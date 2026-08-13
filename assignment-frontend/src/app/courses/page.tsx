"use client";

import { useEffect, useState } from "react";
import ResourceManager, { FieldDef } from "@/components/ResourceManager";
import { api } from "@/lib/api";
import { Course, CourseType } from "@/lib/types";
import { Column } from "@/components/Table";

export default function CoursesPage() {
  const [courseTypes, setCourseTypes] = useState<CourseType[]>([]);

  useEffect(() => {
    api.courseTypes
      .list()
      .then(setCourseTypes)
      .catch(() => setCourseTypes([]));
  }, []);

  const typeName = (id?: number) => courseTypes.find((c) => c.id === id)?.typeName ?? "—";

  const columns: Column<Course>[] = [
    { header: "ID", render: (r) => <span className="font-mono text-xs text-ink-soft/60">#{r.id}</span> },
    { header: "Course", render: (r) => <span className="font-display text-base">{r.name}</span> },
    { header: "Type", render: (r) => <span className="text-sm text-ink-soft">{typeName(r.courseTypeId)}</span> },
  ];

  const fields: FieldDef<Course>[] = [
    { name: "name", label: "Course name", type: "text", required: true, placeholder: "Algebra I" },
    {
      name: "courseTypeId",
      label: "Course type",
      type: "select",
      options: courseTypes.map((c) => ({ value: c.id, label: c.typeName })),
    },
  ];

  return (
    <ResourceManager
      eyebrow="Academic Records"
      title="Courses"
      description="Courses of study offered under each course type."
      itemLabel="course"
      columns={columns}
      fields={fields}
      load={() => api.courses.list()}
      save={(values, editing) => (editing ? api.courses.update(editing.id, values) : api.courses.create(values))}
      remove={(row) => api.courses.remove(row.id)}
    />
  );
}
