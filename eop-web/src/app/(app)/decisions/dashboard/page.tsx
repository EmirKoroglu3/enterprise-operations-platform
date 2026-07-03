"use client";

import Link from "next/link";

import { DashboardLayout } from "@/components/layout/dashboard-layout";
import { MetricsGrid } from "@/components/layout/metrics-grid";
import { PageActions } from "@/components/layout/page-actions";
import { QuickActions } from "@/components/layout/quick-actions";
import { ActivityFeed } from "@/components/ui/activity-feed";
import { Button } from "@/components/ui/button";
import { DashboardWidget } from "@/components/ui/dashboard-widget";
import { ErrorState } from "@/components/ui/error-state";
import { PageSkeleton } from "@/components/ui/page-skeleton";
import { StatCard } from "@/components/ui/stat-card";
import { StatusChip } from "@/components/ui/status-chip";
import { useDecisionDashboard } from "@/hooks/use-decisions";
import { decisionStatusLabels } from "@/lib/decision-labels";
import { DecisionStatus } from "@/types/decisions";

function decisionStatusTone(
  status: DecisionStatus,
): "neutral" | "info" | "success" | "warning" | "danger" {
  switch (status) {
    case DecisionStatus.Approved:
      return "success";
    case DecisionStatus.Rejected:
      return "danger";
    case DecisionStatus.Proposed:
      return "info";
    case DecisionStatus.Cancelled:
      return "warning";
    default:
      return "neutral";
  }
}

export default function DecisionDashboardPage() {
  const { data, isLoading, isError, refetch } = useDecisionDashboard();

  if (isLoading) return <PageSkeleton />;
  if (isError || !data) {
    return <ErrorState title="Dashboard yüklenemedi" onRetry={() => void refetch()} />;
  }

  const totalCount = data.byStatus.reduce((sum, x) => sum + x.count, 0);

  return (
    <DashboardLayout
      title="Karar Dashboard"
      description="Özet metrikler ve onay kuyruğu"
      breadcrumbs={[
        { label: "Ana Sayfa", href: "/dashboard" },
        { label: "Kararlar", href: "/decisions" },
        { label: "Dashboard" },
      ]}
      actions={
        <PageActions>
          <Button variant="outline" asChild>
            <Link href="/decisions">Liste</Link>
          </Button>
          <Button asChild>
            <Link href="/decisions/new">Yeni Karar</Link>
          </Button>
        </PageActions>
      }
      stats={
        <MetricsGrid className="sm:grid-cols-2 lg:grid-cols-3">
          <StatCard title="Toplam Karar" value={totalCount} />
          <StatCard title="Onay Kuyruğu" value={data.approvalQueue.length} />
          <StatCard title="Gecikmiş İncelemeler" value={data.overdueReviews.length} />
        </MetricsGrid>
      }
    >
      <DashboardWidget title="Duruma Göre" className="lg:col-span-4">
        <div className="space-y-2">
          {data.byStatus.map((x) => (
            <div key={x.status} className="flex items-center justify-between text-sm">
              <StatusChip
                label={decisionStatusLabels[x.status]}
                tone={decisionStatusTone(x.status)}
              />
              <span className="font-medium">{x.count}</span>
            </div>
          ))}
        </div>
      </DashboardWidget>

      <DashboardWidget title="Yaklaşan İncelemeler" className="lg:col-span-4">
        {data.upcomingReviews.length === 0 ? (
          <p className="text-sm text-muted-foreground">Kayıt yok</p>
        ) : (
          <QuickActions
            items={data.upcomingReviews.map((d) => ({
              href: `/decisions/${d.id}`,
              title: d.title,
            }))}
          />
        )}
      </DashboardWidget>

      <DashboardWidget title="Onay Kuyruğu" className="lg:col-span-4">
        {data.approvalQueue.length === 0 ? (
          <p className="text-sm text-muted-foreground">Kayıt yok</p>
        ) : (
          <QuickActions
            items={data.approvalQueue.map((d) => ({
              href: `/decisions/${d.id}/approve`,
              title: d.title,
            }))}
          />
        )}
      </DashboardWidget>

      <DashboardWidget title="Gecikmiş İncelemeler" className="lg:col-span-12">
        {data.overdueReviews.length === 0 ? (
          <p className="text-sm text-muted-foreground">Kayıt yok</p>
        ) : (
          <ActivityFeed
            items={data.overdueReviews.map((d) => ({
              id: d.id,
              title: d.title,
              right: (
                <Button variant="outline" size="sm" asChild>
                  <Link href={`/decisions/${d.id}`}>Görüntüle</Link>
                </Button>
              ),
            }))}
          />
        )}
      </DashboardWidget>
    </DashboardLayout>
  );
}
