"use client";

import { ButtonHTMLAttributes } from "react";

type Variant = "primary" | "ghost" | "danger";

const variants: Record<Variant, string> = {
  primary: "bg-ink text-paper hover:bg-ink-soft border border-ink",
  ghost: "bg-transparent text-ink hover:bg-ink/5 border border-rule-strong",
  danger: "bg-transparent text-rust hover:bg-rust-soft border border-rust/40",
};

export default function Button({
  variant = "primary",
  className = "",
  ...props
}: ButtonHTMLAttributes<HTMLButtonElement> & { variant?: Variant }) {
  return (
    <button
      className={`inline-flex items-center gap-2 px-3.5 py-2 text-sm font-medium tracking-tight transition-colors disabled:opacity-40 disabled:cursor-not-allowed ${variants[variant]} ${className}`}
      {...props}
    />
  );
}
