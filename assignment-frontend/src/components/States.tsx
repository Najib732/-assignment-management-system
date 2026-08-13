import { AlertTriangle } from "lucide-react";

export function Loading({ label = "Retrieving records…" }: { label?: string }) {
  return (
    <div className="px-8 py-16 text-center">
      <p className="eyebrow text-ink-soft/50">{label}</p>
    </div>
  );
}

export function ErrorBanner({ message }: { message: string }) {
  return (
    <div className="mx-8 mt-6 flex items-start gap-3 border border-rust/40 bg-rust-soft/50 px-4 py-3 text-sm text-rust">
      <AlertTriangle size={16} className="mt-0.5 shrink-0" />
      <div>
        <p className="font-medium">Could not reach the register.</p>
        <p className="text-rust/80 mt-0.5">{message}</p>
        <p className="text-rust/70 mt-1 text-xs">
          Check that the API is running and that <code>NEXT_PUBLIC_API_BASE_URL</code> points to it (CORS must
          allow this origin).
        </p>
      </div>
    </div>
  );
}
