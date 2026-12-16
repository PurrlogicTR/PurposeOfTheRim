"""Second pawn sheet after Théo's pick on pawns-10.png: kept pawns, healer with new hair,
two stronger options each for the zealot, the loner and the soldier. Core textures only.

Usage: python Workshop/mockup/make_pawns_v2.py   (same requirements as make_pawns_10.py)
Writes Workshop/mockup/pawns-v2.png and prints the parts of each pawn.
"""
from PIL import Image, ImageDraw, ImageFont

from make_pawns_10 import CLOTH, FONT, HERE, LEATHER, PAWNS, STEEL, build

OUT = HERE / "pawns-v2.png"
KEPT = {n: PAWNS[n - 1] for n in (2, 3, 4, 5, 6, 9)}

V2 = [
    ("1", ("Healer", "Female", "Female/Female_Narrow_Normal", "light", "Bob", "red", None,
           [("ShirtButton", CLOTH), ("Jacket", (58, 118, 124))], None)),
    ("2", KEPT[2]), ("3", KEPT[3]), ("4", KEPT[4]), ("5", KEPT[5]), ("6", KEPT[6]),
    ("7a", ("Zealot", "Hulk", "Male/Male_Average_Wide", "light", "Shaved", "black", "BeardKhal",
            [("ShirtBasic", (70, 60, 56)), ("PlateArmor", (196, 198, 204)), ("Cape", (140, 24, 28))], None)),
    ("7b", ("Zealot", "Thin", "Male/Male_Narrow_Pointy", "tan", None, "grey", None,
            [("Robe", (238, 232, 214))], ("TribalHeaddress", "TribalHeaddress", (214, 168, 64)))),
    ("8a", ("Loner", "Thin", "Male/Male_Narrow_Normal", "medium", "Locks", "black", None,
            [("ShirtBasic", (96, 90, 80)), ("Parka", (92, 74, 54))], ("ClothMask", "ClothMask", (58, 58, 62)))),
    ("8b", ("Loner", "Female", "Female/Female_Narrow_Pointy", "pale", None, "black", None,
            [("ShirtBasic", (110, 112, 104)), ("Cape", (62, 72, 58))], ("Hood", "Hood", (70, 80, 62)))),
    ("9", KEPT[9]),
    ("10a", ("Soldier", "Male", "Male/Male_Average_Normal", "brown", None, "black", "BeardStubble",
             [("ShirtButton", (92, 104, 72)), ("FlakJacket", (96, 108, 74))],
             ("AdvancedHelmet", "AdvancedHelmet", (88, 98, 78)))),
    ("10b", ("Soldier", "Female", "Female/Female_Average_Normal", "tan", None, "black", None,
             [("ShirtButton", (60, 62, 66)), ("ReconArmor", (62, 66, 74))],
             ("ReconArmorHelmet", "ReconHelmet", (62, 66, 74)))),
]


def main():
    cell_w, cell_h, cols = 420, 600, 5
    rows = -(-len(V2) // cols)
    sheet = Image.new("RGBA", (cell_w * cols, cell_h * rows), (128, 128, 128, 255))
    d = ImageDraw.Draw(sheet)
    num_font = ImageFont.truetype(str(FONT), 72)
    name_font = ImageFont.truetype(str(FONT), 26)
    for i, (label, p) in enumerate(V2):
        img, parts = build(p)
        x0, y0 = (i % cols) * cell_w, (i // cols) * cell_h
        foot = y0 + 10 + img.getbbox()[3]
        shadow = Image.new("RGBA", (200, 44))
        ImageDraw.Draw(shadow).ellipse([0, 0, 199, 43], fill=(0, 0, 0, 60))
        sheet.alpha_composite(shadow, (x0 + cell_w // 2 - 100, foot - 38))
        sheet.alpha_composite(img, (x0 + (cell_w - img.width) // 2, y0 + 10))
        d.text((x0 + cell_w // 2, y0 + 500), label, font=num_font, fill=(255, 255, 255), anchor="mm",
               stroke_width=4, stroke_fill=(20, 20, 22))
        d.text((x0 + cell_w // 2, y0 + 562), p[0].upper(), font=name_font, fill=(232, 232, 232), anchor="mm")
        print(f"{label}. {p[0]}: " + "; ".join(parts))
    sheet.convert("RGB").save(OUT, optimize=True)
    print(OUT, sheet.size)


if __name__ == "__main__":
    main()
