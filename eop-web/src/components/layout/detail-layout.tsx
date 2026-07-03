import type { ReactNode } from "react";

import type { BreadcrumbItem } from "@/components/layout/breadcrumbs";
import { PageHeader } from "@/components/layout/page-header";
import { cn } from "@/lib/utils";

type DetailLayoutProps = {
  title: string;
  description?: string;
  breadcrumbs?: BreadcrumbItem[];
  actions?: ReactNode;
  /** Optional badges/status row */
  headerMeta?: ReactNode;
  /** Left/main content */
  children: ReactNode;
  /** Right rail (optional) */
  aside?: ReactNode;
  className?: string;
  maxWidth?: "7xl" | "full";
};

export function DetailLayout({
  title,
  description,
  breadcrumbs,
  actions,
  headerMeta,
  children,
  aside,
  className,
  maxWidth = "7xl",
}: DetailLayoutProps) {
  return (
    <div className={cn(maxWidth === "full" ? "" : "mx-auto max-w-7xl", "space-y-6", className)}>
      <PageHeader title={title} description={description} breadcrumbs={breadcrumbs} actions={actions} />
      {headerMeta ? <div className="flex flex-wrap items-center gap-2">{headerMeta}</div> : null}
      <div className={cn("grid gap-6", aside ? "lg:grid-cols-3" : "")}>
        <div className={cn(aside ? "lg:col-span-2" : "")}>{children}</div>
        {aside ? <aside className="space-y-6 lg:col-span-1">{aside}</aside> : null}
      </div>
    </div>
  );
}

