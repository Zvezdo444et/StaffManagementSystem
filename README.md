# Staff Management System

**English** | [Русский](README.ru.md)

![.NET](https://img.shields.io/badge/.NET-8-blue?style=flat-square)
![WPF](https://img.shields.io/badge/WPF-MVVM-orange?style=flat-square)
![License](https://img.shields.io/github/license/Zvezdo444et/StaffManagementSystem?style=flat-square)

Система учёта сотрудников на C# (WPF, .NET 8, MVVM) с базой на SQL Server. Рядом лежит отдельная утилита AdminTool для управления пользователями базы.

## Что внутри

| Проект | Что это |
|---|---|
| **Inspector** | Основное приложение — карточки сотрудников, поиск, отчёты |
| **AdminTools** | Утилита для работы с пользователями базы (логины, пароли, роли) |

У обоих проектов свои README внутри папок (`Inspector/README.md`, `AdminTools/README.md`) — про сборку и детали там.

## Возможности Inspector

- **Карточка сотрудника:** личные данные, члены семьи, паспорт, воинский учёт и регистрация.
- **Квалификация:** история обучения, переподготовки и аттестаций.
- **Назначения:** приёмы и переводы, должности и роли внутри организации.
- **Отпуска:** отдельный раздел учёта отпусков (`VacationRecord`).
- **Поиск:** фильтры по нескольким параметрам (`IEmployeeSearchService`, параметры поиска задаются списками `SearchParameterDef`).
- **Статистика:** сервисный слой (`StatisticsService`) считает сводки по организации.
- **Экспорт:** выгрузка просмотренных данных во внешние форматы (`ExportService`).
- **Пенсионный возраст:** настройки и расчёт (`PensionAgeSettingsService`) по правилам организации.

## AdminTool

Отдельный exe для пользователей базы: подключение по строке подключения к любой БД, список пользователей, создание (логин + пароль, хеш BCrypt), редактирование логина и роли, смена пароля, удаление. Если в таблице `Users` есть колонка `Role`, утилита сама её обнаружит и включит управление ролями.

## Архитектура

MVVM: `Views` / `ViewModels` / `Models` в `Inspector`, бизнес-логика — в сервисах (`EmployeesService`, `EmployeeSearchService`, `StatisticsService`, `ExportService`, `AuthService` и др.) за интерфейсами. Доступу к данным — `InspectorDbContext` (EF).

## Запуск

Требования: .NET 8, SQL Server (LocalDB/Express или выше), Windows x64.

Рядом с exe должен лежать `connection.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER;Database=Inspector;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

### Inspector

```powershell
git clone https://github.com/Zvezdo444et/StaffManagementSystem.git
cd StaffManagementSystem\Inspector
dotnet build
dotnet run
```

### AdminTool

```powershell
cd AdminTools
dotnet publish AdminTool.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:EnableCompressionInSingleFile=true -o ./publish
```

Готовый `AdminTool.exe` появится в `AdminTools/publish/`, `connection.json` в том же формате кладётся рядом с ним. Папка `publish/` в репозиторий не попадает (`.gitignore`).

## Роли в базе (необязательно)

В SSMS или Azure Data Studio:

```sql
ALTER TABLE Users
ADD Role NVARCHAR(50) NOT NULL DEFAULT 'user';

UPDATE Users SET Role = 'user' WHERE Role = '' OR Role IS NULL;
```

После этого AdminTool при следующем запуске сам увидит колонку `Role` и включит управление ролями — базу пересоздавать не надо.

## Структура репозитория

```text
StaffManagementSystem/
├── Inspector/          # основное WPF-приложение (MVVM)
│   ├── Data/           # InspectorDbContext
│   ├── Models/         # Employee, Passport, FamilyMember, VacationRecord, ...
│   ├── Services/       # EmployeesService, StatisticsService, ExportService, AuthService, ...
│   ├── ViewModels/
│   ├── Views/
│   ├── Inspector.sln
│   └── README.md
├── AdminTools/         # утилита управления пользователями БД
│   ├── AdminTool.csproj
│   ├── App.xaml / LoginWindow.xaml / MainWindow.xaml
│   └── README.md
└── LICENSE             # MIT
```

## Лицензия

MIT — см. [LICENSE](LICENSE).
