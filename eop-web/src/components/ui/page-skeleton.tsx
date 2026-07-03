import { Skeleton } from "@/components/ui/skeleton";
import { cn } from "@/lib/utils";

type PageSkeletonProps = {
  className?: string;
  rows?: number;
};

export function PageSkeleton({ className, rows = 4 }: PageSkeletonProps) {
  return (
    <div className={cn("space-y-6 animate-fade-in", className)}>
      <div className="space-y-3">
        <Skeleton className="h-4 w-48 skeleton-shimmer" />
        <Skeleton className="h-9 w-72 skeleton-shimmer" />
        <Skeleton className="h-4 w-96 max-w-full skeleton-shimmer" />
      </div>
      <Skeleton className="h-24 w-full rounded-xl skeleton-shimmer" />
      <div className="space-y-3">
        {Array.from({ length: rows }).map((_, i) => (
          <Skeleton key={i} className="h-16 w-full rounded-xl skeleton-shimmer" />
        ))}
      </div>
    </div>
  );
}
