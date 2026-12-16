"""Thumbnail scene for variant C: real RimWorld pawns and furniture at the game's own scale.

Usage: python Workshop/mockup/make_scene_c.py   (needs RimWorld 1.7 Assets.zip and rimtex.py)
Writes Workshop/mockup/src/vignette-c.png (1280x720, no text), which build.py reads.
Every sprite is a game texture with the game's own colour tint; pawns are body, apparel,
head and hair layered as the game draws them, scaled about x1.6 from their 128 px source.
"""
import sys
from pathlib import Path

from PIL import Image, ImageChops, ImageDraw, ImageFilter

sys.path.insert(0, "D:/Dev/Jarvis/teams/_archive/bob-renderer/thumbs")
import rimtex  # noqa: E402

OUT = Path(__file__).resolve().parent / "src" / "vignette-c.png"
GLORY = Path(__file__).resolve().parents[2] / "Textures" / "Purpose" / "Drives" / "Glory.png"
GOLD = (217, 161, 59)
GOLD_LIGHT = (255, 226, 150)
W, H = 1280, 720
C = 135  # pixels per game cell
PAWN = 1.5 * C  # humanlike pawns are drawn 1.5 cells wide
HEAD_LIFT = 0.34  # head offset above the body in cells, south view
HUMAN = "Things/Pawn/Humanlike/"
FURN = "Things/Building/Furniture/"

WOOD = (133, 97, 67)
WOOD_LIGHT = (160, 118, 80)
FABRIC = (128, 62, 52)
STEEL = (170, 172, 180)
MARBLE = (214, 206, 190)


def tint(img, rgb):
    out = ImageChops.multiply(img, Image.new("RGBA", img.size, rgb + (255,)))
    out.putalpha(img.getchannel("A"))
    return out


def tex(rel, colour=None):
    im = rimtex.load(rel)
    return tint(im, colour) if colour else im


def sized(im, width):
    return im.resize((round(width), round(im.height * width / im.width)), Image.LANCZOS)


def drop_shadow(canvas, im, x, y, alpha=110, blur=6, dx=4, dy=7):
    sh = Image.new("RGBA", im.size, (0, 0, 0, 0))
    sh.putalpha(im.getchannel("A").point(lambda v: v * alpha // 255))
    canvas.alpha_composite(sh.filter(ImageFilter.GaussianBlur(blur)), (x + dx, y + dy))


def place(canvas, rel, cx, cy, width_cells, colour=None, shadow=True):
    im = sized(tex(rel, colour), width_cells * C)
    x, y = round(cx * C - im.width / 2), round(cy * C - im.height / 2)
    if shadow:
        drop_shadow(canvas, im, x, y)
    canvas.alpha_composite(im, (x, y))


def pawn(body, skin, head, hair, hair_rgb, apparel):
    """Layer a south-facing pawn as the game does: body, apparel, head, hair."""
    lift = round(HEAD_LIFT * 128 / 1.5)
    img = Image.new("RGBA", (128, 128 + lift))
    img.alpha_composite(tex(f"{HUMAN}Bodies/Naked_{body}_south", skin), (0, lift))
    for rel, rgb in apparel:
        img.alpha_composite(tex(f"{HUMAN}Apparel/{rel}_south", rgb), (0, lift))
    img.alpha_composite(tex(f"{HUMAN}Heads/{head}_south", skin), (0, 0))
    img.alpha_composite(tex(f"{HUMAN}Hairs/{hair}_south", hair_rgb), (0, 0))
    return sized(img, PAWN)


def stand(canvas, im, cx, cy):
    """Body centre at cell (cx, cy), with the game's soft contact shadow."""
    x = round(cx * C - im.width / 2)
    y = round(cy * C - im.height + PAWN / 2)
    foot = Image.new("RGBA", (round(PAWN * 0.6), round(PAWN * 0.2)))
    ImageDraw.Draw(foot).ellipse([0, 0, foot.width - 1, foot.height - 1], fill=(0, 0, 0, 90))
    canvas.alpha_composite(foot.filter(ImageFilter.GaussianBlur(4)),
                           (round(cx * C - foot.width / 2), round(cy * C + PAWN * 0.22)))
    canvas.alpha_composite(im, (x, y))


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
        img.alpha_composite(piece, (x, -round(C * 0.55)))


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
    halo.putalpha(mask.filter(ImageFilter.GaussianBlur(16)).point(lambda v: min(255, v * 2)))
    img.alpha_composite(halo)
    img.alpha_composite(laurel, (x, y))


def main():
    img = floor()
    top_wall(img)

    # Workshop corner, left: the artist's work table and a finished small sculpture.
    place(img, FURN + "Table2x2_north", 1.0, 1.25, 1.6, WOOD)
    place(img, "Things/Building/Art/SculptureLarge/SculptureLargeOrganicA", 1.0, 1.05, 0.85, MARBLE)
    place(img, FURN + "PlantPot", 0.35, 2.35, 0.5)
    place(img, "Things/Plant/Rose/RoseA", 0.35, 2.2, 0.6)
    place(img, FURN + "LampStanding", 2.85, 0.85, 0.55, STEEL)

    # Centre: the grand sculpture, the colony's purpose made stone.
    place(img, "Things/Building/Art/SculptureGrand/SculptureGrandAbstractA", 4.74, 1.3, 1.9, MARBLE)

    # Infirmary corner, right: a patient in bed, medicine on the floor.
    place(img, FURN + "Bed/Bed_south", 7.3, 1.45, 2.0, FABRIC)
    patient = sized(tint(tex(f"{HUMAN}Heads/Male/Male_Average_Normal_south"), (224, 178, 140)), PAWN)
    hair = sized(tex(f"{HUMAN}Hairs/Curly_south", (40, 32, 28)), PAWN)
    px, py = round(7.3 * C - PAWN / 2), round(0.88 * C - PAWN / 2)
    img.alpha_composite(patient, (px, py))
    img.alpha_composite(hair, (px, py))
    place(img, "Things/Item/Resource/Medicine/MedicineIndustrial/MedicineIndustrial_a", 8.2, 2.35, 0.5)
    place(img, FURN + "LampStanding", 6.3, 0.85, 0.55, STEEL)
    place(img, FURN + "PlantPot", 9.15, 0.95, 0.5)
    place(img, "Things/Plant/Daylily/DaylilyA", 9.15, 0.8, 0.6)

    # Warm evening light before the pawns, so they stay crisp on top.
    img = Image.blend(img, Image.new("RGBA", img.size, (14, 16, 24, 255)), 0.24)
    light(img, round(4.74 * C), round(1.3 * C), round(2.0 * C), (255, 212, 140), 95)
    for cx in (2.85, 6.3):
        light(img, round(cx * C), round(0.85 * C), round(1.4 * C), (255, 186, 100), 110)

    laurel_behind(img, round(4.74 * C), round(1.28 * C), 330)

    # The three colonists, in scene: a hunter back with his bow, the sculptor, the healer at the bedside.
    sculptor = pawn("Female", (236, 196, 160), "Female/Female_Average_Normal", "Braidbun", (196, 156, 92),
                    [("ShirtButton/ShirtButton_Female", (70, 84, 118))])
    hunter = pawn("Male", (196, 140, 104), "Male/Male_Average_Wide", "Mop", (72, 50, 34),
                  [("ShirtButton/ShirtButton_Male", (190, 180, 160)), ("Duster/Duster_Male", (128, 86, 54))])
    healer = pawn("Male", (232, 190, 156), "Male/Male_Narrow_Normal", "Afro", (40, 30, 24),
                  [("ShirtButton/ShirtButton_Male", (220, 222, 226)), ("FlakVest/FlakVest_Male", (98, 112, 76))])
    stand(img, hunter, 1.85, 1.95)
    bow = sized(tex("Things/Item/Equipment/WeaponRanged/BowRecurve"), 0.9 * C).rotate(-35, expand=True,
                                                                                     resample=Image.BICUBIC)
    img.alpha_composite(bow, (round(2.25 * C - bow.width / 2), round(1.85 * C - bow.height / 2)))
    stand(img, sculptor, 3.3, 1.8)
    stand(img, healer, 8.4, 1.6)

    edge = Image.new("L", img.size, 0)
    ImageDraw.Draw(edge).ellipse([-W * 0.2, -H * 0.4, W * 1.2, H * 1.3], fill=255)
    edge = Image.eval(edge.filter(ImageFilter.GaussianBlur(110)), lambda v: 255 - v)
    img.paste((8, 12, 22, 255), (0, 0), edge.point(lambda v: v * 110 // 255))
    img.convert("RGB").save(OUT)
    print(OUT, img.size)


if __name__ == "__main__":
    main()
