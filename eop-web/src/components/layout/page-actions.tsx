import type { ReactNode } from "react";

import { cn } from "@/lib/utils";

type PageActionsProps = {
  children: ReactNode;
  className?: string;
};

export function PageActions({ children, className }: PageActionsProps) {
  return <div className={cn("flex shrink-0 flex-wrap items-center gap-2", className)}>{children}</div>;
}

