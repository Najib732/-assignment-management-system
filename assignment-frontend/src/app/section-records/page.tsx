"use client";

import { useEffect, useState } from "react";
import ResourceManager, { FieldDef } from "@/components/ResourceManager";
import { api } from "@/lib/api";
import { SectionRecord, Section, SchoolClass, AcademicYear } from "@/lib/types";
import { Column } from "@/components/Table";

export default function SectionRecordsPage() {
  const [sections, setSections] = useState<Section[]>([]);
  const [classes, setClasses] = useState<SchoolClass[]>([]);
  const [years, setYears] = useState<AcademicYear[]>([]);

  useEffect(() => {
    api.sections.list().then(setSections).catch(() => setSections([]));
    api.classes.list().then(setClasses).catch(() => setClasses([]));
    api.academicYears.list().then(setYears).catch(() => setYears([]));
  }, []);

  const nameOf = (list: { id: number }[], id: number, key: string) =>
    (list.find((x) => x.id === id) as unknown as Record<string, unknown>)?.[key]?.toString() ?? "—";

  const columns: Column<SectionRecord>[] = [
    { header: "ID", render: (r) => <span className="font-mono text-xs text-ink-soft/60">#{r.id}</span> },
    { header: "Section", render: (r) => nameOf(sections, r.sectionId, "name") },
    { header: "Class", render: (r) => nameOf(classes, r.classId, "name") },
    { header: "Year", render: (r) => nameOf(years, r.academicYearId, "year") },
  ];

  const fields: FieldDef<SectionRecord>[] = [
    {
      name: "sectionId",
      label: "Section",
      type: "select",
      required: true,
      options: sections.map((s) => ({ value: s.id, label: s.name })),
    },
    {
      name: "classId",
      label: "Class",
      type: "select",
      required: true,
      options: classes.map((c) => ({ value: c.id, label: c.name })),
    },
    {
      name: "academicYearId",
      label: "Academic year",
      type: "select",
      required: true,
      options: years.map((y) => ({ value: y.id, label: String(y.year) })),
    },
  ];

  return (
    <ResourceManager
      eyebrow="Academic Records"
      title="Section Records"
      description="Links a section to a class within a given academic year."
      itemLabel="section record"
      columns={columns}
      fields={fields}
      load={() => api.sectionRecords.list()}
      save={(values, editing) =>
        editing ? api.sectionRecords.update(editing.id, values) : api.sectionRecords.create(values)
      }
      remove={(row) => api.sectionRecords.remove(row.id)}
    />
  );
}
