from fastapi import FastAPI
from app.core.config import APP_TITLE, APP_VERSION
from app.db.base import Base
from app.db.session import engine
from app import models  # noqa: F401 — импорт регистрирует ORM-модели
from app.api.routers import users, products

Base.metadata.create_all(bind=engine)

app = FastAPI(title=APP_TITLE, version=APP_VERSION)
app.include_router(users.router, prefix="/api")
app.include_router(products.router, prefix="/api")

@app.get("/")
def root():
    return {"message": "Информационная система «Интернет-магазин» работает"}
