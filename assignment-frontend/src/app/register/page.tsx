"use client";

import { useEffect, useState } from "react";
import { useRouter } from "next/navigation";
import Link from "next/link";
import Button from "@/components/Button";
import { SelectField, TextField } from "@/components/Field";
import PageHeader from "@/components/PageHeader";
import { api, ApiError } from "@/lib/api";
import { getRoleFromTypeName, setCurrentSession } from "@/lib/auth";
import { UserType } from "@/lib/types";

export default function RegisterPage() {
  const router = useRouter();

  const [userTypes, setUserTypes] = useState<UserType[]>([]);
  const [name, setName] = useState("");
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [roleId, setRoleId] = useState("");
  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    api.userTypes
      .list()
      .then((types) => {
        setUserTypes(types);
        if (types.length > 0) {
          setRoleId(String(types[0].id));
        }
      })
      .catch(() => {
        setUserTypes([]);
        setError("Could not load user roles. Make sure the backend API is running.");
      })
      .finally(() => setLoading(false));
  }, []);

  async function handleSubmit(e: React.FormEvent<HTMLFormElement>) {
    e.preventDefault();
    setError(null);

    if (!roleId) {
      setError("Please choose a role before creating the user.");
      return;
    }

    setSaving(true);

    try {
      const response = await api.users.register({
        name,
        email,
        password,
        userTypeId: Number(roleId),
      });
      const actualUser = response.user;

      const resolvedTypeName =
        actualUser.userTypeName ?? userTypes.find((t) => t.id === actualUser.userTypeId)?.typeName;
      const role = getRoleFromTypeName(resolvedTypeName) ?? "student";

      // Backend sets the HttpOnly jwt cookie on register, so the session is ready.
      setCurrentSession({
        userId: actualUser.id,
        userName: actualUser.name,
        userTypeId: actualUser.userTypeId,
        role,
      });

      if (role === "admin") {
        router.push("/");
      } else if (role === "student") {
        router.push("/student");
      } else {
        router.push("/assignments");
      }
    } catch (e) {
      setError(e instanceof ApiError ? e.message : "Could not create the user.");
    } finally {
      setSaving(false);
    }
  }

  return (
    <div>
      <PageHeader
        eyebrow="People"
        title="Create an account"
        description="Register a new user and choose their role. You will be signed in automatically."
      />

      <div className="px-8 py-8 max-w-2xl">
        <form onSubmit={handleSubmit} className="space-y-2">
          <TextField label="Full name" name="name" required value={name} onChange={(e) => setName(e.target.value)} />
          <TextField
            label="Email"
            name="email"
            type="email"
            required
            value={email}
            onChange={(e) => setEmail(e.target.value)}
          />
          <TextField
            label="Password"
            name="password"
            type="password"
            required
            value={password}
            onChange={(e) => setPassword(e.target.value)}
          />

          <SelectField label="Role" name="userTypeId" required value={roleId} onChange={(e) => setRoleId(e.target.value)}>
            <option value="">Select a role…</option>
            {userTypes.map((type) => (
              <option key={type.id} value={type.id}>
                {type.typeName}
              </option>
            ))}
          </SelectField>

          {loading && <p className="text-sm text-ink-soft/60">Loading roles…</p>}
          {error && <p className="text-sm text-rust">{error}</p>}

          <div className="flex items-center gap-3 pt-4">
            <Button type="submit" disabled={saving || loading || userTypes.length === 0}>
              {saving ? "Creating…" : "Create account"}
            </Button>
            <Link href="/" className="text-sm text-ink-soft hover:text-brass underline-offset-2 hover:underline">
              Already have an account? Sign in
            </Link>
          </div>
        </form>
      </div>
    </div>
  );
}
