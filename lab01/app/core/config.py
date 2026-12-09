from pathlib import Path

BASE_DIR = Path(__file__).resolve().parents[2]
DATABASE_URL = f"sqlite:///{BASE_DIR / 'shop.db'}"
APP_TITLE = "Интернет-магазин API"
APP_VERSION = "1.0.0"
