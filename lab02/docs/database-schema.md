# Схема базы данных
## Часть 2
Categories(Id, Name) — Products(Id, Name, Price, CategoryId), связь 1:N.
Customers(Id, Name, Email), Email уникален.
## Часть 3
Users(Id, Login, PassHash). Id — первичный ключ, Login — уникальный индекс, PassHash — хеш пароля.
