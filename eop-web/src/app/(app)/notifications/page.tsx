"use client";

import Link from "next/link";
import { Bell, FileText, Inbox, LayoutDashboard, Settings } from "lucide-react";

import { DashboardLayout } from "@/components/layout/dashboard-layout";
import { PageActions } from "@/components/layout/page-actions";
import { QuickActions } from "@/components/layout/quick-actions";
import { Button } from "@/components/ui/button";
import { ActivityFeed } from "@/components/ui/activity-feed";
import { DashboardWidget } from "@/components/ui/dashboard-widget";
import { ErrorState } from "@/components/ui/error-state";
import { PageSkeleton } from "@/components/ui/page-skeleton";
import { StatCard } from "@/components/ui/stat-card";
import { StatusChip } from "@/components/ui/status-chip";
import {
  useNotificationDashboard,
  useNotificationUnreadCount,
} from "@/hooks/use-notifications";
import { useNotificationsStore } from "@/stores/notifications-store";
import { PERMISSIONS } from "@/lib/auth/permissions";

const links = [
  { href: "/notifications/inbox", title: "Gelen Kutusu", description: "Okunmamış ve arşivlenmiş bildirimler", icon: Inbox, permission: PERMISSIONS.notifications.read },
  { href: "/notifications/dashboard", title: "Dashboard", description: "Teslimat metrikleri ve hacim", icon: LayoutDashboard, permission: PERMISSIONS.notifications.read },
  { href: "/notifications/preferences", title: "Tercihler", description: "Kanal ve sessiz saat ayarları", icon: Settings, permission: PERMISSIONS.notifications.preferences },
  { href: "/notifications/templates", title: "Şablonlar", description: "Bildirim şablon yönetimi", icon: FileText, permission: PERMISSIONS.notifications.manage },
];

export default function NotificationCenterPage() {
  const { data, isLoading, isError, refetch } = useNotificationDashboard();
  const { data: unreadCount } = useNotificationUnreadCount();
  const autoRefresh = useNotificationsStore((s) => s.autoRefresh);
  const toggleAutoRefresh = useNotificationsStore((s) => s.toggleAutoRefresh);

  if (isLoading) return <PageSkeleton />;
  if (isError) return <ErrorState onRetry={() => void refetch()} />;

  return (
    <DashboardLayout
      title="Bildirim Merkezi"
      description="Kurumsal iletişim ve teslimat görünürlüğü"
      breadcrumbs={[
        { label: "Ana Sayfa", href: "/dashboard" },
        { label: "Bildirimler" },
      ]}
      actions={
        <PageActions>
          <Button variant={autoRefresh ? "default" : "outline"} size="sm" onClick={toggleAutoRefresh}>
            {autoRefresh ? "Otomatik Yenileme: Açık" : "Otomatik Yenileme: Kapalı"}
          </Button>
        </PageActions>
      }
      stats={
        <>
          <StatCard title="Okunmamış" value={unreadCount ?? data?.unread.totalCount ?? 0} icon={Bell} />
          <StatCard
            title="Başarısız Teslimat"
            value={data?.failedDeliveries.totalCount ?? 0}
            valueClassName="text-destructive"
          />
          <StatCard title="Toplam Gönderim" value={data?.volume.totalSent ?? 0} />
          <StatCard
            title="Başarı Oranı"
            value={data ? `${data.successRate.successRatePercent.toFixed(1)}%` : "—"}
          />
        </>
      }
    >
      <div className="lg:col-span-12">
        <QuickActions items={links} />
      </div>

      {data && data.unread.recentItems.length > 0 && (
        <div className="lg:col-span-12">
          <DashboardWidget
            title="Son Bildirimler"
            actions={
              <Button variant="ghost" asChild>
                <Link href="/notifications/inbox">Tümünü gör</Link>
              </Button>
            }
          >
            <ActivityFeed
              items={data.unread.recentItems.slice(0, 5).map((item) => ({
                id: item.id,
                title: item.title,
                description: item.summary,
                right: <StatusChip label="Yeni" tone="info" />,
              }))}
            />
          </DashboardWidget>
        </div>
      )}
    </DashboardLayout>
  );
}
