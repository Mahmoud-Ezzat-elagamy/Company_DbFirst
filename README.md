# Company Management System — ASP.NET Core Web API (Database First)

A secure RESTful **Company Management System** Web API built with **ASP.NET Core (.NET 8)**, **Entity Framework Core (Database First)**, **SQL Server**, and **JWT Authentication with Role-Based Authorization (`Admin` / `User`)**.

---

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- SQL Server / SQL Server LocalDB (`(localdb)\MSSQLLocalDB`)
- SQL Server Management Studio (SSMS)
- Visual Studio 2022 (with **Package Manager Console**)

---

## 1. Create the Database

1. Open **SQL Server Management Studio (SSMS)** and connect to your SQL Server instance (e.g., `(localdb)\MSSQLLocalDB`).
2. Open the [`CompanyDbF.sql`](./CompanyDbF.sql) file from the solution root.
3. Execute the script (**F5**). This will:
   - Create the `CompanyDbF` database.
   - Create the `Departments`, `Employees`, and `Users` tables with primary keys, foreign keys, unique constraints, and check constraints.
   - Insert sample departments, employees, and default test users.

---

## 2. Configure the Connection String

Open [`WebApplication1/appsettings.json`](./WebApplication1/appsettings.json) and verify the `CmpDbF` connection string matches your SQL Server instance:

```json
"ConnectionStrings": {
  "CmpDbF": "Server=(localdb)\\MSSQLLocalDB;Database=CompanyDbF;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

> If you are using a default local SQL Server instance instead of LocalDB, change `Server=(localdb)\\MSSQLLocalDB` to `Server=.`.

---

## 3. Scaffold the Database (Package Manager Console)

The models and `CompanyContext` are already scaffolded in `WebApplication1/Models`. If you modify the database schema and need to re-scaffold:

1. In Visual Studio, open **Tools → NuGet Package Manager → Package Manager Console**.
2. Set **Default project** to `WebApplication1`.
3. Run the following command:

```powershell
Scaffold-DbContext "Name=CmpDbF" Microsoft.EntityFrameworkCore.SqlServer -OutputDir Models -Context CompanyContext -Force
```

---

## 4. Run the Application

1. Open `WebApplication1.sln` in Visual Studio and press **F5** (or run `dotnet run` inside `WebApplication1/`).
2. Swagger UI will open automatically in Development mode.
3. On first startup, if the `Users` table is empty, the application automatically seeds a default `Admin` account.

---

## 5. Test Users & Obtaining a JWT

### Default Test Accounts

| Username | Password | Role | Permissions |
| :--- | :--- | :--- | :--- |
| `admin` | `Admin@123` | `Admin` | Full CRUD access to Employees and Departments |
| `user` | `User@123` | `User` | Read-only (`GET`) access to Employees and Departments |

### Steps to Obtain & Use a JWT

1. Send a `POST` request to `/api/auth/login` with JSON body:
   ```json
   {
     "username": "admin",
     "password": "Admin@123"
   }
   ```
2. Copy the `token` string from the `200 OK` response.
3. **In Swagger UI:** Click **Authorize**, paste **only the token** (do not type `Bearer `), and click **Authorize**.
4. **In Postman / HTTP clients:** Add the header `Authorization: Bearer <your-token>`.

---

## 6. API Functionalities

### Authentication (`/api/auth`)
- `POST /api/auth/register` — Register a new user (`Admin` or `User`) with hashed password (`PasswordHasher<User>`).
- `POST /api/auth/login` — Verify credentials and return a signed JWT containing `Id`, `Username`, and `Role` claims.

### Employees (`/api/employees`) — Requires `[Authorize]`
- `GET /api/employees` — List all employees with their department info (`Admin`, `User`).
- `GET /api/employees/{id}` — Get a single employee by ID (`Admin`, `User`).
- `GET /api/employees/department/{departmentId}` — List employees belonging to a specific department (`Admin`, `User`).
- `POST /api/employees` — Create a new employee (`Admin` only).
- `PUT /api/employees/{id}` — Update an existing employee (`Admin` only).
- `DELETE /api/employees/{id}` — Delete an employee (`Admin` only).

### Departments (`/api/departments`) — Requires `[Authorize]`
- `GET /api/departments` — List all departments (`Admin`, `User`).
- `GET /api/departments/{id}` — Get a single department by ID (`Admin`, `User`).
- `POST /api/departments` — Create a new department (`Admin` only).
- `PUT /api/departments/{id}` — Update an existing department (`Admin` only).
- `DELETE /api/departments/{id}` — Delete a department (`Admin` only; prevents deletion if employees are assigned).
