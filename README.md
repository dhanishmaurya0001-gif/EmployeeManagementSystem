# Employee Management System

A web-based Employee Management System developed using ASP.NET Core MVC, Entity Framework Core, and SQL Server. This application helps manage employee records efficiently with authentication, dashboard, search functionality, and CRUD operations.

## Features

- User Registration and Login
- Authentication using ASP.NET Core Identity
- Employee Management (CRUD Operations)
  - Add Employee
  - View Employee Details
  - Edit Employee
  - Delete Employee
- Employee Search Functionality
- Dashboard
- Responsive User Interface
- SQL Server Database Integration

## Technologies Used

- ASP.NET Core MVC
- C#
- Entity Framework Core
- SQL Server
- Bootstrap 5
- ASP.NET Core Identity

## Project Structure

- Controllers
- Models
- Views
- Data
- wwwroot
- Identity Authentication


## Database

Database is managed using Entity Framework Core Migrations.

```bash
Add-Migration InitialCreate
Update-Database
```

## How to Run

1. Clone the repository

```bash
git clone https://github.com/YourGitHubUserName/EmployeeManagementSystem.git
```

2. Open the project in Visual Studio 2022

3. Configure SQL Server connection string in `appsettings.json`

4. Run migrations

```bash
Update-Database
```

5. Run the project

## Future Enhancements

- Employee Photo Upload
- Admin Panel
- Role-Based Authorization
- Department Management
- Attendance Management
- Leave Management
- Reports & Analytics
- Export to PDF/Excel

## Author

Dhanish Kumar Maurya

ASP.NET Core MVC Developer
