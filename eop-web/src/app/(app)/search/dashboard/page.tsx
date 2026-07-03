"use client";

import Link from "next/link";

import { DashboardLayout } from "@/components/layout/dashboard-layout";
import { ActivityFeed } from "@/components/ui/activity-feed";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { DashboardWidget } from "@/components/ui/dashboard-widget";
import { ErrorState } from "@/components/ui/error-state";
import { PageSkeleton } from "@/components/ui/page-skeleton";
import { StatCard } from "@/components/ui/stat-card";
import { useSearchDashboard, useSearchMutations } from "@/hooks/use-search";

export default function SearchDashboardPage() {
  const { data, isLoading, isError, refetch } = useSearchDashboard();
  const { triggerIndex } = useSearchMutations();

  if (isLoading) return <PageSkeleton />;
  if (isError || !data) {
    return <ErrorState title="Dashboard yüklenemedi" onRetry={() => void refetch()} />;
  }

  return (
    <DashboardLayout
      title="Arama Dashboard"
      description="İndeks sağlığı ve arama performansı"
      breadcrumbs={[
        { label: "Ana Sayfa", href: "/dashboard" },
        { label: "Arama", href: "/search" },
        { label: "Dashboard" },
      ]}
      actions={
        <Button variant="outline" asChild>
          <Link href="/search">Arama</Link>
        </Button>
      }
      stats={
        <>
          <StatCard title="İndekslenen" value={data.indexHealth.indexedCount} />
          <StatCard title="Sağlık" value={<Badge>{data.indexHealth.health}</Badge>} />
          <StatCard title="24s Sorgu" value={data.performance.queriesLast24h} />
          <StatCard title="Başarısız İş" value={data.failedIndexingJobs} />
        </>
      }
    >
      <DashboardWidget title="En Çok Aranan" className="lg:col-span-6">
        <ActivityFeed
          items={data.topKeywords.map((k) => ({
            id: k.keyword,
            title: k.keyword,
            right: <span className="text-sm text-muted-foreground">{k.count}</span>,
          }))}
        />
      </DashboardWidget>

      <DashboardWidget title="Son Aramalar" className="lg:col-span-6">
        <ActivityFeed
          items={data.recentSearches.map((h) => ({
            id: h.id,
            title: h.query,
          }))}
        />
      </DashboardWidget>

      <DashboardWidget title="İndeks Yönetimi" className="lg:col-span-12">
        <div className="flex flex-wrap gap-2">
          <Button variant="outline" disabled={triggerIndex.isPending} onClick={() => triggerIndex.mutate("Incremental")}>
            Artımlı
          </Button>
          <Button variant="outline" disabled={triggerIndex.isPending} onClick={() => triggerIndex.mutate("FullRebuild")}>
            Tam Yenileme
          </Button>
          <Button variant="outline" disabled={triggerIndex.isPending} onClick={() => triggerIndex.mutate("Repair")}>
            Onar
          </Button>
          <Button variant="outline" disabled={triggerIndex.isPending} onClick={() => triggerIndex.mutate("Cleanup")}>
            Temizle
          </Button>
        </div>
      </DashboardWidget>
    </DashboardLayout>
  );
}
