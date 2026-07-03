"use client";

import Link from "next/link";

import { DashboardLayout } from "@/components/layout/dashboard-layout";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { DashboardWidget } from "@/components/ui/dashboard-widget";
import { DataTable } from "@/components/ui/data-table";
import { EmptyState } from "@/components/ui/empty-state";
import { ErrorState } from "@/components/ui/error-state";
import { PageSkeleton } from "@/components/ui/page-skeleton";
import { StatCard } from "@/components/ui/stat-card";
import {
  TableBody,
  TableCell,
  TableHead,
  TableHeader,
  TableRow,
} from "@/components/ui/table";
import { useBackgroundJobSchedulerDashboard } from "@/hooks/use-background-jobs";
import {
  backgroundJobPriorityBadgeVariant,
  backgroundJobPriorityLabels,
  backgroundJobScheduleTypeLabels,
} from "@/lib/background-job-labels";
import { formatDateTime } from "@/lib/date";

export default function JobSchedulerPage() {
  const { data, isLoading, isError, refetch } = useBackgroundJobSchedulerDashboard();

  if (isLoading) return <PageSkeleton />;
  if (isError || !data) {
    return <ErrorState title="Zamanlayıcı yüklenemedi" onRetry={() => void refetch()} />;
  }

  return (
    <DashboardLayout
      title="Zamanlayıcı Dashboard"
      description="Tekrarlayan, cron ve gecikmeli işler"
      breadcrumbs={[
        { label: "Ana Sayfa", href: "/dashboard" },
        { label: "Arka Plan İşleri", href: "/jobs" },
        { label: "Zamanlayıcı" },
      ]}
      actions={
        <>
          <Button variant="outline" asChild>
            <Link href="/jobs">Dashboard</Link>
          </Button>
          <Button variant="outline" asChild>
            <Link href="/jobs/failed">Hatalı İşler</Link>
          </Button>
          <Button variant="outline" asChild>
            <Link href="/jobs/retry-queue">Yeniden Deneme</Link>
          </Button>
        </>
      }
      stats={
        <>
          <StatCard title="Toplam" value={data.totalScheduled} />
          <StatCard title="Aktif" value={data.enabledCount} />
          <StatCard title="Pasif" value={data.disabledCount} />
          <StatCard title="Tekrarlayan" value={data.recurringCount} />
          <StatCard title="Cron" value={data.cronCount} />
        </>
      }
    >
      <DashboardWidget title="Zamanlanmış İşler" className="lg:col-span-12">
        {data.items.length === 0 ? (
          <EmptyState title="Zamanlanmış iş yok" description="Henüz zamanlanmış iş tanımlanmamış." />
        ) : (
          <DataTable>
            <TableHeader>
              <TableRow>
                <TableHead>İş</TableHead>
                <TableHead>Tür</TableHead>
                <TableHead className="hidden md:table-cell">İfade</TableHead>
                <TableHead className="hidden sm:table-cell">Sonraki</TableHead>
                <TableHead>Durum</TableHead>
                <TableHead className="hidden lg:table-cell">Öncelik</TableHead>
              </TableRow>
            </TableHeader>
            <TableBody>
              {data.items.map((item) => (
                <TableRow key={item.id}>
                  <TableCell className="font-medium">
                    <div>
                      <p>{item.displayName ?? item.definitionKey}</p>
                      <p className="text-xs text-muted-foreground">{item.handlerKey}</p>
                    </div>
                  </TableCell>
                  <TableCell>
                    <Badge variant="outline">
                      {backgroundJobScheduleTypeLabels[item.scheduleType]}
                    </Badge>
                  </TableCell>
                  <TableCell className="hidden font-mono text-xs md:table-cell">
                    {item.cronExpression ??
                      (item.intervalSeconds != null ? `${item.intervalSeconds}s` : "—")}
                  </TableCell>
                  <TableCell className="hidden text-muted-foreground sm:table-cell">
                    {item.nextExecutionAt ? formatDateTime(item.nextExecutionAt) : "—"}
                  </TableCell>
                  <TableCell>
                    <Badge variant={item.isEnabled ? "default" : "secondary"}>
                      {item.isEnabled ? "Aktif" : "Pasif"}
                    </Badge>
                  </TableCell>
                  <TableCell className="hidden lg:table-cell">
                    <Badge variant={backgroundJobPriorityBadgeVariant(item.priority)}>
                      {backgroundJobPriorityLabels[item.priority]}
                    </Badge>
                  </TableCell>
                </TableRow>
              ))}
            </TableBody>
          </DataTable>
        )}
      </DashboardWidget>
    </DashboardLayout>
  );
}
