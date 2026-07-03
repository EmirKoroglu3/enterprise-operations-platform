"use client";

import Link from "next/link";

import { DashboardLayout } from "@/components/layout/dashboard-layout";
import { ActivityFeed } from "@/components/ui/activity-feed";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { DashboardWidget } from "@/components/ui/dashboard-widget";
import { DataTable } from "@/components/ui/data-table";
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
import { useBackgroundJobDashboard } from "@/hooks/use-background-jobs";
import {
  backgroundJobExecutionBadgeVariant,
  backgroundJobExecutionStateLabels,
  backgroundJobScheduleTypeLabels,
  backgroundJobSourceTypeLabels,
} from "@/lib/background-job-labels";
import { formatDateTime } from "@/lib/date";
import { useBackgroundJobsStore } from "@/stores/background-jobs-store";

export default function JobDashboardPage() {
  const { data, isLoading, isError, refetch } = useBackgroundJobDashboard();
  const autoRefresh = useBackgroundJobsStore((s) => s.autoRefresh);
  const toggleAutoRefresh = useBackgroundJobsStore((s) => s.toggleAutoRefresh);

  if (isLoading) return <PageSkeleton />;
  if (isError || !data) {
    return <ErrorState title="Dashboard yüklenemedi" onRetry={() => void refetch()} />;
  }

  return (
    <DashboardLayout
      title="Arka Plan İşleri"
      description="İş yürütme platformu özeti"
      breadcrumbs={[
        { label: "Ana Sayfa", href: "/dashboard" },
        { label: "Arka Plan İşleri" },
      ]}
      actions={
        <>
          <Button variant={autoRefresh ? "default" : "outline"} size="sm" onClick={toggleAutoRefresh}>
            {autoRefresh ? "Otomatik Yenileme: Açık" : "Otomatik Yenileme: Kapalı"}
          </Button>
          <Button variant="outline" asChild>
            <Link href="/jobs/scheduler">Zamanlayıcı</Link>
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
          <StatCard title="Aktif İşler" value={data.activeJobs} />
          <StatCard title="Hatalı İşler" value={data.failedJobs} valueClassName="text-destructive" />
          <StatCard title="Bekleyen İşler" value={data.pendingJobs} />
          <StatCard title="Workflow Gecikmeleri" value={data.workflowDelays} />
          <StatCard title="SLA İhlalleri" value={data.slaViolations} valueClassName="text-destructive" />
        </>
      }
    >
      <DashboardWidget title="Duruma Göre" className="lg:col-span-4">
        <ActivityFeed
          items={data.byState.map((x) => ({
            id: String(x.state),
            title: backgroundJobExecutionStateLabels[x.state],
            right: <Badge variant="outline">{x.count}</Badge>,
          }))}
        />
      </DashboardWidget>

      <DashboardWidget title="Zamanlama Türüne Göre" className="lg:col-span-4">
        <ActivityFeed
          items={data.byScheduleType.map((x) => ({
            id: String(x.scheduleType),
            title: backgroundJobScheduleTypeLabels[x.scheduleType],
            right: <Badge variant="outline">{x.count}</Badge>,
          }))}
        />
      </DashboardWidget>

      <DashboardWidget title="Kaynağa Göre" className="lg:col-span-4">
        <ActivityFeed
          items={data.bySource.map((x) => ({
            id: String(x.sourceType),
            title: backgroundJobSourceTypeLabels[x.sourceType],
            right: <Badge variant="outline">{x.count}</Badge>,
          }))}
        />
      </DashboardWidget>

      <DashboardWidget title="Son Çalıştırmalar" className="lg:col-span-6">
        {data.recentExecutions.length === 0 ? (
          <p className="text-sm text-muted-foreground">Henüz çalıştırma yok</p>
        ) : (
          <DataTable>
            <TableHeader>
              <TableRow>
                <TableHead>İş</TableHead>
                <TableHead>Durum</TableHead>
                <TableHead className="hidden sm:table-cell">Başlangıç</TableHead>
              </TableRow>
            </TableHeader>
            <TableBody>
              {data.recentExecutions.map((job) => (
                <TableRow key={job.id}>
                  <TableCell className="font-medium">
                    {job.displayName ?? job.definitionKey}
                  </TableCell>
                  <TableCell>
                    <Badge variant={backgroundJobExecutionBadgeVariant(job.state)}>
                      {backgroundJobExecutionStateLabels[job.state]}
                    </Badge>
                  </TableCell>
                  <TableCell className="hidden text-muted-foreground sm:table-cell">
                    {job.startedAt ? formatDateTime(job.startedAt) : "—"}
                  </TableCell>
                </TableRow>
              ))}
            </TableBody>
          </DataTable>
        )}
      </DashboardWidget>

      <DashboardWidget title="Yaklaşan Zamanlanmış İşler" className="lg:col-span-6">
        <ActivityFeed
          items={data.upcomingScheduled.map((item) => ({
            id: item.id,
            title: item.displayName ?? item.definitionKey,
            description: [
              backgroundJobScheduleTypeLabels[item.scheduleType],
              item.nextExecutionAt ? formatDateTime(item.nextExecutionAt) : null,
            ]
              .filter(Boolean)
              .join(" · "),
          }))}
        />
      </DashboardWidget>
    </DashboardLayout>
  );
}
