# -*- coding: utf-8 -*-
"""双包验收图：全尺寸一览 + 小尺寸（32/48 实机像素）对照。"""
import os, json
from PIL import Image, ImageDraw, ImageFont

BASE = os.path.dirname(os.path.abspath(__file__))
DESIGN = os.path.join(BASE, 'design')
FONT = r'C:\Windows\Fonts\msyh.ttc'


def sheet_pack(pack, out_name, dark=False):
    d = os.path.join(DESIGN, pack)
    man = json.load(open(os.path.join(d, 'manifest.json'), encoding='utf-8'))
    cols, cell, pad, foot = 5, 300, 14, 34
    bgc = (18, 24, 48) if dark else (244, 247, 255)
    fgc = (232, 238, 255) if dark else (25, 35, 80)
    sheet = Image.new('RGB', (cols * cell, 3 * (cell + foot)), bgc)
    dr = ImageDraw.Draw(sheet)
    font = ImageFont.truetype(FONT, 17)
    for i, m in enumerate(man):
        im = Image.open(os.path.join(d, m['id'], 'frame_00.png')).convert('RGBA')
        if dark:
            bg = Image.new('RGBA', im.size, bgc + (255,))
        else:
            bg = Image.new('RGBA', im.size, (255, 255, 255, 255))
        bg.alpha_composite(im)
        bg = bg.convert('RGB').resize((cell - pad * 2, cell - pad * 2), Image.LANCZOS)
        x = (i % cols) * cell + pad
        y = (i // cols) * (cell + foot) + pad
        sheet.paste(bg, (x, y))
        kind = '动态 12fps' if m['kind'] == 'ani' else '静态'
        dr.text((x + 4, y + cell - pad * 2 + 5), f'{m["id"]} {m["label"]} · {kind}', fill=fgc, font=font)
    sheet.save(os.path.join(BASE, out_name))
    print('sheet', out_name, sheet.size)


def sheet_small(out_name='sheet_small.png'):
    """每个槽位：32px 与 48px 在浅底/深底的实机像素对照（小尺寸用简化帧）。"""
    packs = ['whale', 'gpt']
    cols = 15
    cell = 130
    rows = len(packs) * 4
    sheet = Image.new('RGB', (cols * cell, rows * 78 + 20), (236, 240, 250))
    dr = ImageDraw.Draw(sheet)
    font = ImageFont.truetype(FONT, 13)
    r = 0
    for pack in packs:
        d = os.path.join(DESIGN, pack)
        man = json.load(open(os.path.join(d, 'manifest.json'), encoding='utf-8'))
        for size in (32, 48):
            for dark in (False, True):
                bg = (24, 30, 54) if dark else (250, 251, 255)
                dr.rectangle([0, 10 + r * 78, cols * cell, 10 + (r + 1) * 78], fill=bg)
                for i, m in enumerate(man):
                    im = Image.open(os.path.join(d, m['id'], 'frame_small_00.png')).convert('RGBA').resize((size, size), Image.LANCZOS)
                    x = i * cell + (cell - size) // 2
                    y = 10 + r * 78 + (72 - size) // 2
                    sheet.paste(im, (x, y), im)
                dr.text((6, 10 + r * 78 + 2), f'{pack} {size}px {"dark" if dark else "light"}', fill=(250, 220, 120) if dark else (60, 70, 110), font=font)
                r += 1
    sheet.save(os.path.join(BASE, out_name))
    print('sheet', out_name, sheet.size)


if __name__ == '__main__':
    sheet_pack('whale', 'sheet_design.png')
    sheet_pack('whale', 'sheet_whale_dark.png', dark=True)
    sheet_pack('gpt', 'sheet_gpt.png')
    sheet_pack('gpt', 'sheet_gpt_dark.png', dark=True)
    sheet_small()