"use client";

import ResourceManager, { FieldDef } from "@/components/ResourceManager";
import { api } from "@/lib/api";
import { Section } from "@/lib/types";
import { Column } from "@/components/Table";

const columns: Column<Section>[] = [
  { header: "ID", render: (r) => <span className="font-mono text-xs text-ink-soft/60">#{r.id}</span> },
  { header: "Section", render: (r) => <span className="font-display text-base">{r.name}</span> },
];

const fields: FieldDef<Section>[] = [
  { name: "name", label: "Section name", type: "text", required: true, placeholder: "A" },
];

export default function SectionsPage() {
  return (
    <ResourceManager
      eyebrow="Academic Records"
      title="Sections"
      description="Subdivisions within a class, used to scope assignments to a specific group."
      itemLabel="section"
      columns={columns}
      fields={fields}
      load={() => api.sections.list()}
      save={(values, editing) => (editing ? api.sections.update(editing.id, values) : api.sections.create(values))}
      remove={(row) => api.sections.remove(row.id)}
    />
  );
}
