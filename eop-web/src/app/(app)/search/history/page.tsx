"use client";

import Link from "next/link";

import { ListLayout } from "@/components/layout/list-layout";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { DashboardWidget } from "@/components/ui/dashboard-widget";
import { ActivityFeed } from "@/components/ui/activity-feed";
import { PageSkeleton } from "@/components/ui/page-skeleton";
import { useSavedSearches, useSearchHistory, useSearchMutations } from "@/hooks/use-search";
import { formatDateTime } from "@/lib/date";

export default function SearchHistoryPage() {
  const { data: history, isLoading } = useSearchHistory();
  const { data: saved } = useSavedSearches();
  const { deleteSaved } = useSearchMutations();

  if (isLoading) return <PageSkeleton />;

  return (
    <ListLayout
      title="Arama Geçmişi"
      description="Son aramalar ve kayıtlı aramalar"
      breadcrumbs={[
        { label: "Ana Sayfa", href: "/dashboard" },
        { label: "Arama", href: "/search" },
        { label: "Geçmiş" },
      ]}
      maxWidth="full"
      className="max-w-3xl"
      actions={
        <Button variant="outline" asChild>
          <Link href="/search">Arama</Link>
        </Button>
      }
    >
      <DashboardWidget title="Kayıtlı Aramalar">
        <ActivityFeed
          items={(saved ?? []).map((s) => ({
            id: s.id,
            title: s.name,
            description: s.query,
            right: (
              <div className="flex items-center gap-2">
                {s.isPinned && <Badge variant="secondary">Sabit</Badge>}
                <Button variant="ghost" size="sm" onClick={() => deleteSaved.mutate(s.id)}>
                  Sil
                </Button>
              </div>
            ),
          }))}
        />
      </DashboardWidget>

      <DashboardWidget title="Son Aramalar">
        <ActivityFeed
          items={(history ?? []).map((h) => ({
            id: h.id,
            title: (
              <Link href={`/search?q=${encodeURIComponent(h.query)}`} className="hover:underline">
                {h.query}
              </Link>
            ),
            time: `${h.resultCount} sonuç · ${formatDateTime(h.searchedAt)}`,
          }))}
        />
      </DashboardWidget>
    </ListLayout>
  );
}
