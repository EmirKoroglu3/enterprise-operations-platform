import type { ReactNode } from "react";

import { cn } from "@/lib/utils";

type MetricsGridProps = {
  children: ReactNode;
  className?: string;
};

export function MetricsGrid({ children, className }: MetricsGridProps) {
  return <div className={cn("grid gap-4 sm:grid-cols-2 lg:grid-cols-4", className)}>{children}</div>;
}

