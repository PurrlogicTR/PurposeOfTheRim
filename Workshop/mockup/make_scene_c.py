"""Thumbnail scene for variant C: the Purpose cast (cast.json) in a workshop built from game textures.

Usage: python Workshop/mockup/make_scene_c.py   (needs RimWorld 1.7 Assets.zip and rimtex.py)
Writes Workshop/mockup/src/vignette-c.png (1280x720, no text), which build.py reads.
Every sprite is a game texture with the game's own colour tint; pawns come from pawnkit.py.
The camera is closer than in play (one cell = 200 px) so the pawns read at thumbnail size.
"""
import sys
from pathlib import Path

from PIL import Image, ImageChops, ImageDraw, ImageFilter

from pawnkit import head_only, load_cast, render

sys.path.insert(0, "D:/Dev/Jarvis/teams/_archive/bob-renderer/thumbs")
import rimtex  # noqa: E402

OUT = Path(__file__).resolve().parent / "src" / "vignette-c.png"
GLORY = Path(__file__).resolve().parents[2] / "Textures" / "Purpose" / "Drives" / "Glory.png"
GOLD = (217, 161, 59)
GOLD_LIGHT = (255, 226, 150)
W, H = 1280, 720
C = 200  # pixels per game cell
PAWN_H = 1.5 * C * (128 + 23) / 128  # 1.5-cell body frame plus the head lift
FURN = "Things/Building/Furniture/"

WOOD = (133, 97, 67)
WOOD_LIGHT = (160, 118, 80)
FABRIC = (128, 62, 52)
STEEL = (170, 172, 180)
MARBLE = (236, 230, 216)


def tint(img, rgb):
    out = ImageChops.multiply(img, Image.new("RGBA", img.size, rgb + (255,)))
    out.putalpha(img.getchannel("A"))
    return out


def tex(rel, colour=None):
    im = rimtex.load(rel)
    return tint(im, colour) if colour else im


def sized(im, width):
    return im.resize((round(width), round(im.height * width / im.width)), Image.LANCZOS)


def drop_shadow(canvas, im, x, y, alpha=110, blur=8, dx=5, dy=9):
    sh = Image.new("RGBA", im.size, (0, 0, 0, 0))
    sh.putalpha(im.getchannel("A").point(lambda v: v * alpha // 255))
    canvas.alpha_composite(sh.filter(ImageFilter.GaussianBlur(blur)), (x + dx, y + dy))


def place(canvas, rel, cx, cy, width_cells, colour=None):
    im = sized(tex(rel, colour), width_cells * C)
    x, y = round(cx * C - im.width / 2), round(cy * C - im.height / 2)
    drop_shadow(canvas, im, x, y)
    canvas.alpha_composite(im, (x, y))


def stand(canvas, pawn, cx, cy):
    """Pawn whose body centre sits on cell (cx, cy), with the game's soft contact shadow."""
    x = round(cx * C - pawn.width / 2)
    y = round(cy * C + 0.75 * C - pawn.height)
    foot = Image.new("RGBA", (round(0.9 * C), round(0.3 * C)))
    ImageDraw.Draw(foot).ellipse([0, 0, foot.width - 1, foot.height - 1], fill=(0, 0, 0, 95))
    canvas.alpha_composite(foot.filter(ImageFilter.GaussianBlur(6)),
                           (round(cx * C - foot.width / 2), round(cy * C + 0.33 * C)))
    canvas.alpha_composite(pawn, (x, y))


def floor():
    tile = tex("Terrain/Surfaces/WoodFloor", WOOD).resize((4 * C, 4 * C), Image.LANCZOS)
    img = Image.new("RGBA", (W, H))
    for y in range(0, H, tile.height):
        for x in range(0, W, tile.width):
            img.alpha_composite(tile, (x, y))
    return img


def top_wall(img):
    """Straight plank wall along the top: the east-west piece of the game's wall atlas, tiled."""
    atlas = tex("Things/Building/Linked/Wall/Wall_Atlas_Planks", WOOD_LIGHT)
    piece = atlas.crop((185, 80, 215, 160))
    h = round(C * 1.25)
    piece = piece.resize((round(piece.width * h / piece.height), h), Image.LANCZOS)
    for x in range(0, W, piece.width):
        img.alpha_composite(piece, (x, -round(C * 0.8)))


def light(img, cx, cy, radius, colour, strength):
    layer = Image.new("RGBA", img.size, colour + (0,))
    mask = Image.new("L", img.size, 0)
    ImageDraw.Draw(mask).ellipse([cx - radius, cy - radius, cx + radius, cy + radius], fill=strength)
    layer.putalpha(mask.filter(ImageFilter.GaussianBlur(radius * 0.45)))
    img.alpha_composite(layer)


def laurel_behind(img, cx, cy, size):
    """The mod's Glory laurel in gold with a soft halo, framing the grand sculpture."""
    icon = Image.open(GLORY).convert("RGBA")
    grey = icon.convert("L").point(lambda v: 255 if v > 90 else 0)
    laurel = Image.composite(Image.new("RGBA", icon.size, GOLD_LIGHT + (255,)),
                             Image.new("RGBA", icon.size, (0, 0, 0, 255)), grey)
    laurel.putalpha(icon.getchannel("A"))
    laurel = laurel.resize((size, size), Image.LANCZOS)
    x, y = cx - size // 2, cy - size // 2
    halo = Image.new("RGBA", img.size, GOLD + (0,))
    mask = Image.new("L", img.size, 0)
    mask.paste(laurel.getchannel("A"), (x, y))
    halo.putalpha(mask.filter(ImageFilter.GaussianBlur(18)).point(lambda v: min(255, v * 2)))
    img.alpha_composite(halo)
    img.alpha_composite(laurel, (x, y))


def main():
    cast = load_cast()
    img = floor()
    top_wall(img)

    # Set dressing, dimmed to evening light; the sculpture comes after so it keeps its contrast.
    place(img, FURN + "LampStanding", 1.4, 0.55, 0.55, STEEL)
    place(img, FURN + "LampStanding", 4.15, 0.55, 0.55, STEEL)
    place(img, FURN + "Bed/Bed_south", 5.0, 1.45, 2.0, FABRIC)
    place(img, "Things/Item/Resource/Medicine/MedicineIndustrial/MedicineIndustrial_a", 5.62, 2.05, 0.45)
    place(img, FURN + "PlantPot", 0.25, 0.6, 0.45)
    place(img, "Things/Plant/Rose/RoseA", 0.25, 0.47, 0.55)
    img = Image.blend(img, Image.new("RGBA", img.size, (14, 16, 24, 255)), 0.3)
    for cx in (1.4, 4.15):
        light(img, round(cx * C), round(0.55 * C), round(1.3 * C), (255, 186, 100), 110)

    # Patient in bed: the cook (pawn 9), resting on the pillow.
    patient = head_only(cast["9"], PAWN_H)
    img.alpha_composite(patient, (round(5.0 * C - patient.width / 2), round(0.82 * C - patient.height / 2)))

    # Centre: the grand sculpture inside the Glory laurel, the colony's purpose made stone.
    light(img, round(3.0 * C), round(0.95 * C), round(1.5 * C), (255, 214, 140), 80)
    laurel_behind(img, round(3.0 * C), round(0.95 * C), 360)
    place(img, "Things/Building/Art/SculptureGrand/SculptureGrandAbstractA", 3.0, 0.98, 1.25, MARBLE)

    # Cast: hunter (3) with his bow, artist (4) by the sculpture, healer (1) at the bedside.
    stand(img, render(cast["3"], PAWN_H), 0.8, 1.35)
    bow = sized(tex("Things/Item/Equipment/WeaponRanged/BowRecurve"), 0.85 * C).rotate(
        -35, expand=True, resample=Image.BICUBIC)
    img.alpha_composite(bow, (round(1.18 * C - bow.width / 2), round(1.25 * C - bow.height / 2)))
    stand(img, render(cast["4"], PAWN_H), 1.95, 1.3)
    stand(img, render(cast["1"], PAWN_H), 5.95, 1.25)

    edge = Image.new("L", img.size, 0)
    ImageDraw.Draw(edge).ellipse([-W * 0.2, -H * 0.4, W * 1.2, H * 1.3], fill=255)
    edge = Image.eval(edge.filter(ImageFilter.GaussianBlur(110)), lambda v: 255 - v)
    img.paste((8, 12, 22, 255), (0, 0), edge.point(lambda v: v * 100 // 255))
    img.convert("RGB").save(OUT)
    print(OUT, img.size)


if __name__ == "__main__":
    main()
