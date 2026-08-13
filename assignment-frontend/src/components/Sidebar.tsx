"use client";

import Link from "next/link";
import { useEffect, useState } from "react";
import { usePathname } from "next/navigation";
import {
  FileStack,
  UploadCloud,
  Users,
  GraduationCap,
  UserCog,
  CalendarRange,
  School,
  Rows3,
  BookOpen,
  Tags,
  ClipboardList,
  Contact,
} from "lucide-react";
import { UserBadge } from "@/components/AuthGate";
import { AppRole, getCurrentSession, subscribeToAuthChanges } from "@/lib/auth";

const groups: { label: string; items: { href: string; label: string; icon: React.ElementType; access?: AppRole[] }[] }[] = [
  {
    label: "Coursework",
    items: [
      { href: "/assignments", label: "Assignments", icon: FileStack, access: ["admin", "teacher", "student"] },
      { href: "/submissions", label: "Submissions", icon: UploadCloud, access: ["admin", "teacher", "student"] },
    ],
  },
  {
    label: "People",
    items: [
      { href: "/register", label: "Register User", icon: Users, access: ["admin"] },
      { href: "/users", label: "Users", icon: Users, access: ["admin"] },
      { href: "/student-profiles", label: "Student Profiles", icon: GraduationCap, access: ["admin"] },
      { href: "/teacher-profiles", label: "Teacher Profiles", icon: UserCog, access: ["admin"] },
    ],
  },
  {
    label: "Academic Records",
    items: [
      { href: "/academic-years", label: "Academic Years", icon: CalendarRange, access: ["admin"] },
      { href: "/classes", label: "Classes", icon: School, access: ["admin"] },
      { href: "/sections", label: "Sections", icon: Rows3, access: ["admin"] },
      { href: "/section-records", label: "Section Records", icon: ClipboardList, access: ["admin"] },
      { href: "/subjects", label: "Subjects", icon: BookOpen, access: ["admin"] },
      { href: "/subject-records", label: "Subject Records", icon: ClipboardList, access: ["admin"] },
    ],
  },
  {
    label: "System",
    items: [
      { href: "/user-types", label: "User Types", icon: Contact, access: ["admin"] },
      { href: "/assignment-statuses", label: "Statuses", icon: Tags, access: ["admin"] },
    ],
  },
];

export default function Sidebar() {
  const pathname = usePathname();
  // Resolve the role on the client only, so admin-only links (like Register User)
  // never appear for teachers/students — not even during server-side rendering.
  const [role, setRole] = useState<AppRole>("student");
  useEffect(() => {
    setRole(getCurrentSession()?.role ?? "student");
    const stop = subscribeToAuthChanges(() => setRole(getCurrentSession()?.role ?? "student"));
    return stop;
  }, []);

  const visibleGroups = groups
    .map((group) => ({
      ...group,
      items: group.items.filter((item) => !item.access || item.access.includes(role)),
    }))
    .filter((group) => group.items.length > 0);

  return (
    <aside className="relative tab-edge w-64 shrink-0 bg-ink text-paper flex flex-col">
      <div className="px-6 pt-8 pb-6 border-b border-ink-soft">
        <p className="eyebrow text-brass-soft">Vol. I — Academic Year</p>
        {role === "admin" && (
          <Link href="/" className="block w-fit">
            <h1 className="font-display text-2xl mt-1 leading-tight hover:text-brass transition-colors">The Register</h1>
          </Link>
        )}
        <p className="text-xs text-paper/60 mt-1">Assignment &amp; Submission Ledger</p>
      </div>

      <nav className="flex-1 overflow-y-auto py-4">
        {visibleGroups.map((group) => (
          <div key={group.label} className="mb-5">
            <p className="eyebrow px-6 mb-2 text-paper/40">{group.label}</p>
            <ul>
              {group.items.map((item) => {
                const active = pathname === item.href;
                const Icon = item.icon;
                return (
                  <li key={item.href}>
                    <Link
                      href={item.href}
                      className={`flex items-center gap-3 px-6 py-2 text-sm border-l-2 transition-colors ${
                        active
                          ? "border-brass bg-white/5 text-paper"
                          : "border-transparent text-paper/70 hover:text-paper hover:bg-white/5"
                      }`}
                    >
                      <Icon size={16} strokeWidth={1.75} />
                      <span>{item.label}</span>
                    </Link>
                  </li>
                );
              })}
            </ul>
          </div>
        ))}
      </nav>

      <UserBadge />
    </aside>
  );
}
