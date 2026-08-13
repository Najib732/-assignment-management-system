"use client";

import ResourceManager, { FieldDef } from "@/components/ResourceManager";
import { api } from "@/lib/api";
import { CourseType } from "@/lib/types";
import { Column } from "@/components/Table";

const columns: Column<CourseType>[] = [
  { header: "ID", render: (r) => <span className="font-mono text-xs text-ink-soft/60">#{r.id}</span> },
  { header: "Type", render: (r) => <span className="font-display text-base">{r.typeName}</span> },
];

const fields: FieldDef<CourseType>[] = [
  { name: "typeName", label: "Type name", type: "text", required: true, placeholder: "Elective" },
];

export default function CourseTypesPage() {
  return (
    <ResourceManager
      eyebrow="Academic Records"
      title="Course Types"
      description="Categories that courses are classified under, such as Core or Elective."
      itemLabel="course type"
      columns={columns}
      fields={fields}
      load={() => api.courseTypes.list()}
      save={(values, editing) =>
        editing ? api.courseTypes.update(editing.id, values) : api.courseTypes.create(values)
      }
      remove={(row) => api.courseTypes.remove(row.id)}
    />
  );
}
