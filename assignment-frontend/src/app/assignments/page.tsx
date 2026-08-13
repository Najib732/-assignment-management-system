"use client";

import { useCallback, useEffect, useState } from "react";
import { Plus, Paperclip } from "lucide-react";
import PageHeader from "@/components/PageHeader";
import Button from "@/components/Button";
import Table, { Column } from "@/components/Table";
import Drawer from "@/components/Drawer";
import { TextField, SelectField, TextAreaField, FileField } from "@/components/Field";
import { Loading, ErrorBanner } from "@/components/States";
import { api, ApiError, fileUrl } from "@/lib/api";
import { getCurrentSession } from "@/lib/auth";
import { Assignment, User, SchoolClass, Section, AcademicYear } from "@/lib/types";

export default function AssignmentsPage() {
  const session = getCurrentSession();
  const currentRole = session?.role ?? "admin";
  const canManageAssignments = currentRole === "admin" || currentRole === "teacher";
  const isStudentView = currentRole === "student";
  const isTeacherView = currentRole === "teacher";

  const [rows, setRows] = useState<Assignment[]>([]);
  const [users, setUsers] = useState<User[]>([]);
  const [classes, setClasses] = useState<SchoolClass[]>([]);
  const [sections, setSections] = useState<Section[]>([]);
  const [years, setYears] = useState<AcademicYear[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  const [drawerOpen, setDrawerOpen] = useState(false);
  const [editing, setEditing] = useState<Assignment | null>(null);
  const [saving, setSaving] = useState(false);
  const [formError, setFormError] = useState<string | null>(null);

  const refresh = useCallback(async () => {
    setLoading(true);
    setError(null);
    try {
      setRows(await api.assignments.list());
    } catch (e) {
      setError(e instanceof ApiError ? e.message : "The connection could not be established.");
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => {
    refresh();
    api.users.list().then(setUsers).catch(() => setUsers([]));
    api.classes.list().then(setClasses).catch(() => setClasses([]));
    api.sections.list().then(setSections).catch(() => setSections([]));
    api.academicYears.list().then(setYears).catch(() => setYears([]));
  }, [refresh]);

  const visibleRows = isStudentView
    ? rows.filter((row) => row.classId && row.sectionId)
    : isTeacherView
      ? rows.filter((row) => row.teacherId === session?.userId)
      : rows;

  const nameOf = <T extends { id: number }>(list: T[], id: number, key: keyof T) =>
    list.find((x) => x.id === id)?.[key]?.toString() ?? `#${id}`;

  const columns: Column<Assignment>[] = [
    {
      header: "Title",
      render: (r) => (
        <div>
          <p className="font-display text-base leading-tight">{r.title}</p>
          <p className="text-xs text-ink-soft/60 mt-0.5">
            {nameOf(classes, r.classId, "name")} · {nameOf(sections, r.sectionId, "name")} ·{" "}
            {nameOf(years, r.yearId, "year")}
          </p>
        </div>
      ),
    },
    { header: "Teacher", render: (r) => <span className="text-sm text-ink-soft">{nameOf(users, r.teacherId, "name")}</span> },
    { header: "Mark", render: (r) => <span className="font-mono text-sm">{r.mark}</span> },
    {
      header: "Deadline",
      render: (r) => <span className="font-mono text-xs text-ink-soft">{formatDate(r.deadline)}</span>,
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
    setFormError(null);
    setDrawerOpen(true);
  }

  function openEdit(row: Assignment) {
    setEditing(row);
    setFormError(null);
    setDrawerOpen(true);
  }

  async function handleDelete(row: Assignment) {
    if (!confirm(`Remove "${row.title}" and its submissions record from the ledger?`)) return;
    try {
      await api.assignments.remove(row.id);
      await refresh();
    } catch (e) {
      alert(e instanceof ApiError ? e.message : "Delete failed.");
    }
  }

  async function handleSubmit(e: React.FormEvent<HTMLFormElement>) {
    e.preventDefault();
    setSaving(true);
    setFormError(null);
    const formEl = e.currentTarget;
    const fd = new FormData(formEl);
    if (editing) fd.set("Id", String(editing.id));

    try {
      if (editing) {
        await api.assignments.update(fd);
      } else {
        await api.assignments.create(fd);
      }
      setDrawerOpen(false);
      await refresh();
    } catch (e) {
      setFormError(e instanceof ApiError ? e.message : "Could not save this assignment.");
    } finally {
      setSaving(false);
    }
  }

  return (
    <div>
      <PageHeader
        eyebrow="Coursework"
        title="Assignments"
        description="Work set by teachers for a class, section, and academic year."
        action={
          canManageAssignments ? (
            <Button onClick={openCreate}>
              <Plus size={15} /> New assignment
            </Button>
          ) : undefined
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
            onEdit={canManageAssignments ? openEdit : undefined}
            onDelete={canManageAssignments ? handleDelete : undefined}
            emptyLabel={isStudentView ? "No assignments are available for your class yet." : "No assignments set yet."}
          />
        )
      )}

      <Drawer
        open={drawerOpen}
        onClose={() => setDrawerOpen(false)}
        eyebrow={editing ? "Amend Entry" : "New Entry"}
        title={editing ? "Edit assignment" : "Set an assignment"}
      >
        <form onSubmit={handleSubmit}>
          <TextField label="Title" name="Title" required defaultValue={editing?.title} placeholder="Chapter 4 Problem Set" />
          <TextAreaField
            label="Description"
            name="Description"
            defaultValue={editing?.description}
            placeholder="Optional instructions for students"
          />
          <SelectField label="Teacher" name="TeacherId" required defaultValue={editing?.teacherId ?? (isTeacherView ? session?.userId : "")}>
            <option value="">Select…</option>
            {users
              .filter((u) => (u.userTypeName || "").toLowerCase().includes("teacher"))
              .map((u) => (
                <option key={u.id} value={u.id}>
                  {u.name}
                </option>
              ))}
          </SelectField>
          <SelectField label="Class" name="ClassId" required defaultValue={editing?.classId ?? ""}>
            <option value="">Select…</option>
            {classes.map((c) => (
              <option key={c.id} value={c.id}>
                {c.name}
              </option>
            ))}
          </SelectField>
          <SelectField label="Section" name="SectionId" required defaultValue={editing?.sectionId ?? ""}>
            <option value="">Select…</option>
            {sections.map((s) => (
              <option key={s.id} value={s.id}>
                {s.name}
              </option>
            ))}
          </SelectField>
          <SelectField label="Academic year" name="YearId" required defaultValue={editing?.yearId ?? ""}>
            <option value="">Select…</option>
            {years.map((y) => (
              <option key={y.id} value={y.id}>
                {y.year}
              </option>
            ))}
          </SelectField>
          <TextField label="Mark" name="Mark" type="number" required defaultValue={editing?.mark} placeholder="100" />
          <TextField
            label="Deadline"
            name="Deadline"
            type="datetime-local"
            required
            defaultValue={editing?.deadline ? toLocalInput(editing.deadline) : undefined}
          />
          {editing && editing.filePath && (
            <div className="-mt-2 mb-4 rounded border border-brass-soft bg-brass-soft/10 px-3 py-2">
              <p className="text-[10px] uppercase tracking-[0.2em] text-ink-soft/60">Current file</p>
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
          <FileField label="Assignment file" name="File" required={!editing} />
          {editing && <p className="text-xs text-ink-soft/50 -mt-3 mb-5">Leave blank to keep the current file.</p>}

          {formError && <p className="text-sm text-rust mb-4">{formError}</p>}

          <div className="flex items-center gap-2 mt-2 pt-4 rule-strong border-t">
            <Button type="submit" disabled={saving}>
              {saving ? "Saving…" : editing ? "Save changes" : "Post assignment"}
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

function formatDate(iso: string) {
  if (!iso) return "—";
  const d = new Date(iso);
  if (isNaN(d.getTime())) return iso;
  return d.toLocaleString(undefined, { dateStyle: "medium", timeStyle: "short" });
}

function toLocalInput(iso: string) {
  const d = new Date(iso);
  if (isNaN(d.getTime())) return "";
  const pad = (n: number) => String(n).padStart(2, "0");
  return `${d.getFullYear()}-${pad(d.getMonth() + 1)}-${pad(d.getDate())}T${pad(d.getHours())}:${pad(d.getMinutes())}`;
}
