"use client";

import type { AnalyticsDataPoint } from "@/types/analytics";

type SimpleBarChartProps = {
  data: AnalyticsDataPoint[];
  className?: string;
};

export function SimpleBarChart({ data, className }: SimpleBarChartProps) {
  const max = Math.max(...data.map((d) => d.value), 1);

  return (
    <div className={className}>
      <div className="flex h-40 items-end gap-2">
        {data.map((point) => (
          <div key={point.label} className="flex flex-1 flex-col items-center gap-1">
            <div
              className="w-full rounded-t bg-primary/80 transition-all"
              style={{ height: `${(point.value / max) * 100}%`, minHeight: point.value > 0 ? 4 : 0 }}
              title={`${point.label}: ${point.value}`}
            />
            <span className="max-w-full truncate text-[10px] text-muted-foreground">{point.label}</span>
          </div>
        ))}
      </div>
    </div>
  );
}

type SimpleLineChartProps = {
  data: AnalyticsDataPoint[];
  className?: string;
};

export function SimpleLineChart({ data, className }: SimpleLineChartProps) {
  if (data.length === 0) return <p className="text-sm text-muted-foreground">Veri yok</p>;

  const max = Math.max(...data.map((d) => d.value), 1);
  const width = 320;
  const height = 120;
  const points = data.map((d, i) => {
    const x = (i / Math.max(data.length - 1, 1)) * width;
    const y = height - (d.value / max) * height;
    return `${x},${y}`;
  });

  return (
    <svg viewBox={`0 0 ${width} ${height}`} className={className ?? "w-full h-32"}>
      <polyline fill="none" stroke="hsl(var(--primary))" strokeWidth="2" points={points.join(" ")} />
    </svg>
  );
}

type KpiCardProps = {
  title: string;
  value: number | string;
  subtitle?: string;
  onTarget?: boolean;
};

export function KpiCard({ title, value, subtitle, onTarget }: KpiCardProps) {
  return (
    <div className="rounded-lg border bg-card p-4 shadow-sm">
      <p className="text-sm text-muted-foreground">{title}</p>
      <p className="mt-1 text-3xl font-bold tabular-nums">{value}</p>
      {subtitle && <p className="mt-1 text-xs text-muted-foreground">{subtitle}</p>}
      {onTarget !== undefined && (
        <span className={`mt-2 inline-block text-xs font-medium ${onTarget ? "text-green-600" : "text-amber-600"}`}>
          {onTarget ? "Hedefte" : "Hedef altı"}
        </span>
      )}
    </div>
  );
}
