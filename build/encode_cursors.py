# -*- coding: utf-8 -*-
"""
光标皮肤 · 编码与打包资源（双包：whale / gpt）
输入：build/design/<pack>/<id>/frame_XX.png（384x384 完整帧）
      build/design/<pack>/<id>/frame_small_XX.png（96x96 小尺寸简化帧）
      build/design/<pack>/manifest.json
输出：build/out/pack/<pack>/*.cur|*.ani
      build/out/ui/<pack>/u_<id>_<i>.png、hero.png、cover.png
      build/out/icon_<pack>.ico、build/out/manifest_<pack>.json
说明：32/48 两个小尺寸用简化帧缩小，64/96 用完整帧缩小；热点按各尺寸所在帧重新校验。
"""
import os, json, struct, shutil, sys, io
from PIL import Image, ImageDraw

BASE = os.path.dirname(os.path.abspath(__file__))
SRC = os.path.join(BASE, '..')
DESIGN_ROOT = os.path.join(BASE, 'design')
OUT = os.path.join(BASE, 'out')
SIZES = [32, 48, 64, 96]
SMALL_SIZES = [32, 48]
DESIGN_W = 384

PACKS = {
    'whale': {'icon_bg': ((110, 140, 255), (140, 165, 255)), 'icon_src': ('render', 'out', 'expr_happy.png')},
    'gpt': {'icon_bg': ((242, 112, 45), (255, 160, 90)), 'icon_src': ('render', 'out', 'gpt', 'expr_happy.png')},
}


# ------------------------------------------------------------------ CUR
def build_dib(im):
    size = im.size[0]
    px = im.load()
    rowbytes = ((size + 31) // 32) * 4
    rows, masks = [], []
    for y in range(size - 1, -1, -1):
        row = bytearray(size * 4)
        mrow = bytearray(rowbytes)
        for x in range(size):
            r, g, b, a = px[x, y]
            row[x * 4:x * 4 + 4] = bytes((b, g, r, a))
            if a == 0:
                mrow[x // 8] |= (0x80 >> (x % 8))
        rows.append(bytes(row)); masks.append(bytes(mrow))
    xor = b''.join(rows); andm = b''.join(masks)
    bih = struct.pack('<IiiHHIIiiII', 40, size, size * 2, 1, 32, 0, len(xor) + len(andm), 0, 0, 0, 0)
    return bih + xor + andm


def build_cur(items):
    """items: [(size, RGBA Image, hotspot_x, hotspot_y), ...] 按尺寸升序。
    CUR 目录项的后两个 WORD 是热点坐标（不是 planes/bitcount）。"""
    header = struct.pack('<HHH', 0, 2, len(items))
    offset = 6 + 16 * len(items)
    entries, data = b'', b''
    for size, im, hx, hy in items:
        dib = build_dib(im)
        entries += struct.pack('<BBBBHHII', size % 256, size % 256, 0, 0, hx, hy, len(dib), offset)
        data += dib
        offset += len(dib)
    return header + entries + data


# ------------------------------------------------------------------ ANI
def riff_chunk(fourcc, data):
    pad = b'\x00' if len(data) % 2 else b''
    return fourcc + struct.pack('<I', len(data)) + data + pad


def build_ani(frame_curs, jif_rate=5):
    n = len(frame_curs)
    anih = struct.pack('<IIIIIIIII', 36, n, n, 0, 0, 32, 1, jif_rate, 0x1)
    rate = riff_chunk(b'rate', b''.join(struct.pack('<I', jif_rate) for _ in range(n)))
    fram = b'fram' + b''.join(riff_chunk(b'icon', c) for c in frame_curs)
    body = riff_chunk(b'anih', anih) + rate + riff_chunk(b'LIST', fram)
    return b'RIFF' + struct.pack('<I', 4 + len(body)) + b'ACON' + body


# ------------------------------------------------------------------ 热点
def hotspot_for(im, hx_d, hy_d):
    """把 384 设计坐标换算到当前尺寸；若落在透明处，就近找实色像素。"""
    size = im.size[0]
    a = im.getchannel('A')
    hx = int(round(hx_d * size / DESIGN_W))
    hy = int(round(hy_d * size / DESIGN_W))
    hx = max(0, min(size - 1, hx)); hy = max(0, min(size - 1, hy))
    if a.getpixel((hx, hy)) >= 40:
        return hx, hy
    best = None
    for rad in range(1, 12):
        for dy in range(-rad, rad + 1):
            for dx in range(-rad, rad + 1):
                x, y = hx + dx, hy + dy
                if 0 <= x < size and 0 <= y < size and a.getpixel((x, y)) >= 60:
                    d = dx * dx + dy * dy
                    if best is None or d < best[0]:
                        best = (d, x, y)
        if best:
            return best[1], best[2]
    return hx, hy


# ------------------------------------------------------------------ 校验
def parse_cur(buf):
    reserved, typ, cnt = struct.unpack_from('<HHH', buf, 0)
    assert typ == 2, 'not a CUR'
    entries = []
    for i in range(cnt):
        w, h, cc, rs, hsx, hsy, bytes_in, off = struct.unpack_from('<BBBBHHII', buf, 6 + 16 * i)
        bih = struct.unpack_from('<IiiHHIIiiII', buf, off)
        assert bih[0] == 40 and bih[1] == w and bih[2] == w * 2 and bih[4] == 32, 'bad DIB'
        assert 0 <= hsx < w and 0 <= hsy < w, 'hotspot out of range'
        entries.append({'w': w, 'h': h, 'hsx': hsx, 'hsy': hsy, 'bpp': 32, 'bytes': bytes_in, 'offset': off})
    return entries


def cur_pixel_alpha(buf, entry, x, y):
    off = entry['offset']
    w = entry['w']
    xor_off = off + 40
    row = w - 1 - y
    return buf[xor_off + row * w * 4 + x * 4 + 3]


def parse_ani(buf):
    assert buf[:4] == b'RIFF' and buf[8:12] == b'ACON', 'not RIFF/ACON'
    riff_size = struct.unpack_from('<I', buf, 4)[0]
    assert riff_size + 8 == len(buf), f'riff size {riff_size} vs {len(buf)}'
    pos = 12
    info = {'frames': 0, 'rate': [], 'curs': []}
    while pos < len(buf):
        cc = buf[pos:pos + 4]; sz = struct.unpack_from('<I', buf, pos + 4)[0]
        data = buf[pos + 8:pos + 8 + sz]
        if cc == b'anih':
            vals = struct.unpack_from('<IIIIIIIII', data, 0)
            info['frames'] = vals[1]; info['jif'] = vals[7]; info['flags'] = vals[8]
        elif cc == b'rate':
            info['rate'] = list(struct.unpack(f'<{sz // 4}I', data))
        elif cc == b'LIST':
            assert data[:4] == b'fram'
            p = 4
            while p < sz:
                c2 = data[p:p + 4]; s2 = struct.unpack_from('<I', data, p + 4)[0]
                if c2 == b'icon':
                    info['curs'].append(data[p + 8:p + 8 + s2])
                p += 8 + s2 + (s2 % 2)
        pos += 8 + sz + (sz % 2)
    return info


def build_icon(pack):
    bg = PACKS[pack]['icon_bg']
    src_path = os.path.join(SRC, *PACKS[pack]['icon_src'])
    src = Image.open(src_path).convert('RGBA')
    wb = src.crop(src.split()[-1].getbbox())
    icon_sizes = [16, 24, 32, 48, 64, 128, 256]
    icons = []
    for s in icon_sizes:
        canvas = Image.new('RGBA', (s, s), (0, 0, 0, 0))
        mask = Image.new('L', (s * 4, s * 4), 0)
        ImageDraw.Draw(mask).rounded_rectangle([0, 0, s * 4 - 1, s * 4 - 1], radius=int(s * 4 * 0.23), fill=255)
        mask = mask.resize((s, s), Image.LANCZOS)
        g = Image.new('RGBA', (s, s))
        for yy in range(s):
            for xx in range(s):
                t = (xx + yy) / (2 * s)
                g.putpixel((xx, yy), (int(bg[0][0] + (bg[1][0] - bg[0][0]) * t),
                                      int(bg[0][1] + (bg[1][1] - bg[0][1]) * t),
                                      int(bg[0][2] + (bg[1][2] - bg[0][2]) * t), 255))
        canvas.paste(g, (0, 0), mask)
        th = int(s * 0.88)
        tw = int(th * wb.width / wb.height)
        wl = wb.resize((tw, th), Image.LANCZOS)
        canvas.alpha_composite(wl, ((s - tw) // 2, int(s * 0.07)))
        icons.append(canvas)
    blobs = []
    for s, im in zip(icon_sizes, icons):
        b = io.BytesIO(); im.save(b, 'PNG'); blobs.append(b.getvalue())
    hdr = struct.pack('<HHH', 0, 1, len(icons))
    off = 6 + 16 * len(icons)
    ent = b''
    for s, b in zip(icon_sizes, blobs):
        ent += struct.pack('<BBBBHHII', s % 256, s % 256, 0, 0, 1, 32, len(b), off)
        off += len(b)
    ico_path = os.path.join(OUT, f'icon_{pack}.ico')
    with open(ico_path, 'wb') as f:
        f.write(hdr + ent + b''.join(blobs))
    print('icon', pack, os.path.getsize(ico_path))


def encode_pack(pack):
    design = os.path.join(DESIGN_ROOT, pack)
    pack_dir = os.path.join(OUT, 'pack', pack)
    ui_dir = os.path.join(OUT, 'ui', pack)
    os.makedirs(pack_dir, exist_ok=True)
    os.makedirs(ui_dir, exist_ok=True)
    manifest = json.load(open(os.path.join(design, 'manifest.json'), encoding='utf-8'))
    full = []
    for m in manifest:
        sid, key, fname, kind = m['id'], m['key'], m['file'], m['kind']
        n = m['frames']
        frames = [Image.open(os.path.join(design, sid, f'frame_{i:02d}.png')).convert('RGBA') for i in range(n)]
        smalls = [Image.open(os.path.join(design, sid, f'frame_small_{i:02d}.png')).convert('RGBA') for i in range(n)]
        # 每个尺寸的帧：32/48 用简化帧，64/96 用完整帧
        sized = []
        for i in range(n):
            row = []
            for s in SIZES:
                src_im = smalls[i] if s in SMALL_SIZES else frames[i]
                row.append((s, src_im.resize((s, s), Image.LANCZOS)))
            sized.append(row)
        hotspots = {}
        for si, s in enumerate(SIZES):
            hotspots[s] = hotspot_for(sized[0][si][1], m['hotspot'][0], m['hotspot'][1])
        ext = 'ani' if kind == 'ani' else 'cur'
        outname = f"{sid}_{fname}.{ext}"
        if kind == 'ani':
            curs = [build_cur([(s, f, hotspots[s][0], hotspots[s][1]) for s, f in sized[i]]) for i in range(n)]
            data = build_ani(curs, jif_rate=5)
        else:
            data = build_cur([(s, f, hotspots[s][0], hotspots[s][1]) for s, f in sized[0]])
        path = os.path.join(pack_dir, outname)
        with open(path, 'wb') as f:
            f.write(data)
        # ---------------- 校验
        if kind == 'ani':
            info = parse_ani(data)
            assert info['frames'] == n and len(info['curs']) == n and info['rate'] == [5] * n, f'ANI check fail {outname}'
            for fr in info['curs']:
                ents = parse_cur(fr)
                assert len(ents) == len(SIZES)
                for s, e in zip(SIZES, ents):
                    assert e['w'] == s and e['bpp'] == 32
        else:
            ents = parse_cur(data)
            assert len(ents) == len(SIZES)
            for s, e in zip(SIZES, ents):
                assert e['w'] == s and e['bpp'] == 32
        for si, s in enumerate(SIZES):
            hx, hy = hotspots[s]
            alpha0 = sized[0][si][1].getchannel('A').getpixel((hx, hy))
            assert alpha0 >= 40, f'hotspot transparent {outname} {s}px {(hx, hy)} alpha={alpha0}'
            if kind == 'static':
                assert (ents[si]['hsx'], ents[si]['hsy']) == (hx, hy), 'hotspot not written'
                a2 = cur_pixel_alpha(data, ents[si], hx, hy)
                assert a2 >= 40, f'hotspot transparent in encoded cur {outname} {s}px'
            else:
                for fi, fr in enumerate(info['curs']):
                    e = parse_cur(fr)[si]
                    assert (e['hsx'], e['hsy']) == (hx, hy), 'ani frame hotspot mismatch'
        # UI 帧（192px）
        for i, f in enumerate(frames):
            f.resize((192, 192), Image.LANCZOS).save(os.path.join(ui_dir, f'u_{sid}_{i:02d}.png'))
        size_bytes = os.path.getsize(path)
        print(f'[{pack}] {outname:20s} {size_bytes/1024:7.1f} KB  hotspots={hotspots}')
        full.append({**m, 'file': outname, 'bytes': size_bytes,
                     'hotspots': {str(k): list(v) for k, v in hotspots.items()}})

    build_icon(pack)
    src_path = os.path.join(SRC, *PACKS[pack]['icon_src'])
    src = Image.open(src_path).convert('RGBA')
    wb = src.crop(src.split()[-1].getbbox())
    hero = wb.resize((round(256 * wb.width / wb.height), 256), Image.LANCZOS)
    hero.save(os.path.join(ui_dir, 'hero.png'))
    cover = Image.open(os.path.join(design, '01', 'frame_00.png')).convert('RGBA').resize((160, 160), Image.LANCZOS)
    cover.save(os.path.join(ui_dir, 'cover.png'))
    with open(os.path.join(OUT, f'manifest_{pack}.json'), 'w', encoding='utf-8') as f:
        json.dump(full, f, ensure_ascii=False, indent=2)
    print('pack done', pack, 'slots =', len(full))


def main():
    packs = sys.argv[1:] or list(PACKS.keys())
    if not os.path.isdir(OUT):
        os.makedirs(OUT)
    if len(packs) == len(PACKS):
        for sub in ('pack', 'ui'):
            d = os.path.join(OUT, sub)
            if os.path.isdir(d):
                shutil.rmtree(d)
    os.makedirs(os.path.join(OUT, 'pack'), exist_ok=True)
    os.makedirs(os.path.join(OUT, 'ui'), exist_ok=True)
    for pk in packs:
        encode_pack(pk)
    print('ALL OK')


if __name__ == '__main__':
    main()