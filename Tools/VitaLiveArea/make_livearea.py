"""Builds the Vita bubble icon and LiveArea images from the game logo and an in-game shot.
Outputs 8-bit palette PNGs (what the Vita expects) into Tools/VitaLiveArea/sce_sys.
usage: uv run --python 3.15 --with pillow python -I make_livearea.py logo.png screenshot.png"""
import os, sys
from PIL import Image, ImageDraw, ImageFilter, ImageEnhance

logo_path, shot_path = sys.argv[1], sys.argv[2]
out = os.path.join(os.path.dirname(os.path.abspath(__file__)), "sce_sys")
os.makedirs(os.path.join(out, "livearea", "contents"), exist_ok=True)

logo = Image.open(logo_path).convert("RGBA")
logo = logo.crop(logo.getbbox())
shot = Image.open(shot_path).convert("RGB")
# In-game City shot without HUD: x 120..800, y 0..405 (fps/version, money, stats and timer are outside).
scene = shot.crop((120, 0, 800, 405))

def fit(img, w, h):
    s = max(w / img.width, h / img.height)
    r = img.resize((max(w, round(img.width * s)), max(h, round(img.height * s))), Image.LANCZOS)
    x, y = (r.width - w) // 2, (r.height - h) // 2
    return r.crop((x, y, x + w, y + h))

def place_logo(canvas, width, cx, cy):
    lg = logo.resize((width, round(logo.height * width / logo.width)), Image.LANCZOS)
    canvas.alpha_composite(lg, (round(cx - lg.width / 2), round(cy - lg.height / 2)))

def save_indexed(img, path):
    img.convert("RGB").quantize(colors=256, method=Image.Quantize.MEDIANCUT, dither=Image.Dither.FLOYDSTEINBERG).save(path, optimize=True)
    print("wrote", path, Image.open(path).size, Image.open(path).mode)

def scene_bg(w, h, darken=0.55, blur=0):
    bg = fit(scene, w, h)
    if blur: bg = bg.filter(ImageFilter.GaussianBlur(blur))
    bg = ImageEnhance.Brightness(bg).enhance(darken)
    return bg.convert("RGBA")

# icon0: 128x128 bubble
icon = scene_bg(128, 128, 0.45, 1.5)
place_logo(icon, 124, 64, 64)
save_indexed(icon, os.path.join(out, "icon0.png"))

# pic0: 960x544 shown while the app starts / in the LiveArea preview
pic = scene_bg(960, 544, 0.85)
place_logo(pic, 520, 480, 150)
save_indexed(pic, os.path.join(out, "pic0.png"))

# LiveArea background 840x500
bg = scene_bg(840, 500, 0.75)
place_logo(bg, 460, 420, 130)
save_indexed(bg, os.path.join(out, "livearea", "contents", "bg0.png"))

# LiveArea start gate 280x158
gate = scene_bg(280, 158, 0.5, 1)
place_logo(gate, 250, 140, 79)
save_indexed(gate, os.path.join(out, "livearea", "contents", "default_gate.png"))
