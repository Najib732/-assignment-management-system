"use client";

import { useEffect, useState } from "react";
import Link from "next/link";
import { ArrowUpRight } from "lucide-react";
import { api, ApiError } from "@/lib/api";
import { getCurrentSession } from "@/lib/auth";
import { Assignment, AssignmentStatus, SubmissionAssignment, User } from "@/lib/types";
import { ErrorBanner, Loading } from "@/components/States";
import StatusStamp from "@/components/StatusStamp";

const today = new Date();

export default function DashboardPage() {
  const session = getCurrentSession();
  const isStudent = session?.role === "student";

  const [assignments, setAssignments] = useState<Assignment[]>([]);
  const [submissions, setSubmissions] = useState<SubmissionAssignment[]>([]);
  const [statuses, setStatuses] = useState<AssignmentStatus[]>([]);
  const [users, setUsers] = useState<User[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    Promise.all([
      api.assignments.list(),
      api.submissions.list(),
      api.assignmentStatuses.list(),
      api.users.list(),
    ])
      .then(([a, s, st, u]) => {
        setAssignments(a);
        setSubmissions(s);
        setStatuses(st);
        setUsers(u);
      })
      .catch((e) => setError(e instanceof ApiError ? e.message : "The connection could not be established."))
      .finally(() => setLoading(false));
  }, []);

  const statusName = (id: number) => statuses.find((s) => s.id === id)?.name;
  const userName = (id: number) => users.find((u) => u.id === id)?.name ?? `#${id}`;
  const assignmentTitle = (id: number) => assignments.find((a) => a.id === id)?.title ?? `#${id}`;

  const pendingCount = submissions.filter((s) => (statusName(s.statusId) || "").toLowerCase() === "pending").length;
  const confirmedCount = submissions.filter((s) => (statusName(s.statusId) || "").toLowerCase() === "confirmed").length;
  const upcoming = assignments
    .filter((a) => new Date(a.deadline).getTime() > today.getTime())
    .sort((a, b) => new Date(a.deadline).getTime() - new Date(b.deadline).getTime())[0];

  const recentSubmissions = [...submissions]
    .sort((a, b) => new Date(b.submissionTime ?? 0).getTime() - new Date(a.submissionTime ?? 0).getTime())
    .slice(0, 6);

  return (
    <div>
      {/* Cover / hero */}
      <div className="px-8 pt-12 pb-8 rule-strong border-b">
        <p className="eyebrow text-brass">
          {today.toLocaleDateString(undefined, { weekday: "long", year: "numeric", month: "long", day: "numeric" })}
        </p>
        <h1 className="font-display text-5xl mt-2 leading-[1.05]">
          The Register.
          <br />
          <span className="text-ink-soft/50">Kept, not just stored.</span>
        </h1>
        <p className="text-sm text-ink-soft/70 mt-4 max-w-lg">
          A single ledger for everything set, submitted, and signed off across your classes — assignments on the
          left page, submissions on the right, nothing editable once it's confirmed.
        </p>
      </div>

      {error && <ErrorBanner message={error} />}

      {loading ? (
        <Loading label="Opening the ledger…" />
      ) : (
        !error && (
          <>
            {/* Tallies */}
            <div className="grid grid-cols-2 md:grid-cols-4 rule-strong border-b divide-x divide-rule">
              <Tally label="Assignments set" value={assignments.length} href="/assignments" />
              <Tally label="Submissions filed" value={submissions.length} href="/submissions" />
              <Tally label="Awaiting review" value={pendingCount} href="/submissions" accent="brass" />
              <Tally label="Confirmed & locked" value={confirmedCount} href="/submissions" accent="sage" />
            </div>

            <div className="grid md:grid-cols-5">
              {/* Recent entries */}
              <div className="md:col-span-3 rule-strong md:border-r">
                <div className="px-8 pt-8 pb-3 flex items-center justify-between">
                  <p className="eyebrow text-ink-soft/60">Recent Submissions</p>
                  <Link href="/submissions" className="text-xs text-brass hover:underline inline-flex items-center gap-1">
                    Open ledger <ArrowUpRight size={12} />
                  </Link>
                </div>
                {recentSubmissions.length === 0 ? (
                  <p className="px-8 pb-10 text-sm text-ink-soft/50">Nothing filed yet this term.</p>
                ) : (
                  <ul>
                    {recentSubmissions.map((s) => (
                      <li key={s.id} className="px-8 py-3.5 rule border-t flex items-center justify-between gap-4">
                        <div className="min-w-0">
                          <p className="text-sm truncate">{assignmentTitle(s.assignmentId)}</p>
                          <p className="text-xs text-ink-soft/50">{userName(s.studentId)}</p>
                        </div>
                        <StatusStamp name={statusName(s.statusId)} />
                      </li>
                    ))}
                  </ul>
                )}
              </div>

              {/* Next deadline + shortcuts */}
              <div className="md:col-span-2">
                <div className="px-8 pt-8 pb-4">
                  <p className="eyebrow text-ink-soft/60 mb-3">Next Deadline</p>
                  {upcoming ? (
                    <div className="card p-5">
                      <p className="font-display text-lg leading-snug">{upcoming.title}</p>
                      <p className="text-xs font-mono text-ink-soft/60 mt-2">
                        Due{" "}
                        {new Date(upcoming.deadline).toLocaleString(undefined, {
                          dateStyle: "medium",
                          timeStyle: "short",
                        })}
                      </p>
                    </div>
                  ) : (
                    <p className="text-sm text-ink-soft/50">Nothing on the calendar.</p>
                  )}
                </div>

                {!isStudent && (
                  <div className="px-8 pt-4 pb-10 rule-strong border-t">
                    <p className="eyebrow text-ink-soft/60 mb-3">Quick Filing</p>
                    <div className="flex flex-col gap-2">
                      <ShortcutLink href="/assignments" label="Set a new assignment" />
                      <ShortcutLink href="/submissions" label="File a submission" />
                    </div>
                  </div>
                )}
              </div>
            </div>
          </>
        )
      )}
    </div>
  );
}

function Tally({
  label,
  value,
  href,
  accent,
}: {
  label: string;
  value: number;
  href: string;
  accent?: "brass" | "sage";
}) {
  const color = accent === "brass" ? "text-brass" : accent === "sage" ? "text-sage" : "text-ink";
  return (
    <Link href={href} className="px-8 py-7 hover:bg-brass-soft/10 transition-colors block">
      <p className={`font-display text-4xl ${color}`}>{value}</p>
      <p className="eyebrow text-ink-soft/50 mt-1.5">{label}</p>
    </Link>
  );
}

function ShortcutLink({ href, label }: { href: string; label: string }) {
  return (
    <Link
      href={href}
      className="flex items-center justify-between px-4 py-2.5 border border-rule-strong text-sm hover:border-brass hover:text-brass transition-colors"
    >
      {label}
      <ArrowUpRight size={14} />
    </Link>
  );
}
