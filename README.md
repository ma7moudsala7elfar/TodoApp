# TaskFlow - ASP.NET Core MVC To-Do List Application

TaskFlow is a responsive, modern To-Do List web application built using **ASP.NET Core MVC (.NET 8.0)**, **Entity Framework Core (Code-First)**, and **SQL Server**.

---

## Key Features
- **Clean MVC Architecture**: Divided logically into Models, Views, Controllers, Filters, and DbContext configuration.
- **Session-Based Authentication**: Secure login checking and logout mechanism using a custom Action Filter attribute (`SessionAuthorizeAttribute`).
- **Modern UI**: Styled with **Bootstrap 5**, **Bootstrap Icons**, **Google Fonts (Inter)**, glassmorphic elements, soft gradients, and hover transitions.
- **Task Management (CRUD)**: Create, Read, Update, Delete (with confirmation modal), and status toggling from the main dashboard.
- **Validation Support**: Combined client-side (jQuery Validation) and server-side model validation.
- **Overdue Indicator**: Highlights pending tasks that have passed their due dates.

---

## Prerequisites
Before running this application, ensure you have:
1. **.NET 8.0 SDK** or newer installed.
2. **SQL Server** (LocalDB, Express, or standard SQL Server) running.
3. **Entity Framework Core CLI tools** installed globally. You can install it using:
   ```bash
   dotnet tool install --global dotnet-ef
   ```

---

## Getting Started

### 1. Database Connection Configuration
Open the `appsettings.json` file in the root folder of the project. Locate the connection string placeholder:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=YOUR_SERVER_NAME;Database=TodoDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
}
```

Update `YOUR_SERVER_NAME` to point to your active SQL Server instance (for example, `(localdb)\\mssqllocaldb` for Visual Studio LocalDB, or `localhost` / `.` for a standard local SQL Server instance).

### 2. Apply Database Migrations
Run the following commands in your terminal from the `TodoApp/` project root directory:

1. **Create the initial database migration**:
   ```bash
   dotnet ef migrations add InitialCreate
   ```
2. **Apply the migration to create the database schema**:
   ```bash
   dotnet ef database update
   ```

This will automatically create a database named `TodoDb` and a single table named `Tasks` with the following schema:
- `Id` (int, Primary Key, Identity)
- `Title` (nvarchar(100), Required)
- `Description` (nvarchar(max), Optional)
- `DueDate` (DateTime, Required)
- `IsCompleted` (bool, default: false)
- `UserId` (int, default: 1)

### 3. Run the Application
Start the ASP.NET Core web server by running:
```bash
dotnet run
```

Or, run in watch mode to automatically reload on code edits:
```bash
dotnet watch
```

Once running, navigate to the local server URL (usually printed in the terminal, e.g., `http://localhost:5000` or `https://localhost:5001`).

---

## Authentication Credentials

The application is protected by a custom session filter. By default, it will redirect you to the login page (`/Account/Login`).

- **Default Username**: `admin`
- **Default Password**: `Password123!`

You can customize these credentials in `appsettings.json`:
```json
"AdminCredentials": {
  "Username": "admin",
  "Password": "Password123!"
}
```
