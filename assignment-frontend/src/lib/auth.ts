import type { User, UserType } from "@/lib/types";

export type AppRole = "admin" | "teacher" | "student";

export interface AuthSession {
  userId: number;
  userName: string;
  role: AppRole;
  userTypeId: number;
}

const AUTH_STORAGE_KEY = "register.current-user";
const AUTH_EVENT_NAME = "register-auth-changed";

export function getRoleFromTypeName(typeName: string | null | undefined): AppRole | null {
  const normalized = (typeName ?? "").trim().toLowerCase();

  if (!normalized) return null;
  if (normalized.includes("admin")) return "admin";
  if (normalized.includes("teacher")) return "teacher";
  if (normalized.includes("student")) return "student";

  return null;
}

export function getRoleFromUserTypeId(userTypeId: number, userTypes: UserType[]): AppRole | null {
  return getRoleFromTypeName(userTypes.find((type) => type.id === userTypeId)?.typeName);
}

export function getCurrentSession(): AuthSession | null {
  if (typeof window === "undefined") return null;

  try {
    const raw = window.localStorage.getItem(AUTH_STORAGE_KEY);
    if (!raw) return null;
    const parsed = JSON.parse(raw) as AuthSession;
    if (!parsed || typeof parsed.userId !== "number" || !parsed.role) return null;
    return parsed;
  } catch {
    return null;
  }
}

export function setCurrentSession(session: AuthSession | null) {
  if (typeof window === "undefined") return;

  if (!session) {
    window.localStorage.removeItem(AUTH_STORAGE_KEY);
  } else {
    window.localStorage.setItem(AUTH_STORAGE_KEY, JSON.stringify(session));
  }

  window.dispatchEvent(new Event(AUTH_EVENT_NAME));
}

export function clearCurrentSession() {
  setCurrentSession(null);
}

export function subscribeToAuthChanges(listener: () => void) {
  if (typeof window === "undefined") return () => {};

  window.addEventListener(AUTH_EVENT_NAME, listener);
  return () => window.removeEventListener(AUTH_EVENT_NAME, listener);
}

export function getUserRole(user?: Pick<User, "userTypeId"> | null, userTypes: UserType[] = []): AppRole | null {
  if (!user) return null;
  return getRoleFromUserTypeId(user.userTypeId, userTypes);
}

export function canAccessRole(currentRole: AppRole | null | undefined, allowedRoles: AppRole[]) {
  return !!currentRole && allowedRoles.includes(currentRole);
}

export function requireRole(currentRole: AppRole | null | undefined, allowedRoles: AppRole[]) {
  return canAccessRole(currentRole, allowedRoles) ? currentRole : null;
}
