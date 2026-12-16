"""Compose the thumbnail backdrop (variant B) from real RimWorld textures, upscaled.

Usage: python Workshop/mockup/make_backdrop.py   (needs RimWorld 1.7 Assets.zip and rimtex.py)
Writes Workshop/mockup/src/vignette-bg.png, which build.py reads. Textures come from the game
unchanged except for the material tint the game itself applies (wood, fabric, steel).
"""
import sys
from pathlib import Path

from PIL import Image, ImageDraw, ImageFilter

sys.path.insert(0, "D:/Dev/Jarvis/teams/_archive/bob-renderer/thumbs")
import rimtex  # noqa: E402

OUT = Path(__file__).resolve().parent / "src" / "vignette-bg.png"
W, H = 2752, 1536
C = 420  # pixels per game cell, matched to the painted pawns: textures are drawn at 64 px per cell, so x6.5

WOOD = (133, 97, 67)
WOOD_LIGHT = (160, 118, 80)
FABRIC = (128, 62, 52)
STEEL = (170, 172, 180)


def tinted(rel, colour=None):
    im = rimtex.load(rel)
    if colour is None:
        return im
    r, g, b, a = im.split()
    mul = [ch.point(lambda v, k=k: v * k // 255) for ch, k in zip((r, g, b), colour)]
    return Image.merge("RGBA", (*mul, a))


def place(canvas, rel, cx, cy, width_cells, colour=None):
    """Draw a texture centred on cell coordinates (cx, cy), width given in cells."""
    im = tinted(rel, colour)
    w = int(width_cells * C)
    im = im.resize((w, int(im.height * w / im.width)), Image.LANCZOS)
    shadow = Image.new("RGBA", im.size, (0, 0, 0, 0))
    shadow.putalpha(im.getchannel("A").point(lambda v: v * 110 // 255))
    shadow = shadow.filter(ImageFilter.GaussianBlur(10))
    x, y = int(cx * C - w / 2), int(cy * C - im.height / 2)
    canvas.alpha_composite(shadow, (x + 8, y + 14))
    canvas.alpha_composite(im, (x, y))


def floor():
    tile = tinted("Terrain/Surfaces/WoodFloor", WOOD).resize((4 * C, 4 * C), Image.LANCZOS)
    img = Image.new("RGBA", (W, H))
    for y in range(0, H, tile.height):
        for x in range(0, W, tile.width):
            img.alpha_composite(tile, (x, y))
    return img


def top_wall(img):
    """Straight plank wall along the top: the east-west piece of the game's wall atlas, tiled."""
    atlas = tinted("Things/Building/Linked/Wall/Wall_Atlas_Planks", WOOD_LIGHT)
    piece = atlas.crop((185, 80, 215, 160))
    h = int(C * 1.25)
    piece = piece.resize((int(piece.width * h / piece.height), h), Image.LANCZOS)
    for x in range(0, W, piece.width):
        img.alpha_composite(piece, (x, -int(C * 0.62)))


def glow(img, cx, cy, radius, colour, strength):
    layer = Image.new("RGBA", img.size, colour + (0,))
    mask = Image.new("L", img.size, 0)
    ImageDraw.Draw(mask).ellipse([cx - radius, cy - radius, cx + radius, cy + radius], fill=strength)
    layer.putalpha(mask.filter(ImageFilter.GaussianBlur(radius * 0.45)))
    img.alpha_composite(layer)


def main():
    img = floor()
    top_wall(img)
    f = "Things/Building/Furniture/"
    # Left side
    place(img, f + "Bookcase/Bookcase_south", 0.75, 0.9, 1.5, WOOD)
    place(img, f + "LampStanding", 1.85, 0.85, 0.62, STEEL)
    place(img, f + "PlantPot", 0.32, 1.9, 0.5)
    place(img, "Things/Plant/Rose/RoseA", 0.32, 1.72, 0.6)
    # Right side
    place(img, f + "LampStanding", 4.65, 0.85, 0.62, STEEL)
    place(img, f + "Armchair_south", 5.45, 0.98, 0.95, FABRIC)
    place(img, f + "EndTable_south", 6.3, 0.88, 0.55, WOOD)
    place(img, f + "PlantPot", 6.3, 1.95, 0.5)
    place(img, "Things/Plant/Daylily/DaylilyA", 6.3, 1.77, 0.6)

    # Evening light: dim room, warm pools under the lamps, cool falloff to the edges.
    img = Image.blend(img, Image.new("RGBA", img.size, (14, 16, 24, 255)), 0.42)
    for cx in (1.85, 4.65):
        glow(img, int(cx * C), int(0.85 * C), int(1.5 * C), (255, 186, 100), 130)
    glow(img, W // 2, int(0.5 * C), int(1.6 * C), (255, 214, 140), 60)
    img = img.filter(ImageFilter.GaussianBlur(4))
    edge = Image.new("L", img.size, 0)
    ImageDraw.Draw(edge).ellipse([-W * 0.15, -H * 0.35, W * 1.15, H * 1.2], fill=255)
    edge = Image.eval(edge.filter(ImageFilter.GaussianBlur(220)), lambda v: 255 - v)
    img.paste((8, 12, 22, 255), (0, 0), edge.point(lambda v: v * 200 // 255))
    img.convert("RGB").save(OUT)
    print(OUT, img.size)


if __name__ == "__main__":
    main()
