import type { ReactNode } from "react";

import { cn } from "@/lib/utils";

type BulkActionsBarProps = {
  visible: boolean;
  selectedCount: number;
  actions: ReactNode;
  className?: string;
};

export function BulkActionsBar({ visible, selectedCount, actions, className }: BulkActionsBarProps) {
  if (!visible) return null;

  return (
    <div className={cn("sticky bottom-4 z-10", className)}>
      <div className="glass-panel rounded-xl border border-border/60 p-3 elevation-md">
        <div className="flex flex-col gap-3 sm:flex-row sm:items-center sm:justify-between">
          <div className="text-sm">
            <span className="font-medium">{selectedCount}</span>{" "}
            <span className="text-muted-foreground">öğe seçildi</span>
          </div>
          <div className="flex flex-col-reverse gap-2 sm:flex-row sm:justify-end">{actions}</div>
        </div>
      </div>
    </div>
  );
}

