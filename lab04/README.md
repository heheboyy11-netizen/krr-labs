# Лабораторная работа № 4 — Оптимизация проекта и разработка модульных тестов

Проект создан путем рефакторинга логики репозитория товаров из лабораторной работы № 2 (`Part2_Repository`).

## Структура
- `StoreApp/Entities` — сущности Category, Product, Customer и IEntity.
- `StoreApp/Data` — контекст EF Core и конфигурация SQLite.
- `StoreApp/Repositories` — контракт и реализация репозитория товаров.
- `StoreApp/Services` — бизнес-правила работы с товарами.
- `StoreApp.Tests` — модульные тесты сервиса с xUnit и Moq.
- `.github/workflows/dotnet.yml` — автоматическая сборка и запуск тестов при push и pull request.

## Требования
.NET 10 SDK.

## Запуск тестов и сбор покрытия
Из каталога `lab04`:
```powershell
dotnet restore StoreApp.sln
dotnet test StoreApp.sln --collect:"XPlat Code Coverage"
```
Результат покрытия Coverlet формируется в `StoreApp.Tests/TestResults`.

## Настройка обязательной проверки в GitHub
После загрузки репозитория открыть Settings -> Rules -> Rulesets (или Branches -> Branch protection rules), создать правило для `main` и включить обязательное прохождение проверки `build-and-test`. Тогда GitHub будет блокировать слияние pull request при ошибке сборки или тестов.
