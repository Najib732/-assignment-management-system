"use client";

import { useEffect, useState } from "react";
import ResourceManager, { FieldDef } from "@/components/ResourceManager";
import { api } from "@/lib/api";
import { TeacherAcademicProfile, User, AcademicYear } from "@/lib/types";
import { Column } from "@/components/Table";

export default function TeacherProfilesPage() {
  const [users, setUsers] = useState<User[]>([]);
  const [years, setYears] = useState<AcademicYear[]>([]);

  useEffect(() => {
    api.users.list().then(setUsers).catch(() => setUsers([]));
    api.academicYears.list().then(setYears).catch(() => setYears([]));
  }, []);

  const userName = (id: number) => users.find((u) => u.id === id)?.name ?? `User #${id}`;
  const yearName = (id: number) => years.find((y) => y.id === id)?.year ?? "—";

  const columns: Column<TeacherAcademicProfile>[] = [
    { header: "ID", render: (r) => <span className="font-mono text-xs text-ink-soft/60">#{r.id}</span> },
    { header: "Teacher", render: (r) => <span className="font-display text-base">{userName(r.userId)}</span> },
    { header: "Year", render: (r) => String(yearName(r.academicYearId)) },
  ];

  const fields: FieldDef<TeacherAcademicProfile>[] = [
    {
      name: "userId",
      label: "Teacher",
      type: "select",
      required: true,
      options: users
        .filter((u) => (u.userTypeName || "").toLowerCase().includes("teacher"))
        .map((u) => ({ value: u.id, label: u.name })),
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
      eyebrow="People"
      title="Teacher Academic Profiles"
      description="Records which academic year a teacher is actively assigned to."
      itemLabel="teacher profile"
      columns={columns}
      fields={fields}
      load={() => api.teacherProfiles.list()}
      save={(values, editing) =>
        editing ? api.teacherProfiles.update({ ...values, id: editing.id }) : api.teacherProfiles.create(values)
      }
      remove={(row) => api.teacherProfiles.remove(row.id)}
    />
  );
}
