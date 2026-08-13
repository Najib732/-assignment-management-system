"use client";

import ResourceManager, { FieldDef } from "@/components/ResourceManager";
import { api } from "@/lib/api";
import { AssignmentStatus } from "@/lib/types";
import { Column } from "@/components/Table";
import StatusStamp from "@/components/StatusStamp";

const columns: Column<AssignmentStatus>[] = [
  { header: "ID", render: (r) => <span className="font-mono text-xs text-ink-soft/60">#{r.id}</span> },
  { header: "Status", render: (r) => <span className="font-display text-base">{r.name}</span> },
  { header: "Stamp preview", render: (r) => <StatusStamp name={r.name} /> },
];

const fields: FieldDef<AssignmentStatus>[] = [
  { name: "name", label: "Status name", type: "text", required: true, placeholder: "Pending" },
];

export default function AssignmentStatusesPage() {
  return (
    <ResourceManager
      eyebrow="System"
      title="Statuses"
      description="Lookup values used to mark assignments and submissions — try Pending, Confirmed, Late, or Graded to see the stamp respond."
      itemLabel="status"
      columns={columns}
      fields={fields}
      load={() => api.assignmentStatuses.list()}
      save={(values, editing) =>
        editing ? api.assignmentStatuses.update(editing.id, values) : api.assignmentStatuses.create(values)
      }
      remove={(row) => api.assignmentStatuses.remove(row.id)}
    />
  );
}
