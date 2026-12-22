from PIL import Image, ImageDraw, ImageFont
import json, os
b = os.path.dirname(os.path.abspath(__file__))
d = os.path.join(b, "design")
man = json.load(open(os.path.join(d, "manifest.json"), encoding="utf-8"))
cols = 5; cell = 300; pad = 14; foot = 34
rows = 3
sheet = Image.new("RGB", (cols*cell, rows*(cell+foot)), (244, 247, 255))
dr = ImageDraw.Draw(sheet)
font = ImageFont.truetype(r"C:\Windows\Fonts\msyh.ttc", 17)
for i, m in enumerate(man):
    im = Image.open(os.path.join(d, m["id"], "frame_00.png")).convert("RGBA")
    bg = Image.new("RGBA", im.size, (255,255,255,255)); bg.alpha_composite(im)
    bg = bg.convert("RGB").resize((cell-pad*2, cell-pad*2), Image.LANCZOS)
    x = (i%cols)*cell + pad; y = (i//cols)*(cell+foot) + pad
    sheet.paste(bg, (x, y))
    kind = "动态 12fps" if m["kind"] == "ani" else "静态"
    dr.text((x+4, y+cell-pad*2+5), f'{m["id"]} {m["label"]} · {kind}', fill=(25, 35, 80), font=font)
sheet.save(os.path.join(b, "sheet_design.png"))
print("sheet", sheet.size)
