# Staff Management System (Inspector)

A comprehensive, enterprise-grade Human Resources Management System with a dedicated admin utility for user management.

---

## 📦 Projects

| Project | Description |
|---|---|
| **Inspector** | Main HRMS application |
| **AdminTool** | Standalone utility for managing database users |

---

## 📝 Overview

This system provides a centralized platform for managing the entire lifecycle of an employee within an organization. Designed with a focus on robustness, modularity, and detailed data tracking, it goes far beyond simple record-keeping — acting as a sophisticated platform for managing professional growth, statutory requirements, and employee welfare.

---

## ✨ Key Features

### 👤 Employee Profile Management
- **Comprehensive Records:** Stores complete personal data, including family members, passport information, and detailed military/registration records.
- **Qualification Tracking:** Manages an extensive history of professional training and qualifications.
- **Appointments & Roles:** Accurately records employment appointments and various roles within the organization.

### 🕒 Time & Leave Management
- **Leave Tracking:** Dedicated views for tracking and managing vacation records, ensuring compliance and transparency.

### 🔎 Advanced Search & Reporting
- **Intelligent Filtering:** Sophisticated search capabilities with multiple criteria.
- **Statistical Analysis:** Dedicated service layers calculate and present meaningful organizational statistics.
- **Data Export:** Seamless integration for exporting all viewed data types to external formats.

### 🛡️ Statutory & Lifecycle Calculations
- **Pension Age Calculation:** Dedicated logic for managing complex entitlements adhering to configurable organizational rules.

### 🔑 AdminTool
- Connect to any database via connection string
- View all users
- Create new users (login + password with BCrypt hashing)
- Edit login and role of existing users
- Change password (in edit form or via quick change)
- Delete users
- Role management (if the `Role` column exists in the DB)

---

## 💡 Architecture

- **MVVM Pattern:** Sharp separation between Views, ViewModels, and Models.
- **Service Layer:** Business logic abstracted into dedicated services (`EmployeesService`, `IEmployeeSearchService`, etc.).
- **Dependency Injection Ready:** Heavy use of interfaces makes the system highly testable and extensible.

---

## 🚀 Getting Started

### Prerequisites
- .NET 8.0
- SQL Server (Express or higher)
- Windows x64

### Inspector (Main App)

```powershell
git clone https://github.com/Zvezdo444et/StaffManagementSystem.git
cd StaffManagementSystem
dotnet build
dotnet run
```

Place `connection.json` next to the executable:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER;Database=Inspector;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

### AdminTool

```powershell
cd AdminTool
dotnet publish AdminTool.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:EnableCompressionInSingleFile=true -o ./publish
```

The ready-to-use `AdminTool.exe` will appear in `AdminTool/publish/`. Place `connection.json` next to it with the same format as above.

> The `publish/` folder is excluded from the repository via `.gitignore`.

---

## 🗄️ Database Setup

### Add Role Support (optional, no DB recreation needed)

Run this SQL script in SSMS or Azure Data Studio:

```sql
ALTER TABLE Users
ADD Role NVARCHAR(50) NOT NULL DEFAULT 'user';

UPDATE Users SET Role = 'user' WHERE Role = '' OR Role IS NULL;
```

After that, restart AdminTool — it will automatically detect the `Role` column and enable role management.

---

## 📁 Repository Structure

```
StaffManagementSystem/
├── Data/
├── Models/
├── Properties/
├── Resources/
├── Services/
├── ViewModels/
├── Views/
├── AdminTool/
│   ├── AdminTool.csproj
│   ├── App.xaml / App.xaml.cs
│   ├── LoginWindow.xaml / .cs
│   ├── MainWindow.xaml / .cs
│   ├── connection.json
│   └── README.md
├── Inspector.csproj
├── Inspector.sln
├── App.xaml
├── MainWindow.xaml
└── connection.json
```

---

## 📄 License

This project is licensed under the [MIT License](LICENSE).
