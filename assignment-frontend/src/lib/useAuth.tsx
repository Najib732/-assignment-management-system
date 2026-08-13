"use client";

import { useEffect, useState, useCallback } from "react";
import { api } from "./api";
import {
  AuthSession,
  clearCurrentSession,
  getCurrentSession,
  getRoleFromTypeName,
  setCurrentSession,
  subscribeToAuthChanges,
} from "./auth";

import type { User } from "./types";

export function useAuth() {
  const [session, setSession] = useState<AuthSession | null>(() => getCurrentSession());

  useEffect(() => {
    const stop = subscribeToAuthChanges(() => setSession(getCurrentSession()));
    return stop;
  }, []);

  const login = useCallback(async (email: string, password: string) => {
    const user: User = await api.users.login(email, password);
    const role = getRoleFromTypeName((user as any).userTypeName) ?? "student";
    const next: AuthSession = {
      userId: user.id,
      userName: (user as any).name || user.email,
      userTypeId: user.userTypeId,
      role,
    };
    setCurrentSession(next);
    setSession(next);
    return next;
  }, []);

  const logout = useCallback(async () => {
    try {
      await fetch("/api/user/logout", { method: "POST", credentials: "include" });
    } catch {
      /* ignore */
    }
    clearCurrentSession();
    setSession(null);
  }, []);

  return { session, login, logout } as const;
}
