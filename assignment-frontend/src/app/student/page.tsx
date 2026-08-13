"use client";

import { useEffect, useState } from "react";
import { api } from "@/lib/api";
import Link from "next/link";

export default function StudentHome() {
  const [assignments, setAssignments] = useState<any[]>([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    let mounted = true;
    async function load() {
      try {
        const list = await api.assignments.list();
        if (mounted) setAssignments(list || []);
      } catch (e) {
        console.error(e);
      } finally {
        if (mounted) setLoading(false);
      }
    }
    load();
    return () => {
      mounted = false;
    };
  }, []);

  if (loading) return <div className="p-6">Loading assignments…</div>;

  return (
    <div className="p-6">
      <h1 className="text-2xl font-bold mb-4">Student Dashboard</h1>
      <p className="mb-4">Here are your assignments. You can view and submit from this page.</p>

      {assignments.length === 0 ? (
        <div>No assignments available.</div>
      ) : (
        <ul className="space-y-3">
          {assignments.map((a) => (
            <li key={a.id} className="border p-3 rounded">
              <div className="flex justify-between items-center">
                <div>
                  <div className="font-semibold">{a.title || a.name || `Assignment ${a.id}`}</div>
                  <div className="text-sm text-gray-500">Due: {a.dueDate ?? '—'}</div>
                </div>
                <div className="flex items-center gap-3">
                  <Link href={`/student/submissions?assignmentId=${a.id}`} className="text-brass">
                    Submit
                  </Link>
                  <Link href="/student/submissions" className="text-ink-soft text-sm">Manage submissions</Link>
                </div>
              </div>
            </li>
          ))}
        </ul>
      )}
    </div>
  );
}
