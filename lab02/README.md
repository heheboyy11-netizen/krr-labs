# Лабораторная работа № 2 — Интерфейсы. Репозиторий. JSON

Три проекта на C# / .NET 10:
- `Part1_Interfaces` — интерфейсы, наследование, ISP, полиморфизм.
- `Part2_Repository` — EF Core, SQLite, IRepository<T>, GenericRepository, специализированные репозитории и Unit of Work.
- `Part3_UserApi` — REST API CRUD пользователей с JSON и SQLite.

Требуется .NET 10 SDK.

Из корня `lab02`:
```powershell
dotnet restore Lab02.sln
dotnet build Lab02.sln
dotnet run --project Part1_Interfaces
dotnet run --project Part2_Repository
dotnet run --project Part3_UserApi
```
API: `http://localhost:5000/swagger`. Примеры HTTP-запросов — в `Part3_UserApi/Part3_UserApi.http`.

`PassHash` должен содержать заранее вычисленный хеш; открытый пароль API не принимает и не возвращает.
