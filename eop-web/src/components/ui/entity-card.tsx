import type { ReactNode } from "react";
import Link from "next/link";

import { cn } from "@/lib/utils";

type EntityCardProps = {
  href?: string;
  title: ReactNode;
  description?: ReactNode;
  meta?: ReactNode;
  right?: ReactNode;
  className?: string;
};

export function EntityCard({ href, title, description, meta, right, className }: EntityCardProps) {
  const content = (
    <div className="flex flex-wrap items-start justify-between gap-3">
      <div className="min-w-0 flex-1">
        <div className={cn("truncate font-medium text-foreground", href && "group-hover:text-primary")}>{title}</div>
        {description ? <div className="mt-1 text-sm text-muted-foreground line-clamp-2">{description}</div> : null}
        {meta ? <div className="mt-2 text-xs text-muted-foreground">{meta}</div> : null}
      </div>
      {right ? <div className="flex shrink-0 items-center gap-2">{right}</div> : null}
    </div>
  );

  if (!href) {
    return (
      <div className={cn("block rounded-xl border bg-card p-4 elevation-sm", className)}>
        {content}
      </div>
    );
  }

  return (
    <Link
      href={href}
      className={cn(
        "group block rounded-xl border bg-card p-4 elevation-sm transition-all hover:border-primary/30 hover:elevation-md",
        className,
      )}
    >
      {content}
    </Link>
  );
}

