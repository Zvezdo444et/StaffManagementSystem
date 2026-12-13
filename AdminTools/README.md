# AdminTool

**English** | [Русский](README.ru.md)

![.NET](https://img.shields.io/badge/.NET-8-blue?style=flat-square)
![WPF](https://img.shields.io/badge/WPF-AdminTool-orange?style=flat-square)

A separate utility for managing the users of the Inspector database: connect to any database by connection string, list users, create new ones (login + password hashed with BCrypt), edit login and role, change password, delete users. If the `Users` table has a `Role` column, the utility detects it itself and enables role management.

For building the whole project, see the root [README](../README.md) of Staff Management System.

## Building

```powershell
dotnet publish AdminTool.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:EnableCompressionInSingleFile=true -o ./publish
```

The finished `AdminTool.exe` will appear in the `publish/` folder. Put `connection.json` with the connection string next to it — or enter the string directly in the field at launch.

## Roles without recreating the database

In SSMS or Azure Data Studio:

```sql
ALTER TABLE Users
ADD Role NVARCHAR(50) NOT NULL DEFAULT 'user';

UPDATE Users SET Role = 'user' WHERE Role = '' OR Role IS NULL;
```

After that, restart AdminTool — it will detect the `Role` column and enable role management. In the main app the role is read in `AuthService` after login (`user.Role ?? "user"`), checks are done via `currentUser.Role == "admin"`.

## Structure

```text
AdminTools/
├── AdminTool.csproj
├── App.xaml / App.xaml.cs
├── LoginWindow.xaml / .cs
├── MainWindow.xaml / .cs
├── connection.json    # next to the exe (or the string is entered in the UI)
└── README.md
```
