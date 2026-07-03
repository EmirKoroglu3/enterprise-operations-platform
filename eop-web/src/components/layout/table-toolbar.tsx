import type { ReactNode } from "react";

import { cn } from "@/lib/utils";

type TableToolbarProps = {
  left?: ReactNode;
  right?: ReactNode;
  meta?: ReactNode;
  className?: string;
};

export function TableToolbar({ left, right, meta, className }: TableToolbarProps) {
  if (!left && !right && !meta) return null;

  return (
    <div
      className={cn(
        "flex flex-col gap-3 rounded-xl border bg-card/70 p-3 sm:flex-row sm:items-center sm:justify-between elevation-sm",
        className,
      )}
    >
      <div className="flex min-w-0 flex-1 flex-col gap-2 sm:flex-row sm:items-center">{left}</div>
      {meta ? <div className="text-xs text-muted-foreground">{meta}</div> : null}
      <div className="flex shrink-0 flex-wrap items-center gap-2">{right}</div>
    </div>
  );
}

