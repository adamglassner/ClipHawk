"""Generates the ClipHawk icon: src/ClipHawk.Desktop/Assets/cliphawk.ico + .png and assets/cliphawk-256.png.
Run: python tools/make_icon.py   (needs Pillow)

A violet tile holding a dark program monitor with a play button, and under it a little timeline: three colored clips on
two tracks with a playhead running through them.
"""
from PIL import Image, ImageDraw, ImageFilter
import os

S = 1024
here = os.path.dirname(os.path.abspath(__file__))
root = os.path.dirname(here)


def lerp(a, b, t):
    t = max(0.0, min(1.0, t))
    return tuple(int(a[i] + (b[i] - a[i]) * t) for i in range(len(a)))


def grad(box, c0, c1, vertical=0.65):
    x0, y0, x1, y1 = box
    g = Image.new("RGBA", (S, S), (0, 0, 0, 0))
    px = g.load()
    for y in range(max(0, int(y0)), min(S, int(y1))):
        for x in range(max(0, int(x0)), min(S, int(x1))):
            t = (x - x0) / (x1 - x0) * (1 - vertical) + (y - y0) / (y1 - y0) * vertical
            px[x, y] = lerp(c0, c1, t)
    return g


def mask_of(draw_fn):
    m = Image.new("L", (S, S), 0)
    draw_fn(ImageDraw.Draw(m))
    return m


def shadow(m, color, blur, offset):
    sh = Image.new("RGBA", (S, S), (0, 0, 0, 0))
    sh.paste(color, (0, 0), m)
    img.alpha_composite(sh.filter(ImageFilter.GaussianBlur(blur)), offset)


BIG = 4

img = Image.new("RGBA", (S, S), (0, 0, 0, 0))

# Tile
tile = [96, 96, 928, 928]
tile_mask = mask_of(lambda d: d.rounded_rectangle(tile, radius=196, fill=255))
shadow(mask_of(lambda d: d.rounded_rectangle([110, 130, 914, 934], radius=190, fill=255)), (40, 10, 90, 130), 34, (0, 0))
img.paste(grad(tile, (168, 110, 255, 255), (86, 34, 196, 255)), (0, 0), tile_mask)
hl = Image.new("RGBA", (S, S), (0, 0, 0, 0))
ImageDraw.Draw(hl).ellipse([60, -260, 964, 360], fill=(255, 255, 255, 50))
hl = hl.filter(ImageFilter.GaussianBlur(40))
img.paste(hl, (0, 0), Image.composite(hl.split()[3], Image.new("L", (S, S), 0), tile_mask))

# Program monitor: white bezel, dark screen with a sunset, play button in the middle
mx0, my0, mx1, my1 = 196, 196, 828, 586
bezel = mask_of(lambda d: d.rounded_rectangle([mx0, my0, mx1, my1], radius=44, fill=255))
shadow(bezel, (30, 8, 70, 150), 24, (0, 16))
img.paste(Image.new("RGBA", (S, S), (255, 255, 255, 255)), (0, 0), bezel)
sx0, sy0, sx1, sy1 = mx0 + 26, my0 + 26, mx1 - 26, my1 - 26
screen = mask_of(lambda d: d.rounded_rectangle([sx0, sy0, sx1, sy1], radius=24, fill=255))
img.paste(grad([sx0, sy0, sx1, sy1], (255, 170, 110, 255), (120, 40, 150, 255), vertical=1.0), (0, 0), screen)
scene = Image.new("RGBA", (S, S), (0, 0, 0, 0))
sd = ImageDraw.Draw(scene)
sd.ellipse([600, 330, 700, 430], fill=(255, 226, 150, 255))
sd.polygon([(sx0, sy1), (sx0, 470), (330, 400), (440, 460), (560, 380), (sx1, 470), (sx1, sy1)], fill=(52, 20, 80, 255))
img.paste(scene, (0, 0), Image.composite(scene.split()[3], Image.new("L", (S, S), 0), screen))
cx, cy, r = (mx0 + mx1) / 2, (my0 + my1) / 2, 84
play = Image.new("RGBA", (S * BIG, S * BIG), (0, 0, 0, 0))
pd = ImageDraw.Draw(play)
pd.ellipse([(cx - r) * BIG, (cy - r) * BIG, (cx + r) * BIG, (cy + r) * BIG], fill=(255, 255, 255, 235))
pd.polygon([((cx - 26) * BIG, (cy - 42) * BIG), ((cx + 46) * BIG, cy * BIG), ((cx - 26) * BIG, (cy + 42) * BIG)], fill=(108, 52, 220, 255))
img.alpha_composite(play.resize((S, S), Image.LANCZOS))

# Timeline: two tracks of clips with a playhead
tl = Image.new("RGBA", (S * BIG, S * BIG), (0, 0, 0, 0))
td = ImageDraw.Draw(tl)
def clip(x0, y0, x1, y1, c):
    td.rounded_rectangle([x0 * BIG, y0 * BIG, x1 * BIG, y1 * BIG], radius=18 * BIG, fill=c)
clip(196, 636, 470, 716, (255, 255, 255, 255))
clip(486, 636, 828, 716, (190, 236, 255, 255))
clip(196, 736, 640, 816, (255, 214, 120, 255))
for i in range(14):  # a little waveform on the audio clip
    x = 226 + i * 28
    h = [14, 26, 18, 32, 22, 12, 28, 20, 30, 16, 24, 14, 22, 10][i]
    td.rounded_rectangle([x * BIG, (776 - h) * BIG, (x + 12) * BIG, (776 + h) * BIG], radius=6 * BIG, fill=(196, 120, 20, 255))
px = 560
td.rectangle([(px - 7) * BIG, 612 * BIG, (px + 7) * BIG, 840 * BIG], fill=(255, 64, 96, 255))
td.polygon([((px - 30) * BIG, 600 * BIG), ((px + 30) * BIG, 600 * BIG), (px * BIG, 640 * BIG)], fill=(255, 64, 96, 255))
tl = tl.resize((S, S), Image.LANCZOS)
shadow(tl.split()[3], (30, 8, 70, 140), 14, (0, 10))
img.alpha_composite(tl)

out_dir = os.path.join(root, "src", "ClipHawk.Desktop", "Assets")
os.makedirs(out_dir, exist_ok=True)
os.makedirs(os.path.join(root, "assets"), exist_ok=True)
small = img.resize((256, 256), Image.LANCZOS)
small.save(os.path.join(out_dir, "cliphawk.png"))
small.save(os.path.join(root, "assets", "cliphawk-256.png"))
img.save(os.path.join(out_dir, "cliphawk.ico"), sizes=[(16, 16), (24, 24), (32, 32), (48, 48), (64, 64), (128, 128), (256, 256)])
print("icon written")
