# Информационная система «Интернет-магазин»

Учебный проект для лабораторной работы № 1 по дисциплине «Разработка кода информационных систем».

## Стек
- Python 3.11+
- FastAPI — HTTP API (Presentation Layer)
- SQLAlchemy 2 — доступ к данным (DAL)
- SQLite — учебная СУБД
- Pydantic — проверка входных данных

## Запуск
1. Создать виртуальное окружение: `python -m venv .venv`
2. Активировать его.
3. Установить зависимости: `pip install -r requirements.txt`
4. Запустить приложение: `uvicorn app.main:app --reload`
5. Открыть документацию API: `http://127.0.0.1:8000/docs`

При первом запуске автоматически создается файл `shop.db` и таблицы базы данных.

## Структура
- `app/api/routers` — маршруты API (UI/API).
- `app/services` — бизнес-правила (BLL).
- `app/repositories` — операции чтения и записи (DAL).
- `app/models` — ORM-модели сущностей.
- `app/schemas` — схемы запросов и ответов.
- `app/db` — подключение и инициализация БД.
- `app/core` — настройки приложения.

## Основные сущности
User, Address, Category, Product, Inventory, Cart, CartItem, Order, OrderItem, Payment, Review.
