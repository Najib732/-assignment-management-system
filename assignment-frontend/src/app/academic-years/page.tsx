"use client";

import ResourceManager, { FieldDef } from "@/components/ResourceManager";
import { api } from "@/lib/api";
import { AcademicYear } from "@/lib/types";
import { Column } from "@/components/Table";

const columns: Column<AcademicYear>[] = [
  { header: "ID", render: (r) => <span className="font-mono text-xs text-ink-soft/60">#{r.id}</span> },
  { header: "Year", render: (r) => <span className="font-display text-base">{r.year}</span> },
];

const fields: FieldDef<AcademicYear>[] = [
  { name: "year", label: "Academic year", type: "text", required: true, placeholder: "2025–2026" },
];

export default function AcademicYearsPage() {
  return (
    <ResourceManager
      eyebrow="Academic Records"
      title="Academic Years"
      description="The academic sessions that classes, sections, and profiles are filed under."
      itemLabel="academic year"
      columns={columns}
      fields={fields}
      load={() => api.academicYears.list()}
      save={(values, editing) =>
        editing ? api.academicYears.update(editing.id, values) : api.academicYears.create(values)
      }
      remove={(row) => api.academicYears.remove(row.id)}
    />
  );
}
