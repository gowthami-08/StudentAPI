# Student Management System (`MyFirstApi` + `MyFirstApi.Web`)

![.NET 8](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet&logoColor=white)
![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-Web%20API-512BD4)
![Blazor Server](https://img.shields.io/badge/Blazor-Interactive%20Server-512BD4)
![EF Core](https://img.shields.io/badge/EF%20Core-8.0.34-blue)
![SQL Server](https://img.shields.io/badge/SQL%20Server-Database-CC2927?logo=microsoftsqlserver&logoColor=white)
![Swagger](https://img.shields.io/badge/OpenAPI-Swagger-85EA2D?logo=swagger&logoColor=black)

A full-stack **.NET 8** portfolio solution featuring a layered **ASP.NET Core Web API** (`MyFirstApi`) and a companion **Blazor Interactive Server Web Portal** (`MyFirstApi.Web`) for managing student records, course grades, credit-weighted GPA calculation, and role-based user access.

---

## Table of Contents

- [Tech Stack](#tech-stack)
- [Architecture](#architecture)
- [Features](#features)
- [API Endpoints](#api-endpoints)
- [Sample Request & Response Payloads](#sample-request--response-payloads)
- [Authentication & Role-Based Authorization](#authentication--role-based-authorization)
- [Pagination, Search & Sorting](#pagination-search--sorting)
- [API Versioning & Swagger](#api-versioning--swagger)
- [Configuration & Secrets Management](#configuration--secrets-management)
- [Database Setup & Migrations](#database-setup--migrations)
- [Running Locally](#running-locally)
- [Known Notes & Roadmap](#known-notes--roadmap)

---

## Tech Stack

| Layer | Technology / Package | Version |
| :--- | :--- | :--- |
| **Backend API** | ASP.NET Core Web API (`MyFirstApi`) | `net8.0` |
| **Frontend UI** | Blazor Web App — Interactive Server (`MyFirstApi.Web`), Bootstrap 5 | `net8.0` |
| **ORM & Database** | `Microsoft.EntityFrameworkCore`, `SqlServer`, `Tools` | `8.0.34` |
| **Auth & Security** | `Microsoft.AspNetCore.Authentication.JwtBearer`, `IPasswordHasher<AppUser>`, `ProtectedSessionStorage` | `8.0.34` |
| **API Versioning** | `Asp.Versioning.Mvc` / `Asp.Versioning.Mvc.ApiExplorer` | `8.1.1` / `8.1.0` |
| **API Docs** | `Swashbuckle.AspNetCore` (OpenAPI v1 & v2 + XML comments) | `6.6.2` |
| **Configuration** | Strongly-typed `IOptions<SchoolSettings>` with DataAnnotations validation | Built-in |

---

## Architecture

The solution uses a **Controller -> Service -> Repository -> DbContext** layered architecture for the Web API, paired with a Blazor Server frontend that communicates over HTTP using a typed `HttpClient`.

```mermaid
flowchart LR
    UI["MyFirstApi.Web (Blazor Server UI)"] -->|Bearer JWT / HTTP| MW["RequestTimeMiddleware"]
    Client["Swagger UI / API Client"] -->|Bearer JWT / HTTP| MW
    MW --> Ctrl["Controllers (Auth, Students, V1/V2, Users, Info, Test)"]
    Ctrl --> Svc["Services (Auth, Student, User)"]
    Svc --> Repo["Repositories (Student, User)"]
    Repo --> DB[("SQL Server (AppDbContext / EF Core)")]
```

### Project Structure

```text
MyFirstApi/
├── MyFirstApi.slnx                  # Solution file referencing both projects
├── run.ps1                          # One-command build & launch script for API + Web
├── .gitignore
├── README.md
│
├── MyFirstApi/                      # ASP.NET Core 8 Web API (Backend)
│   ├── Constants/
│   │   └── UserRoles.cs             # Role constants (Admin, Teacher, Student, User)
│   ├── Controllers/
│   │   ├── AuthController.cs        # Register & Login endpoints
│   │   ├── InfoController.cs        # Configuration reading demo (IConfiguration / IOptions)
│   │   ├── StudentController.cs     # Students CRUD, email lookup, grades & GPA
│   │   ├── StudentsV1Controllers.cs # Version 1.0 endpoint (/api/v1/students)
│   │   ├── StudentsV2Controllers.cs # Version 2.0 endpoint (/api/v2/students)
│   │   ├── TestController.cs        # Health check endpoint (/api/test/hello)
│   │   └── UserController.cs        # Admin-only role assignment (/api/users/{id}/role)
│   ├── Data/
│   │   └── AppDbContext.cs          # EF Core DbContext & unique index on Users.Email
│   ├── DTOs/                        # Request/response DTOs & DataAnnotations validation
│   ├── Interfaces/                  # IAuthService, IUserRepository, IUserService
│   ├── Middleware/
│   │   ├── RequestTimeMiddleware.cs     # Active request timing & status logger
│   │   └── GlobalExceptionMiddleware.cs # Included (currently commented out)
│   ├── Migrations/                  # EF Core migrations & AppDbContextModelSnapshot
│   ├── Models/                      # Student, CourseGrade, AppUser
│   ├── Properties/
│   │   └── launchSettings.json      # Local HTTP/HTTPS launch profiles
│   ├── Repositories/                # IStudentRepository, StudentRepository, UserRepository
│   ├── Services/                    # AuthService, IStudentService, StudentService, UserService
│   ├── Settings/
│   │   └── SchoolSettings.cs        # Strongly-typed configuration options model
│   ├── appsettings.json             # Base configuration (safe placeholders only)
│   ├── appsettings.Development.json # Development overrides
│   ├── MyFirstApi.csproj
│   └── Program.cs                   # DI, JWT auth, versioning, Swagger, HTTP pipeline
│
└── MyFirstApi.Web/                  # Blazor Web App — Interactive Server (Frontend)
    ├── Components/
    │   ├── Layout/                  # MainLayout, NavMenu
    │   ├── Pages/                   # Home, Students, StudentDetail, Login, Register, RoleManagement, Error
    │   └── Shared/                  # AlertBanner, ConfirmDialog, RoleBadge, StatCard, StudentFormModal
    ├── Models/
    │   └── ApiModels.cs             # Frontend request/response DTOs
    ├── Services/
    │   ├── AuthSessionService.cs    # ProtectedSessionStorage JWT session manager
    │   └── StudentApiClient.cs      # Typed HttpClient wrapper for MyFirstApi
    ├── Properties/
    │   └── launchSettings.json
    ├── wwwroot/                     # Custom CSS & Bootstrap 5
    ├── appsettings.json             # ApiSettings:BaseUrl (default http://localhost:5252)
    ├── MyFirstApi.Web.csproj
    └── Program.cs
```

---

## Features

- **Student Management (CRUD):** Create, list, fetch by ID, fetch by email, update, and delete students with duplicate email checks and configurable capacity limits (`SchoolSettings:MaxStudents`).
- **Course Grades & GPA Calculation:** Add subject grades (`Subject`, `Credits`, `GradePoint` on a `0.0–4.0` scale) and compute credit-weighted GPA rounded to 2 decimal places (`GET /api/students/{id}/gpa`).
- **JWT Authentication:** Registration and login backed by ASP.NET Core Identity `IPasswordHasher<AppUser>` and HMAC-SHA256 JWT tokens with configurable issuer, audience, signing key, and expiry.
- **Role-Based Authorization:** Role-restricted access using `Admin`, `Teacher`, `Student`, and `User` constants, plus an Admin-only endpoint to change user roles.
- **API Versioning:** URL-segment versioning (`/api/v1/students` and `/api/v2/students`) with `AssumeDefaultVersionWhenUnspecified = true` (default `1.0`) and `ReportApiVersions = true`.
- **Swagger / OpenAPI:** Separate `v1` and `v2` OpenAPI documents, XML doc comments, and JWT Bearer authorization support directly in Swagger UI. Root `/` redirects to `/swagger`.
- **Pagination, Searching & Sorting:** Database-level implementation in `StudentRepository.GetPagedAsync` + `PageResponseDto<T>`, and active client-side filtering/sorting/paging in the Blazor Student Directory. See [Pagination, Search & Sorting](#pagination-search--sorting).
- **Custom Middleware:** `RequestTimeMiddleware` logs method, path, response status code, and elapsed execution time in milliseconds. `GlobalExceptionMiddleware` is provided in `Middleware/` (currently commented out).
- **Options Validation:** `SchoolSettings` is bound with `ValidateDataAnnotations().ValidateOnStart()` so invalid configuration fails fast on startup.
- **Companion Blazor Portal:** Responsive web UI for login/registration, dashboard metrics, student directory (with `Standard` / `API v2` toggle), grade/GPA management, and Admin role updates.

---

## API Endpoints

### Authentication (`api/auth` — Public)

| Method | Route | Auth | Description | Status Codes |
| :--- | :--- | :--- | :--- | :--- |
| `POST` | `/api/auth/register` | Public | Register a new user (assigns `User` role) | `200`, `400`, `409` |
| `POST` | `/api/auth/login` | Public | Authenticate user and return JWT token | `200`, `400`, `401` |

### Students (`api/students` — Requires JWT)

| Method | Route | Allowed Roles | Description | Status Codes |
| :--- | :--- | :--- | :--- | :--- |
| `GET` | `/api/students` | `Admin`, `User` | Retrieve all students | `200`, `401`, `403` |
| `GET` | `/api/students/{id}` | Any authenticated | Retrieve a student by ID (`id > 0`) | `200`, `400`, `401`, `404` |
| `GET` | `/api/students/by-email?email=...` | Any authenticated | Retrieve a student by email address | `200`, `400`, `401`, `404` |
| `POST` | `/api/students` | `Admin` | Create a new student (checks `MaxStudents` & unique email) | `201`, `400`, `401`, `403`, `409` |
| `PUT` | `/api/students/{id}` | `Admin` | Update an existing student | `204`, `400`, `401`, `403`, `404`, `409` |
| `DELETE` | `/api/students/{id}` | `Admin` | Delete a student (cascades to grades) | `204`, `400`, `401`, `403`, `404` |
| `POST` | `/api/students/{id}/grades` | Any authenticated | Add a course grade to a student | `201`, `400`, `401`, `404` |
| `GET` | `/api/students/{id}/gpa` | Any authenticated | Calculate credit-weighted GPA for a student | `200`, `401`, `404` |

### Versioned Student Endpoints (Requires JWT)

| Method | Route | API Version | Allowed Roles | Description |
| :--- | :--- | :--- | :--- | :--- |
| `GET` | `/api/v1/students` | `1.0` | `Admin`, `User` | Version 1 student listing |
| `GET` | `/api/v2/students` | `2.0` | `Admin`, `User` | Version 2 student listing (`StudentV2ResponseDto`) |

### User Management (`api/users` — `Admin` Only)

| Method | Route | Allowed Roles | Description | Status Codes |
| :--- | :--- | :--- | :--- | :--- |
| `PUT` | `/api/users/{id}/role` | `Admin` | Assign a role (`Admin`, `Teacher`, `Student`, `User`) | `200`, `400`, `401`, `403`, `404` |

### Diagnostics & Configuration Demo (Public)

| Method | Route | Description |
| :--- | :--- | :--- |
| `GET` | `/api/info` | Returns active environment and `SchoolSettings` read via `IConfiguration` and `IOptions<SchoolSettings>` |
| `GET` | `/api/test/hello` | Simple health/connectivity check (`"Hello from TestController"`) |

---

## Sample Request & Response Payloads

### Register (`POST /api/auth/register`)

```json
{
  "fullName": "Jane Doe",
  "email": "jane.doe@example.com",
  "password": "Password@123"
}
```

### Login (`POST /api/auth/login`)

Request:
```json
{
  "email": "jane.doe@example.com",
  "password": "Password@123"
}
```

Response (`200 OK`):
```json
{
  "message": "Login successful",
  "userName": "Jane Doe",
  "email": "jane.doe@example.com",
  "role": "User",
  "token": "<jwt-token>",
  "expiresAt": "2026-12-19T16:30:00Z"
}
```

### Create Student (`POST /api/students` — `Admin` only)

```json
{
  "name": "Anita Rao",
  "email": "anita.rao@example.com",
  "age": 20,
  "course": "Computer Science",
  "phone": "555-0101",
  "gradePoints": [3.7]
}
```

> Note: Both `CreateStudentDto` and `UpdateStudentDto` require at least one value in `gradePoints` (`gradepoints` on update).

### Add Course Grade (`POST /api/students/{id}/grades`)

```json
{
  "subject": "Data Structures",
  "credits": 4,
  "gradePoint": 3.8
}
```

### Calculate GPA (`GET /api/students/{id}/gpa`)

```json
{
  "studentId": 1,
  "name": "Anita Rao",
  "gradeCount": 2,
  "totalCredits": 7,
  "gpa": 3.74
}
```

### Change User Role (`PUT /api/users/{id}/role` — `Admin` only)

```json
{
  "role": "Admin"
}
```

---

## Authentication & Role-Based Authorization

1. **Register** via `POST /api/auth/register`. Passwords must be at least 8 characters with an uppercase letter, lowercase letter, digit, and special character (`@$!%*?&`). Public registrations are assigned the **`User`** role.
2. **Login** via `POST /api/auth/login` to receive a signed JWT (`HS256`) valid for `Jwt:ExpiryMinutes` (default `30` minutes) with `NameIdentifier`, `Name`, `Email`, `Role`, and `app` claims.
3. **Send Authenticated Requests** with the HTTP header:
   ```http
   Authorization: Bearer <your-jwt-token>
   ```
   In Swagger UI, click **Authorize** and paste your JWT token.
4. **Role Permissions Matrix:**

| Action | `Admin` | `User` | `Teacher` / `Student` |
| :--- | :---: | :---: | :---: |
| List students (`GET /api/students`, `v1`, `v2`) | Yes | Yes | No (`403`) |
| Get student by ID / email | Yes | Yes | Yes |
| Add grade & view GPA | Yes | Yes | Yes |
| Create / Update / Delete student | Yes | No (`403`) | No (`403`) |
| Change user role (`PUT /api/users/{id}/role`) | Yes | No (`403`) | No (`403`) |

> **Bootstrapping the first Admin account:** There is no seeded Admin user in the database migrations. After registering your first user via `/api/auth/register`, promote that account directly in SQL Server:
> ```sql
> UPDATE Users SET Role = 'Admin' WHERE Email = 'your-email@example.com';
> ```
> Then log in again to obtain a fresh JWT with the `Admin` claim.

---

## Pagination, Search & Sorting

- **Backend (Repository + DTO ready):** `StudentRepository.GetPagedAsync(pageNumber, pageSize, search, sortBy, sortOrder)` implements SQL-level filtering across `Name`, `Email`, and `Course`, sorting by `name`, `age`, `email`, `course`, or `id` (`asc`/`desc`), and `Skip`/`Take` pagination returning `(List<Student> Students, int TotalCount)`. `PageResponseDto<T>` defines the paged contract (`Items`, `pageNumber`, `PageSize`, `TotalCount`, `TotalPages`).
  - *Current status:* `GET /api/students` currently executes the unpaged list overload. The paged controller and service overloads are preserved commented out in `MyFirstApi/Controllers/StudentController.cs`, `MyFirstApi/Services/IStudentService.cs`, and `MyFirstApi/Services/StudentService.cs`.
- **Frontend (`MyFirstApi.Web`):** The Blazor Student Directory (`Components/Pages/Students.razor`) provides active search, exact email lookup, column sorting (`id`, `name`, `email`, `age`, `course`), and pagination (`5` / `10` / `20` items per page) over the fetched student list.

---

## API Versioning & Swagger

- **Versioning Strategy:** URL-segment versioning configured via `Asp.Versioning.Mvc` (`UrlSegmentApiVersionReader`).
  - Default version: `1.0` (`AssumeDefaultVersionWhenUnspecified = true`).
  - Supported versions reported in `api-supported-versions` response headers (`ReportApiVersions = true`).
  - Routes: `/api/v1/students` and `/api/v2/students`.
- **Swagger / OpenAPI:**
  - Enabled in `Program.cs` with separate definitions for `v1` (`/swagger/v1/swagger.json`) and `v2` (`/swagger/v2/swagger.json`).
  - Loads XML documentation comments generated via `<GenerateDocumentationFile>true</GenerateDocumentationFile>`.
  - Includes a `Bearer` JWT security definition so protected endpoints can be tested interactively.
  - Navigating to the API root `/` redirects to `/swagger`.

---

## Configuration & Secrets Management

`MyFirstApi/appsettings.json` contains **no real secrets** or passwords:
- `Jwt:Key` uses the placeholder `REPLACE-WITH-A-LONG-RANDOM-SECRET-KEY-AT-LEAST-32-BYTES`.
- `ConnectionStrings:DefaultConnection` uses local SQL Server with Windows Integrated Authentication (`Trusted_Connection=True`).
- `SchoolSettings:SupportEmail` uses the fictional address `support@greenvalley.edu`.

Never commit real JWT signing keys or SQL passwords to source control. Use one of the options below for local runs or deployment:

### Option 1: .NET User Secrets (Recommended for Local Development)

`MyFirstApi/MyFirstApi.csproj` already defines a `UserSecretsId`. Run from the `MyFirstApi/` directory:

```bash
cd MyFirstApi
dotnet user-secrets set "Jwt:Key" "your-cryptographically-random-secret-key-at-least-32-bytes"
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Database=StudentEFCoreDB;Trusted_Connection=True;TrustServerCertificate=True;"
```

### Option 2: Environment Variables

PowerShell:
```powershell
$env:Jwt__Key = "your-cryptographically-random-secret-key-at-least-32-bytes"
$env:ConnectionStrings__DefaultConnection = "Server=localhost;Database=StudentEFCoreDB;Trusted_Connection=True;TrustServerCertificate=True;"
```

Bash / Linux / macOS:
```bash
export Jwt__Key="your-cryptographically-random-secret-key-at-least-32-bytes"
export ConnectionStrings__DefaultConnection="Server=localhost;Database=StudentEFCoreDB;User Id=<user>;Password=<password>;TrustServerCertificate=True;"
```

> **Note:** `Jwt:Key` must be at least 32 UTF-8 bytes (256 bits) for `HS256` token signing.

---

## Database Setup & Migrations

`AppDbContext` manages three SQL Server tables:

| Table | Purpose | Notes |
| :--- | :--- | :--- |
| `Students` | Core student records | Primary key `Id` (Identity) |
| `Coursegrades` | Course grades per student | FK `StudentId` -> `Students.Id` (`ON DELETE CASCADE`) |
| `Users` | Application user accounts & roles | Unique index on `Email` (`IX_Users_Email`) |

Included EF Core migrations in `MyFirstApi/Migrations/`:
- `20261111145423_InitialCreate` — creates `Students` and `Coursegrades`
- `20261123102959_AddAppUsers` — creates `Users` and unique email index

Apply migrations to your local SQL Server instance:

```bash
dotnet tool install --global dotnet-ef   # if not already installed
dotnet ef database update --project MyFirstApi
```

> **Heads-up for fresh databases:** In the current `AddAppUsers` migration snapshot, the boolean column is named `IsAsctive`, whereas `AppUser.cs` defines the property as `IsActive`. If you encounter `Invalid column name 'IsActive'` on a newly created database, generate a migration that renames the column or update your local database schema accordingly.

---

## Running Locally

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) (solution also builds with newer SDKs targeting `net8.0`)
- Microsoft SQL Server (LocalDB, Express, or full instance)

### Steps

1. **Clone the repository:**
   ```bash
   git clone <your-repo-url>
   cd MyFirstApi
   ```

2. **Configure secrets** (`Jwt:Key` and optionally `ConnectionStrings:DefaultConnection`) — see [Configuration & Secrets Management](#configuration--secrets-management).

3. **Apply EF Core migrations:**
   ```bash
   dotnet ef database update --project MyFirstApi
   ```

4. **Build and launch both projects:**

   **Option A — Quick Start (PowerShell):**
   ```powershell
   .\run.ps1
   ```
   Builds the solution, starts the API (`http://localhost:5252`) and Blazor Portal (`http://localhost:5086`), and opens the portal in your browser.

   **Option B — Two Separate Terminals:**
   ```bash
   dotnet restore
   dotnet build
   ```
   Terminal 1 (Web API):
   ```bash
   dotnet run --project MyFirstApi
   ```
   Terminal 2 (Blazor Web Portal):
   ```bash
   dotnet run --project MyFirstApi.Web
   ```

5. **Open in your browser:**
   - **Blazor Student Portal:** `http://localhost:5086` (HTTPS profile: `https://localhost:7252`)
   - **Swagger UI (API):** `http://localhost:5252/swagger` (HTTPS profile: `https://localhost:7268/swagger`)

---

## Known Notes & Roadmap

Items identified during code audit as good future enhancements (left untouched to preserve existing behavior):

- **Column name alignment:** Add an EF Core migration to rename `Users.IsAsctive` -> `IsActive` (and align `Students.Phone` nullability between `Student.cs` and `InitialCreate`).
- **Enable server-side pagination:** Switch `StudentsController.GetAll` to the existing paged overload backed by `StudentRepository.GetPagedAsync`.
- **Enable global exception handling:** Uncomment and register `GlobalExceptionMiddleware` ahead of routing in `Program.cs`.
- **Password rehash fix:** In `AuthService.LoginAsync`, call `_userRepository.UpdateAsync(user)` instead of `AddAsync(user)` on `SuccessRehashNeeded`.
- **V1 response projection:** Project results in `StudentsV1Controllers.GetAll` to `StudentV1ResponseDto` so `v1` and `v2` return distinct contracts.
- **Package alignment:** Align `Asp.Versioning.Mvc` (`8.1.1`) and `Asp.Versioning.Mvc.ApiExplorer` (`8.1.0`).
- **DTO & cleanup:** Review whether `CreateStudentDto`/`UpdateStudentDto` should persist `GradePoints`, remove commented-out legacy code blocks, update `MyFirstApi.http` with real endpoints, and add automated unit/integration tests.
