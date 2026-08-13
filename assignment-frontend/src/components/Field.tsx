"use client";

import { InputHTMLAttributes, SelectHTMLAttributes, TextareaHTMLAttributes } from "react";

const base =
  "w-full bg-transparent border-0 border-b border-rule-strong pb-1.5 pt-1 text-sm text-ink placeholder:text-ink-soft/40 focus:border-brass focus:outline-none";

function Wrap({ label, required, children }: { label: string; required?: boolean; children: React.ReactNode }) {
  return (
    <label className="block mb-5">
      <span className="eyebrow text-ink-soft/70 block mb-1.5">
        {label}
        {required && <span className="text-rust ml-1">*</span>}
      </span>
      {children}
    </label>
  );
}

export function TextField({
  label,
  required,
  ...props
}: { label: string; required?: boolean } & InputHTMLAttributes<HTMLInputElement>) {
  return (
    <Wrap label={label} required={required}>
      <input className={base} required={required} {...props} />
    </Wrap>
  );
}

export function TextAreaField({
  label,
  required,
  ...props
}: { label: string; required?: boolean } & TextareaHTMLAttributes<HTMLTextAreaElement>) {
  return (
    <Wrap label={label} required={required}>
      <textarea className={`${base} resize-none`} rows={3} required={required} {...props} />
    </Wrap>
  );
}

export function SelectField({
  label,
  required,
  children,
  ...props
}: { label: string; required?: boolean } & SelectHTMLAttributes<HTMLSelectElement>) {
  return (
    <Wrap label={label} required={required}>
      <select className={`${base} appearance-none`} required={required} {...props}>
        {children}
      </select>
    </Wrap>
  );
}

export function FileField({
  label,
  required,
  ...props
}: { label: string; required?: boolean } & InputHTMLAttributes<HTMLInputElement>) {
  return (
    <Wrap label={label} required={required}>
      <input
        type="file"
        className="w-full text-sm text-ink-soft file:mr-3 file:px-3 file:py-1.5 file:border file:border-rule-strong file:bg-transparent file:text-xs file:eyebrow file:cursor-pointer hover:file:border-brass"
        required={required}
        {...props}
      />
    </Wrap>
  );
}
