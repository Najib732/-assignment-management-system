"use client";

import { useCallback, useEffect, useState } from "react";
import { useRouter } from "next/navigation";
import { Plus, Paperclip, Lock } from "lucide-react";
import PageHeader from "@/components/PageHeader";
import Button from "@/components/Button";
import Table, { Column } from "@/components/Table";
import Drawer from "@/components/Drawer";
import { TextField, SelectField, FileField } from "@/components/Field";
import { Loading, ErrorBanner } from "@/components/States";
import StatusStamp from "@/components/StatusStamp";
import { api, ApiError, fileUrl } from "@/lib/api";
import { getCurrentSession } from "@/lib/auth";
import { SubmissionAssignment, Assignment, AssignmentStatus } from "@/lib/types";

export default function StudentSubmissionsPage() {
  const session = getCurrentSession();
  const router = useRouter();

  const [rows, setRows] = useState<SubmissionAssignment[]>([]);
  const [assignments, setAssignments] = useState<Assignment[]>([]);
  const [statuses, setStatuses] = useState<AssignmentStatus[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  const [drawerOpen, setDrawerOpen] = useState(false);
  const [editing, setEditing] = useState<SubmissionAssignment | null>(null);
  const [saving, setSaving] = useState(false);
  const [createStatusId, setCreateStatusId] = useState<string>("");
  const [createAssignmentId, setCreateAssignmentId] = useState<string>("");
  const [formError, setFormError] = useState<string | null>(null);

  const refresh = useCallback(async () => {
    setLoading(true);
    setError(null);
    try {
      if (!session) {
        router.push("/register");
        return;
      }
      setRows(await api.submissions.mine());
    } catch (e) {
      setError(e instanceof ApiError ? e.message : "The connection could not be established.");
    } finally {
      setLoading(false);
    }
  }, [session, router]);

  useEffect(() => {
    refresh();
    api.assignments.list().then(setAssignments).catch(() => setAssignments([]));
    api.assignmentStatuses.list().then(setStatuses).catch(() => setStatuses([]));
  }, [refresh]);

  useEffect(() => {
    try {
      const params = new URLSearchParams(window.location.search);
      const q = params.get("assignmentId");
      if (q) {
        setCreateAssignmentId(q);
        setCreateStatusId(pendingStatusId());
        setEditing(null);
        setFormError(null);
        setDrawerOpen(true);
      }
    } catch (e) {
      /* ignore */
    }
  }, []);

  const visibleRows = rows.filter((row) => row.studentId === session?.userId);
  const assignmentTitle = (id: number) => assignments.find((a) => a.id === id)?.title ?? `#${id}`;
  const statusName = (id: number) => statuses.find((s) => s.id === id)?.name;
  const isConfirmed = (row: SubmissionAssignment) => (statusName(row.statusId) || "").toLowerCase() === "confirmed";
  const pendingStatusId = () => {
    const pending = statuses.find((status) => (status.name || "").toLowerCase() === "pending");
    return pending ? String(pending.id) : "";
  };

  const columns: Column<SubmissionAssignment>[] = [
    { header: "Assignment", render: (r) => <span className="font-display text-base">{assignmentTitle(r.assignmentId)}</span> },
    { header: "Status", render: (r) => <StatusStamp name={statusName(r.statusId)} /> },
    { header: "Marks", render: (r) => <span className="font-mono text-sm">{r.marks ?? "—"}</span> },
    { header: "Submitted", render: (r) => <span className="font-mono text-xs text-ink-soft">{formatDate(r.submissionTime)}</span> },
    { header: "File", render: (r) => r.filePath ? (
      <a href={fileUrl(r.filePath)} target="_blank" rel="noreferrer" className="inline-flex items-center gap-1 text-xs text-brass hover:underline">
        <Paperclip size={12} /> View
      </a>
    ) : (
      <span className="text-xs text-ink-soft/40">—</span>
    ) },
  ];

  function openCreate() {
    setEditing(null);
    setCreateAssignmentId("");
    setCreateStatusId(pendingStatusId());
    setFormError(null);
    setDrawerOpen(true);
  }

  function openEdit(row: SubmissionAssignment) {
    if (row.studentId !== session?.userId) {
      alert("You can only edit your own submission.");
      return;
    }
    if (isConfirmed(row)) {
      alert("This submission is confirmed and locked — it can no longer be edited.");
      return;
    }
    setEditing(row);
    setCreateAssignmentId(String(row.assignmentId));
    setCreateStatusId(String(row.statusId));
    setFormError(null);
    setDrawerOpen(true);
  }

  async function handleDelete(row: SubmissionAssignment) {
    if (row.studentId !== session?.userId) {
      alert("You can only remove your own submission.");
      return;
    }
    if (isConfirmed(row)) {
      alert("This submission is confirmed and locked — it can no longer be deleted.");
      return;
    }
    if (!confirm("Remove this submission from the ledger?")) return;
    try {
      await api.submissions.remove(row.id);
      await refresh();
    } catch (e) {
      alert(e instanceof ApiError ? e.message : "Delete failed.");
    }
  }

  async function handleSubmit(e: React.FormEvent<HTMLFormElement>) {
    e.preventDefault();
    setSaving(true);
    setFormError(null);
    const fd = new FormData(e.currentTarget);

    if (editing) {
      fd.set("Id", String(editing.id));
      fd.set("AssignmentId", String(fd.get("AssignmentId") ?? editing.assignmentId));
      fd.set("StudentId", String(session?.userId ?? editing.studentId));
      if (!fd.get("Marks")) fd.set("Marks", String(editing.marks ?? 0));
    } else {
      fd.set("StudentId", String(session?.userId ?? ""));
    }

    try {
      if (editing) await api.submissions.update(fd);
      else await api.submissions.create(fd);
      setDrawerOpen(false);
      await refresh();
    } catch (e) {
      setFormError(e instanceof ApiError ? e.message : "Could not save this submission.");
    } finally {
      setSaving(false);
    }
  }

  return (
    <div>
      <PageHeader eyebrow="Coursework" title="My Submissions" description="Submit work and view your submissions." action={<Button onClick={openCreate}><Plus size={15} /> Submit work</Button>} />

      {error && <ErrorBanner message={error} />}

      <div className="p-6">
        <section>
          <h2 className="text-lg font-semibold mb-4">Your submissions</h2>
          {loading ? <Loading /> : (
            <Table columns={columns} rows={visibleRows} onEdit={openEdit} onDelete={handleDelete} emptyLabel="You have not submitted anything yet." />
          )}
        </section>
      </div>

      <Drawer open={drawerOpen} onClose={() => setDrawerOpen(false)} eyebrow={editing ? "Amend Entry" : "New Entry"} title={editing ? "Edit submission" : "File a submission"}>
        <form onSubmit={handleSubmit}>
          <SelectField label="Assignment" name="AssignmentId" required value={createAssignmentId} onChange={(e) => setCreateAssignmentId(e.target.value)}>
            <option value="">Select…</option>
            {assignments.map((a) => (
              <option key={a.id} value={a.id}>{a.title}</option>
            ))}
          </SelectField>

          {editing && editing.filePath && (
            <div className="-mt-2 mb-4 rounded border border-brass-soft bg-brass-soft/10 px-3 py-2">
              <p className="text-[10px] uppercase tracking-[0.2em] text-ink-soft/60">Current submitted file</p>
              <a
                href={fileUrl(editing.filePath)}
                target="_blank"
                rel="noreferrer"
                className="mt-1 inline-block text-sm text-brass underline break-all"
              >
                {(editing.filePath.split("/").pop() ?? editing.filePath).replace(/%20/g, " ")}
              </a>
            </div>
          )}
          <FileField label="Submission file" name="File" required={!editing} />

          <SelectField label="Status" name="StatusId" value={createStatusId} onChange={(e) => setCreateStatusId(e.target.value)}>
            <option value="">Select…</option>
            {statuses.map((s) => (<option key={s.id} value={s.id}>{s.name}</option>))}
          </SelectField>

          {formError && <p className="text-sm text-rust mb-4">{formError}</p>}

          <div className="flex items-center gap-2 mt-2 pt-4 rule-strong border-t">
            <Button type="submit" disabled={saving}>{saving ? "Saving…" : editing ? "Save changes" : "File submission"}</Button>
            <Button type="button" variant="ghost" onClick={() => setDrawerOpen(false)}>Cancel</Button>
          </div>
        </form>
      </Drawer>
    </div>
  );
}

function formatDate(iso?: string) {
  if (!iso) return "—";
  const d = new Date(iso);
  if (isNaN(d.getTime())) return iso;
  return d.toLocaleString(undefined, { dateStyle: "medium", timeStyle: "short" });
}
