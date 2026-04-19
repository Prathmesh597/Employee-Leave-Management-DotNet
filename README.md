# Employee Leave Management System

A role-based Employee Leave Management web application built with ASP.NET Core MVC .NET 8 and SQL Server.

## Screenshots

### Home Page

![Home Page](project_screenshots/Home_Page.jpg)

### Login Page

![Login Page](project_screenshots/Login_Page.jpg)

### Admin Dashboard

![Admin Dashboard](project_screenshots/Admin_Dashboard.jpg)

### Admin — Manage Departments

![Manage Departments](project_screenshots/Admin_Manage_Departments.gif)

### Admin — Manage Leave Types

![Manage Leave Types](project_screenshots/Admin_Manage_LeaveTypes.gif)

### Admin — Manage Users

![Manage Users](project_screenshots/Admin_Manage_Users.gif)

### Admin — View All Leaves

![View All Leaves](project_screenshots/Admin_View_All_Leaves.jpg)

### Employee Dashboard

![Employee Dashboard](project_screenshots/Employee_Dashboard.jpg)

### Employee — Apply Leave

![Apply Leave](project_screenshots/Employee_Apply_Leave.gif)

### Manager Dashboard

![Manager Dashboard](project_screenshots/Manager_Dashboard.jpg)

### Manager — Approve/Reject Leave

![Approve Reject Leave](project_screenshots/Manager_ApproveOrReject_Leave.gif)

---

## Features

### Admin

- Manage Departments (CRUD)
- Manage Leave Types (CRUD)
- Manage Users — Create, Edit, Delete, Assign Roles
- View All Leave Records

### Manager

- View Team Leave Requests
- Approve or Reject Leave Requests with Comments

### Employee

- Apply for Leave with Balance Check
- View Leave History and Status
- Cancel Pending Leave Requests
- View Leave Balance per Leave Type

---

## Tech Stack

| Technology     | Details                      |
| -------------- | ---------------------------- |
| Framework      | ASP.NET Core MVC .NET 8      |
| Language       | C#                           |
| Database       | SQL Server (LocalDB)         |
| ORM            | Entity Framework Core 8      |
| Authentication | ASP.NET Core Identity        |
| UI             | Bootstrap 5, Bootstrap Icons |
| IDE            | Visual Studio 2022           |

---

## Architecture

- **MVC Pattern** — Models, Views, Controllers
- **Areas** — Separate areas for Admin, Manager, Employee
- **Role-Based Access Control** — Admin, Manager, Employee roles
- **Entity Framework Core** — Code First approach

---

## Database Models

- `ApplicationUser` — Extended Identity User
- `Department` — Company departments
- `LeaveType` — Types of leave with days allowed
- `LeaveRequest` — Leave applications
- `LeaveBalance` — Leave balance per employee per leave type

---

## How To Run

### Prerequisites

- Visual Studio 2022
- .NET 8 SDK
- SQL Server LocalDB

### Steps

1. Clone the repository:

```bash
git clone https://github.com/Prathmesh597/Employee-Leave-Management-DotNet.git
```

2. Navigate to project folder:

```bash
cd Employee-Leave-Management-DotNet/LeaveManagementSystem
```

3. Copy `appsettings.example.json` and rename to `appsettings.json`:

```bash
cp appsettings.example.json appsettings.json
```

4. Update connection string in `appsettings.json` with your SQL Server details.

5. Run database migrations:

```bash
dotnet ef database update
```

6. Run the project:

```bash
dotnet run
```

---

## Default Login Credentials

| Role  | Email           | Password  |
| ----- | --------------- | --------- |
| Admin | admin@gmail.com | Admin@123 |

> Admin can create Manager and Employee accounts from the dashboard.

---

## Project Structure

| Folder               | Purpose                            |
| -------------------- | ---------------------------------- |
| `Areas/Admin/`       | Admin controllers and views        |
| `Areas/Manager/`     | Manager controllers and views      |
| `Areas/Employee/`    | Employee controllers and views     |
| `Controllers/`       | Shared controllers (Home, Account) |
| `Data/`              | DbContext and Seeder               |
| `Models/`            | Database models                    |
| `Models/enums/`      | Enum definitions                   |
| `Models/ViewModels/` | View specific models               |
| `Views/`             | Shared views and layout            |
| `wwwroot/`           | Static files (CSS, JS, Images)     |

---

## Developer

**Prathmesh Powar**

- GitHub: [@Prathmesh597](https://github.com/Prathmesh597)
