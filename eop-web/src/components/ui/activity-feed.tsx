import type { ReactNode } from "react";

import { cn } from "@/lib/utils";

export type ActivityFeedItem = {
  id: string;
  title: ReactNode;
  description?: ReactNode;
  time?: ReactNode;
  actor?: ReactNode;
  icon?: ReactNode;
  right?: ReactNode;
};

type ActivityFeedProps = {
  items: ActivityFeedItem[];
  className?: string;
};

export function ActivityFeed({ items, className }: ActivityFeedProps) {
  return (
    <div className={cn("space-y-2", className)}>
      {items.map((item) => (
        <div key={item.id} className="flex items-start gap-3 rounded-xl border bg-card p-3 elevation-sm">
          {item.icon ? (
            <div className="mt-0.5 flex h-9 w-9 items-center justify-center rounded-lg bg-muted/60 text-muted-foreground">
              {item.icon}
            </div>
          ) : null}
          <div className="min-w-0 flex-1">
            <div className="flex flex-wrap items-center gap-2">
              <div className="truncate font-medium">{item.title}</div>
              {item.actor ? <div className="text-xs text-muted-foreground">{item.actor}</div> : null}
              {item.time ? <div className="text-xs text-muted-foreground">{item.time}</div> : null}
            </div>
            {item.description ? <div className="mt-1 text-sm text-muted-foreground">{item.description}</div> : null}
          </div>
          {item.right ? <div className="shrink-0">{item.right}</div> : null}
        </div>
      ))}
    </div>
  );
}

