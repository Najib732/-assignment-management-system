"use client";

import { useEffect, useState } from "react";
import ResourceManager, { FieldDef } from "@/components/ResourceManager";
import { api, ApiError } from "@/lib/api";
import { User, UserType } from "@/lib/types";
import { Column } from "@/components/Table";

export default function UsersPage() {
  const [userTypes, setUserTypes] = useState<UserType[]>([]);

  useEffect(() => {
    api.userTypes
      .list()
      .then(setUserTypes)
      .catch(() => setUserTypes([]));
  }, []);

  const typeName = (id?: number) => userTypes.find((t) => t.id === id)?.typeName ?? "—";

  const columns: Column<User>[] = [
    { header: "ID", render: (r) => <span className="font-mono text-xs text-ink-soft/60">#{r.id}</span> },
    { header: "Name", render: (r) => <span className="font-display text-base">{r.name}</span> },
    { header: "Email", render: (r) => <span className="font-mono text-xs text-ink-soft">{r.email}</span> },
    { header: "Role", render: (r) => <span className="text-sm text-ink-soft">{typeName(r.userTypeId)}</span> },
  ];

  const fields: FieldDef<User>[] = [
    { name: "name", label: "Full name", type: "text", required: true, placeholder: "Jordan Blake" },
    { name: "email", label: "Email", type: "text", required: true, placeholder: "jordan@school.edu" },
    {
      name: "password",
      label: "Password",
      type: "text",
      required: false,
      placeholder: "Leave blank to keep the current password",
    },
    {
      name: "userTypeId",
      label: "Role",
      type: "select",
      required: true,
      options: userTypes.map((t) => ({ value: t.id, label: t.typeName })),
    },
  ];

  return (
    <ResourceManager
      eyebrow="People"
      title="Users"
      description="Every teacher, student, and administrator registered in the system."
      itemLabel="user"
      columns={columns}
      fields={fields}
      skipPrefillOnEdit={["password"]}
      load={() => api.users.list()}
      save={(values, editing) => {
        const payload = { ...values };
        if (editing) {
          if (!payload.password) delete payload.password;
        } else if (!payload.password) {
          throw new ApiError(400, "Password is required when creating a user.");
        }
        return editing ? api.users.update(editing.id, payload) : api.users.create(payload);
      }}
      remove={(row) => api.users.remove(row.id)}
    />
  );
}
