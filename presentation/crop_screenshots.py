from pathlib import Path
from PIL import Image

workspace = Path(__file__).resolve().parent.parent
source = workspace / "presentation" / "media" / "slide6-auth.png"
target = workspace / "working files" / "decks" / "presentation-ff3e034f" / "media" / "slide6-auth-crop.png"
with Image.open(source) as image:
    image.crop((680, 280, 1240, 760)).save(target)
