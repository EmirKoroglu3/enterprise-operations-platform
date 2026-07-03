import type { ReactNode } from "react";

import { PageHeader } from "@/components/layout/page-header";
import type { BreadcrumbItem } from "@/components/layout/breadcrumbs";
import { cn } from "@/lib/utils";

import { FilterBar } from "./filter-bar";

type ListLayoutProps = {
  title: string;
  description?: string;
  breadcrumbs?: BreadcrumbItem[];
  actions?: ReactNode;
  /** Optional filter/search area */
  filters?: ReactNode;
  /** Optional top stats/widgets */
  summary?: ReactNode;
  children: ReactNode;
  className?: string;
  maxWidth?: "xl" | "2xl" | "7xl" | "full";
};

export function ListLayout({
  title,
  description,
  breadcrumbs,
  actions,
  filters,
  summary,
  children,
  className,
  maxWidth = "7xl",
}: ListLayoutProps) {
  const width =
    maxWidth === "full"
      ? ""
      : maxWidth === "xl"
        ? "max-w-xl"
        : maxWidth === "2xl"
          ? "max-w-2xl"
          : "max-w-7xl";

  return (
    <div className={cn("mx-auto space-y-6", width, className)}>
      <PageHeader title={title} description={description} breadcrumbs={breadcrumbs} actions={actions} />
      {summary}
      {filters ? <FilterBar>{filters}</FilterBar> : null}
      {children}
    </div>
  );
}

