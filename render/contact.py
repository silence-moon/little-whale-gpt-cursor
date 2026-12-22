from PIL import Image, ImageDraw
import glob, os, sys
r = os.path.dirname(os.path.abspath(__file__))
out = os.path.join(r, "out")
files = sorted(glob.glob(os.path.join(out, "expr_*.png")))
cols = 5
cell = 230
rows = (len(files)+cols-1)//cols
sheet = Image.new("RGB", (cols*cell, rows*(cell+22)), (245,247,252))
d = ImageDraw.Draw(sheet)
def bbox_crop(im):
    a = im.split()[-1].point(lambda v: 255 if v>10 else 0)
    b = a.getbbox()
    return im.crop(b) if b else im
for i,f in enumerate(files):
    im = bbox_crop(Image.open(f).convert("RGBA"))
    im.thumbnail((cell-16, cell-16), Image.LANCZOS)
    x = (i%cols)*cell + (cell-im.width)//2
    y = (i//cols)*(cell+22) + (cell-im.height)//2
    sheet.paste(im, (x,y), im)
    d.text(((i%cols)*cell+6, (i//cols)*(cell+22)+cell+4), os.path.basename(f)[5:-4], fill=(30,40,70))
sheet.save(os.path.join(r, "contact_expr.png"))
print("ok", sheet.size, len(files))
