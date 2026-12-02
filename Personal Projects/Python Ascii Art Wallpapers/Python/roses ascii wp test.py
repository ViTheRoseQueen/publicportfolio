import os
import ctypes
from PIL import Image, ImageDraw, ImageFont

# Configuration
INPUT_IMAGE = r"C:\Users\vithe\OneDrive\Desktop\code\publicportfolio\Personal Projects\Python Ascii Art Wallpapers\Input\roses test.jpg"
# r at the beginning creates a raw string. meaning it will read as a filepath, thus removing the error
OUTPUT_WALLPAPER = os.path.abspath("ascii_wallpaper_roses_test.png")
WALLPAPER_SIZE = (1920, 1080)
BG_COLOR = (15, 15, 20)        # Dark background
TEXT_COLOR = (0, 255, 136)     # Cyber green
ASCII_CHARS = "@%#*+=-:. "     # Darkest to lightest

def create_and_set_wallpaper(image_path, cols=160, auto_apply=True):
    # Resize and convert image to grayscale
    img = Image.open(image_path)
    width, height = img.size
    aspect_ratio = height / width
    new_height = int(cols * aspect_ratio * 0.55)
    img = img.resize((cols, new_height)).convert("L")

    # Convert pixels to ASCII string
    pixels = img.getdata()
    ascii_str = "".join(ASCII_CHARS[pixel * len(ASCII_CHARS) // 256] for pixel in pixels)
    ascii_lines = [ascii_str[i:i + cols] for i in range(0, len(ascii_str), cols)]
    ascii_art = "\n".join(ascii_lines)

    # Create canvas
    canvas = Image.new("RGB", WALLPAPER_SIZE, BG_COLOR)
    draw = ImageDraw.Draw(canvas)

    # Load built-in Windows 11 monospace font
    try:
        font = ImageFont.truetype("cascadiamono.ttf", size=14)
    except IOError:
        font = ImageFont.truetype("consola.ttf", size=14)

    # Center text block
    bbox = draw.multiline_textbbox((0, 0), ascii_art, font=font)
    text_w, text_h = bbox[2] - bbox[0], bbox[3] - bbox[1]
    x = (WALLPAPER_SIZE[0] - text_w) // 2
    y = (WALLPAPER_SIZE[1] - text_h) // 2

    # Draw and save
    draw.multiline_text((x, y), ascii_art, fill=TEXT_COLOR, font=font)
    canvas.save(OUTPUT_WALLPAPER)
    print(f"Saved to {OUTPUT_WALLPAPER}")

create_and_set_wallpaper(INPUT_IMAGE)
