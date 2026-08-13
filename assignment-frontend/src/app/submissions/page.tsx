"use client";

import { useCallback, useEffect, useState } from "react";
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
import { SubmissionAssignment, Assignment, User, AssignmentStatus } from "@/lib/types";

export default function SubmissionsPage() {
  const session = getCurrentSession();
  const currentRole = session?.role ?? "admin";
  const isStudentView = currentRole === "student";
  const isTeacherView = currentRole === "teacher";

  const [rows, setRows] = useState<SubmissionAssignment[]>([]);
  const [assignments, setAssignments] = useState<Assignment[]>([]);
  const [users, setUsers] = useState<User[]>([]);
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
      setRows(isStudentView ? await api.submissions.mine() : await api.submissions.list());
    } catch (e) {
      setError(e instanceof ApiError ? e.message : "The connection could not be established.");
    } finally {
      setLoading(false);
    }
  }, [isStudentView]);

  useEffect(() => {
    refresh();
    api.assignments.list().then(setAssignments).catch(() => setAssignments([]));
    api.users.list().then(setUsers).catch(() => setUsers([]));
    api.assignmentStatuses.list().then(setStatuses).catch(() => setStatuses([]));
  }, [refresh]);

  // Open create drawer when assignmentId query param present (student quick-submit)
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

  const visibleRows = isStudentView ? rows.filter((row) => row.studentId === session?.userId) : rows;
  const assignmentTitle = (id: number) => assignments.find((a) => a.id === id)?.title ?? `#${id}`;
  const userName = (id: number) => users.find((u) => u.id === id)?.name ?? `#${id}`;
  const statusName = (id: number) => statuses.find((s) => s.id === id)?.name;
  const isConfirmed = (row: SubmissionAssignment) => (statusName(row.statusId) || "").toLowerCase() === "confirmed";
  const pendingStatusId = () => {
    const pending = statuses.find((status) => (status.name || "").toLowerCase() === "pending");
    return pending ? String(pending.id) : "";
  };

  const columns: Column<SubmissionAssignment>[] = [
    {
      header: "Assignment",
      render: (r) => <span className="font-display text-base">{assignmentTitle(r.assignmentId)}</span>,
    },
    { header: "Student", render: (r) => <span className="text-sm text-ink-soft">{userName(r.studentId)}</span> },
    { header: "Status", render: (r) => <StatusStamp name={statusName(r.statusId)} /> },
    { header: "Marks", render: (r) => <span className="font-mono text-sm">{r.marks ?? "—"}</span> },
    {
      header: "Submitted",
      render: (r) => <span className="font-mono text-xs text-ink-soft">{formatDate(r.submissionTime)}</span>,
    },
    {
      header: "File",
      render: (r) =>
        r.filePath ? (
          <a
            href={fileUrl(r.filePath)}
            target="_blank"
            rel="noreferrer"
            className="inline-flex items-center gap-1 text-xs text-brass hover:underline"
          >
            <Paperclip size={12} /> View
          </a>
        ) : (
          <span className="text-xs text-ink-soft/40">—</span>
        ),
    },
  ];

  function openCreate() {
    setEditing(null);
    setCreateAssignmentId("");
    setCreateStatusId(pendingStatusId());
    setFormError(null);
    setDrawerOpen(true);
  }

  function openEdit(row: SubmissionAssignment) {
    if (isStudentView && row.studentId !== session?.userId) {
      alert("You can only edit your own submission.");
      return;
    }
    if (isStudentView && isConfirmed(row)) {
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
    if (isStudentView && row.studentId !== session?.userId) {
      alert("You can only remove your own submission.");
      return;
    }
    if (isStudentView && isConfirmed(row)) {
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

    const assignmentId = Number(fd.get("AssignmentId") ?? editing?.assignmentId ?? 0);
    const assignmentLimit = assignments.find((assignment) => assignment.id === assignmentId)?.mark;
    const rawMarksValue = String(fd.get("Marks") ?? "");
    const parsedMarksValue = Number(rawMarksValue);

    if (!Number.isNaN(parsedMarksValue) && assignmentLimit != null && parsedMarksValue > assignmentLimit) {
      setFormError(`Marks cannot be greater than the assignment limit (${assignmentLimit}).`);
      setSaving(false);
      return;
    }

    if (editing) {
      fd.set("Id", String(editing.id));
      fd.set("AssignmentId", String(fd.get("AssignmentId") ?? editing.assignmentId));
      fd.set("StudentId", String(fd.get("StudentId") ?? session?.userId ?? editing.studentId));

      const rawStatusValue = String(fd.get("StatusId") ?? "");
      const parsedStatusId = Number(rawStatusValue);
      const statusIdFromName = statuses.find((status) => (status.name || "").toLowerCase() === rawStatusValue.trim().toLowerCase())?.id;

      if (rawStatusValue && !Number.isNaN(parsedStatusId)) {
        fd.set("StatusId", String(parsedStatusId));
      } else if (statusIdFromName) {
        fd.set("StatusId", String(statusIdFromName));
      } else {
        fd.set("StatusId", String(editing.statusId ?? 0));
      }

      if (rawMarksValue && !Number.isNaN(parsedMarksValue)) {
        fd.set("Marks", String(parsedMarksValue));
      } else if (!rawMarksValue || rawMarksValue === "") {
        fd.set("Marks", String(editing.marks ?? 0));
      }
    } else if (isStudentView) {
      fd.set("StudentId", String(session?.userId ?? ""));
    }

    try {
      if (editing) {
        await api.submissions.update(fd);
      } else {
        await api.submissions.create(fd);
      }
      setDrawerOpen(false);
      const pendingStatus = statuses.find((status) => (status.name || "").toLowerCase() === "pending");
      setCreateStatusId(pendingStatus ? String(pendingStatus.id) : "");
      await refresh();
    } catch (e) {
      setFormError(e instanceof ApiError ? e.message : "Could not save this submission.");
    } finally {
      setSaving(false);
    }
  }

  if (isStudentView) {
    return (
      <div>
        <PageHeader
          eyebrow="Coursework"
          title="My Submissions"
          description="Submit work and view your submissions."
          action={
            <Button onClick={openCreate}>
              <Plus size={15} /> Submit work
            </Button>
          }
        />

        {error && <ErrorBanner message={error} />}

        <div className="p-6">
          <section>
            <h2 className="text-lg font-semibold mb-4">Your submissions</h2>
            {loading ? (
              <Loading />
            ) : (
              <Table
                columns={columns}
                rows={visibleRows}
                onEdit={openEdit}
                onDelete={handleDelete}
                emptyLabel="You have not submitted anything yet."
              />
            )}
          </section>
        </div>

        <Drawer
          open={drawerOpen}
          onClose={() => setDrawerOpen(false)}
          eyebrow={editing ? "Amend Entry" : "New Entry"}
          title={editing ? "Edit submission" : "File a submission"}
        >
          <form onSubmit={handleSubmit}>
            <SelectField label="Assignment" name="AssignmentId" required value={createAssignmentId} onChange={(e) => setCreateAssignmentId(e.target.value)}>
              <option value="">Select…</option>
              {assignments.map((a) => (
                <option key={a.id} value={a.id}>
                  {a.title}
                </option>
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

            <SelectField
              label="Status"
              name="StatusId"
              value={createStatusId}
              onChange={(e) => setCreateStatusId(e.target.value)}
            >
              <option value="">Select…</option>
              {statuses.map((s) => (
                <option key={s.id} value={s.id}>
                  {s.name}
                </option>
              ))}
            </SelectField>

            {formError && <p className="text-sm text-rust mb-4">{formError}</p>}

            <div className="flex items-center gap-2 mt-2 pt-4 rule-strong border-t">
              <Button type="submit" disabled={saving}>
                {saving ? "Saving…" : editing ? "Save changes" : "File submission"}
              </Button>
              <Button type="button" variant="ghost" onClick={() => setDrawerOpen(false)}>
                Cancel
              </Button>
            </div>
          </form>
        </Drawer>
      </div>
    );
  }

  // Teacher/Admin view (unchanged)
  return (
    <div>
      <PageHeader
        eyebrow="Coursework"
        title="Submissions"
        description="Student submissions, graded and locked once confirmed."
        action={
          <Button onClick={openCreate}>
            <Plus size={15} /> New submission
          </Button>
        }
      />

      {error && <ErrorBanner message={error} />}
      {loading ? (
        <Loading />
      ) : (
        !error && (
          <Table
            columns={columns}
            rows={visibleRows}
            onEdit={isTeacherView ? openEdit : undefined}
            onDelete={isTeacherView ? handleDelete : undefined}
            emptyLabel={"No submissions filed yet."}
          />
        )
      )}

      <Drawer
        open={drawerOpen}
        onClose={() => setDrawerOpen(false)}
        eyebrow={editing ? "Amend Entry" : "New Entry"}
        title={editing ? "Edit submission" : "File a submission"}
      >
        <form onSubmit={handleSubmit}>
          <SelectField label="Assignment" name="AssignmentId" required value={createAssignmentId} onChange={(e) => setCreateAssignmentId(e.target.value)}>
            <option value="">Select…</option>
            {assignments.map((a) => (
              <option key={a.id} value={a.id}>
                {a.title}
              </option>
            ))}
          </SelectField>
          <SelectField
            label="Student"
            name="StudentId"
            required
            defaultValue={editing?.studentId ?? (isStudentView ? session?.userId ?? "" : "")}
            disabled={isStudentView}
          >
            <option value="">Select…</option>
            {users.map((u) => (
              <option key={u.id} value={u.id}>
                {u.name}
              </option>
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

          {editing && !isStudentView && (
            <p className="text-xs text-ink-soft/50 -mt-3 mb-5">Leave blank to keep the current file.</p>
          )}
          {editing && isStudentView && (
            <p className="text-xs text-ink-soft/50 -mt-3 mb-5">Choose a new file to replace the current submission.</p>
          )}
          {!editing && <FileField label="Submission file" name="File" required />}
          {editing && <FileField label="Submission file" name="File" />}

          <SelectField
            label="Status"
            name="StatusId"
            value={createStatusId}
            onChange={(e) => setCreateStatusId(e.target.value)}
          >
            <option value="">Select…</option>
            {statuses.map((s) => (
              <option key={s.id} value={s.id}>
                {s.name}
              </option>
            ))}
          </SelectField>

          {editing && (currentRole as string) !== "student" && (
            <>
              <TextField
                label="Marks"
                name="Marks"
                type="number"
                defaultValue={editing.marks ?? ""}
                placeholder="85"
                max={assignments.find((assignment) => assignment.id === editing.assignmentId)?.mark ?? undefined}
              />
            </>
          )}

          {editing && isStudentView && editing.marks != null && (
            <div className="-mt-2 mb-4 rounded border border-rule-strong bg-transparent px-3 py-2">
              <p className="text-[10px] uppercase tracking-[0.2em] text-ink-soft/60">Current mark</p>
              <p className="mt-1 text-sm font-medium text-ink">{editing.marks}</p>
            </div>
          )}

          {formError && <p className="text-sm text-rust mb-4">{formError}</p>}

          <div className="flex items-center gap-2 mt-2 pt-4 rule-strong border-t">
            <Button type="submit" disabled={saving}>
              {saving ? "Saving…" : editing ? "Save changes" : "File submission"}
            </Button>
            <Button type="button" variant="ghost" onClick={() => setDrawerOpen(false)}>
              Cancel
            </Button>
          </div>
          {!editing && (
            <p className="flex items-center gap-1.5 text-xs text-ink-soft/50 mt-4">
              <Lock size={12} /> Submission time is stamped by the server, not editable here.
            </p>
          )}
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
