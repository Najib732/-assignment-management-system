"use client";

import { FormEvent, ReactNode, useEffect, useState } from "react";
import { useRouter } from "next/navigation";
import { LogOut } from "lucide-react";
import { api } from "@/lib/api";
import {
  AppRole,
  AuthSession,
  clearCurrentSession,
  getCurrentSession,
  getRoleFromTypeName,
  setCurrentSession,
  subscribeToAuthChanges,
} from "@/lib/auth";
import { User, UserType } from "@/lib/types";
import Button from "@/components/Button";

function roleLabel(role: AppRole | null) {
  if (role === "admin") return "Administrator";
  if (role === "teacher") return "Teacher";
  if (role === "student") return "Student";
  return "User";
}

export default function AuthGate({ children }: { children: ReactNode }) {
  const [session, setSession] = useState<AuthSession | null>(null);
  const [userTypes, setUserTypes] = useState<UserType[]>([]);
  const [isReady, setIsReady] = useState(false);
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [error, setError] = useState<string | null>(null);
  const [submitting, setSubmitting] = useState(false);
  const router = useRouter();

  useEffect(() => {
    setSession(getCurrentSession());

    const stop = subscribeToAuthChanges(() => {
      setSession(getCurrentSession());
    });

    return stop;
  }, []);

  useEffect(() => {
    async function load() {
      try {
        const fetchedTypes = await api.userTypes.list().catch(() => []);
        setUserTypes(fetchedTypes);
      } catch {
        setUserTypes([]);
      } finally {
        setIsReady(true);
      }
    }

    async function tryRestoreSession() {
      // If there's already a client session, nothing to do
      if (getCurrentSession()) return;
      try {
        const res = await fetch('/api/token/refresh', { method: 'POST', credentials: 'include' });
        if (!res.ok) return;
        const body = await res.json();
        const token = (body && body.token) || body?.accessToken;
        if (!token) return;
        // Decode JWT payload (no verification) to extract sub and role
        try {
          const parts = token.split('.');
          if (parts.length < 2) return;
          const payload = JSON.parse(decodeURIComponent(escape(atob(parts[1].replace(/-/g, '+').replace(/_/g, '/')))));
          const userId = Number(payload.sub) || 0;
          const roleName = (payload.role ?? payload.roles ?? '') as string;
          const role = getRoleFromTypeName(roleName) ?? 'student';
          const nextSession: AuthSession = {
            userId,
            userName: `User ${userId}`,
            userTypeId: 0,
            role,
          };
          setCurrentSession(nextSession);
          setSession(nextSession);
        } catch {
          /* ignore */
        }
      } catch {
        /* ignore */
      }
    }

    load();
    // Only attempt restore if the browser indicates a refresh token was set (non-HttpOnly indicator)
    try {
      if (typeof document !== 'undefined' && document.cookie && document.cookie.indexOf('hasRefresh=1') !== -1) {
        tryRestoreSession();
      }
    } catch {
      tryRestoreSession();
    }
  }, []);

  if (!isReady) {
    return <div className="min-h-screen flex items-center justify-center bg-paper text-ink">Loading…</div>;
  }

  // Every page requires a session; without one, only the login form is shown.
  if (!session) {
    const submitLogin = async (e: FormEvent) => {
      e.preventDefault();
      setSubmitting(true);
      setError(null);

      try {
        const matchedUser = await api.users.login(email.trim(), password);
        // normalize response: some backends return { token, user } while others return user directly
        const actualUser = (matchedUser as any)?.user ?? matchedUser;

        // Prefer userTypeName from server if available, otherwise resolve from userTypes by id
        const serverTypeName = (actualUser as any).userTypeName as string | undefined;
        const resolvedTypeName = serverTypeName ?? userTypes.find((type) => type.id === actualUser.userTypeId)?.typeName;
        const role = getRoleFromTypeName(resolvedTypeName) ?? "student";
        const nextSession = {
          userId: actualUser.id,
          userName: actualUser.name ?? actualUser.email,
          userTypeId: actualUser.userTypeId,
          role,
        };

        setCurrentSession(nextSession);
        setSession(nextSession);
        // Redirect user based on role
        try {
          if (role === "admin") {
            router.push("/");
          } else if (role === "student") {
            router.push("/student");
          } else {
            router.push("/assignments");
          }
        } catch {}
      } catch (err) {
        console.error(err);
        setError("Invalid email or password. Use a real user account from the backend.");
      } finally {
        setSubmitting(false);
      }
    };

    return (
      <div className="min-h-screen bg-ink text-paper flex items-center justify-center px-6 py-10">
        <div className="w-full max-w-xl rounded-2xl border border-paper/15 bg-paper/5 p-8 shadow-[0_20px_80px_rgba(0,0,0,0.35)]">
          <div className="mb-8">
            <p className="eyebrow text-brass-soft">The Register</p>
            <h1 className="font-display text-4xl mt-2">Sign in</h1>
            <p className="text-sm text-paper/70 mt-2">
              Use a real user account from the system. Admins, teachers, and students are all determined by their role type.
            </p>
          </div>

          <form onSubmit={submitLogin} className="space-y-5">
            <label className="block">
              <span className="eyebrow text-paper/60 block mb-2">Email</span>
              <input
                value={email}
                onChange={(event) => setEmail(event.target.value)}
                className="w-full rounded-md border border-paper/15 bg-paper/5 px-3 py-2.5 text-sm outline-none focus:border-brass"
                type="email"
                placeholder="name@example.com"
                required
              />
            </label>

            <label className="block">
              <span className="eyebrow text-paper/60 block mb-2">Password</span>
              <input
                value={password}
                onChange={(event) => setPassword(event.target.value)}
                className="w-full rounded-md border border-paper/15 bg-paper/5 px-3 py-2.5 text-sm outline-none focus:border-brass"
                type="password"
                placeholder="••••••••"
                required
              />
            </label>

            {error && <p className="text-sm text-rust-soft">{error}</p>}

            <Button type="submit" disabled={submitting} className="w-full justify-center">
              {submitting ? "Signing in…" : "Login"}
            </Button>
          </form>
        </div>
      </div>
    );
  }

  return (
    <>
      {children}
    </>
  );
}

export function UserBadge() {
  const session = getCurrentSession();

  if (!session) return null;

  return (
    <div className="px-6 py-4 border-t border-ink-soft text-[11px] text-paper/70 flex items-center justify-between gap-3">
      <div>
        <div className="eyebrow text-paper/50">Signed in</div>
        <div className="text-paper">{session.userName}</div>
        <div className="text-paper/50">{roleLabel(session.role)}</div>
      </div>
      <button
        type="button"
        onClick={() => clearCurrentSession()}
        className="inline-flex items-center gap-1 rounded border border-paper/15 px-2 py-1 text-paper/80 hover:border-brass hover:text-brass"
      >
        <LogOut size={12} /> Logout
      </button>
    </div>
  );
}
