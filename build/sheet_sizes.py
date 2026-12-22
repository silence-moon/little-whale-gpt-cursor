from PIL import Image, ImageDraw
import json, os
b = os.path.dirname(os.path.abspath(__file__))
d = os.path.join(b, "design")
man = json.load(open(os.path.join(d, "manifest.json"), encoding="utf-8"))
# two sheets: dark bg and light bg, rows = slots, columns = 384 preview + 32/48/64/96 at 1:1 and 1:1 on dark/light
sizes = [32, 48, 64, 96]
for theme, bgc, fgc in (("light", (246,248,253,255), (30,40,80)), ("dark", (18,24,48,255), (200,214,255))):
    W = 300 + sum(s+26 for s in sizes) + 40
    sheet = Image.new("RGBA", (W, len(man)*116+10), bgc)
    dr = ImageDraw.Draw(sheet)
    for i, m in enumerate(man):
        im = Image.open(os.path.join(d, m["id"], "frame_00.png")).convert("RGBA")
        y0 = 8 + i*116
        prev = im.resize((104,104), Image.LANCZOS)
        sheet.alpha_composite(prev, (8, y0+4))
        dr.text((120, y0+44), f'{m["id"]} {m["key"]}', fill=fgc)
        x = 300
        for s in sizes:
            sm = im.resize((s, s), Image.LANCZOS)
            sheet.alpha_composite(sm, (x, y0 + 4 + (104-s)//2))
            dr.text((x, y0+92), f"{s}px", fill=fgc)
            x += s + 26
    sheet.convert("RGB").save(os.path.join(b, f"sheet_sizes_{theme}.png"))
print("done")
