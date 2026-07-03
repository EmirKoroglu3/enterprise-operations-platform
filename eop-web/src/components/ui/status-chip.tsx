import { cva, type VariantProps } from "class-variance-authority";

import { cn } from "@/lib/utils";

const statusChipVariants = cva(
  "inline-flex items-center gap-2 rounded-full border px-2.5 py-1 text-xs font-medium",
  {
    variants: {
      tone: {
        neutral: "bg-muted/50 text-foreground border-border/60",
        info: "bg-primary/10 text-primary border-primary/20",
        success: "bg-[hsl(var(--success))/0.10] text-[hsl(var(--success))] border-[hsl(var(--success))/0.20]",
        warning: "bg-[hsl(var(--warning))/0.10] text-[hsl(var(--warning))] border-[hsl(var(--warning))/0.20]",
        danger: "bg-destructive/10 text-destructive border-destructive/20",
      },
    },
    defaultVariants: {
      tone: "neutral",
    },
  },
);

type StatusChipProps = {
  label: string;
  dot?: boolean;
  className?: string;
} & VariantProps<typeof statusChipVariants>;

export function StatusChip({ label, dot = true, tone, className }: StatusChipProps) {
  return (
    <span className={cn(statusChipVariants({ tone }), className)}>
      {dot ? (
        <span
          className={cn(
            "h-1.5 w-1.5 rounded-full",
            tone === "info"
              ? "bg-primary"
              : tone === "success"
                ? "bg-[hsl(var(--success))]"
                : tone === "warning"
                  ? "bg-[hsl(var(--warning))]"
                  : tone === "danger"
                    ? "bg-destructive"
                    : "bg-muted-foreground",
          )}
          aria-hidden
        />
      ) : null}
      {label}
    </span>
  );
}

