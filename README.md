# Task Management System

A **Task Management System** built with **ASP.NET Core MVC** using **Entity Framework Core** and **Microsoft SQL Server**.

---

## 1. Project Overview

This application provides a complete CRUD (Create, Read, Update, Delete) system for managing tasks with search and filtering capabilities. It follows the **MVC architectural pattern** with server-side Razor page rendering.

**Key Features:**
- Create, Read, Update, and Delete tasks
- Search by Title
- Filter by Status, Due Date Range, and Created By
- Audit trail (CreatedBy, UpdatedBy with timestamps)
- Bootstrap 5 responsive UI with status badges

---

## 2. Database Design

### DB-First Approach

The **DB-First** approach was chosen because:
1. **Database is the source of truth** — the schema is designed and managed independently
2. **DBA-friendly** — database changes are controlled via SQL scripts
3. **Production alignment** — mirrors real-world enterprise workflows where DBAs manage schemas

### ER Diagram

```
┌──────────────────────────────────────────┐
│                  Tasks                    │
├──────────────────────────────────────────┤
│ PK  TaskId            INT (IDENTITY)     │
│     TaskTitle          NVARCHAR(255)  NN  │
│     TaskDescription    NVARCHAR(MAX)      │
│     TaskDueDate        DATE               │
│     TaskStatus         NVARCHAR(50)       │
│     TaskRemarks        NVARCHAR(MAX)      │
│     CreatedOn          DATETIME       DF  │
│     UpdatedOn          DATETIME           │
│     CreatedBy          NVARCHAR(100)      │
│     UpdatedBy          NVARCHAR(100)      │
└──────────────────────────────────────────┘
  NN = NOT NULL, DF = DEFAULT GETDATE()
```

### Data Dictionary

| Column           | Type          | Nullable | Description                       |
|------------------|---------------|----------|-----------------------------------|
| TaskId           | INT (PK)      | No       | Auto-incremented primary key      |
| TaskTitle        | NVARCHAR(255) | No       | Title of the task                 |
| TaskDescription  | NVARCHAR(MAX) | Yes      | Detailed description              |
| TaskDueDate      | DATE          | Yes      | When the task is due              |
| TaskStatus       | NVARCHAR(50)  | Yes      | Pending / In Progress / Completed |
| TaskRemarks      | NVARCHAR(MAX) | Yes      | Additional remarks                |
| CreatedOn        | DATETIME      | No       | Record creation timestamp         |
| UpdatedOn        | DATETIME      | Yes      | Last modification timestamp       |
| CreatedBy        | NVARCHAR(100) | Yes      | Name of the creator               |
| UpdatedBy        | NVARCHAR(100) | Yes      | Name of the last editor           |

### Indexes

| Index Name             | Column(s)  | Purpose                  |
|------------------------|------------|--------------------------|
| PK_Tasks (Clustered)   | TaskId     | Primary key lookups      |
| IX_Tasks_TaskStatus    | TaskStatus | Filter by status         |
| IX_Tasks_TaskDueDate   | TaskDueDate| Filter by due date range |
| IX_Tasks_CreatedBy     | CreatedBy  | Filter by creator        |
| IX_Tasks_TaskTitle     | TaskTitle  | Search by title          |

---

## 3. Application Structure

### Standard MVC (Server-Side Rendering)

This application uses **ASP.NET Core MVC** with **Razor Views** for server-side page rendering (Multi-Page Application).

```
TaskManagementSystem/
├── Controllers/
│   ├── HomeController.cs             # Home & Privacy pages
│   └── TasksController.cs           # Full CRUD + Search actions
├── Models/
│   ├── Tasks.cs                      # Entity (maps to Tasks table)
│   ├── TaskManagementDBContext.cs    # EF Core DbContext
│   └── TaskSearchViewModel.cs       # Search/Filter ViewModel
├── DTOs/
│   ├── TaskDto.cs                    # Data Transfer Object
│   └── TaskSearchDto.cs             # Search parameters DTO
├── Validators/
│   └── TaskDtoValidator.cs           # FluentValidation rules for TaskDto
├── Views/
│   ├── Home/
│   │   ├── Index.cshtml              # Home page
│   │   └── Privacy.cshtml            # Privacy page
│   ├── Tasks/
│   │   ├── Index.cshtml              # Task listing + search panel
│   │   ├── Create.cshtml             # Create form
│   │   ├── Edit.cshtml               # Edit form
│   │   ├── Details.cshtml            # Read-only detail view
│   │   └── Delete.cshtml             # Delete confirmation
│   └── Shared/
│       └── _Layout.cshtml            # Master layout with navbar
├── SQL/
│   └── DatabaseScript.sql            # CREATE DATABASE + TABLE + Indexes
├── appsettings.json                  # Connection string config
├── Program.cs                        # App startup & DI registration
└── README.md                         # This file
```

---

## 4. Frontend Structure

| Choice          | Reason                                             |
|-----------------|----------------------------------------------------|
| Razor Views     | Server-side rendering, tight MVC integration       |
| Bootstrap 5     | Responsive, well documented, fast to implement     |
| Bootstrap Icons | Consistent icon set, CDN-based, no extra packages  |
| Multi-Page App  | Simpler than SPA for CRUD apps, SEO-friendly       |

---

## 5. Build & Run Instructions

### Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0) or later
- [SQL Server](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) (Express or Developer edition)
- SQL Server Management Studio (SSMS)

### Step 1: Create the Database

Open SSMS and execute the SQL script:

```
SQL/DatabaseScript.sql
```

This creates the `TaskManagementDB` database, the `Tasks` table, and all indexes.

### Step 2: Update Connection String

Edit `appsettings.json` and update the Server name to match your SQL Server instance:

```json
"ConnectionStrings": {
  "TaskManagementDB": "Server=YOUR_SERVER_NAME;Database=TaskManagementDB;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

### Step 3: Build & Run

```bash
cd TaskManagementSystem
dotnet build
dotnet run
```

Open your browser and navigate to the URL shown in the console (e.g., `http://localhost:5000`).

---

## 6. Technologies Used

| Area       | Technology                    |
|------------|-------------------------------|
| Language   | C# (.NET 9)                   |
| Framework  | ASP.NET Core MVC              |
| ORM        | Entity Framework Core         |
| Database   | Microsoft SQL Server Express  |
| Frontend   | Razor Views + Bootstrap 5     |
| Icons      | Bootstrap Icons               |
| Validation | FluentValidation              |

---

## 7. Validation Rules (FluentValidation)

The system uses **FluentValidation** for robust, decoupled data validation of the `TaskDto`.

**Applied Rules:**
- **Task Title**: Required, maximum 100 characters.
- **Task Description**: Required, maximum 300 characters.
- **Task Status**: Required, must be one of: *Pending*, *In Progress*, or *Completed*.
- **Task Due Date**: If provided, it cannot be in the past.

- 
Validation is performed on the server side and errors are displayed directly in the **Create** and **Edit** forms using ASP.NET Core's built-in validation tag helpers.

---

## 8. Assumptions & Limitations

- Single-user environment
- No authentication or role-based access
- Hard delete is used instead of soft delete

These were intentionally excluded to keep the focus on MVC, DB design, and CRUD operations.