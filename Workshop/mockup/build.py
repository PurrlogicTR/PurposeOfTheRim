"""Build the Steam Workshop images of Purpose of the Rim (Vanilla Expanded page layout).

Usage: python Workshop/mockup/build.py   (from the repository root)
Writes Workshop/images/*.png. Text comes from Defs/ and Workshop/description.bbcode.
"""
import sys
from pathlib import Path

from PIL import Image, ImageDraw, ImageFilter, ImageFont, ImageOps

sys.path.insert(0, "D:/Dev/Jarvis/teams/_archive/bob-renderer/thumbs")
import rimtex  # noqa: E402

ROOT = Path(__file__).resolve().parents[2]
HERE = ROOT / "Workshop" / "mockup"
OUT = ROOT / "Workshop" / "images"
TEX = ROOT / "Textures" / "Purpose"
BACKDROP = HERE / "src" / "vignette-bg.png"  # real game textures, see make_backdrop.py
PAWNS = HERE / "src" / "vignette-pawns.png"  # the painted pawns of vignette-art.jpg, cut out
SCENE_C = HERE / "src" / "vignette-c.png"  # real pawns at game scale and laurel, see make_scene_c.py
SHOT = ROOT / "Workshop" / "screenshots" / "purpose-tab.png"

TITLE_FONT = HERE / "fonts" / "RussoOne-Regular.ttf"
WIN = Path("C:/Windows/Fonts")

GOLD = (217, 161, 59)
GOLD_LIGHT = (255, 226, 150)
GOLD_DARK = (122, 85, 18)
NAVY = (23, 32, 46)
PANEL = (16, 22, 32)


def font(path, size):
    return ImageFont.truetype(str(path), size)


def gradient_text(size, text, fnt, top, bottom, stroke, shadow=True):
    """Text filled with a vertical gradient, thick black outline and drop shadow, on transparent RGBA."""
    w, h = size
    layer = Image.new("RGBA", size, (0, 0, 0, 0))
    mask = Image.new("L", size, 0)
    d = ImageDraw.Draw(mask)
    bbox = d.textbbox((0, 0), text, font=fnt, stroke_width=stroke)
    tx = (w - (bbox[2] - bbox[0])) // 2 - bbox[0]
    ty = (h - (bbox[3] - bbox[1])) // 2 - bbox[1]
    outline = Image.new("L", size, 0)
    ImageDraw.Draw(outline).text((tx, ty), text, font=fnt, fill=255, stroke_width=stroke, stroke_fill=255)
    d.text((tx, ty), text, font=fnt, fill=255)
    if shadow:
        sh = outline.filter(ImageFilter.GaussianBlur(stroke * 1.2))
        layer.paste((0, 0, 0, 200), (stroke // 2, stroke), sh)
    layer.paste((10, 10, 12, 255), (0, 0), outline)
    grad = Image.new("RGBA", size)
    gd = ImageDraw.Draw(grad)
    y0, y1 = ty + bbox[1], ty + bbox[3]
    for y in range(h):
        t = min(1, max(0, (y - y0) / max(1, y1 - y0)))
        gd.line([(0, y), (w, y)], fill=tuple(int(a + (b - a) * t) for a, b in zip(top, bottom)) + (255,))
    layer.paste(grad, (0, 0), mask)
    return layer


def capsule_art():
    """Painted pawns over a room built from real game textures, with the Glory laurel behind the centre pawn."""
    art = Image.open(BACKDROP).convert("RGBA")
    laurel = tint(Image.open(TEX / "Drives" / "Glory.png"), GOLD_LIGHT).resize((900, 900), Image.LANCZOS)
    lx, ly = art.width // 2 - 450 + 6, 20
    halo = Image.new("RGBA", art.size, GOLD + (0,))
    halo_mask = Image.new("L", art.size, 0)
    halo_mask.paste(laurel.getchannel("A"), (lx, ly))
    halo.putalpha(halo_mask.filter(ImageFilter.GaussianBlur(40)).point(lambda v: min(255, v * 2)))
    art.alpha_composite(halo)
    art.alpha_composite(laurel, (lx, ly))
    art.alpha_composite(Image.open(PAWNS).convert("RGBA"))
    return art.convert("RGB")


def vignette(w, h, art, compact=False):
    """VE-style thumbnail: stacked outlined title over the art. compact keeps the title in the bottom
    third so the pawns of variant C have room."""
    s = 2
    W, H = w * s, h * s
    ratio = W / H
    ch = int(art.width / ratio)
    top = min(int(art.height * 0.02), art.height - ch)
    img = art.crop((0, top, art.width, top + ch)).resize((W, H), Image.LANCZOS).convert("RGBA")

    shade = Image.new("L", (W, H), 0)
    sd = ImageDraw.Draw(shade)
    for y in range(H):
        t = max(0, (y - H * (0.58 if compact else 0.50)) / (H * 0.50))
        sd.line([(0, y), (W, y)], fill=int(170 * t ** 1.3))
    img.paste((8, 12, 20, 255), (0, 0), shade)

    k = 0.72 if compact else 1.0
    main = gradient_text((W, int(H * 0.32 * k)), "PURPOSE", font(TITLE_FONT, int(H * 0.25 * k)),
                         GOLD_LIGHT, GOLD_DARK, stroke=int(H * 0.016 * k))
    img.alpha_composite(main, (0, int(H * (0.615 if compact else 0.50))))

    line_y = int(H * (0.85 if compact else 0.815))
    d = ImageDraw.Draw(img)
    d.rectangle([int(W * 0.06), line_y - 3 * s, int(W * 0.94), line_y + 3 * s], fill=(12, 12, 14, 255))
    d.rectangle([int(W * 0.06) + s, line_y - 1 * s, int(W * 0.94) - s, line_y + 1 * s], fill=(222, 226, 232, 255))

    sub = gradient_text((W, int(H * 0.17 * k)), "OF THE RIM", font(TITLE_FONT, int(H * 0.105 * k)),
                        (250, 252, 255), (160, 168, 180), stroke=int(H * 0.012 * k))
    img.alpha_composite(sub, (0, int(H * (0.86 if compact else 0.825))))
    return img.resize((w, h), Image.LANCZOS).convert("RGB")


def banner_strip():
    """Background strip shared by every section banner: the game's wood floor, dark and warm."""
    wood = rimtex.load("Terrain/Surfaces/WoodFloor").convert("L").resize((512, 512), Image.LANCZOS)
    band = Image.new("L", (800, 40))
    band.paste(wood.crop((0, 200, 512, 240)), (0, 0))
    band.paste(wood.crop((0, 300, 288, 340)), (512, 0))
    band = ImageOps.colorize(ImageOps.autocontrast(band, cutoff=1), (40, 25, 13), (96, 64, 36)).convert("RGBA")
    fade = Image.new("L", band.size, 0)
    fd = ImageDraw.Draw(fade)
    for x in range(800):
        fd.line([(x, 0), (x, 40)], fill=int(225 * max(0, 1 - x / 380)))
    band.paste((20, 12, 6, 255), (0, 0), fade)
    return band


def banner(label, strip, icon, drives):
    """Section banner: title, a short row of the mod's drive icons, the laurel medallion, a gilded rule."""
    img = strip.copy()
    d = ImageDraw.Draw(img)
    d.rectangle([0, 37, 800, 40], fill=GOLD)
    d.line([(0, 37), (800, 37)], fill=GOLD_LIGHT)
    x = 742
    for drive in drives:
        ic = tint(Image.open(TEX / "Drives" / f"{drive}.png"), GOLD).resize((22, 22), Image.LANCZOS)
        x -= 26
        img.alpha_composite(ic, (x, 8))
    for cx in (x - 10, 750):
        d.polygon([(cx, 16), (cx + 3, 19), (cx, 22), (cx - 3, 19)], fill=GOLD_DARK)
    d.text((14, 20), label, font=font(TITLE_FONT, 22), fill=(245, 245, 245), anchor="lm",
           stroke_width=2, stroke_fill=(8, 6, 4))
    d.ellipse([761, 1, 799, 39], fill=(40, 26, 14), outline=GOLD, width=2)
    ic = icon.resize((32, 32), Image.LANCZOS)
    img.alpha_composite(ic, (764, 4))
    return img.convert("RGB")


def tint(icon, colour):
    """Recolour a white game icon, keeping its alpha and its black outline."""
    icon = icon.convert("RGBA")
    grey = icon.convert("L")
    col = Image.new("RGBA", icon.size, colour + (255,))
    black = Image.new("RGBA", icon.size, (0, 0, 0, 255))
    out = Image.composite(col, black, grey.point(lambda v: 255 if v > 90 else 0))
    out.putalpha(icon.getchannel("A"))
    return out


def map_backdrop(w, h):
    """Darkened in-game map that fades into night blue, as in VE showcase images."""
    shot = Image.open(SHOT).convert("RGB")
    crop = shot.crop((640, 120, 1600, 660))
    scale = max(w / crop.width, (h * 0.75) / crop.height)
    crop = crop.resize((int(crop.width * scale), int(crop.height * scale)), Image.LANCZOS)
    crop = crop.crop((0, 0, w, min(h, crop.height)))
    crop = Image.blend(crop, Image.new("RGB", crop.size, (10, 14, 22)), 0.35)
    img = Image.new("RGBA", (w, h), NAVY + (255,))
    img.paste(crop, (0, 0))
    fade = Image.new("L", (w, h), 0)
    fd = ImageDraw.Draw(fade)
    for y in range(h):
        t = min(1, max(0, (y - h * 0.18) / (h * 0.42)))
        fd.line([(0, y), (w, y)], fill=int(255 * t))
    img.paste(NAVY + (255,), (0, 0), fade)
    d = ImageDraw.Draw(img)
    d.rectangle([0, 0, w - 1, h - 1], outline=(52, 64, 82), width=2)
    d.rectangle([16, 18, 21, h - 18], fill=(70, 80, 96, 160))
    return img


def wrap(text, fnt, width):
    words, lines, cur = text.split(), [], ""
    for wd in words:
        trial = (cur + " " + wd).strip()
        if fnt.getlength(trial) <= width:
            cur = trial
        else:
            lines.append(cur)
            cur = wd
    lines.append(cur)
    return lines


def showcase(header, entries, h=668):
    """Entries are (icon path, title, tag, body text). Built bottom-up like the VE faction showcase."""
    w = 800
    img = map_backdrop(w, h)
    d = ImageDraw.Draw(img)
    f_head = font(TITLE_FONT, 34)
    d.text((48, 40), header, font=f_head, fill=(250, 250, 250), stroke_width=3, stroke_fill=(8, 8, 10))
    d.rectangle([48, 88, 48 + 90, 92], fill=GOLD)

    f_title = font(WIN / "arial.ttf", 27)
    f_tag = font(WIN / "arial.ttf", 20)
    f_body = font(WIN / "ariali.ttf", 16)
    blocks = []
    for icon, title, tag, body in entries:
        lines = wrap(body, f_body, 630)
        blocks.append((icon, title, tag, lines, 44 + len(lines) * 21 + 16))
    y = h - 22 - sum(b[4] for b in blocks) - 16 * (len(blocks) - 1)
    for icon, title, tag, lines, bh in blocks:
        ic = tint(Image.open(icon), GOLD).resize((56, 56), Image.LANCZOS)
        img.alpha_composite(ic, (44, y - 6))
        d.text((112, y + 20), title, font=f_title, fill=(250, 250, 250), anchor="lm")
        tw = f_title.getlength(title)
        d.text((112 + tw + 10, y + 22), tag, font=f_tag, fill=(170, 178, 190), anchor="lm")
        box = Image.new("RGBA", (650, bh - 44), (12, 17, 26, 205))
        img.alpha_composite(box, (110, y + 44))
        d.rectangle([110, y + 44, 760, y + bh], outline=(92, 104, 122), width=1)
        for i, line in enumerate(lines):
            d.text((122, y + 52 + i * 21), line, font=f_body, fill=(232, 236, 242))
        y += bh + 16
    return img.convert("RGB")


def tab_showcase():
    """The real Purpose tab, framed as an interface showcase rather than a raw screenshot."""
    w, h = 800, 600
    img = map_backdrop(w, h)
    d = ImageDraw.Draw(img)
    d.text((48, 40), "THE PURPOSE TAB", font=font(TITLE_FONT, 34), fill=(250, 250, 250),
           stroke_width=3, stroke_fill=(8, 8, 10))
    d.rectangle([48, 88, 138, 92], fill=GOLD)
    panel = Image.open(SHOT).convert("RGB").crop((0, 190, 520, 660))
    pw = 470
    panel = panel.resize((pw, int(panel.height * pw / panel.width)), Image.LANCZOS)
    px, py = 48, 116
    glow = Image.new("RGBA", (pw + 24, panel.height + 24), (0, 0, 0, 0))
    ImageDraw.Draw(glow).rectangle([12, 12, pw + 12, panel.height + 12], fill=(0, 0, 0, 220))
    img.alpha_composite(glow.filter(ImageFilter.GaussianBlur(8)), (px - 6, py - 4))
    img.paste(panel, (px, py))
    d.rectangle([px - 1, py - 1, px + pw, py + panel.height], outline=GOLD, width=2)
    f_body = font(WIN / "ariali.ttf", 17)
    text = ("The Purpose tab of a colonist: drive, hidden life dream, then milestone "
            "and personal goals with their progress.")
    lines = wrap(text, f_body, 220)
    box_h = 24 + len(lines) * 23
    bx, by = 540, py + 40
    img.alpha_composite(Image.new("RGBA", (236, box_h), (12, 17, 26, 205)), (bx, by))
    d.rectangle([bx, by, bx + 236, by + box_h], outline=(92, 104, 122), width=1)
    for i, line in enumerate(lines):
        d.text((bx + 10, by + 12 + i * 23), line, font=f_body, fill=(232, 236, 242))
    return img.convert("RGB")


def save(img, name):
    path = OUT / name
    img.quantize(256, method=Image.Quantize.MEDIANCUT, dither=Image.Dither.FLOYDSTEINBERG).save(path, optimize=True)
    print(f"{name}: {img.size[0]}x{img.size[1]}, {path.stat().st_size // 1024} KB")


def main():
    OUT.mkdir(parents=True, exist_ok=True)
    # Thumbnail A (series capsule) is cropped and rendered by T:/Dev/_tools/vignette-cadrage.
    art = capsule_art()
    save(vignette(630, 330, art), "thumbnail_B_630x330.png")
    save(vignette(640, 360, art), "Preview_B_640x360.png")
    art = Image.open(SCENE_C).convert("RGB")
    save(vignette(630, 330, art, compact=True), "thumbnail_C_630x330.png")
    save(vignette(640, 360, art, compact=True), "Preview_C_640x360.png")

    strip = banner_strip()
    laurel = tint(Image.open(TEX / "Drives" / "Glory.png"), GOLD)
    for label, drives in [("DETAILS", ["Healer", "Builder", "Scholar"]), ("CONTENTS", ["Artist", "Hunter", "Parent"]),
                          ("COMPATIBILITY", ["Gardener", "Provider", "Roadborn"]),
                          ("KNOWN ISSUES", ["Survivor", "Juggernaut", "Redeemer"]),
                          ("FAQ", ["Beastmaster", "Fisher", "Skyfarer"]), ("CREDITS", ["Bond", "Master", "Zealot"])]:
        save(banner(label, strip, laurel, drives), f"banner_{label.lower().replace(' ', '_')}.png")

    save(showcase("33 DRIVES", [
        (TEX / "Drives" / "Healer.png", "Healer's soul", "(drive)",
         "Lives to keep others alive. A death on their watch cuts deep."),
        (TEX / "Drives" / "Builder.png", "Builder", "(drive)",
         "Driven to raise something that will outlast them in stone and steel."),
        (TEX / "Drives" / "Hunter.png", "Hunter", "(drive)",
         "Lives for the chase and the clean kill. The wilds are their larder."),
    ], h=560), "showcase_drives.png")

    save(showcase("LIFE DREAMS", [
        (TEX / "Goals" / "Arc_Healer.png", "Save everyone", "(life dream: lifebinder)",
         "They fought to keep everyone alive, and won. Healing comes to them as second nature now."),
        (TEX / "Goals" / "Arc_Builder.png", "Raise a lasting monument", "(life dream: master builder)",
         "They raised something meant to stand for generations, and build with quiet certainty."),
        (TEX / "Goals" / "Arc_Hunter.png", "Become a master hunter", "(life dream: master hunter)",
         "They read the wild like a page and never come home empty-handed."),
    ], h=560), "showcase_life_dreams.png")

    save(showcase("10 NIGHTMARES", [
        (TEX / "Nightmares" / "NM_Fire.png", "Burning alive", "(nightmare)",
         "Scar, shaken: they faced the thing they dreaded most, and did not come back whole."),
        (TEX / "Nightmares" / "NM_LoseLovedOne.png", "Losing someone they love", "(nightmare)",
         "Scar, heartbroken: they lost what they loved most, and a part of them quietly closed off."),
        (TEX / "Nightmares" / "NM_Madness.png", "Losing their mind", "(nightmare)",
         "Scar, hollow: they reached for something beyond, and came back emptied out."),
    ], h=560), "showcase_nightmares.png")

    save(tab_showcase(), "showcase_purpose_tab.png")


if __name__ == "__main__":
    main()
