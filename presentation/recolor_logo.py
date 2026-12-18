from pathlib import Path
from PIL import Image

media_dir = Path(__file__).resolve().parent / "media"
image = Image.open(media_dir / "logo.png").convert("RGBA")
pixels = []
for _, _, _, alpha in image.getdata():
    pixels.append((0, 107, 128, alpha))
image.putdata(pixels)
image.save(media_dir / "logo-teal.png")
