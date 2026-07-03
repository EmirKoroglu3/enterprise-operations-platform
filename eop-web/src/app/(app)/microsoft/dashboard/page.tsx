"use client";

import Link from "next/link";

import { DashboardLayout } from "@/components/layout/dashboard-layout";
import { PageActions } from "@/components/layout/page-actions";
import { Button } from "@/components/ui/button";
import { ActivityFeed } from "@/components/ui/activity-feed";
import { DashboardWidget } from "@/components/ui/dashboard-widget";
import { ErrorState } from "@/components/ui/error-state";
import { PageSkeleton } from "@/components/ui/page-skeleton";
import { StatCard } from "@/components/ui/stat-card";
import { StatusChip } from "@/components/ui/status-chip";
import { useMicrosoftDashboard, useMicrosoftHealth } from "@/hooks/use-microsoft";
import {
  microsoftHealthStatusLabels,
  microsoftProviderLabels,
  microsoftSyncStatusLabels,
} from "@/lib/microsoft-labels";
import { formatDateTime } from "@/lib/date";

export default function MicrosoftDashboardPage() {
  const { data, isLoading } = useMicrosoftDashboard();
  const { data: health } = useMicrosoftHealth();

  if (isLoading) return <PageSkeleton />;
  if (!data) return <ErrorState title="Dashboard yüklenemedi" message="Microsoft dashboard verisi alınamadı." />;

  return (
    <DashboardLayout
      title="Microsoft Dashboard"
      description="Entegrasyon ve senkronizasyon özeti"
      breadcrumbs={[
        { label: "Ana Sayfa", href: "/dashboard" },
        { label: "Microsoft 365", href: "/microsoft" },
        { label: "Dashboard" },
      ]}
      actions={
        <PageActions>
          <Button variant="outline" asChild>
            <Link href="/microsoft">Merkez</Link>
          </Button>
        </PageActions>
      }
      stats={
        <>
          <StatCard
            title="Bağlantı"
            value={
              <StatusChip
                label={data.isConnected ? "Bağlı" : "Bağlı Değil"}
                tone={data.isConnected ? "success" : "neutral"}
              />
            }
          />
          <StatCard title="Başarısız Sync (24s)" value={data.failedSyncJobsLast24h} />
          <StatCard title="Başarısız API (24s)" value={data.failedApiCallsLast24h} />
          <StatCard title="Mail Kuyruğu" value={data.mailQueuePending} />
        </>
      }
    >
      <div className="lg:col-span-6">
        <DashboardWidget title="Provider Sağlığı">
          <ActivityFeed
            items={(health ?? data.providerHealth).map((h) => ({
              id: String(h.provider),
              title: microsoftProviderLabels[h.provider],
              right: (
                <StatusChip
                  label={microsoftHealthStatusLabels[h.status]}
                  tone="neutral"
                  dot={false}
                />
              ),
            }))}
          />
        </DashboardWidget>
      </div>

      <div className="lg:col-span-6">
        <DashboardWidget title="Son Senkronizasyonlar">
          <ActivityFeed
            items={data.recentSyncJobs.map((job) => ({
              id: job.id,
              title: microsoftProviderLabels[job.provider],
              right: (
                <StatusChip
                  label={microsoftSyncStatusLabels[job.status]}
                  tone="neutral"
                  dot={false}
                />
              ),
            }))}
          />
        </DashboardWidget>
      </div>

      <div className="lg:col-span-12">
        <DashboardWidget title="Son API Çağrıları">
          <ActivityFeed
            items={data.recentApiCalls.map((log) => ({
              id: log.id,
              title: log.operation,
              time: formatDateTime(log.calledAt),
            }))}
          />
        </DashboardWidget>
      </div>
    </DashboardLayout>
  );
}
