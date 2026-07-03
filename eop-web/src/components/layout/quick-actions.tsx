"use client";

import type { ReactNode } from "react";
import Link from "next/link";
import type { LucideIcon } from "lucide-react";

import { useAuthStore } from "@/stores/auth-store";
import { cn } from "@/lib/utils";

type QuickAction = {
  href: string;
  title: string;
  description?: string;
  icon?: LucideIcon;
  right?: ReactNode;
  permission?: string | string[] | readonly string[];
};

type QuickActionsProps = {
  items: QuickAction[];
  className?: string;
};

export function QuickActions({ items, className }: QuickActionsProps) {
  const hasPermission = useAuthStore((s) => s.hasPermission);
  const hasAnyPermission = useAuthStore((s) => s.hasAnyPermission);

  const visibleItems = items.filter((item) => {
    if (!item.permission) {
      return true;
    }
    if (typeof item.permission === "string") {
      return hasPermission(item.permission);
    }
    return hasAnyPermission([...item.permission]);
  });

  if (visibleItems.length === 0) {
    return null;
  }

  return (
    <div className={cn("grid gap-3 sm:grid-cols-2", className)}>
      {visibleItems.map((a) => {
        const Icon = a.icon;
        return (
          <Link
            key={a.href}
            href={a.href}
            className="group flex items-start gap-3 rounded-xl border bg-card p-4 elevation-sm transition-all hover:border-primary/30 hover:elevation-md"
          >
            {Icon ? (
              <div className="mt-0.5 flex h-10 w-10 items-center justify-center rounded-xl bg-primary/10 text-primary">
                <Icon className="h-5 w-5" />
              </div>
            ) : null}
            <div className="min-w-0 flex-1">
              <div className="font-medium group-hover:text-primary">{a.title}</div>
              {a.description ? <div className="mt-1 text-sm text-muted-foreground">{a.description}</div> : null}
            </div>
            {a.right ? <div className="shrink-0">{a.right}</div> : null}
          </Link>
        );
      })}
    </div>
  );
}
