import type { ReactNode } from "react";
import { AlertCircle } from "lucide-react";

import { cn } from "@/lib/utils";

type FieldMessageProps = {
  children: ReactNode;
  tone?: "neutral" | "error" | "success" | "warning";
  className?: string;
};

export function FieldMessage({ children, tone = "neutral", className }: FieldMessageProps) {
  const styles =
    tone === "error"
      ? "text-destructive"
      : tone === "success"
        ? "text-[hsl(var(--success))]"
        : tone === "warning"
          ? "text-[hsl(var(--warning))]"
          : "text-muted-foreground";

  return (
    <p className={cn("mt-1 flex items-start gap-2 text-xs", styles, className)} role={tone === "error" ? "alert" : undefined}>
      {tone === "error" ? <AlertCircle className="mt-0.5 h-3.5 w-3.5 shrink-0" aria-hidden /> : null}
      <span className="min-w-0">{children}</span>
    </p>
  );
}

