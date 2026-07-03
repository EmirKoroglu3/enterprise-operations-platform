"use client";

import { KpiCard, SimpleBarChart, SimpleLineChart } from "@/components/analytics/chart-widgets";
import { DashboardNav } from "@/components/analytics/dashboard-nav";
import { DashboardLayout } from "@/components/layout/dashboard-layout";
import { MetricsGrid } from "@/components/layout/metrics-grid";
import { DashboardWidget } from "@/components/ui/dashboard-widget";
import { ErrorState } from "@/components/ui/error-state";
import { PageSkeleton } from "@/components/ui/page-skeleton";
import { StatCard } from "@/components/ui/stat-card";
import { useExecutiveDashboard } from "@/hooks/use-analytics";
import { formatDateTime } from "@/lib/date";

export default function ExecutiveDashboardPage() {
  const { data, isLoading, isError, refetch } = useExecutiveDashboard();

  if (isLoading) return <PageSkeleton />;
  if (isError || !data) {
    return <ErrorState title="Yönetici paneli yüklenemedi" onRetry={() => void refetch()} />;
  }

  return (
    <DashboardLayout
      title="Yönetici Paneli"
      description={`Son güncelleme: ${formatDateTime(data.generatedAt)}`}
      breadcrumbs={[
        { label: "Ana Sayfa", href: "/dashboard" },
        { label: "Analitik", href: "/dashboard" },
        { label: "Yönetici Paneli" },
      ]}
      stats={
        <>
          {data.kpis.map((kpi) => (
            <KpiCard
              key={kpi.code}
              title={kpi.name}
              value={
                typeof kpi.currentValue === "number"
                  ? kpi.currentValue.toFixed(kpi.code.includes("rate") ? 1 : 0)
                  : kpi.currentValue
              }
              onTarget={kpi.isOnTarget}
            />
          ))}
        </>
      }
    >
      <div className="lg:col-span-12">
        <DashboardNav />
      </div>

      <DashboardWidget title="Toplantı Trendleri" className="lg:col-span-6">
        <SimpleLineChart data={data.meetings.meetingTrends} />
      </DashboardWidget>

      <DashboardWidget title="Kimlik & Erişim" className="lg:col-span-6">
        <MetricsGrid className="grid-cols-2">
          <KpiCard title="Aktif Kullanıcılar" value={data.identity.activeUsers} />
          <KpiCard title="Günlük Giriş" value={data.identity.dailyLogins} />
        </MetricsGrid>
      </DashboardWidget>

      {data.charts.map((series) => (
        <DashboardWidget key={series.name} title={series.name} className="lg:col-span-6">
          <SimpleBarChart data={series.points} />
        </DashboardWidget>
      ))}

      <div className="grid gap-4 sm:grid-cols-3 lg:col-span-12">
        <StatCard title="Toplantılar" value={data.meetings.totalMeetings} />
        <StatCard
          title="Depolama (bayt)"
          value={(data.documents as { totalStorageBytes?: number }).totalStorageBytes ?? 0}
        />
        <StatCard
          title="Microsoft Bağlantı"
          value={(data.microsoft as { isConnected?: boolean }).isConnected ? "Bağlı" : "Yok"}
        />
      </div>
    </DashboardLayout>
  );
}
