"use client";

import ResourceManager, { FieldDef } from "@/components/ResourceManager";
import { api } from "@/lib/api";
import { Subject } from "@/lib/types";
import { Column } from "@/components/Table";

const columns: Column<Subject>[] = [
  { header: "ID", render: (r) => <span className="font-mono text-xs text-ink-soft/60">#{r.id}</span> },
  { header: "Subject", render: (r) => <span className="font-display text-base">{r.name}</span> },
];

const fields: FieldDef<Subject>[] = [
  { name: "name", label: "Subject name", type: "text", required: true, placeholder: "Mathematics" },
];

export default function SubjectsPage() {
  return (
    <ResourceManager
      eyebrow="Academic Records"
      title="Subjects"
      description="Subjects taught across classes and referenced by subject records."
      itemLabel="subject"
      columns={columns}
      fields={fields}
      load={() => api.subjects.list()}
      save={(values, editing) => (editing ? api.subjects.update(editing.id, values) : api.subjects.create(values))}
      remove={(row) => api.subjects.remove(row.id)}
    />
  );
}
