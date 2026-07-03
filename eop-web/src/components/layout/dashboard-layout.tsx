import type { ReactNode } from "react";

import type { BreadcrumbItem } from "@/components/layout/breadcrumbs";
import { PageHeader } from "@/components/layout/page-header";
import { cn } from "@/lib/utils";

type DashboardLayoutProps = {
  title: string;
  description?: string;
  breadcrumbs?: BreadcrumbItem[];
  actions?: ReactNode;
  /** Top KPI cards */
  stats?: ReactNode;
  /** Main widget grid */
  children: ReactNode;
  className?: string;
};

export function DashboardLayout({
  title,
  description,
  breadcrumbs,
  actions,
  stats,
  children,
  className,
}: DashboardLayoutProps) {
  return (
    <div className={cn("mx-auto max-w-7xl space-y-6", className)}>
      <PageHeader title={title} description={description} breadcrumbs={breadcrumbs} actions={actions} />
      {stats ? <div className="grid gap-4 sm:grid-cols-2 lg:grid-cols-4">{stats}</div> : null}
      <div className="grid gap-4 lg:grid-cols-12">{children}</div>
    </div>
  );
}

