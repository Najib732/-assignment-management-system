"use client";

import ResourceManager, { FieldDef } from "@/components/ResourceManager";
import { api } from "@/lib/api";
import { SchoolClass } from "@/lib/types";
import { Column } from "@/components/Table";

const columns: Column<SchoolClass>[] = [
  { header: "ID", render: (r) => <span className="font-mono text-xs text-ink-soft/60">#{r.id}</span> },
  { header: "Class", render: (r) => <span className="font-display text-base">{r.name}</span> },
];

const fields: FieldDef<SchoolClass>[] = [
  { name: "name", label: "Class name", type: "text", required: true, placeholder: "Grade 9" },
];

export default function ClassesPage() {
  return (
    <ResourceManager
      eyebrow="Academic Records"
      title="Classes"
      description="The class levels assignments and student profiles are organised by."
      itemLabel="class"
      columns={columns}
      fields={fields}
      load={() => api.classes.list()}
      save={(values, editing) => (editing ? api.classes.update(editing.id, values) : api.classes.create(values))}
      remove={(row) => api.classes.remove(row.id)}
    />
  );
}
