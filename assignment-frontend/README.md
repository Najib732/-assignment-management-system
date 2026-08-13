# The Register — Assignment Ledger (Front End)

Next.js (App Router, TypeScript, Tailwind CSS v4) front end for the ASP.NET
Core **Assignment Management System** API. Every page sits behind a login;
navigation and capabilities adapt to the signed-in role
(`Admin` / `Teacher` / `Student`).

## Stack

- Next.js (App Router), React, TypeScript
- Tailwind CSS v4
- No extra state/data libraries — a typed `fetch` wrapper in `src/lib/api.ts`
- `lucide-react` for icons
- Session via HttpOnly `jwt` cookie; role read client-side from a `/me`
  style response stored in sessionStorage

## Roles

| Role | What they see |
|---|---|
| Admin | Everything, including user management, user types, statuses, all submissions |
| Teacher | Own assignments + grading; can change submission status/marks regardless of current status |
| Student | Assignments for their class and only their own submissions |

Students cannot edit a submission once its status is `Confirmed` (a locked
notice replaces the edit form, matching the workflow).

## Getting started

1. **Point it at the backend** (default `http://localhost:5202`):

   ```bash
   cp .env.local.example .env.local
   # set NEXT_PUBLIC_API_BASE_URL=http://localhost:5202 (no trailing slash)
   ```

2. **Install and run:**

   ```bash
   npm install
   npm run dev
   ```

   Open http://localhost:3000. Log in with any demo account (seeded by the
   backend):

   | Role | Email | Password |
   |---|---|---|
   | Admin | `admin@onnorokom.school` | `Admin@12345` |
   | Teacher | `teacher@onnorokom.school` | `Teacher@12345` |
   | Student | `student@onnorokom.school` | `Student@12345` |

3. **Production build:**

   ```bash
   npm run build
   npm start
   ```

## Project structure

```
src/
├── app/
│   ├── page.tsx                 # Dashboard (deadlines, pending/confirmed counts, recent activity)
│   ├── register/page.tsx        # Self-signup (name/email/password/role) — behind the login gate
│   ├── assignments/page.tsx     # Assignments — multipart upload, lookups, teacher owns only their rows
│   ├── submissions/page.tsx     # Submissions — grading, "Confirmed" lock, file upload
│   ├── student/submissions/page.tsx  # Student-only view of their own submissions
│   ├── users/page.tsx           # Users (password never pre-filled on edit)
│   ├── student-profiles/, teacher-profiles/, section-records/, subject-records/
│   ├── academic-years/, classes/, sections/, subjects/, assignment-statuses/,
│   │   user-types/   # lookup tables via ResourceManager (courses & course-types
│   │                 # exist but are hidden from the sidebar)
│   └── globals.css              # design tokens ("academic ledger" theme)
├── components/
│   ├── AuthGate.tsx             # renders the login form when there is no session
│   ├── Sidebar.tsx              # role-aware nav; "The Register" brand shows only for admins
│   ├── ResourceManager.tsx      # generic list + create/edit drawer + delete
│   ├── Table.tsx, Drawer.tsx, Field.tsx, Button.tsx, PageHeader.tsx, States.tsx
│   └── StatusStamp.tsx          # colored stamp for Pending/Confirmed/Late/Graded
└── lib/
    ├── api.ts                   # typed fetch client — one function per controller
    ├── auth.ts / useAuth.tsx    # session helpers (current session, role)
    └── types.ts                 # TypeScript interfaces mirroring the backend DTOs
```

## Design notes

- **Lookup tables** are all driven by the same `ResourceManager` component
  with a `fields`/`columns` config — no repeated CRUD boilerplate.
- **Assignments and Submissions** are hand-built pages for
  `multipart/form-data` uploads, cross-entity lookups, and business-rule UI
  (the `Confirmed` lock).
- **User edit forms** never pre-fill or submit the password; a blank password
  leaves it unchanged, and it is still required when creating a user.
- Fonts are plain system stacks so the build never depends on reaching
  fonts.googleapis.com.

## Known API assumptions

- Every API call requires the `jwt` cookie; `AuthGate` shows the login form
  when it is missing, including on `/register`.
- File links open the path returned by the API relative to
  `NEXT_PUBLIC_API_BASE_URL` (e.g. `/uploads/assignments/{guid}`).
- The backend must be running at `NEXT_PUBLIC_API_BASE_URL` with CORS enabled
  for `http://localhost:3000`.
