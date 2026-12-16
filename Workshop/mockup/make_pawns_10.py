"""Sheet of 10 unique colonists assembled only from real RimWorld textures, one per drive.

Usage: python Workshop/mockup/make_pawns_10.py   (needs RimWorld 1.7 Assets.zip and rimtex.py)
Writes Workshop/mockup/pawns-10.png (5x2 grid, south view, x3) and prints the parts of each pawn.
Layering follows the game: body, apparel by layer, head, beard, then hair or headgear
(headgear hides the hair except face masks, as in vanilla). Only Core is installed: no DLC hair, beard or apparel.
"""
import sys
from pathlib import Path

from PIL import Image, ImageChops, ImageDraw, ImageFont

sys.path.insert(0, "D:/Dev/Jarvis/teams/_archive/bob-renderer/thumbs")
import rimtex  # noqa: E402

HERE = Path(__file__).resolve().parent
OUT = HERE / "pawns-10.png"
FONT = HERE / "fonts" / "RussoOne-Regular.ttf"
HUMAN = "Things/Pawn/Humanlike/"
SCALE = 3
LIFT = round(0.34 * 128 / 1.5)  # head offset above the body, south view, in source pixels

# Skin and hair colours in the game's range; materials as the game tints them.
SKIN = {"pale": (247, 222, 200), "light": (236, 196, 160), "medium": (214, 168, 128),
        "tan": (186, 136, 98), "brown": (140, 96, 66), "dark": (96, 64, 46)}
HAIR = {"black": (36, 30, 28), "brown": (84, 58, 38), "chestnut": (120, 72, 40), "blond": (214, 176, 112),
        "red": (156, 72, 36), "grey": (168, 166, 160), "white": (226, 224, 218)}
CLOTH = (236, 234, 228)
LEATHER = (150, 110, 72)
STEEL = (176, 178, 186)
PLASTEEL = (160, 178, 190)
FACE_GEAR = {"ClothMask", "WarMask"}  # cover the face only: the game still draws the hair

# drive, body, head, skin, hair, hair colour, beard, apparel [(folder, colour)], headgear (folder, file, colour)
PAWNS = [
    ("Healer", "Female", "Female/Female_Narrow_Normal", "light", "Ponytails", "red", None,
     [("ShirtButton", CLOTH), ("Jacket", (58, 118, 124))], None),
    ("Builder", "Hulk", "Male/Male_Average_Wide", "tan", None, "brown", "BeardFull",
     [("ShirtBasic", (196, 118, 46)), ("FlakVest", (176, 150, 70))], ("SimpleHelmet", "SimpleHelmet", STEEL)),
    ("Hunter", "Thin", "Male/Male_Narrow_Pointy", "medium", None, "chestnut", "BeardStubble",
     [("ShirtButton", (196, 184, 150)), ("Duster", LEATHER)], ("CowboyHat", "CowboyHat", (120, 84, 52))),
    ("Artist", "Female", "Female/Female_Average_Wide", "brown", "Long", "black", None,
     [("ShirtButton", (150, 52, 62)), ("Cape", (54, 62, 96))], None),
    ("Scholar", "Fat", "Male/Male_Average_Normal", "pale", "Elder", "white", "BeardWizard",
     [("Robe", (76, 64, 120))], None),
    ("Gardener", "Thin", "Female/Female_Narrow_Wide", "tan", "Pigtails", "blond", None,
     [("TribalA", (132, 150, 82))], None),
    ("Zealot", "Male", "Male/Male_Narrow_Normal", "light", None, "black", "BeardMachete",
     [("Robe", (132, 28, 30))], ("Hood", "Hood", (44, 40, 46))),
    ("Loner", "Female", "Female/Female_HeavyJaw_Normal", "dark", "Mess", "black", None,
     [("ShirtBasic", (90, 96, 92)), ("Parka", (84, 96, 108))], None),
    ("Cook", "Male", "Male/Male_Average_Pointy", "medium", "Curly", "red", "BeardMuttonChops",
     [("ShirtBasic", CLOTH)], None),
    ("Soldier", "Male", "Male/Male_Average_Normal", "brown", None, "black", None,
     [("ShirtButton", (92, 104, 72)), ("PowerArmor", PLASTEEL)], ("PowerArmorHelmet", "PowerArmorHelmet", PLASTEEL)),
]


def tint(img, rgb):
    """Multiply by a colour; every layer is brought to the game's 128 px pawn frame first
    (beards, capes and hoods ship at higher resolution for the same 1.5-cell mesh)."""
    if img.size != (128, 128):
        img = img.resize((128, 128), Image.LANCZOS)
    out = ImageChops.multiply(img, Image.new("RGBA", img.size, rgb + (255,)))
    out.putalpha(img.getchannel("A").point(lambda v: 0 if v < 12 else v))  # drop compression noise
    return out


def apparel_path(folder, body):
    """Body-specific worn texture; the game's file names mix case (FlakJacket_male, Duster_Male)."""
    for b in (body, body.lower()):
        rel = f"{HUMAN}Apparel/{folder}/{folder}_{b}_south"
        try:
            rimtex.load(rel)
            return rel
        except FileNotFoundError:
            continue
    raise FileNotFoundError(f"{folder} for body {body}")


def build(p):
    drive, body, head, skin, hair, hair_col, beard, apparel, headgear = p
    skin_rgb, hair_rgb = SKIN[skin], HAIR[hair_col]
    parts = [f"Bodies/Naked_{body} (skin {skin})", f"Heads/{head} (skin {skin})"]
    img = Image.new("RGBA", (128, 128 + LIFT))
    img.alpha_composite(tint(rimtex.load(f"{HUMAN}Bodies/Naked_{body}_south"), skin_rgb), (0, LIFT))
    for folder, rgb in apparel:
        rel = apparel_path(folder, body)
        img.alpha_composite(tint(rimtex.load(rel), rgb), (0, LIFT))
        parts.append(f"{rel[len(HUMAN):].removesuffix('_south')} {rgb}")
    img.alpha_composite(tint(rimtex.load(f"{HUMAN}Heads/{head}_south"), skin_rgb), (0, 0))
    if beard:
        img.alpha_composite(tint(rimtex.load(f"{HUMAN}Beards/{beard}_south"), hair_rgb), (0, 0))
        parts.append(f"Beards/{beard} ({hair_col})")
    if hair and (not headgear or headgear[0] in FACE_GEAR):
        img.alpha_composite(tint(rimtex.load(f"{HUMAN}Hairs/{hair}_south"), hair_rgb), (0, 0))
        parts.append(f"Hairs/{hair} ({hair_col})")
    if headgear:
        folder, name, rgb = headgear
        img.alpha_composite(tint(rimtex.load(f"{HUMAN}Apparel/{folder}/{name}_south"), rgb), (0, 0))
        parts.append(f"Apparel/{folder}/{name} {rgb}")
    return img.resize((img.width * SCALE, img.height * SCALE), Image.LANCZOS), parts


def main():
    cell_w, cell_h, cols = 420, 600, 5
    sheet = Image.new("RGBA", (cell_w * cols, cell_h * 2), (128, 128, 128, 255))
    d = ImageDraw.Draw(sheet)
    num_font = ImageFont.truetype(str(FONT), 72)
    name_font = ImageFont.truetype(str(FONT), 26)
    for i, p in enumerate(PAWNS):
        img, parts = build(p)
        x0, y0 = (i % cols) * cell_w, (i // cols) * cell_h
        foot = y0 + 10 + img.getbbox()[3]
        shadow = Image.new("RGBA", (200, 44))
        ImageDraw.Draw(shadow).ellipse([0, 0, 199, 43], fill=(0, 0, 0, 60))
        sheet.alpha_composite(shadow, (x0 + cell_w // 2 - 100, foot - 38))
        sheet.alpha_composite(img, (x0 + (cell_w - img.width) // 2, y0 + 10))
        d.text((x0 + cell_w // 2, y0 + 500), str(i + 1), font=num_font, fill=(255, 255, 255), anchor="mm",
               stroke_width=4, stroke_fill=(20, 20, 22))
        d.text((x0 + cell_w // 2, y0 + 562), p[0].upper(), font=name_font, fill=(232, 232, 232), anchor="mm")
        print(f"{i + 1}. {p[0]}: " + "; ".join(parts))
    sheet.convert("RGB").save(OUT, optimize=True)
    print(OUT, sheet.size)


if __name__ == "__main__":
    main()
