const BASE_URL = process.env.NEXT_PUBLIC_API_BASE_URL || "http://localhost:5202";

import { clearCurrentSession } from "./auth";

export class ApiError extends Error {
  status: number;
  constructor(status: number, message: string) {
    super(message);
    this.status = status;
  }
}

async function handle<T>(res: Response, redirectOnUnauthorized = true): Promise<T> {
  if (!res.ok) {
    // If unauthorized, clear local session and redirect to login/register for UX
    if (res.status === 401 && redirectOnUnauthorized) {
      try {
        clearCurrentSession();
      } catch {}
      if (typeof window !== "undefined" && window.location.pathname !== "/register") {
        try {
          window.location.href = "/register";
        } catch {}
      }
    }

    let message = res.statusText;
    try {
      const body = await res.text();
      if (body) message = body;
    } catch {
      /* ignore */
    }
    throw new ApiError(res.status, message || `Request failed (${res.status})`);
  }
  if (res.status === 204) return undefined as T;
  const text = await res.text();
  return (text ? JSON.parse(text) : undefined) as T;
}

async function getJSON<T>(path: string): Promise<T> {
  const res = await fetch(`${BASE_URL}${path}`, { cache: "no-store", credentials: "include" });
  return handle<T>(res);
}

async function sendJSON<T>(path: string, method: string, body?: unknown, redirectOnUnauthorized = true): Promise<T> {
  const res = await fetch(`${BASE_URL}${path}`, {
    method,
    credentials: "include",
    headers: { "Content-Type": "application/json" },
    body: body !== undefined ? JSON.stringify(body) : undefined,
  });
  return handle<T>(res, redirectOnUnauthorized);
}

async function sendForm<T>(path: string, method: string, form: FormData): Promise<T> {
  const res = await fetch(`${BASE_URL}${path}`, { method, credentials: "include", body: form });
  return handle<T>(res);
}

async function del(path: string): Promise<void> {
  const res = await fetch(`${BASE_URL}${path}`, { method: "DELETE", credentials: "include" });
  return handle<void>(res);
}

/** Resource with GET/POST/PUT/DELETE all addressed by /api/{Name}/{id} */
function standardResource<T extends { id: number }>(name: string) {
  const base = `/api/${name}`;
  return {
    list: () => getJSON<T[]>(base),
    get: (id: number) => getJSON<T>(`${base}/${id}`),
    create: (payload: Partial<T>) => sendJSON<T>(base, "POST", payload),
    update: (id: number, payload: Partial<T>) => sendJSON<T>(`${base}/${id}`, "PUT", payload),
    remove: (id: number) => del(`${base}/${id}`),
  };
}

/** Resource where PUT is sent to /api/{Name} with the id inside the body */
function bodyIdResource<T extends { id: number }>(name: string) {
  const base = `/api/${name}`;
  return {
    list: () => getJSON<T[]>(base),
    get: (id: number) => getJSON<T>(`${base}/${id}`),
    create: (payload: Partial<T>) => sendJSON<T>(base, "POST", payload),
    update: (payload: Partial<T>) => sendJSON<T>(base, "PUT", payload),
    remove: (id: number) => del(`${base}/${id}`),
  };
}

import type {
  AcademicYear,
  Assignment,
  AssignmentStatus,
  Course,
  CourseType,
  SchoolClass,
  Section,
  SectionRecord,
  Subject,
  SubjectRecord,
  StudentAcademicProfile,
  SubmissionAssignment,
  TeacherAcademicProfile,
  User,
  UserType,
} from "./types";

export const api = {
  academicYears: standardResource<AcademicYear>("AcademicYear"),
  classes: standardResource<SchoolClass>("Class"),
  sections: standardResource<Section>("Section"),
  courseTypes: standardResource<CourseType>("CourseType"),
  courses: standardResource<Course>("Course"),
  subjects: standardResource<Subject>("Subject"),
  assignmentStatuses: standardResource<AssignmentStatus>("AssignmentStatus"),
  userTypes: standardResource<UserType>("UserType"),
  users: {
    ...standardResource<User>("User"),
    login: (email: string, password: string) =>
      sendJSON<User>("/api/User/login", "POST", { email, password }, false),
    register: (payload: Partial<User>) =>
      sendJSON<{ token: string; user: User }>("/api/User/register", "POST", payload, false),
  },
  sectionRecords: standardResource<SectionRecord>("SectionRecord"),

  subjectRecords: bodyIdResource<SubjectRecord>("SubjectRecord"),

  studentProfiles: {
    ...standardResource<StudentAcademicProfile>("StudentAcademicProfile"),
    update: (payload: Partial<StudentAcademicProfile>) =>
      sendJSON<StudentAcademicProfile>(`/api/StudentAcademicProfile`, "PUT", payload),
    byUserYear: (userId: number, academicYearId: number) =>
      getJSON<StudentAcademicProfile>(
        `/api/StudentAcademicProfile/by-user-year?userId=${userId}&academicYearId=${academicYearId}`
      ),
  },
  teacherProfiles: {
    ...standardResource<TeacherAcademicProfile>("TeacherAcademicProfile"),
    update: (payload: Partial<TeacherAcademicProfile>) =>
      sendJSON<TeacherAcademicProfile>(`/api/TeacherAcademicProfile`, "PUT", payload),
    byUserYear: (userId: number, academicYearId: number) =>
      getJSON<TeacherAcademicProfile>(
        `/api/TeacherAcademicProfile/by-user-year?userId=${userId}&academicYearId=${academicYearId}`
      ),
  },

  assignments: {
    list: () => getJSON<Assignment[]>("/api/Assignment"),
    get: (id: number) => getJSON<Assignment>(`/api/Assignment/${id}`),
    create: (form: FormData) => sendForm<Assignment>("/api/Assignment", "POST", form),
    update: (form: FormData) => sendForm<Assignment>("/api/Assignment", "PUT", form),
    remove: (id: number) => del(`/api/Assignment/${id}`),
  },

  submissions: {
    list: () => getJSON<SubmissionAssignment[]>("/api/SubmissionAssignment"),
    mine: () => getJSON<SubmissionAssignment[]>("/api/SubmissionAssignment/mine"),
    get: (id: number) => getJSON<SubmissionAssignment>(`/api/SubmissionAssignment/${id}`),
    create: (form: FormData) => sendForm<SubmissionAssignment>("/api/SubmissionAssignment", "POST", form),
    update: (form: FormData) => sendForm<SubmissionAssignment>("/api/SubmissionAssignment", "PUT", form),
    remove: (id: number) => del(`/api/SubmissionAssignment/${id}`),
  },
};

export function fileUrl(path?: string): string | undefined {
  if (!path) return undefined;
  if (path.startsWith("http")) return path;
  return `${BASE_URL}${path.startsWith("/") ? "" : "/"}${path}`;
}

export { BASE_URL };
