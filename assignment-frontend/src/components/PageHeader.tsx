export default function PageHeader({
  eyebrow,
  title,
  description,
  action,
}: {
  eyebrow: string;
  title: string;
  description?: string;
  action?: React.ReactNode;
}) {
  return (
    <div className="flex items-start justify-between gap-6 px-8 pt-10 pb-6 rule-strong border-b">
      <div>
        <p className="eyebrow text-brass">{eyebrow}</p>
        <h1 className="font-display text-3xl mt-1 text-ink">{title}</h1>
        {description && <p className="text-sm text-ink-soft/70 mt-2 max-w-xl">{description}</p>}
      </div>
      {action}
    </div>
  );
}
