"use client";

import { useEffect, useState, useCallback } from "react";
import { Plus } from "lucide-react";
import PageHeader from "./PageHeader";
import Button from "./Button";
import Table, { Column } from "./Table";
import Drawer from "./Drawer";
import { TextField, SelectField, TextAreaField } from "./Field";
import { Loading, ErrorBanner } from "./States";
import { ApiError } from "@/lib/api";

export type FieldDef<T> = {
  name: keyof T & string;
  label: string;
  type: "text" | "number" | "select" | "textarea";
  required?: boolean;
  options?: { value: number | string; label: string }[];
  placeholder?: string;
};

type Row = { id: number };

export default function ResourceManager<T extends Row>({
  eyebrow,
  title,
  description,
  columns,
  fields,
  load,
  save,
  remove,
  itemLabel = "entry",
  skipPrefillOnEdit = [],
}: {
  eyebrow: string;
  title: string;
  description?: string;
  columns: Column<T>[];
  fields: FieldDef<T>[];
  load: () => Promise<T[]>;
  save: (values: Record<string, unknown>, editing: T | null) => Promise<unknown>;
  remove: (row: T) => Promise<void>;
  itemLabel?: string;
  skipPrefillOnEdit?: string[];
}) {
  const [rows, setRows] = useState<T[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [drawerOpen, setDrawerOpen] = useState(false);
  const [editing, setEditing] = useState<T | null>(null);
  const [formValues, setFormValues] = useState<Record<string, unknown>>({});
  const [saving, setSaving] = useState(false);
  const [formError, setFormError] = useState<string | null>(null);

  const refresh = useCallback(async () => {
    setLoading(true);
    setError(null);
    try {
      const data = await load();
      setRows(data);
    } catch (e) {
      setError(e instanceof ApiError ? e.message : "The connection could not be established.");
    } finally {
      setLoading(false);
    }
  }, [load]);

  useEffect(() => {
    refresh();
  }, [refresh]);

  function openCreate() {
    setEditing(null);
    const initial: Record<string, unknown> = {};
    fields.forEach((f) => (initial[f.name] = ""));
    setFormValues(initial);
    setFormError(null);
    setDrawerOpen(true);
  }

  function openEdit(row: T) {
    setEditing(row);
    const initial: Record<string, unknown> = {};
    fields.forEach((f) => (initial[f.name] = skipPrefillOnEdit.includes(f.name) ? "" : (row[f.name] ?? "")));
    setFormValues(initial);
    setFormError(null);
    setDrawerOpen(true);
  }

  async function handleDelete(row: T) {
    if (!confirm(`Remove this ${itemLabel} from the register? This cannot be undone.`)) return;
    try {
      await remove(row);
      await refresh();
    } catch (e) {
      alert(e instanceof ApiError ? e.message : "Delete failed.");
    }
  }

  async function handleSubmit(e: React.FormEvent) {
    e.preventDefault();
    setSaving(true);
    setFormError(null);
    try {
      const payload: Record<string, unknown> = {};
      for (const f of fields) {
        const raw = formValues[f.name];
        payload[f.name] = f.type === "number" || f.type === "select" ? (raw === "" ? null : Number(raw)) : raw;
      }
      await save(payload, editing);
      setDrawerOpen(false);
      await refresh();
    } catch (e) {
      setFormError(e instanceof ApiError ? e.message : "Could not save this entry.");
    } finally {
      setSaving(false);
    }
  }

  return (
    <div>
      <PageHeader
        eyebrow={eyebrow}
        title={title}
        description={description}
        action={
          <Button onClick={openCreate}>
            <Plus size={15} /> New {itemLabel}
          </Button>
        }
      />

      {error && <ErrorBanner message={error} />}
      {loading ? <Loading /> : !error && <Table columns={columns} rows={rows} onEdit={openEdit} onDelete={handleDelete} />}

      <Drawer
        open={drawerOpen}
        onClose={() => setDrawerOpen(false)}
        eyebrow={editing ? "Amend Entry" : "New Entry"}
        title={editing ? `Edit ${itemLabel}` : `Register ${itemLabel}`}
      >
        <form onSubmit={handleSubmit}>
          {fields.map((f) => {
            const value = (formValues[f.name] as string | number | undefined) ?? "";
            if (f.type === "select") {
              return (
                <SelectField
                  key={f.name}
                  label={f.label}
                  required={f.required}
                  value={value}
                  onChange={(e) => setFormValues((v) => ({ ...v, [f.name]: e.target.value }))}
                >
                  <option value="">Select…</option>
                  {f.options?.map((opt) => (
                    <option key={opt.value} value={opt.value}>
                      {opt.label}
                    </option>
                  ))}
                </SelectField>
              );
            }
            if (f.type === "textarea") {
              return (
                <TextAreaField
                  key={f.name}
                  label={f.label}
                  required={f.required}
                  value={value}
                  placeholder={f.placeholder}
                  onChange={(e) => setFormValues((v) => ({ ...v, [f.name]: e.target.value }))}
                />
              );
            }
            return (
              <TextField
                key={f.name}
                label={f.label}
                required={f.required}
                type={f.type === "number" ? "number" : "text"}
                value={value}
                placeholder={f.placeholder}
                onChange={(e) => setFormValues((v) => ({ ...v, [f.name]: e.target.value }))}
              />
            );
          })}

          {formError && <p className="text-sm text-rust mb-4">{formError}</p>}

          <div className="flex items-center gap-2 mt-6 pt-4 rule-strong border-t">
            <Button type="submit" disabled={saving}>
              {saving ? "Saving…" : editing ? "Save changes" : "Add to register"}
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
