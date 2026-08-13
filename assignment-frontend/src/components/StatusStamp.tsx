const KIND_STYLE: Record<
  string,
  { color: string; border: string; rotate: string; fill?: string }
> = {
  pending: { color: "var(--brass)", border: "var(--brass)", rotate: "-3deg" },
  confirmed: { color: "var(--sage)", border: "var(--sage)", rotate: "2deg", fill: "var(--sage-soft)" },
  late: { color: "var(--rust)", border: "var(--rust)", rotate: "-2deg", fill: "var(--rust-soft)" },
  graded: { color: "var(--ink)", border: "var(--ink)", rotate: "3deg", fill: "var(--slate-soft)" },
  default: { color: "var(--slate)", border: "var(--slate)", rotate: "0deg" },
};

function kindFor(name: string | undefined) {
  const key = (name || "").trim().toLowerCase();
  if (key in KIND_STYLE) return key;
  return "default";
}

export default function StatusStamp({ name }: { name?: string }) {
  const kind = kindFor(name);
  const style = KIND_STYLE[kind];
  const label = name && name.trim().length > 0 ? name : "Unset";

  return (
    <span
      className="inline-flex items-center justify-center px-2.5 py-1 font-mono text-[11px] font-medium uppercase tracking-[0.12em] select-none"
      style={{
        color: style.color,
        border: `1.5px solid ${style.border}`,
        borderRadius: "3px 9px 4px 8px / 8px 4px 9px 3px",
        transform: `rotate(${style.rotate})`,
        background: style.fill ?? "transparent",
        boxShadow: `inset 0 0 0 1px ${style.border}22`,
        mixBlendMode: "multiply",
      }}
    >
      {label}
    </span>
  );
}
