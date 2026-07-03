"use client";

import Link from "next/link";

import { DashboardLayout } from "@/components/layout/dashboard-layout";
import { MetricsGrid } from "@/components/layout/metrics-grid";
import { PageActions } from "@/components/layout/page-actions";
import { ActivityFeed } from "@/components/ui/activity-feed";
import { Button } from "@/components/ui/button";
import { DashboardWidget } from "@/components/ui/dashboard-widget";
import { ErrorState } from "@/components/ui/error-state";
import { PageSkeleton } from "@/components/ui/page-skeleton";
import { StatCard } from "@/components/ui/stat-card";
import { StatusChip } from "@/components/ui/status-chip";
import { useTaskDashboard } from "@/hooks/use-tasks";
import { formatDate } from "@/lib/date";
import { taskPriorityLabels, taskStatusLabels } from "@/lib/task-labels";
import { WorkTaskStatus } from "@/types/tasks";

function taskStatusTone(
  status: WorkTaskStatus,
): "neutral" | "info" | "success" | "warning" | "danger" {
  switch (status) {
    case WorkTaskStatus.Done:
      return "success";
    case WorkTaskStatus.InProgress:
      return "info";
    case WorkTaskStatus.Blocked:
    case WorkTaskStatus.Cancelled:
      return "danger";
    case WorkTaskStatus.OnHold:
      return "warning";
    default:
      return "neutral";
  }
}

export default function TaskDashboardPage() {
  const { data, isLoading, isError, refetch } = useTaskDashboard();

  if (isLoading) return <PageSkeleton />;
  if (isError || !data) {
    return <ErrorState title="Dashboard yüklenemedi" onRetry={() => void refetch()} />;
  }

  const workload = data.personalWorkload;

  return (
    <DashboardLayout
      title="Görev Dashboard"
      description="Özet metrikler ve iş yükü"
      breadcrumbs={[
        { label: "Ana Sayfa", href: "/dashboard" },
        { label: "Görevler", href: "/tasks" },
        { label: "Dashboard" },
      ]}
      actions={
        <PageActions>
          <Button variant="outline" asChild>
            <Link href="/tasks">Liste</Link>
          </Button>
          <Button asChild>
            <Link href="/tasks/new">Yeni Görev</Link>
          </Button>
        </PageActions>
      }
      stats={
        <MetricsGrid>
          <StatCard title="Atanan Görevler" value={workload.assignedCount} />
          <StatCard title="Devam Eden" value={workload.inProgressCount} />
          <StatCard title="Bu Hafta Bitiş" value={workload.dueThisWeekCount} />
          <StatCard
            title="Kalan Saat"
            value={
              workload.totalRemainingHours != null
                ? workload.totalRemainingHours.toFixed(1)
                : "—"
            }
          />
        </MetricsGrid>
      }
    >
      <DashboardWidget title="Duruma Göre" className="lg:col-span-4">
        <div className="space-y-2">
          {data.byStatus.map((x) => (
            <div key={x.status} className="flex items-center justify-between text-sm">
              <StatusChip
                label={taskStatusLabels[x.status]}
                tone={taskStatusTone(x.status)}
              />
              <span className="font-medium">{x.count}</span>
            </div>
          ))}
        </div>
      </DashboardWidget>

      <DashboardWidget title="Önceliğe Göre" className="lg:col-span-4">
        <div className="space-y-2">
          {data.byPriority.map((x) => (
            <div key={x.priority} className="flex items-center justify-between text-sm">
              <span>{taskPriorityLabels[x.priority]}</span>
              <span className="font-medium">{x.count}</span>
            </div>
          ))}
        </div>
      </DashboardWidget>

      <DashboardWidget title="Departmana Göre" className="lg:col-span-4">
        {data.byDepartment.length === 0 ? (
          <p className="text-sm text-muted-foreground">Kayıt yok</p>
        ) : (
          <div className="space-y-2">
            {data.byDepartment.map((x, idx) => (
              <div key={idx} className="flex items-center justify-between text-sm">
                <span className="truncate">
                  {x.departmentId ? x.departmentId.slice(0, 8) : "Atanmamış"}
                </span>
                <span className="font-medium">{x.count}</span>
              </div>
            ))}
          </div>
        )}
      </DashboardWidget>

      <DashboardWidget title="Gecikmiş Görevler" className="lg:col-span-6">
        {data.overdueTasks.length === 0 ? (
          <p className="text-sm text-muted-foreground">Gecikmiş görev yok</p>
        ) : (
          <ActivityFeed
            items={data.overdueTasks.map((t) => ({
              id: t.id,
              title: t.title,
              description: t.dueDate ? `Bitiş: ${formatDate(t.dueDate)}` : undefined,
              right: (
                <Button variant="outline" size="sm" asChild>
                  <Link href={`/tasks/${t.id}`}>Görüntüle</Link>
                </Button>
              ),
            }))}
          />
        )}
      </DashboardWidget>

      <DashboardWidget title="Yaklaşan Bitişler" className="lg:col-span-6">
        {data.upcomingDeadlines.length === 0 ? (
          <p className="text-sm text-muted-foreground">Yaklaşan bitiş yok</p>
        ) : (
          <ActivityFeed
            items={data.upcomingDeadlines.map((t) => ({
              id: t.id,
              title: t.title,
              description: t.dueDate ? `Bitiş: ${formatDate(t.dueDate)}` : undefined,
              right: (
                <Button variant="outline" size="sm" asChild>
                  <Link href={`/tasks/${t.id}`}>Görüntüle</Link>
                </Button>
              ),
            }))}
          />
        )}
      </DashboardWidget>
    </DashboardLayout>
  );
}
