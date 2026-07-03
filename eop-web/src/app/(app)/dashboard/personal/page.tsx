"use client";

import { DashboardNav } from "@/components/analytics/dashboard-nav";
import { KpiCard } from "@/components/analytics/chart-widgets";
import { DashboardLayout } from "@/components/layout/dashboard-layout";
import { Badge } from "@/components/ui/badge";
import { ActivityFeed } from "@/components/ui/activity-feed";
import { DashboardWidget } from "@/components/ui/dashboard-widget";
import { ErrorState } from "@/components/ui/error-state";
import { PageSkeleton } from "@/components/ui/page-skeleton";
import { usePersonalDashboard } from "@/hooks/use-analytics";
import { formatDateTime } from "@/lib/date";

export default function PersonalDashboardPage() {
  const { data, isLoading, isError, refetch } = usePersonalDashboard();

  if (isLoading) return <PageSkeleton />;
  if (isError || !data) {
    return <ErrorState title="Kişisel panel yüklenemedi" onRetry={() => void refetch()} />;
  }

  return (
    <DashboardLayout
      title="Kişisel Panel"
      description={`Son güncelleme: ${formatDateTime(data.generatedAt)}`}
      breadcrumbs={[
        { label: "Ana Sayfa", href: "/dashboard" },
        { label: "Analitik", href: "/dashboard" },
        { label: "Kişisel Panel" },
      ]}
      stats={
        <>
          <KpiCard title="Bekleyen Onaylar" value={data.pendingApprovals} />
          <KpiCard title="Okunmamış Bildirim" value={data.unreadNotifications} />
          <KpiCard title="Atanan Görev" value={data.workload.assignedCount} />
          <KpiCard title="Devam Eden" value={data.workload.inProgressCount} />
        </>
      }
    >
      <div className="lg:col-span-12">
        <DashboardNav />
      </div>

      <DashboardWidget title="Yaklaşan Toplantılar" className="lg:col-span-6">
        <ActivityFeed
          items={data.upcomingMeetings.map((m) => ({
            id: m.id,
            title: m.title,
            time: formatDateTime(m.startAt),
            right: <Badge variant="outline">{formatDateTime(m.startAt)}</Badge>,
          }))}
        />
      </DashboardWidget>

      <DashboardWidget title="Görevlerim" className="lg:col-span-6">
        <ActivityFeed
          items={data.myTasks.slice(0, 8).map((t) => ({
            id: String((t as { id?: string }).id),
            title: (t as { title?: string }).title ?? "Görev",
          }))}
        />
      </DashboardWidget>
    </DashboardLayout>
  );
}
