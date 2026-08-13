"use client";

import { X } from "lucide-react";
import { useEffect } from "react";

export default function Drawer({
  open,
  title,
  eyebrow,
  onClose,
  children,
}: {
  open: boolean;
  title: string;
  eyebrow?: string;
  onClose: () => void;
  children: React.ReactNode;
}) {
  useEffect(() => {
    function onKey(e: KeyboardEvent) {
      if (e.key === "Escape") onClose();
    }
    if (open) document.addEventListener("keydown", onKey);
    return () => document.removeEventListener("keydown", onKey);
  }, [open, onClose]);

  if (!open) return null;

  return (
    <div className="fixed inset-0 z-40 flex justify-end">
      <button
        aria-label="Close panel"
        className="absolute inset-0 bg-ink/40"
        onClick={onClose}
      />
      <div className="relative z-10 h-full w-full max-w-md bg-paper-raised border-l border-rule-strong shadow-2xl overflow-y-auto">
        <div className="flex items-start justify-between px-6 pt-6 pb-4 rule-strong border-b">
          <div>
            {eyebrow && <p className="eyebrow text-brass">{eyebrow}</p>}
            <h2 className="font-display text-xl mt-1">{title}</h2>
          </div>
          <button
            onClick={onClose}
            aria-label="Close"
            className="p-1.5 text-ink-soft hover:text-ink hover:bg-ink/5"
          >
            <X size={18} />
          </button>
        </div>
        <div className="px-6 py-6">{children}</div>
      </div>
    </div>
  );
}
