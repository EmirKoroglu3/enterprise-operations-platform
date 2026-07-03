"use client";

import { useState } from "react";

import { DashboardNav } from "@/components/analytics/dashboard-nav";
import { DashboardLayout } from "@/components/layout/dashboard-layout";
import { FilterBar } from "@/components/layout/filter-bar";
import { FormLayout, FormSection } from "@/components/layout/form-layout";
import { ActivityFeed } from "@/components/ui/activity-feed";
import { Button } from "@/components/ui/button";
import { DashboardWidget } from "@/components/ui/dashboard-widget";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { SearchInput } from "@/components/ui/search-input";
import { useAnalyticsMutations } from "@/hooks/use-analytics";
import { searchAnalytics } from "@/lib/api/analytics";
import { useAnalyticsStore } from "@/stores/analytics-store";

export default function DashboardSettingsPage() {
  const autoRefresh = useAnalyticsStore((s) => s.autoRefresh);
  const refreshIntervalMs = useAnalyticsStore((s) => s.refreshIntervalMs);
  const setAutoRefresh = useAnalyticsStore((s) => s.setAutoRefresh);
  const setRefreshIntervalMs = useAnalyticsStore((s) => s.setRefreshIntervalMs);
  const { invalidateCache } = useAnalyticsMutations();
  const [searchQ, setSearchQ] = useState("");
  const [searchHits, setSearchHits] = useState<Awaited<ReturnType<typeof searchAnalytics>> | null>(null);

  return (
    <DashboardLayout
      title="Dashboard Ayarları"
      description="Kişiselleştirme, filtreler ve canlı güncelleme"
      breadcrumbs={[
        { label: "Ana Sayfa", href: "/dashboard" },
        { label: "Analitik", href: "/dashboard" },
        { label: "Ayarlar" },
      ]}
    >
      <div className="lg:col-span-12">
        <DashboardNav />
      </div>

      <DashboardWidget title="Canlı Güncelleme (SignalR)" className="lg:col-span-6">
        <FormLayout
          actions={
            <Button variant="outline" disabled={invalidateCache.isPending} onClick={() => invalidateCache.mutate()}>
              Önbelleği temizle
            </Button>
          }
        >
          <FormSection title="Yenileme">
            <div className="flex items-center gap-2">
              <input
                id="auto-refresh"
                type="checkbox"
                checked={autoRefresh}
                onChange={(e) => setAutoRefresh(e.target.checked)}
              />
              <Label htmlFor="auto-refresh">Otomatik yenile</Label>
            </div>
            <div>
              <Label htmlFor="interval">Yenileme aralığı (ms)</Label>
              <Input
                id="interval"
                type="number"
                value={refreshIntervalMs}
                onChange={(e) => setRefreshIntervalMs(Number(e.target.value))}
              />
            </div>
          </FormSection>
        </FormLayout>
      </DashboardWidget>

      <DashboardWidget title="Dashboard Arama" className="lg:col-span-6">
        <FilterBar>
          <SearchInput
            placeholder="Widget, rapor veya panel ara..."
            value={searchQ}
            onChange={(e) => setSearchQ(e.target.value)}
            className="flex-1"
          />
          <Button
            variant="secondary"
            onClick={async () => {
              if (searchQ.length < 2) return;
              setSearchHits(await searchAnalytics(searchQ));
            }}
          >
            Ara
          </Button>
        </FilterBar>
        {searchHits && (
          <ActivityFeed
            className="mt-4"
            items={[...searchHits.dashboards, ...searchHits.widgets, ...searchHits.reports].map((hit) => ({
              id: `${hit.category}-${hit.id}`,
              title: hit.title,
              description: hit.category,
            }))}
          />
        )}
      </DashboardWidget>
    </DashboardLayout>
  );
}
