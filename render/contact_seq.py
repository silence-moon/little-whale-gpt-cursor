from PIL import Image, ImageDraw
import glob, os, collections
r = os.path.dirname(os.path.abspath(__file__))
out = os.path.join(r, "out")
groups = collections.OrderedDict()
for f in sorted(glob.glob(os.path.join(out, "seq_*.png"))):
    base = os.path.basename(f)[4:-4]
    name = base.rsplit("_",1)[0]
    groups.setdefault(name, []).append(f)
cell=170; cols=6
sheet = Image.new("RGB", (cols*cell, len(groups)*(cell+20)), (245,247,252))
d = ImageDraw.Draw(sheet)
for ri,(name,files) in enumerate(groups.items()):
    idx = [round(i*(len(files)-1)/(cols-1)) for i in range(cols)]
    for ci,i in enumerate(idx):
        im = Image.open(files[i]).convert("RGBA")
        a = im.split()[-1].point(lambda v: 255 if v>10 else 0); b=a.getbbox(); im=im.crop(b)
        im.thumbnail((cell-8, cell-8), Image.LANCZOS)
        sheet.paste(im, (ci*cell+(cell-im.width)//2, ri*(cell+20)+(cell-im.height)//2), im)
    d.text((4, ri*(cell+20)+cell+2), name + f"  ({len(files)} frames)", fill=(30,40,70))
sheet.save(os.path.join(r, "contact_seq.png"))
print("ok", sheet.size, list(groups.keys()))
