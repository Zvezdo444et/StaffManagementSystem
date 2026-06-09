# Inspector AdminTool — Утилита администратора

Отдельный `.exe` для управления пользователями базы данных Inspector.

## Возможности
- Подключение к любой БД через строку подключения
- Просмотр всех пользователей
- Создание нового пользователя (логин + пароль с BCrypt-хешированием)
- Редактирование логина и роли существующего пользователя
- Смена пароля (в форме редактирования или через "Быструю смену")
- Удаление пользователя
- Управление ролями (если в БД есть колонка Role)

---

## Сборка

```
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
```

Готовый `AdminTool.exe` появится в папке `publish/`.

---

## Добавление ролей (опционально, без пересоздания БД)

Выполните один SQL-скрипт в SSMS или Azure Data Studio:

```sql
-- Добавить колонку Role в таблицу Users
ALTER TABLE Users
ADD Role NVARCHAR(50) NOT NULL DEFAULT 'user';

-- Обновить существующих пользователей
UPDATE Users SET Role = 'user' WHERE Role = '' OR Role IS NULL;
```

После этого перезапустите AdminTool и переподключитесь —
утилита автоматически обнаружит колонку и включит управление ролями.

---

## Использование ролей в основном приложении Inspector

В `AuthService.cs` после успешной авторизации можно добавить:

```csharp
// Если колонка Role есть — читать её:
public string GetRole(User user)
{
    // Можно добавить поле Role в модель User
    // или читать отдельным запросом
    return user.Role ?? "user";
}
```

В моделях/сервисах проверять: `currentUser.Role == "admin"`.

---

## Структура проекта

```
AdminTool/
├AdminTool.csproj
├App.xaml
├App.xaml.cs
├MainWindow.xaml        ← UI
├MainWindow.xaml.cs     ← Вся логика
├connection.json        ← (создать рядом с .exe)
└README.md
```

## connection.json (рядом с .exe, опционально)

Строку подключения также можно вписать прямо в поле при запуске.
