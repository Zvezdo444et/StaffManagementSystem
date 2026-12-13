# Inspector

**English** | [Русский](README.ru.md)

![.NET](https://img.shields.io/badge/.NET-8-blue?style=flat-square)
![WPF](https://img.shields.io/badge/WPF-MVVM-orange?style=flat-square)

Основное приложение системы учёта сотрудников (Staff Management System): карточки сотрудников, поиск, статистика и экспорт. Архитектура — MVVM, доступ к SQL Server через EF (`InspectorDbContext`), логика — в сервисах за интерфейсами.

Подробнее про весь проект и AdminTool — в корневом [README](../README.md).

## Возможности

- **Карточка сотрудника:** личные данные, члены семьи, паспорт, воинский учёт и регистрация, образование.
- **Квалификация:** история обучения, повышения квалификации, переподготовки и аттестаций.
- **Назначения:** приёмы, переводы и роли внутри организации.
- **Отпуска:** учёт отпусков отдельной сущностью (`VacationRecord`).
- **Поиск:** многокритериальный поиск (`EmployeeSearchService`), параметры задаются в UI.
- **Статистика:** сервис `StatisticsService` считает сводки по организации.
- **Экспорт:** выгрузка данных во внешние форматы (`ExportService`).
- **Пенсионный возраст:** настройки и расчёт по правилам организации (`PensionAgeSettingsService`).

## Архитектура

- `Models/` — сущности (`Employee`, `Passport`, `FamilyMember`, `MilitaryRegistration`, `AppointmentTransfer`, `VacationRecord`, `User`, ...), параметры поиска — в `Models/Search/`.
- `Services/` — бизнес-логика: `EmployeesService`, `EmployeeSearchService`, `StatisticsService`, `ExportService`, `AuthService`, `PensionAgeSettingsService` (у каждого свой интерфейс `I...Service`).
- `ViewModels/` — вью-модели окон и деталей карточки сотрудника (`Employees/`, `Details/`, `Search/`, `Navigation/`).
- `Views/` — окна и страницы WPF, конвертеры и поведение для таблиц.
- `Data/` — `InspectorDbContext`.

## Запуск

Требования: .NET 8, SQL Server, Windows x64. Рядом с exe — `connection.json` (пример — в корневом README репозитория).

```powershell
dotnet build
dotnet run
```
