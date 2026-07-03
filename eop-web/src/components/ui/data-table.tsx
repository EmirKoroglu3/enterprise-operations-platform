import type { ReactNode } from "react";

import { cn } from "@/lib/utils";
import { Table } from "@/components/ui/table";

type DataTableProps = {
  /** Optional sticky header wrapper later; keep minimal now */
  children: ReactNode;
  className?: string;
  containerClassName?: string;
  emptyState?: ReactNode;
};

export function DataTable({ children, className, containerClassName, emptyState }: DataTableProps) {
  return (
    <div className={cn("rounded-xl border bg-card elevation-sm", containerClassName)}>
      <div className="overflow-auto">
        <Table className={cn("w-full", className)}>{children}</Table>
      </div>
      {emptyState ? <div className="border-t p-4">{emptyState}</div> : null}
    </div>
  );
}

