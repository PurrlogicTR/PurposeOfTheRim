"""Sheet comparing the section banners of the three "of the Rim" mods, read from their repositories.

Usage: python Workshop/mockup/compare_banners.py   (run each mod's build.py first)
Writes Workshop/mockup/banners-compare.png.
"""
from pathlib import Path

from PIL import Image, ImageDraw, ImageFont

HERE = Path(__file__).resolve().parent
DEV = HERE.parents[2]
FONT = HERE / "fonts" / "RussoOne-Regular.ttf"
MODS = [
    ("Purpose of the Rim", "PurposeOfTheRim", (217, 161, 59), "wood floor, gold, drive icons, laurel"),
    ("Trauma of the Rim", "TraumaOfTheRim", (179, 38, 30), "cracked concrete, blood spatter, red, trauma icon"),
    ("Talking Together AI", "TalkingTogetherAI", (79, 119, 171), "soil at night, campfire and embers, blue, speech bubble"),
]
ORDER = ["details", "contents", "dark_side", "compatibility", "known_issues", "faq", "credits"]
PAD, GAP, HEAD = 24, 10, 46


def main():
    columns = []
    for title, repo, accent, note in MODS:
        images = DEV / repo / "Workshop" / "images"
        banners = [Image.open(images / f"banner_{n}.png").convert("RGB") for n in ORDER
                   if (images / f"banner_{n}.png").exists()]
        columns.append((title, accent, note, banners))
    rows = max(len(c[3]) for c in columns)
    w = PAD * 2 + 800
    block = HEAD + rows * (40 + GAP) + PAD
    sheet = Image.new("RGB", (w, PAD + block * len(columns)), (27, 40, 56))
    d = ImageDraw.Draw(sheet)
    big, small = ImageFont.truetype(str(FONT), 20), ImageFont.truetype("C:/Windows/Fonts/arial.ttf", 13)
    y = PAD
    for title, accent, note, banners in columns:
        d.text((PAD, y + 4), title.upper(), font=big, fill=accent)
        d.text((PAD + d.textlength(title.upper(), font=big) + 14, y + 10), note, font=small, fill=(143, 152, 160))
        by = y + HEAD
        for b in banners:
            sheet.paste(b, (PAD, by))
            by += 40 + GAP
        y += block
    sheet.save(HERE / "banners-compare.png", optimize=True)
    print(f"banners-compare.png: {sheet.size[0]}x{sheet.size[1]}")


if __name__ == "__main__":
    main()
