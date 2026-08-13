"use client";

import ResourceManager, { FieldDef } from "@/components/ResourceManager";
import { api } from "@/lib/api";
import { UserType } from "@/lib/types";
import { Column } from "@/components/Table";

const columns: Column<UserType>[] = [
  { header: "ID", render: (r) => <span className="font-mono text-xs text-ink-soft/60">#{r.id}</span> },
  { header: "Type", render: (r) => <span className="font-display text-base">{r.typeName}</span> },
];

const fields: FieldDef<UserType>[] = [
  { name: "typeName", label: "Type name", type: "text", required: true, placeholder: "Teacher" },
];

export default function UserTypesPage() {
  return (
    <ResourceManager
      eyebrow="System"
      title="User Types"
      description="Roles that distinguish teachers, students, and administrators."
      itemLabel="user type"
      columns={columns}
      fields={fields}
      load={() => api.userTypes.list()}
      save={(values, editing) =>
        editing ? api.userTypes.update(editing.id, values) : api.userTypes.create(values)
      }
      remove={(row) => api.userTypes.remove(row.id)}
    />
  );
}
