# Employee Management System

A cross-platform desktop and mobile application built with **.NET MAUI** for **Madina Enterprises** to streamline employee, department, and leave-request management.

## Overview

The Employee Management System (EMS) is a comprehensive business application designed to help organizations manage their workforce efficiently. It provides role-based access (Admin / User) and supports a full set of HR operations including employee records, department management, leave requests, and user account administration — all backed by a local SQLite database.

## Features

### Authentication & User Management
- Local sign-in for the academic prototype
- Account creation and registration
- Forgot password / password reset workflow
- Role-based access control (Admin vs. User)
- Update email and password from user settings

### Employee Management
- Create, read, update, and delete employee records
- Search employees by name, department, or position
- Track employee details: name, email, department, and position
- View employee list with sortable columns

### Department Management
- Add and remove departments
- List all departments
- Look up departments by name

### Leave Request Management
- Submit leave requests with start/end dates and reason
- Automatic day count calculation
- Approval workflow with status tracking (Pending / Approved / Rejected)
- Admin review and approval of pending requests

### Admin Dashboard
- Overview of total employees, departments, and pending leave requests
- Quick navigation to management screens
- Administrative settings panel

## Tech Stack

- **Framework:** .NET MAUI (.NET 8)
- **Language:** C# 12
- **UI:** XAML with Microsoft.Maui.Controls
- **Database:** SQLite (via `sqlite-net-pcl` and `Microsoft.Data.Sqlite`)
- **Security:** SHA-256 password hashing
- **Architecture:** Code-behind with a singleton `DatabaseService`

### Supported Platforms
- Windows (10.0.17763.0+)
- Android (API 21+)
- iOS (11.0+)
- macOS / Mac Catalyst (13.1+)

## Project Structure

```
EmployeeManagementSystem/
├── App.xaml / App.xaml.cs          # Application entry point and navigation
├── MauiProgram.cs                  # MAUI app builder & DI configuration
├── DatabaseService.cs              # SQLite data access layer
├── EmployeeManagementSystem.csproj # Project file
├── employees.db3                   # SQLite database file
│
├── Models/                         # Data models
│   ├── Employee.cs                 # Employee entity (INotifyPropertyChanged)
│   ├── Department.cs
│   ├── DepartmentEntity.cs         # Department table model
│   ├── LeaveRequest.cs             # Leave request with approval workflow
│   └── UserAccount.cs              # User account with role
│
├── Views/                          # XAML pages and code-behind
│   ├── LoginView.xaml              # Login screen
│   ├── CreateAccount.xaml          # Account registration
│   ├── ForgotPassword.xaml         # Password recovery
│   ├── ResetPassword.xaml          # Password reset
│   ├── NewPass.xaml                # New password entry
│   ├── Dashboard.xaml              # Main dashboard
│   ├── EmployeeManagement.xaml     # Employee CRUD screen
│   ├── LeaveRequests.xaml          # Leave request management
│   ├── AdminSettings.xaml          # Admin settings panel
│   └── UserSettings.xaml           # User profile settings
│
├── Platforms/                      # Platform-specific code
│   ├── Android/
│   ├── iOS/
│   ├── MacCatalyst/
│   ├── Windows/
│   └── Tizen/
│
├── Resources/                      # App assets
│   ├── AppIcon/                    # Application icons
│   ├── Splash/                     # Splash screen
│   ├── Images/                     # In-app images and icons
│   ├── Fonts/                      # Custom fonts (Lato)
│   ├── Raw/                        # Raw embedded assets
│   └── Styles/                     # XAML styles and colors
│
└── Properties/                     # Launch settings
```

## Getting Started

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [.NET MAUI workload](https://learn.microsoft.com/dotnet/maui/get-started/installation)
- One of the following IDEs:
  - Visual Studio 2022 (17.8+) with the **.NET Multi-platform App UI development** workload
  - JetBrains Rider
  - Visual Studio Code with the .NET MAUI extension

Install the MAUI workload if needed:

```bash
dotnet workload install maui
```

### Clone the Repository

```bash
git clone https://github.com/asjad-rehman/EmployeeManagementSystem.git
cd EmployeeManagementSystem
```

### Build

```bash
dotnet restore
dotnet build
```

### Run

Run on Windows:

```bash
dotnet build -t:Run -f net8.0-windows10.0.19041.0
```

Run on Android (with emulator or device attached):

```bash
dotnet build -t:Run -f net8.0-android
```

Or simply press **F5** in Visual Studio with the desired target selected.

## Database

The application uses a local SQLite database (`employees.db3`) stored in the user's local application data folder. The database and the following tables are created automatically on first launch:

| Table          | Description                                         |
| -------------- | --------------------------------------------------- |
| `Employee`     | Employee records (ID, name, email, dept, position) |
| `UserAccounts` | Login credentials and roles                         |
| `LeaveRequests`| Leave requests with approval status                 |
| `Departments`  | Department list                                     |

All passwords are stored as SHA-256 hashes — plaintext passwords are never persisted.

## Usage

1. **Launch the app** — you'll be greeted by the login screen.
2. **Create an account** via the *Create Account* link if you're a new user, or log in with existing credentials.
3. **Dashboard** — admins see the full dashboard with statistics and navigation to management screens.
4. **Manage Employees** — add, edit, search, or delete employee records.
5. **Manage Leave Requests** — submit new requests or approve/reject pending ones (admin).
6. **Settings** — update your email, password, or (for admins) manage system settings.

### Default Roles

- **Admin** — full access to all management screens and approvals
- **User** — limited access (typically their own profile and leave requests)

## Contributing

Contributions are welcome. To contribute:

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/my-feature`)
3. Commit your changes (`git commit -m "Add my feature"`)
4. Push to the branch (`git push origin feature/my-feature`)
5. Open a Pull Request

## License

This project is developed for Madina Enterprises. All rights reserved.

## Acknowledgements

- Built with [.NET MAUI](https://dotnet.microsoft.com/apps/maui)
- SQLite ORM powered by [sqlite-net-pcl](https://github.com/praeclarum/sqlite-net)
- Fonts: [Lato](https://fonts.google.com/specimen/Lato)


## Team and scope

This was a five-person academic team project. Muhammad Asjad Rehman Hashmi contributed to full-stack feature integration and delivery coordination. The commit history records individual implementation credit. The original team repository was hosted by [Shehanshah1](https://github.com/Shehanshah1/employeemanagementsystem).

## Security limitations

This prototype uses a fast, unsalted SHA-256 password hash. A production system would require a purpose-built password hashing algorithm, stronger account recovery and a security review. A database file is tracked in this repository. A read-only inspection of the tracked database found one empty employee table and no account table. Use fictitious records for development. Start with a clean local application data directory and use fictitious records during evaluation. No automated test suite or CI workflow was identified in the default branch.
