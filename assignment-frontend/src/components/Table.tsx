"use client";

import { Pencil, Trash2 } from "lucide-react";

export interface Column<T> {
  header: string;
  render: (row: T) => React.ReactNode;
  className?: string;
}

export default function Table<T extends { id: number }>({
  columns,
  rows,
  onEdit,
  onDelete,
  emptyLabel = "No entries recorded yet.",
}: {
  columns: Column<T>[];
  rows: T[];
  onEdit?: (row: T) => void;
  onDelete?: (row: T) => void;
  emptyLabel?: string;
}) {
  if (rows.length === 0) {
    return (
      <div className="px-8 py-16 text-center">
        <p className="font-display text-lg text-ink-soft/60">{emptyLabel}</p>
      </div>
    );
  }

  return (
    <div className="overflow-x-auto">
      <table className="w-full text-sm">
        <thead>
          <tr className="rule-strong border-b text-left">
            {columns.map((col) => (
              <th key={col.header} className="eyebrow text-ink-soft/60 px-8 py-3 font-medium whitespace-nowrap">
                {col.header}
              </th>
            ))}
            {(onEdit || onDelete) && <th className="px-8 py-3" />}
          </tr>
        </thead>
        <tbody>
          {rows.map((row) => (
            <tr key={row.id} className="rule border-b hover:bg-brass-soft/10 transition-colors">
              {columns.map((col) => (
                <td key={col.header} className={`px-8 py-3.5 align-middle ${col.className ?? ""}`}>
                  {col.render(row)}
                </td>
              ))}
              {(onEdit || onDelete) && (
                <td className="px-8 py-3.5 text-right whitespace-nowrap">
                  <div className="inline-flex items-center gap-1">
                    {onEdit && (
                      <button
                        onClick={() => onEdit(row)}
                        aria-label="Edit"
                        className="p-1.5 text-ink-soft hover:text-brass hover:bg-brass-soft/20"
                      >
                        <Pencil size={15} />
                      </button>
                    )}
                    {onDelete && (
                      <button
                        onClick={() => onDelete(row)}
                        aria-label="Delete"
                        className="p-1.5 text-ink-soft hover:text-rust hover:bg-rust-soft/40"
                      >
                        <Trash2 size={15} />
                      </button>
                    )}
                  </div>
                </td>
              )}
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}
