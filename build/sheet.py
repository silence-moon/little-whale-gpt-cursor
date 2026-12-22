from PIL import Image, ImageDraw
import json, os
b = os.path.dirname(os.path.abspath(__file__))
d = os.path.join(b, "design")
man = json.load(open(os.path.join(d, "manifest.json"), encoding="utf-8"))
cols = 5; cell = 300; pad = 14
rows = 3
sheet = Image.new("RGB", (cols*cell, rows*(cell+30)), (236, 241, 252))
dr = ImageDraw.Draw(sheet)
for i, m in enumerate(man):
    im = Image.open(os.path.join(d, m["id"], "frame_00.png")).convert("RGBA")
    bg = Image.new("RGBA", im.size, (255,255,255,255)); bg.alpha_composite(im)
    bg = bg.convert("RGB").resize((cell-pad*2, cell-pad*2), Image.LANCZOS)
    x = (i%cols)*cell + pad; y = (i//cols)*(cell+30) + pad
    sheet.paste(bg, (x, y))
    dr.text((x, y+cell-pad*2+4), f'{m["id"]} {m["label"]} [{m["kind"]}]', fill=(25, 35, 80))
sheet.save(os.path.join(b, "sheet_design.png"))
print("sheet", sheet.size)
