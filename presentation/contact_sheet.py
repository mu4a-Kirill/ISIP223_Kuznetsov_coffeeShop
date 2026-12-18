from pathlib import Path
from PIL import Image, ImageDraw

root = Path(__file__).resolve().parent
shots = root.parent / "presentation-shots"
canvas = Image.new("RGB", (1440, 1120), "#D9E2E5")
draw = ImageDraw.Draw(canvas)
for index in range(1, 13):
    image = Image.open(shots / f"page-{index}.png").convert("RGB")
    image.thumbnail((470, 264))
    x = ((index - 1) % 3) * 480 + 5
    y = ((index - 1) // 3) * 280
    image = image.resize((470, 264))
    canvas.paste(image, (x, y))
    draw.text((x + 5, y + 5), str(index), fill="#D00000")
canvas.save(root.parent / "presentation-shots" / "overview.png")
