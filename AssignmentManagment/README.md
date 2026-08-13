# Assignment Management System — API

ASP.NET Core Web API (`.NET 8`) for managing assignments, student submissions,
grading, and academic metadata — the backend for **"The Register"** front end.

- Teachers set assignments (with file upload) for a class / section / academic year.
- Students submit files; teachers review and assign status + marks.
- JWT-based authentication (HttpOnly cookie) with role-based authorization
  (`Admin`, `Teacher`, `Student`).
- Seed data + auto-migration so a fresh database works out of the box.

---

## 1. Tech Stack

- ASP.NET Core Web API (.NET 8)
- C# 12
- Entity Framework Core 8 + Npgsql (PostgreSQL)
- AutoMapper 16
- JWT Bearer authentication (cookie transport)
- Swagger / OpenAPI
- Layered architecture: `Controller → Service → Repository → DbContext`
- xUnit + Moq + EF InMemory for tests (`AssignmentManagment.Tests`)

---

## 2. Authentication & Roles

Auth is JWT-based. The token is written to an HttpOnly cookie named `jwt` on
`login`/`register` and read from the same cookie by the JwtBearer handler.
All endpoints require a valid session unless marked `[AllowAnonymous]`.

| Role | Capabilities |
|---|---|
| `Admin` | Everything: users, user types, academic data, assignments, submissions |
| `Teacher` | Read/create/update/delete their own assignments; list users; grade submissions |
| `Student` | View assignments, submit files, view their own submissions |

`POST /api/User/register` and `POST /api/User/login` are public
(`[AllowAnonymous]`). `GET /api/UserType` is public so the sign-up flow can
load role options. Everything else requires a logged-in user.

### Demo credentials (seeded automatically)

| Role | Email | Password |
|---|---|---|
| Admin | `admin@onnorokom.school` | `Admin@12345` |
| Teacher | `teacher@onnorokom.school` | `Teacher@12345` |
| Student | `student@onnorokom.school` | `Student@12345` |

Passwords are stored as ASP.NET Identity v3 hashes (`PasswordHasher<User>`).

---

## 3. Business Rules

1. **One submission per student per assignment.** Re-submitting for the same
   assignment throws `InvalidOperationException` ("Student has already
   submitted for this assignment.").
2. **Submission time is server-side.** `SubmissionTime = DateTime.UtcNow` is
   set on the server, never accepted from the client.
3. **Files are stored on disk** under `wwwroot/uploads/{assignments,submissions}`
   and the relative path is persisted in the database.
4. **Confirmed submissions are locked from editing in the UI.** The front end
   shows a locked notice instead of the edit form when a submission's status
   is `Confirmed`. The API itself allows status changes (so teachers can
   always adjust a status), while a re-uploaded file updates the submission
   timestamp.
5. **Duplicate user emails are rejected** (`409 Conflict`) on register/create.
6. **Assignments can only be created/updated/deleted by `Teacher`/`Admin`.**
7. **Users are hashed on write; passwords are never stored in plain text.**

---

## 4. API Endpoints (role gate)

Base route: `api/{Controller}`. Roles shown are the minimum allowed.

### Auth

| Method | Route | Access | Notes |
|---|---|---|---|
| POST | `/api/User/register` | Public | Creates user, hashes password, sets JWT cookie |
| POST | `/api/User/login` | Public | Validates credentials, sets JWT cookie |
| POST | `/api/User/logout` | Authenticated | Clears JWT cookie |

### Users

| Method | Route | Access |
|---|---|---|
| GET | `/api/User` | Admin, Teacher |
| GET | `/api/User/{id}` | Admin |
| POST | `/api/User` | Admin |
| PUT | `/api/User/{id}` | Admin |
| DELETE | `/api/User/{id}` | Admin |

### User types

| Method | Route | Access |
|---|---|---|
| GET | `/api/UserType` | Public |
| GET | `/api/UserType/{id}` | Public |
| POST | `/api/UserType` | Admin |
| PUT | `/api/UserType/{id}` | Admin |
| DELETE | `/api/UserType/{id}` | Admin |

### Assignments

| Method | Route | Access |
|---|---|---|
| GET | `/api/Assignment` | Student, Teacher, Admin |
| GET | `/api/Assignment/{id}` | Student, Teacher, Admin |
| POST | `/api/Assignment` | Teacher, Admin |
| PUT | `/api/Assignment` | Teacher, Admin |
| DELETE | `/api/Assignment/{id}` | Teacher, Admin |

### Submissions

| Method | Route | Access |
|---|---|---|
| GET | `/api/SubmissionAssignment` | Student, Teacher, Admin |
| GET | `/api/SubmissionAssignment/mine` | Student, Teacher, Admin — filtered to the calling student |
| GET | `/api/SubmissionAssignment/{id}` | Student, Teacher, Admin |
| POST | `/api/SubmissionAssignment` | Student, Teacher, Admin (multipart) |
| PUT | `/api/SubmissionAssignment` | Student, Teacher, Admin (multipart) |
| DELETE | `/api/SubmissionAssignment/{id}` | Student, Teacher, Admin |

### Lookup / academic data

`AcademicYear`, `Class`, `Section`, `Course`, `CourseType`, `Subject`,
`SubjectRecord`, `SectionRecord`, `AssignmentStatus`,
`StudentAcademicProfile`, `TeacherAcademicProfile` — standard CRUD under
`api/{Controller}`. All require an authenticated session; refer to Swagger for
the full contract.

---

## 5. Setup

### Prerequisites

- .NET 8 SDK
- PostgreSQL (running locally)
- (Optional) `dotnet-ef` tool: `dotnet tool install --global dotnet-ef`

### 1) Configure the environment

`.env` lives next to `Program.cs`, in the `AssignmentManagment/AssignmentManagment`
folder (this is where the app reads it from on startup). Create it from the
committed example:

```bash
cd AssignmentManagment/AssignmentManagment
cp .env.example .env
```

Edit `.env`:

```env
DB_CONNECTION_STRING="Host=localhost;Database=assignment_management;Username=postgres;Password=your_password;Port=5432"
JWT_SECRET="a_long_random_secret_at_least_32_chars"
JWT_EXP_MINUTES=60
```

> The real `.env` is git-ignored; only `.env.example` is committed.

### 2) Run (migrations + seed happen automatically)

```bash
cd AssignmentManagment
dotnet restore
dotnet run
```

On startup the app:
- applies any pending EF Core migrations (`Database.Migrate()`), and
- seeds demo data if tables are empty (user types, statuses, academic years,
  classes, sections, course types, courses, demo users, one demo assignment).

Alternatively, create the schema manually with the committed SQL script:

```bash
psql -d assignment_management -f AssignmentManagment/db_script.sql
```

or with the EF tool:

```bash
dotnet ef database update
```

### 3) Access Swagger

```
http://localhost:5202/swagger
```

Swagger is enabled in the `Development` environment (i.e. when started with
`dotnet run` or `ASPNETCORE_ENVIRONMENT=Development`).

The API listens on `http://localhost:5202` (see `Properties/launchSettings.json`
/ `AssignmentManagment.http`).

---

## 6. Tests

```bash
dotnet test AssignmentManagment.sln
```

Coverage (25 tests in `AssignmentManagment.Tests`):

- **UserRepoTests** — password hashing on write, role name populated,
  login valid / wrong password / unknown email, duplicate-email check.
- **SubmissionAssignmentRepoTests** — create stores server timestamp + file
  path, duplicate submission throws, resubmit-on-different-assignment allowed,
  status/marks update, unknown submission throws, student-scoped list,
  delete true/false.
- **ServiceTests** — service-layer propagation of not-found and duplicate errors.
- **AuthorizationTests** — every endpoint carries `[Authorize]`/`[AllowAnonymous]`
  and the role gates match the matrix above.

---

## 7. Structure

```
AssignmentManagment/
├── AssignmentManagment.sln
├── db_script.sql              # full schema SQL (generated from migrations)
├── AssignmentManagment/
│   ├── Program.cs             # DI, JWT, CORS, env loading, DbSeeder hook
│   ├── AutoMapper/MappingProfile.cs
│   ├── Controller/            # API controllers
│   ├── Data/                  # entities + ApplicationDbContext + DbSeeder
│   ├── DTO/                   # request/response models
│   ├── Interface/             # repository interfaces
│   ├── Repo/                  # EF repositories + file storage
│   ├── Service/               # business logic
│   ├── Services/TokenService.cs  # JWT issuance
│   └── Migrations/            # EF Core migrations
└── AssignmentManagment.Tests/ # xUnit + Moq + EF InMemory tests
```

---

## 8. Assumptions

- The API binds HTTP on `http://localhost:5202` and the front end is served
  from `http://localhost:3000` (CORS is configured for that origin).
- `POST /api/User/register` is public even though the UI hides registration
  behind a session; it is reachable directly for API clients and admins.
- The teacher "own assignments" filter is applied in the front end (the API
  has no `/mine` for assignments).
- File links in the API are relative (`/uploads/...`) and are resolved by the
  front end against `NEXT_PUBLIC_API_BASE_URL`.

---

## 9. Known Limitations

- The API does not yet enforce per-student ownership on
  `SubmissionAssignment` `GetAll`/`GetById`/`Update`/`Delete`; the front end
  restricts students to their own rows via `/mine`. Ownership checks server-side
  are a recommended next step.
- `UserDTO` includes the password hash in read responses (used by the legacy
  admin UI); this should be stripped from list/get responses in production.
- File uploads have no size/type enforcement beyond `IFormFile`.
- The "Confirmed lock" is enforced in the UI, not the repository
  (`SubmissionAssignmentRepo.Update` allows status changes for any status).
