# -*- coding: utf-8 -*-
"""
光标皮肤 · 图稿合成（双包：whale 小鲸鱼蓝色系 / gpt 银白角色橙色系）
输入：render/out/expr_*.png（whale，Coopanion deepseek scheme 渲染）
      render/out/gpt/expr_*.png（gpt，Coopanion chatgpt scheme 渲染）
输出：build/design/<pack>/<slot>/frame_XX.png（384x384 RGBA，full 方案）
      build/design/<pack>/<slot>/frame_small_XX.png（96x96 简化方案，用于 32/48 小尺寸）
      build/design/<pack>/manifest.json
"""
import os, json, math, shutil
import numpy as np
from PIL import Image, ImageDraw, ImageFont, ImageFilter, ImageChops

BASE = os.path.dirname(os.path.abspath(__file__))
SRC = os.path.join(BASE, '..')
RENDER_OUT = os.path.join(SRC, 'render', 'out')
DESIGN_ROOT = os.path.join(BASE, 'design')

W = 384            # 设计尺寸
S = 2              # 超采样倍数（small 方案为 1）
WS = W * S
OW = 7             # 白色描边厚度（设计像素）
FONT_B = r'C:\Windows\Fonts\segoeuib.ttf'
SMALL = False      # True 时输出小尺寸简化方案

WHITE = (255, 255, 255)

# 当前包的全局配置（use_pack 切换）
OUT = RENDER_OUT
DESIGN = os.path.join(DESIGN_ROOT, 'whale')
BLUE_L = BLUE = BLUE_D = NAVY = GOLD_L = GOLD = CYAN_L = PINK_L = RED = WHITE
STICKER_COL = (255, 255, 255)
STICKER_RIM = None

PACKS = {
    # 小鲸鱼：DeepSeek 蓝（沿用 v1 配色）
    'whale': {
        'scheme': 'deepseek', 'title': '小鲸鱼', 'lang': 'zh',
        'src': RENDER_OUT,
        'pal': {
            'BLUE_L': (122, 150, 255), 'BLUE': (77, 107, 254), 'BLUE_D': (45, 68, 214), 'NAVY': (27, 37, 89),
            'GOLD_L': (255, 226, 150), 'GOLD': (255, 184, 77), 'CYAN_L': (140, 226, 255),
            'PINK_L': (255, 130, 150), 'RED': (232, 72, 90),
        },
        'sticker': (255, 255, 255), 'rim': None,
    },
    # GPT：银白女仆 + 橙色 #F2702D 指针，暖色描边 + 橙色外圈
    'gpt': {
        'scheme': 'chatgpt', 'title': 'GPT', 'lang': 'en',
        'src': os.path.join(RENDER_OUT, 'gpt'),
        'pal': {
            'BLUE_L': (255, 176, 108), 'BLUE': (242, 112, 45), 'BLUE_D': (186, 68, 16), 'NAVY': (84, 32, 10),
            'GOLD_L': (255, 243, 205), 'GOLD': (255, 200, 112), 'CYAN_L': (255, 218, 168),
            'PINK_L': (255, 130, 150), 'RED': (232, 72, 90),
        },
        'sticker': (255, 249, 242), 'rim': (242, 112, 45),
    },
}


def use_pack(name, small=False):
    """切换全局配色 / 素材目录 / 小尺寸模式。"""
    global OUT, DESIGN, SMALL, S, WS, OW
    global BLUE_L, BLUE, BLUE_D, NAVY, GOLD_L, GOLD, CYAN_L, PINK_L, RED, WHITE, STICKER_COL, STICKER_RIM
    p = PACKS[name]
    OUT = p['src']
    DESIGN = os.path.join(DESIGN_ROOT, name)
    pal = p['pal']
    BLUE_L, BLUE, BLUE_D, NAVY = pal['BLUE_L'], pal['BLUE'], pal['BLUE_D'], pal['NAVY']
    GOLD_L, GOLD, CYAN_L = pal['GOLD_L'], pal['GOLD'], pal['CYAN_L']
    PINK_L, RED = pal['PINK_L'], pal['RED']
    WHITE = (255, 255, 255)
    STICKER_COL = p['sticker']
    STICKER_RIM = p['rim']
    SMALL = small
    S = 1 if small else 2
    WS = W * S
    OW = 6 if small else 7
    _layer_cache.clear()


# ---------------------------------------------------------------- 基础工具
def new_canvas():
    return Image.new('RGBA', (WS, WS), (0, 0, 0, 0))


def sc(pts):
    return [(x * S, y * S) for x, y in pts]


def poly_mask(pts, grow=0):
    """多边形蒙版；grow>0 时外扩 grow 像素（圆角）。"""
    m = Image.new('L', (WS, WS), 0)
    dr = ImageDraw.Draw(m)
    p = sc(pts)
    if grow > 0:
        g = grow * S
        dr.line(p + [p[0]], fill=255, width=int(2 * g), joint='curve')
        for x, y in p:
            dr.ellipse([x - g, y - g, x + g, y + g], fill=255)
    dr.polygon(p, fill=255)
    return m


def line_mask(p1, p2, width, grow=0):
    """粗线段蒙版（圆头）。"""
    m = Image.new('L', (WS, WS), 0)
    dr = ImageDraw.Draw(m)
    a, b = (p1[0] * S, p1[1] * S), (p2[0] * S, p2[1] * S)
    w = (width + 2 * grow) * S
    dr.line([a, b], fill=255, width=int(w))
    r = w / 2
    dr.ellipse([a[0] - r, a[1] - r, a[0] + r, a[1] + r], fill=255)
    dr.ellipse([b[0] - r, b[1] - r, b[0] + r, b[1] + r], fill=255)
    return m


def roundrect_mask(box, radius, grow=0):
    m = Image.new('L', (WS, WS), 0)
    dr = ImageDraw.Draw(m)
    x0, y0, x1, y1 = box
    g = grow
    dr.rounded_rectangle([(x0 - g) * S, (y0 - g) * S, (x1 + g) * S, (y1 + g) * S],
                         radius=(radius + g) * S, fill=255)
    return m


def ellipse_mask(cx, cy, rx, ry=None, grow=0):
    ry = rx if ry is None else ry
    m = Image.new('L', (WS, WS), 0)
    dr = ImageDraw.Draw(m)
    dr.ellipse([(cx - rx - grow) * S, (cy - ry - grow) * S, (cx + rx + grow) * S, (cy + ry + grow) * S], fill=255)
    return m


def ring_mask(cx, cy, r_out, r_in, grow=0):
    """圆环；grow 为外圈描边厚度（外半径 +grow，内半径 -grow 保持环厚）。"""
    a = ellipse_mask(cx, cy, r_out + grow, grow=grow)
    b = ellipse_mask(cx, cy, max(1, r_in - grow))
    return ImageChops.subtract(a, b)


def arc_mask(cx, cy, r, thickness, a0, a1, steps=64, grow=0):
    """圆弧（中心线半径 r，线宽 thickness，角度制，带圆头）。"""
    m = Image.new('L', (WS, WS), 0)
    dr = ImageDraw.Draw(m)
    w = (thickness + 2 * grow) * S
    n = max(8, int(steps * max(1, abs(a1 - a0)) / 360))
    pts = []
    for i in range(n + 1):
        a = math.radians(a0 + (a1 - a0) * i / n)
        pts.append((cx + r * math.cos(a), cy + r * math.sin(a)))
    dr.line(sc(pts), fill=255, width=int(w), joint='curve')
    rr = w / 2
    for (x, y) in (pts[0], pts[-1]):
        dr.ellipse([x * S - rr, y * S - rr, x * S + rr, y * S + rr], fill=255)
    return m


def text_mask(txt, cx, cy, size, font=FONT_B):
    m = Image.new('L', (WS, WS), 0)
    dr = ImageDraw.Draw(m)
    f = ImageFont.truetype(font, int(size * S))
    dr.text((cx * S, cy * S), txt, font=f, fill=255, anchor='mm')
    return m


def union(*masks):
    out = masks[0]
    for m in masks[1:]:
        out = ImageChops.lighter(out, m)
    return out


def add_mask(img, mask, color, alpha=255):
    layer = Image.new('RGBA', img.size, color + (alpha,))
    layer.putalpha(ImageChops.multiply(layer.getchannel('A'), mask))
    img.alpha_composite(layer)


def gradient_rgba(size, c1, c2, direction=(1, 1)):
    w, h = size
    import numpy as np
    xs = np.linspace(0, 1, w, dtype=np.float32)[None, :]
    ys = np.linspace(0, 1, h, dtype=np.float32)[:, None]
    dx, dy = direction
    norm = math.hypot(dx, dy) or 1.0
    v = xs * (dx / norm) + ys * (dy / norm)
    t = (v - float(v.min())) / (float(v.max() - v.min()) or 1.0)
    t = np.clip(t, 0, 1)[..., None]
    c1 = np.array(c1, dtype=np.float32); c2 = np.array(c2, dtype=np.float32)
    arr = (c1[None, None, :] * (1 - t) + c2[None, None, :] * t).astype('uint8')
    return Image.fromarray(arr, 'RGB').convert('RGBA')


def add_gradient(img, mask, c1, c2, direction=(1, 1)):
    g = gradient_rgba(img.size, c1, c2, direction)
    g.putalpha(ImageChops.multiply(g.getchannel('A'), mask))
    img.alpha_composite(g)


def add_gloss(img, mask, alpha=95):
    """在蒙版上叠一层柔和白色高光（左上）。"""
    g = gradient_rgba(img.size, (255, 255, 255), (255, 255, 255), (1, 1))
    a = ImageChops.multiply(mask, g.getchannel('A'))
    # 用竖向渐隐
    import numpy as np
    fade = np.linspace(1, 0, img.size[1], dtype=np.float32)[:, None]
    fa = (np.array(a, dtype=np.float32) * fade * alpha / 255).astype('uint8')
    layer = Image.new('RGBA', img.size, (255, 255, 255, 0))
    layer.putalpha(Image.fromarray(fa, 'L'))
    img.alpha_composite(layer)


def _dilate(a, ow):
    pad = ow + 2
    ap = np.pad(a, pad)
    h = ap.copy()
    for d in range(1, ow + 1):
        h[:, d:] |= ap[:, :-d]
        h[:, :-d] |= ap[:, d:]
    v = h.copy()
    for d in range(1, ow + 1):
        v[d:, :] |= h[:-d, :]
        v[:-d, :] |= h[d:, :]
    return v, pad


def _mask_from(v):
    return Image.fromarray((v * 255).astype('uint8')).filter(ImageFilter.GaussianBlur(0.7)).point(lambda x: 255 if x > 60 else 0)


def sticker(im, ow=9, col=None, rim=None, rim_w=0):
    """给透明 PNG 加贴纸描边；rim 为可选外圈颜色（在最外层扩 ow+rim_w 像素处画 rim 色，内侧 ow 像素画 col 色）。"""
    im = im.convert('RGBA')
    col = col or STICKER_COL
    rim = STICKER_RIM if rim is None else rim
    a = np.array(im.getchannel('A')) > 28
    H, Wd = a.shape
    total = ow + (rim_w if (rim is not None and rim_w > 0) else 0)
    v, pad = _dilate(a, total)
    out = Image.new('RGBA', (Wd + 2 * pad, H + 2 * pad), (0, 0, 0, 0))
    if rim is not None and rim_w > 0:
        rl = Image.new('RGBA', out.size, tuple(rim) + (255,))
        rl.putalpha(_mask_from(v))
        out.alpha_composite(rl)
        v2, pad2 = _dilate(a, ow)
        m2 = Image.new('L', out.size, 0)
        m2.paste(_mask_from(v2), (pad - pad2, pad - pad2))
        wl = Image.new('RGBA', out.size, tuple(col) + (255,))
        wl.putalpha(m2)
        out.alpha_composite(wl)
    else:
        wl = Image.new('RGBA', out.size, tuple(col) + (255,))
        wl.putalpha(_mask_from(v))
        out.alpha_composite(wl)
    out.alpha_composite(im, (pad, pad))
    return out


def paste_clip(canvas, im, pos):
    x, y = int(round(pos[0])), int(round(pos[1]))
    Wc, Hc = canvas.size
    x0, y0 = max(0, x), max(0, y)
    x1, y1 = min(Wc, x + im.width), min(Hc, y + im.height)
    if x1 <= x0 or y1 <= y0:
        return
    canvas.alpha_composite(im.crop((x0 - x, y0 - y, x1 - x, y1 - y)), (x0, y0))


_layer_cache = {}


def _soft_bottom(im, fade=56):
    """把裁切图底部渐隐，让角色像从光标后面探出来，而不是硬边裁切。"""
    import numpy as np
    a = np.array(im.getchannel('A')).astype(np.float32)
    H = a.shape[0]
    r = np.arange(H, dtype=np.float32)[:, None]
    k = np.clip((H - r) / fade, 0, 1)
    k = k * k * (3 - 2 * k)
    a = (a * k).astype('uint8')
    im = im.copy()
    im.putalpha(Image.fromarray(a, 'L'))
    return im


CROP_BOX = {
    'head': (116, 56, 564, 530),
    'bust': (120, 190, 560, 560),
    'mini': (168, 108, 536, 476),     # 小尺寸简化：只保留脸部与刘海，放大五官
    'full': None,
}


def whale_layer(expr, h, crop='head', ow=9, flip=False, fade=56):
    key = (expr, h, crop, ow, flip, fade, SMALL)
    if key in _layer_cache:
        return _layer_cache[key]
    if SMALL:
        # 小尺寸简化方案：收紧到脸部、去掉底部渐隐、加粗描边，让 32/48px 下五官仍可辨
        crop, fade, ow = 'mini', 0, max(ow, 11)
    src = Image.open(os.path.join(OUT, f'expr_{expr}.png')).convert('RGBA')
    box = CROP_BOX[crop]
    im = src.crop(box) if box else src.crop(src.split()[-1].getbbox())
    if flip:
        im = im.transpose(Image.FLIP_LEFT_RIGHT)
    rim_w = 3 if (STICKER_RIM is not None and SMALL) else 2 if STICKER_RIM is not None else 0
    st = sticker(im, ow=ow, rim_w=rim_w)
    if fade:
        st = _soft_bottom(st, fade)
    w0, h0 = st.size
    th = int(round(h * S))
    tw = int(round(th * w0 / h0))
    st = st.resize((tw, th), Image.LANCZOS)
    _layer_cache[key] = st
    return st


def put_whale(canvas, expr, x, y, h, crop='head', ow=9, flip=False):
    paste_clip(canvas, whale_layer(expr, h, crop, ow, flip), (x * S, y * S))


# ---------------------------------------------------------------- 常用图形
def arrow_pts(k=16.5, tip=(12, 10)):
    base = [(0, 0), (0, 16.5), (4.2, 12.6), (6.9, 18.8), (9.3, 17.8), (6.5, 11.5), (11.7, 11.5)]
    return [(tip[0] + x * k, tip[1] + y * k) for x, y in base]


def draw_arrow_shape(c, pts, outline=OW):
    outer = poly_mask(pts, grow=outline)
    add_mask(c, outer, WHITE)
    fill = poly_mask(pts)
    add_gradient(c, fill, BLUE_L, BLUE_D, (1, 1))


def draw_arrow(c, k=16.5, tip=(12, 10), outline=OW):
    draw_arrow_shape(c, arrow_pts(k, tip), outline)


def check_mark(c, cx, cy, s, outline=6, color=(101, 207, 162)):
    p1, p2, p3 = (cx - 0.55 * s, cy + 0.02 * s), (cx - 0.12 * s, cy + 0.42 * s), (cx + 0.58 * s, cy - 0.42 * s)
    outer = union(line_mask(p1, p2, 0.24 * s, grow=outline), line_mask(p2, p3, 0.24 * s, grow=outline))
    add_mask(c, outer, WHITE)
    fill = union(line_mask(p1, p2, 0.24 * s), line_mask(p2, p3, 0.24 * s))
    add_mask(c, fill, color)


# ---------------------------------------------------------------- 15 枚光标设计
# 每个函数返回 (canvas, hotspot_design(x,y), description)

def c01_arrow(t=None):
    c = new_canvas()
    put_whale(c, 'happy', 162, 92, 226)
    draw_arrow(c, 16.4, (12, 10))
    return c, (14, 13), '小鲸鱼贴着经典指针探头微笑，最日常的「正常选择」'


def c02_help(t=None):
    c = new_canvas()
    put_whale(c, 'surprised', 162, 100, 222)
    draw_arrow(c, 14.2, (10, 10))
    bob = 9 * math.sin(2 * math.pi * t)
    # 问号徽章
    bx, by, r = 310, 68 + bob, 44
    add_mask(c, ellipse_mask(bx, by, r + 7), WHITE)
    add_gradient(c, ellipse_mask(bx, by, r), GOLD_L, GOLD, (0.4, 1))
    # 高光
    add_mask(c, ellipse_mask(bx - 14, by - 16, 14, 9), (255, 255, 255), 95)
    add_mask(c, text_mask('?', bx, by - 2, 66), NAVY)
    return c, (12, 12), '惊讶的小鲸鱼顶着晃动的问号徽章——「帮助选择」'


def c03_appstarting(t=None):
    c = new_canvas()
    put_whale(c, 'happy', 150, 90, 232)
    draw_arrow(c, 13.6, (10, 10))
    # 三个跳动的思考点
    for i in range(3):
        ph = (t - i * 0.14) % 1.0
        k = 0.5 + 0.5 * math.sin(math.pi * ph) if ph < 0.6 else 0.35 + 0.15 * (1 - ph)
        r = 10 + 9 * k
        cx, cy = 296 + i * 33, 68 - i * 10 - 6 * k
        add_mask(c, ellipse_mask(cx, cy, r + 6), WHITE)
        add_gradient(c, ellipse_mask(cx, cy, r), BLUE_L if i < 2 else GOLD_L, BLUE if i < 2 else GOLD, (0.3, 1))
    return c, (12, 12), '小鲸鱼在后台悄悄打字，三个小球轮流跳动——「后台运行」'


def c04_wait(t=None):
    c = new_canvas()
    put_whale(c, 'sleepy', 82, 76, 232)
    # 外圈旋转加载环
    cx, cy, R = 192, 194, 170
    a0 = -90 + 360 * t
    a1 = a0 + 235
    outer = arc_mask(cx, cy, R, 22, a0, a1, grow=OW)
    add_mask(c, outer, WHITE)
    fill = arc_mask(cx, cy, R, 22, a0, a1)
    add_gradient(c, fill, CYAN_L, BLUE, (0.2, 1))
    # 环上的小装饰点
    for i in range(2):
        a = math.radians(a0 + 235 + 26 + i * 22)
        px, py = cx + R * math.cos(a), cy + R * math.sin(a)
        r = 8 - i * 2.5
        add_mask(c, ellipse_mask(px, py, r + 5), WHITE)
        add_mask(c, ellipse_mask(px, py, r), BLUE)
    return c, (192, 194), '困困的小鲸鱼被旋转光环包围——「忙碌」'


def c05_crosshair(t=None):
    c = new_canvas()
    put_whale(c, 'excited', 216, 10, 170)
    cx, cy = 172, 192
    # 外环
    outer = ring_mask(cx, cy, 112, 82, grow=OW)
    add_mask(c, outer, WHITE)
    fill = ring_mask(cx, cy, 112, 82)
    add_gradient(c, fill, BLUE_L, BLUE_D, (1, 1))
    # 四向刻度
    for ang in (0, 90, 180, 270):
        a = math.radians(ang)
        p1 = (cx + 132 * math.cos(a), cy + 132 * math.sin(a))
        p2 = (cx + 92 * math.cos(a), cy + 92 * math.sin(a))
        add_mask(c, line_mask(p1, p2, 20, grow=OW), WHITE)
        add_gradient(c, line_mask(p1, p2, 20), BLUE_L, BLUE, (1, 1))
    # 中心点
    add_mask(c, ellipse_mask(cx, cy, 22 + OW), WHITE)
    add_gradient(c, ellipse_mask(cx, cy, 22), GOLD_L, GOLD, (0.4, 1))
    add_mask(c, ellipse_mask(cx - 6, cy - 7, 6), (255, 255, 255), 200)
    return c, (cx, cy), '瞄准环 + 十字刻度，小鲸鱼在旁边两眼放光——「精确选择」'


def c06_ibeam(t=None):
    c = new_canvas()
    put_whale(c, 'wink', 178, 74, 212)
    # I 形光标
    vbar = line_mask((150, 46), (150, 338), 30)
    top = line_mask((100, 46), (200, 46), 28)
    bot = line_mask((100, 338), (200, 338), 28)
    fill = union(vbar, top, bot)
    outer = union(line_mask((150, 46), (150, 338), 30, grow=OW),
                  line_mask((100, 46), (200, 46), 28, grow=OW),
                  line_mask((100, 338), (200, 338), 28, grow=OW))
    add_mask(c, outer, WHITE)
    add_gradient(c, fill, BLUE_L, BLUE_D, (1, 0.4))
    add_mask(c, line_mask((143, 70), (143, 310), 5), (255, 255, 255), 120)
    return c, (150, 150), '带衬线的蓝色 I 形光标，小鲸鱼眨眼探头——「文本选择」'


def c07_nwpen(t=None):
    c = new_canvas()
    put_whale(c, 'happy', 186, 86, 204)
    # 钢笔：笔尖在左下，笔杆指向右上
    ux, uy = 0.7071, -0.7071
    px, py = 0.7071, 0.7071
    tip = (46, 340)
    base = (tip[0] + 74 * ux, tip[1] + 74 * uy)          # 笔尖根部中心
    top = (base[0] + 172 * ux, base[1] + 172 * uy)        # 笔杆末端中心
    hw_n, hw_b = 27, 29
    nib = [tip, (base[0] + hw_n * px, base[1] + hw_n * py), (base[0] - hw_n * px, base[1] - hw_n * py)]
    n1 = (base[0] + hw_n * px, base[1] + hw_n * py)
    n2 = (base[0] - hw_n * px, base[1] - hw_n * py)
    b1 = (base[0] + hw_b * px, base[1] + hw_b * py)
    b2 = (base[0] - hw_b * px, base[1] - hw_b * py)
    t1 = (top[0] + hw_b * px, top[1] + hw_b * py)
    t2 = (top[0] - hw_b * px, top[1] - hw_b * py)
    barrel = [b1, b2, t2, t1]
    # 外形白色描边（多边形 + 圆角）
    outer_nib = poly_mask(nib, grow=OW)
    outer_bar = union(poly_mask(barrel, grow=OW), ellipse_mask(top[0], top[1], hw_b, grow=OW))
    add_mask(c, union(outer_nib, outer_bar), WHITE)
    # 笔杆渐变
    fill_bar = union(poly_mask(barrel), ellipse_mask(top[0], top[1], hw_b))
    add_gradient(c, fill_bar, BLUE_L, BLUE_D, (1, -1))
    # 笔尖金色
    add_gradient(c, poly_mask(nib), GOLD_L, GOLD, (-0.6, 1))
    # 笔尖中缝 + 气孔
    add_mask(c, line_mask(tip, base, 4), NAVY, 220)
    add_mask(c, ellipse_mask(base[0] - 6 * ux, base[1] - 6 * uy, 5), NAVY, 220)
    # 笔环
    ring1 = (base[0] + 34 * ux, base[1] + 34 * uy)
    add_mask(c, line_mask((ring1[0] + hw_b * px, ring1[1] + hw_b * py), (ring1[0] - hw_b * px, ring1[1] - hw_b * py), 9), (255, 255, 255), 210)
    ring2 = (base[0] + 52 * ux, base[1] + 52 * uy)
    add_mask(c, line_mask((ring2[0] + hw_b * px, ring2[1] + hw_b * py), (ring2[0] - hw_b * px, ring2[1] - hw_b * py), 9), CYAN_L, 235)
    # 笔杆高光
    hl1 = (base[0] + 20 * ux + 14 * px, base[1] + 20 * uy + 14 * py)
    hl2 = (top[0] - 24 * ux + 14 * px, top[1] - 24 * uy + 14 * py)
    add_mask(c, line_mask(hl1, hl2, 6), (255, 255, 255), 140)
    return c, (48, 338), '金色笔尖的蓝杆钢笔，小鲸鱼在笔杆旁探头——「手写输入」'


def c08_no(t=None):
    c = new_canvas()
    put_whale(c, 'sad', 184, 88, 208)
    cx, cy = 162, 196
    outer = ring_mask(cx, cy, 148, 113, grow=OW)
    add_mask(c, outer, WHITE)
    fill = ring_mask(cx, cy, 148, 113)
    add_gradient(c, fill, PINK_L, RED, (0.6, 1))
    # 斜杠
    a = math.radians(-45)
    p1 = (cx + 100 * math.cos(a), cy + 100 * math.sin(a))
    p2 = (cx - 100 * math.cos(a), cy - 100 * math.sin(a))
    add_mask(c, line_mask(p1, p2, 28, grow=OW), WHITE)
    add_gradient(c, line_mask(p1, p2, 28), PINK_L, RED, (1, 1))
    return c, (cx, cy), '红色禁止环配上委屈的小鲸鱼——「不可用」'


def c09_sizens(t=None):
    c = new_canvas()
    put_whale(c, 'surprised', 176, 94, 212)
    # 上下双箭头
    shaft = line_mask((150, 106), (150, 280), 30)
    up = poly_mask([(150, 22), (96, 112), (204, 112)])
    dn = poly_mask([(150, 362), (96, 272), (204, 272)])
    outer = union(line_mask((150, 106), (150, 280), 30, grow=OW),
                  poly_mask([(150, 22), (96, 112), (204, 112)], grow=OW),
                  poly_mask([(150, 362), (96, 272), (204, 272)], grow=OW))
    add_mask(c, outer, WHITE)
    add_gradient(c, union(shaft, up, dn), BLUE_L, BLUE_D, (0.3, 1))
    add_mask(c, line_mask((141, 100), (141, 280), 6), (255, 255, 255), 110)
    return c, (150, 192), '上下双箭头，小鲸鱼在箭头后张望——「垂直调整大小」'


def c10_sizewe(t=None):
    c = new_canvas()
    put_whale(c, 'happy', 112, 8, 180)
    # 左右双箭头
    shaft = line_mask((106, 208), (280, 208), 30)
    lf = poly_mask([(22, 208), (108, 152), (108, 264)])
    rt = poly_mask([(362, 208), (276, 152), (276, 264)])
    outer = union(line_mask((106, 208), (280, 208), 30, grow=OW),
                  poly_mask([(22, 208), (108, 152), (108, 264)], grow=OW),
                  poly_mask([(362, 208), (276, 152), (276, 264)], grow=OW))
    add_mask(c, outer, WHITE)
    add_gradient(c, union(shaft, lf, rt), BLUE_L, BLUE_D, (1, 0.4))
    add_mask(c, line_mask((104, 199), (282, 199), 6), (255, 255, 255), 110)
    return c, (192, 208), '左右双箭头，小鲸鱼趴在箭头上方——「水平调整大小」'


def c11_sizenwse(t=None):
    c = new_canvas()
    put_whale(c, 'happy', 184, 24, 206)
    cx, cy = 190, 192
    ux, uy = 0.7071, 0.7071
    px, py = -0.7071, 0.7071
    tipA = (30, 32)                     # 左上
    tipB = (350, 352)                   # 右下
    def head(tip, sgn):
        bx, by = tip[0] + sgn * 74 * ux, tip[1] + sgn * 74 * uy
        return [tip, (bx + 54 * px, by + 54 * py), (bx - 54 * px, by - 54 * py)]
    hA, hB = head(tipA, 1), head(tipB, -1)
    shaft = line_mask((tipA[0] + 60 * ux, tipA[1] + 60 * uy), (tipB[0] - 60 * ux, tipB[1] - 60 * uy), 32)
    outer = union(line_mask((tipA[0] + 60 * ux, tipA[1] + 60 * uy), (tipB[0] - 60 * ux, tipB[1] - 60 * uy), 32, grow=OW),
                  poly_mask(hA, grow=OW), poly_mask(hB, grow=OW))
    add_mask(c, outer, WHITE)
    add_gradient(c, union(shaft, poly_mask(hA), poly_mask(hB)), BLUE_L, BLUE_D, (1, 1))
    return c, (190, 192), '左上—右下对角双箭头，小鲸鱼在右上角探头——「对角调整一」'


def c12_sizenesw(t=None):
    c = new_canvas()
    put_whale(c, 'wink', 4, 32, 200)
    ux, uy = 0.7071, -0.7071
    px, py = 0.7071, 0.7071
    tipA = (32, 352)                    # 左下
    tipB = (352, 36)                    # 右上
    def head(tip, sgn):
        bx, by = tip[0] + sgn * 74 * ux, tip[1] + sgn * 74 * uy
        return [tip, (bx + 54 * px, by + 54 * py), (bx - 54 * px, by - 54 * py)]
    hA, hB = head(tipA, 1), head(tipB, -1)
    p1 = (tipA[0] + 60 * ux, tipA[1] + 60 * uy); p2 = (tipB[0] - 60 * ux, tipB[1] - 60 * uy)
    outer = union(line_mask(p1, p2, 32, grow=OW), poly_mask(hA, grow=OW), poly_mask(hB, grow=OW))
    add_mask(c, outer, WHITE)
    add_gradient(c, union(line_mask(p1, p2, 32), poly_mask(hA), poly_mask(hB)), BLUE_L, BLUE_D, (1, -1))
    return c, (192, 194), '左下—右上对角双箭头，小鲸鱼眨眼——「对角调整二」'


def c13_sizeall(t=None):
    c = new_canvas()
    put_whale(c, 'determined', 214, 212, 160)
    cx, cy = 186, 192
    vshaft = line_mask((cx, 96), (cx, 288), 32)
    hshaft = line_mask((78, cy), (294, cy), 32)
    up = poly_mask([(cx, 22), (132, 104), (240, 104)])
    dn = poly_mask([(cx, 362), (132, 280), (240, 280)])
    lf = poly_mask([(18, cy), (100, 136), (100, 248)])
    rt = poly_mask([(354, cy), (272, 136), (272, 248)])
    outer = union(line_mask((cx, 96), (cx, 288), 32, grow=OW), line_mask((78, cy), (294, cy), 32, grow=OW),
                  poly_mask([(cx, 22), (132, 104), (240, 104)], grow=OW), poly_mask([(cx, 362), (132, 280), (240, 280)], grow=OW),
                  poly_mask([(18, cy), (100, 136), (100, 248)], grow=OW), poly_mask([(354, cy), (272, 136), (272, 248)], grow=OW))
    add_mask(c, outer, WHITE)
    add_gradient(c, union(vshaft, hshaft, up, dn, lf, rt), BLUE_L, BLUE_D, (1, 1))
    add_mask(c, ellipse_mask(cx, cy, 26), NAVY)
    add_mask(c, ellipse_mask(cx, cy, 18), GOLD_L)
    return c, (cx, cy), '四向移动箭头 + 中心金点，小鲸鱼元气满满——「移动」'


def c14_uparrow(t=None):
    c = new_canvas()
    put_whale(c, 'thinking', 148, 92, 212)
    head = poly_mask([(150, 22), (82, 134), (218, 134)])
    shaft = line_mask((150, 118), (150, 340), 36)
    outer = union(poly_mask([(150, 22), (82, 134), (218, 134)], grow=OW), line_mask((150, 118), (150, 340), 36, grow=OW))
    add_mask(c, outer, WHITE)
    add_gradient(c, union(head, shaft), BLUE_L, BLUE_D, (0.4, 1))
    add_mask(c, line_mask((140, 128), (140, 330), 6), (255, 255, 255), 110)
    return c, (150, 34), '向上粗箭头，小鲸鱼托腮思考——「候选选择」'


def c15_hand(t=None):
    c = new_canvas()
    put_whale(c, 'happy', 170, 86, 200)
    # 手套手型：食指竖起
    index = roundrect_mask((62, 30, 108, 208), 23)
    palm = roundrect_mask((56, 156, 216, 336), 46)
    k1 = roundrect_mask((112, 146, 156, 222), 22)
    k2 = roundrect_mask((156, 158, 196, 226), 20)
    k3 = roundrect_mask((196, 180, 228, 236), 16)
    thumb = line_mask((80, 250), (38, 208), 42)
    fill = union(index, palm, k1, k2, k3, thumb)
    outer = union(roundrect_mask((62, 30, 108, 208), 23, grow=OW), roundrect_mask((56, 156, 216, 336), 46, grow=OW),
                  roundrect_mask((112, 146, 156, 222), 22, grow=OW), roundrect_mask((156, 158, 196, 226), 20, grow=OW),
                  roundrect_mask((196, 180, 228, 236), 16, grow=OW), line_mask((80, 250), (38, 208), 42, grow=OW))
    add_mask(c, outer, WHITE)
    add_gradient(c, fill, BLUE_L, BLUE_D, (1, 1))
    # 袖口
    cuff = roundrect_mask((72, 318, 204, 354), 16)
    add_mask(c, roundrect_mask((72, 318, 204, 354), 16, grow=4), WHITE)
    add_gradient(c, cuff, CYAN_L, BLUE, (1, 0))
    # 食指高光 + 指节线
    add_mask(c, line_mask((76, 56), (76, 178), 6), (255, 255, 255), 130)
    for (x, y0, y1) in ((132, 176, 214), (174, 184, 220), (208, 198, 226)):
        add_mask(c, line_mask((x, y0), (x, y1), 5), NAVY, 90)
    return c, (85, 46), '竖起食指的蓝手套，小鲸鱼在掌边探头——「链接选择」'


SLOTS = [
    # id, 注册表键, 中文名, 类型(static/ani), fps, 设计函数, 文件名
    ('01', 'Arrow', '正常选择', 'static', 0, c01_arrow, 'arrow'),
    ('02', 'Help', '帮助选择', 'ani', 12, c02_help, 'help'),
    ('03', 'AppStarting', '后台运行', 'ani', 12, c03_appstarting, 'appstarting'),
    ('04', 'Wait', '忙碌', 'ani', 12, c04_wait, 'wait'),
    ('05', 'Crosshair', '精确选择', 'static', 0, c05_crosshair, 'crosshair'),
    ('06', 'IBeam', '文本选择', 'static', 0, c06_ibeam, 'ibeam'),
    ('07', 'NWPen', '手写输入', 'static', 0, c07_nwpen, 'nwpen'),
    ('08', 'No', '不可用', 'static', 0, c08_no, 'no'),
    ('09', 'SizeNS', '垂直调整', 'static', 0, c09_sizens, 'sizens'),
    ('10', 'SizeWE', '水平调整', 'static', 0, c10_sizewe, 'sizewe'),
    ('11', 'SizeNWSE', '对角调整一', 'static', 0, c11_sizenwse, 'sizenwse'),
    ('12', 'SizeNESW', '对角调整二', 'static', 0, c12_sizenesw, 'sizenesw'),
    ('13', 'SizeAll', '移动', 'static', 0, c13_sizeall, 'sizeall'),
    ('14', 'UpArrow', '候选选择', 'static', 0, c14_uparrow, 'uparrow'),
    ('15', 'Hand', '链接选择', 'static', 0, c15_hand, 'hand'),
]


def render_pack(pack):
    """渲染一个包：先 full（384 设计、2x 超采样），再 small（96 设计、1x，脸部特写简化）。"""
    out_dir = os.path.join(DESIGN_ROOT, pack)
    if os.path.isdir(out_dir):
        shutil.rmtree(out_dir)
    os.makedirs(out_dir, exist_ok=True)
    manifest = []
    for small in (False, True):
        use_pack(pack, small=small)
        print(f'=== pack {pack} small={small} S={S}')
        for sid, key, label, kind, fps, fn, fname in SLOTS:
            d = os.path.join(out_dir, sid)
            os.makedirs(d, exist_ok=True)
            n = 12 if kind == 'ani' else 1
            hs = None
            for i in range(n):
                t = i / n if kind == 'ani' else None
                c, hs, desc = fn(t)
                if small:
                    # 1x 设计稿（384 画布 1 倍光栅）→ 96px 简化帧
                    c.resize((96, 96), Image.LANCZOS).save(os.path.join(d, f'frame_small_{i:02d}.png'))
                else:
                    c.resize((W, W), Image.LANCZOS).save(os.path.join(d, f'frame_{i:02d}.png'))
            if not small:
                if pack == 'gpt':
                    desc = (desc.replace('小鲸鱼', 'GPT 角色').replace('蓝杆', '橙杆')
                                .replace('蓝色 I 形', '橙色 I 形').replace('蓝手套', '橙手套')
                                .replace('中心金点', '中心奶白点'))
                manifest.append({
                    'id': sid, 'key': key, 'label': label, 'kind': kind, 'fps': fps,
                    'frames': n, 'hotspot': list(hs), 'desc': desc, 'file': fname,
                    'pack': pack, 'set': PACKS[pack]['scheme'],
                })
                print('designed', sid, label, 'frames', n, 'hotspot', hs)
    with open(os.path.join(out_dir, 'manifest.json'), 'w', encoding='utf-8') as f:
        json.dump(manifest, f, ensure_ascii=False, indent=2)
    print('manifest saved', pack)


def main():
    import sys
    names = sys.argv[1:] or list(PACKS.keys())
    for pk in names:
        render_pack(pk)


if __name__ == '__main__':
    main()