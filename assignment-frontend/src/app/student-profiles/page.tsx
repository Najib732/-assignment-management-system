"use client";

import { useEffect, useState } from "react";
import ResourceManager, { FieldDef } from "@/components/ResourceManager";
import { api } from "@/lib/api";
import { StudentAcademicProfile, User, AcademicYear, SchoolClass, Section } from "@/lib/types";
import { Column } from "@/components/Table";

export default function StudentProfilesPage() {
  const [users, setUsers] = useState<User[]>([]);
  const [years, setYears] = useState<AcademicYear[]>([]);
  const [classes, setClasses] = useState<SchoolClass[]>([]);
  const [sections, setSections] = useState<Section[]>([]);

  useEffect(() => {
    api.users.list().then(setUsers).catch(() => setUsers([]));
    api.academicYears.list().then(setYears).catch(() => setYears([]));
    api.classes.list().then(setClasses).catch(() => setClasses([]));
    api.sections.list().then(setSections).catch(() => setSections([]));
  }, []);

  const userName = (id: number) => users.find((u) => u.id === id)?.name ?? `User #${id}`;
  const yearName = (id: number) => years.find((y) => y.id === id)?.year ?? "—";
  const className = (id?: number) => classes.find((c) => c.id === id)?.name ?? "—";
  const sectionName = (id?: number) => sections.find((s) => s.id === id)?.name ?? "—";

  const columns: Column<StudentAcademicProfile>[] = [
    { header: "ID", render: (r) => <span className="font-mono text-xs text-ink-soft/60">#{r.id}</span> },
    { header: "Student", render: (r) => <span className="font-display text-base">{userName(r.userId)}</span> },
    { header: "Year", render: (r) => String(yearName(r.academicYearId)) },
    { header: "Class", render: (r) => className(r.classId) },
    { header: "Section", render: (r) => sectionName(r.sectionId) },
  ];

  const fields: FieldDef<StudentAcademicProfile>[] = [
    {
      name: "userId",
      label: "Student",
      type: "select",
      required: true,
      options: users
        .filter((u) => (u.userTypeName || "").toLowerCase().includes("student"))
        .map((u) => ({ value: u.id, label: u.name })),
    },
    {
      name: "academicYearId",
      label: "Academic year",
      type: "select",
      required: true,
      options: years.map((y) => ({ value: y.id, label: String(y.year) })),
    },
    {
      name: "classId",
      label: "Class",
      type: "select",
      options: classes.map((c) => ({ value: c.id, label: c.name })),
    },
    {
      name: "sectionId",
      label: "Section",
      type: "select",
      options: sections.map((s) => ({ value: s.id, label: s.name })),
    },
  ];

  return (
    <ResourceManager
      eyebrow="People"
      title="Student Academic Profiles"
      description="Places a student within a class and section for a given academic year."
      itemLabel="student profile"
      columns={columns}
      fields={fields}
      load={() => api.studentProfiles.list()}
      save={(values, editing) =>
        editing ? api.studentProfiles.update({ ...values, id: editing.id }) : api.studentProfiles.create(values)
      }
      remove={(row) => api.studentProfiles.remove(row.id)}
    />
  );
}
