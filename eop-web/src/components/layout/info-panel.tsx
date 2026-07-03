import type { ReactNode } from "react";

import { cn } from "@/lib/utils";

type InfoPanelProps = {
  title?: string;
  children: ReactNode;
  tone?: "neutral" | "info" | "warning";
  className?: string;
};

export function InfoPanel({ title, children, tone = "neutral", className }: InfoPanelProps) {
  const styles =
    tone === "info"
      ? "border-primary/20 bg-primary/5"
      : tone === "warning"
        ? "border-[hsl(var(--warning))/0.25] bg-[hsl(var(--warning))/0.08]"
        : "border-border/60 bg-card/60";

  return (
    <div className={cn("rounded-xl border p-4 elevation-sm", styles, className)}>
      {title ? <div className="mb-2 text-sm font-semibold">{title}</div> : null}
      <div className="text-sm text-muted-foreground">{children}</div>
    </div>
  );
}

