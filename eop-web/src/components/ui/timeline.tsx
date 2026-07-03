import type { ReactNode } from "react";

import { cn } from "@/lib/utils";

export type TimelineItem = {
  id: string;
  title: ReactNode;
  description?: ReactNode;
  time?: ReactNode;
  tone?: "neutral" | "info" | "success" | "warning" | "danger";
  right?: ReactNode;
};

type TimelineProps = {
  items: TimelineItem[];
  className?: string;
};

export function Timeline({ items, className }: TimelineProps) {
  return (
    <div className={cn("space-y-3", className)}>
      {items.map((item, idx) => (
        <div key={item.id} className="flex gap-3">
          <div className="flex flex-col items-center">
            <div
              className={cn(
                "mt-1 h-3 w-3 rounded-full border bg-background",
                item.tone === "info"
                  ? "border-primary/40 bg-primary/10"
                  : item.tone === "success"
                    ? "border-[hsl(var(--success))/0.40] bg-[hsl(var(--success))/0.10]"
                    : item.tone === "warning"
                      ? "border-[hsl(var(--warning))/0.40] bg-[hsl(var(--warning))/0.10]"
                      : item.tone === "danger"
                        ? "border-destructive/40 bg-destructive/10"
                        : "border-border/60 bg-muted/40",
              )}
              aria-hidden
            />
            {idx < items.length - 1 ? <div className="mt-2 h-full w-px bg-border/60" aria-hidden /> : null}
          </div>

          <div className="flex min-w-0 flex-1 items-start justify-between gap-3 rounded-xl border bg-card p-3 elevation-sm">
            <div className="min-w-0">
              <div className="flex flex-wrap items-center gap-2">
                <div className="truncate font-medium">{item.title}</div>
                {item.time ? <div className="text-xs text-muted-foreground">{item.time}</div> : null}
              </div>
              {item.description ? (
                <div className="mt-1 text-sm text-muted-foreground line-clamp-2">{item.description}</div>
              ) : null}
            </div>
            {item.right ? <div className="shrink-0">{item.right}</div> : null}
          </div>
        </div>
      ))}
    </div>
  );
}

