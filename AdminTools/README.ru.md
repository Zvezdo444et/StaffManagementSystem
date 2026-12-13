# AdminTool

[English](README.md) | **Русский**

![.NET](https://img.shields.io/badge/.NET-8-blue?style=flat-square)
![WPF](https://img.shields.io/badge/WPF-AdminTool-orange?style=flat-square)

Отдельная утилита для управления пользователями базы Inspector: подключение к любой БД по строке подключения, список пользователей, создание (логин + пароль с хешированием BCrypt), редактирование логина и роли, смена пароля, удаление. Если в таблице `Users` есть колонка `Role`, утилита сама её найдёт и включит управление ролями.

Про сборку всего проекта — корневой [README](../README.md) репозитория Staff Management System.

## Сборка

```powershell
dotnet publish AdminTool.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:EnableCompressionInSingleFile=true -o ./publish
```

Готовый `AdminTool.exe` появится в папке `publish/`. Рядом с ним должен лежать `connection.json` со строкой подключения — или строку можно вписать прямо в поле при запуске.

## Роли без пересоздания базы

В SSMS или Azure Data Studio:

```sql
ALTER TABLE Users
ADD Role NVARCHAR(50) NOT NULL DEFAULT 'user';

UPDATE Users SET Role = 'user' WHERE Role = '' OR Role IS NULL;
```

После этого перезапустите AdminTool — он обнаружит колонку `Role` и включит управление ролями. В основном приложении роль читается в `AuthService` после авторизации (`user.Role ?? "user"`), проверки — по `currentUser.Role == "admin"`.

## Структура

```text
AdminTools/
├── AdminTool.csproj
├── App.xaml / App.xaml.cs
├── LoginWindow.xaml / .cs
├── MainWindow.xaml / .cs
├── connection.json    # рядом с exe (или строка вводится в UI)
└── README.md
```
