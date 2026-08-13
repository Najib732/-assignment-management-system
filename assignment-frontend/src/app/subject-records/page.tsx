"use client";

import { useEffect, useState } from "react";
import ResourceManager, { FieldDef } from "@/components/ResourceManager";
import { api } from "@/lib/api";
import { SubjectRecord, Subject, SchoolClass, AcademicYear } from "@/lib/types";
import { Column } from "@/components/Table";

export default function SubjectRecordsPage() {
  const [subjects, setSubjects] = useState<Subject[]>([]);
  const [classes, setClasses] = useState<SchoolClass[]>([]);
  const [years, setYears] = useState<AcademicYear[]>([]);

  useEffect(() => {
    api.subjects.list().then(setSubjects).catch(() => setSubjects([]));
    api.classes.list().then(setClasses).catch(() => setClasses([]));
    api.academicYears.list().then(setYears).catch(() => setYears([]));
  }, []);

  const nameOf = (list: { id: number }[], id: number | undefined, key: string) =>
    (list.find((x) => x.id === id) as unknown as Record<string, unknown>)?.[key]?.toString() ?? "—";

  const columns: Column<SubjectRecord>[] = [
    { header: "ID", render: (r) => <span className="font-mono text-xs text-ink-soft/60">#{r.id}</span> },
    { header: "Subject", render: (r) => nameOf(subjects, r.subjectId, "name") },
    { header: "Class", render: (r) => nameOf(classes, r.classId, "name") },
    { header: "Year", render: (r) => nameOf(years, r.academicYearId, "year") },
  ];

  const fields: FieldDef<SubjectRecord>[] = [
    {
      name: "subjectId",
      label: "Subject",
      type: "select",
      required: true,
      options: subjects.map((s) => ({ value: s.id, label: s.name })),
    },
    {
      name: "classId",
      label: "Class",
      type: "select",
      options: classes.map((c) => ({ value: c.id, label: c.name })),
    },
    {
      name: "academicYearId",
      label: "Academic year",
      type: "select",
      options: years.map((y) => ({ value: y.id, label: String(y.year) })),
    },
  ];

  return (
    <ResourceManager
      eyebrow="Academic Records"
      title="Subject Records"
      description="Links a subject to a class within a given academic year."
      itemLabel="subject record"
      columns={columns}
      fields={fields}
      load={() => api.subjectRecords.list()}
      save={(values, editing) =>
        editing ? api.subjectRecords.update({ ...values, id: editing.id }) : api.subjectRecords.create(values)
      }
      remove={(row) => api.subjectRecords.remove(row.id)}
    />
  );
}
