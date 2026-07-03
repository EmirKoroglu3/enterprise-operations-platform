"use client";

import { DashboardNav } from "@/components/analytics/dashboard-nav";
import { DashboardLayout } from "@/components/layout/dashboard-layout";
import { Badge } from "@/components/ui/badge";
import { ActivityFeed } from "@/components/ui/activity-feed";
import { DashboardWidget } from "@/components/ui/dashboard-widget";
import { ErrorState } from "@/components/ui/error-state";
import { PageSkeleton } from "@/components/ui/page-skeleton";
import { useWidgetCatalog } from "@/hooks/use-analytics";
import { useAuthStore } from "@/stores/auth-store";

export default function WidgetsDashboardPage() {
  const { data, isLoading, isError, refetch } = useWidgetCatalog();
  const hasAnyPermission = useAuthStore((s) => s.hasAnyPermission);

  if (isLoading) return <PageSkeleton />;
  if (isError || !data) {
    return <ErrorState title="Widget kataloğu yüklenemedi" onRetry={() => void refetch()} />;
  }

  const visibleWidgets = (data ?? []).filter(
    (w) => !w.requiredPermissions?.length || hasAnyPermission(w.requiredPermissions),
  );

  const grouped = visibleWidgets.reduce<Record<string, typeof visibleWidgets>>((acc, item) => {
    (acc[item.category] ??= []).push(item);
    return acc;
  }, {});

  return (
    <DashboardLayout
      title="Widget Kataloğu"
      description="Rol tabanlı, yeniden boyutlandırılabilir widget çerçevesi"
      breadcrumbs={[
        { label: "Ana Sayfa", href: "/dashboard" },
        { label: "Analitik", href: "/dashboard" },
        { label: "Widget Kataloğu" },
      ]}
    >
      <div className="lg:col-span-12">
        <DashboardNav />
      </div>

      {Object.entries(grouped).map(([category, items]) => (
        <DashboardWidget key={category} title={category} className="lg:col-span-12">
          <ActivityFeed
            items={items.map((w) => ({
              id: w.widgetType,
              title: w.title,
              description: `${w.description ?? ""} · ${w.widgetType}`,
              right: w.defaultChartType ? <Badge variant="secondary">{w.defaultChartType}</Badge> : null,
            }))}
          />
        </DashboardWidget>
      ))}
    </DashboardLayout>
  );
}
