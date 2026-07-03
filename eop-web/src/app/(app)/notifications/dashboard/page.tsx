"use client";

import Link from "next/link";

import { DashboardLayout } from "@/components/layout/dashboard-layout";
import { PageActions } from "@/components/layout/page-actions";
import { Button } from "@/components/ui/button";
import { ActivityFeed } from "@/components/ui/activity-feed";
import { DashboardWidget } from "@/components/ui/dashboard-widget";
import { EmptyState } from "@/components/ui/empty-state";
import { ErrorState } from "@/components/ui/error-state";
import { PageSkeleton } from "@/components/ui/page-skeleton";
import { StatCard } from "@/components/ui/stat-card";
import { StatusChip } from "@/components/ui/status-chip";
import { useNotificationDashboard } from "@/hooks/use-notifications";
import {
  notificationChannelLabels,
  notificationDeliveryStatusLabels,
  notificationSourceModuleLabels,
} from "@/lib/notification-labels";

export default function NotificationDashboardPage() {
  const { data, isLoading } = useNotificationDashboard();

  if (isLoading) return <PageSkeleton />;
  if (!data) return <ErrorState title="Dashboard yüklenemedi" message="Bildirim dashboard verisi alınamadı." />;

  return (
    <DashboardLayout
      title="Bildirim Dashboard"
      description="Teslimat performansı ve hacim analizi"
      breadcrumbs={[
        { label: "Ana Sayfa", href: "/dashboard" },
        { label: "Bildirimler", href: "/notifications" },
        { label: "Dashboard" },
      ]}
      actions={
        <PageActions>
          <Button variant="outline" asChild>
            <Link href="/notifications">Merkez</Link>
          </Button>
        </PageActions>
      }
      stats={
        <>
          <StatCard title="Okunmamış" value={data.unread.totalCount} />
          <StatCard
            title="Başarısız (24s)"
            value={data.failedDeliveries.last24HoursCount}
            valueClassName="text-destructive"
          />
          <StatCard title="Son 24s Hacim" value={data.volume.last24HoursCount} />
          <StatCard
            title="Başarı Oranı"
            value={`${data.successRate.successRatePercent.toFixed(1)}%`}
            hint={`${data.successRate.deliveredCount} teslim / ${data.successRate.failedCount} hata`}
          />
        </>
      }
    >
      <div className="lg:col-span-6">
        <DashboardWidget title="Kaynağa Göre Hacim">
          {data.volume.bySource.length === 0 ? (
            <EmptyState title="Veri yok" />
          ) : (
            <ActivityFeed
              items={data.volume.bySource.map((x) => ({
                id: String(x.sourceModule),
                title: notificationSourceModuleLabels[x.sourceModule],
                right: <StatusChip label={String(x.count)} tone="neutral" dot={false} />,
              }))}
            />
          )}
        </DashboardWidget>
      </div>

      <div className="lg:col-span-6">
        <DashboardWidget title="Kanala Göre Hacim">
          {data.volume.byChannel.length === 0 ? (
            <EmptyState title="Veri yok" />
          ) : (
            <ActivityFeed
              items={data.volume.byChannel.map((x) => ({
                id: String(x.channel),
                title: notificationChannelLabels[x.channel],
                right: <StatusChip label={String(x.count)} tone="neutral" dot={false} />,
              }))}
            />
          )}
        </DashboardWidget>
      </div>

      <div className="lg:col-span-12">
        <DashboardWidget title="Son Başarısız Teslimatlar">
          {data.failedDeliveries.recentItems.length === 0 ? (
            <EmptyState title="Başarısız teslimat yok" />
          ) : (
            <ActivityFeed
              items={data.failedDeliveries.recentItems.map((d) => ({
                id: d.id,
                title: d.notificationTitle,
                description: (
                  <>
                    {notificationChannelLabels[d.channel]} •{" "}
                    {notificationDeliveryStatusLabels[d.status]}
                    {d.lastErrorMessage && (
                      <span className="mt-1 block text-xs text-destructive">{d.lastErrorMessage}</span>
                    )}
                  </>
                ),
              }))}
            />
          )}
        </DashboardWidget>
      </div>
    </DashboardLayout>
  );
}
