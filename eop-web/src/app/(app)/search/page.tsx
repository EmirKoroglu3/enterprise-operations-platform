"use client";

import Link from "next/link";
import { useRouter, useSearchParams } from "next/navigation";
import { useState } from "react";
import { Search as SearchIcon } from "lucide-react";

import { FilterBar } from "@/components/layout/filter-bar";
import { ListLayout } from "@/components/layout/list-layout";
import { Toolbar } from "@/components/layout/toolbar";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { DashboardWidget } from "@/components/ui/dashboard-widget";
import { EmptyState } from "@/components/ui/empty-state";
import { EntityCard } from "@/components/ui/entity-card";
import { ErrorState } from "@/components/ui/error-state";
import { SearchInput } from "@/components/ui/search-input";
import { PageSkeleton } from "@/components/ui/page-skeleton";
import { useGlobalSearch, useSearchSuggestions } from "@/hooks/use-search";
import { resolveSearchResultHref } from "@/lib/search-routes";
import { useSearchStore } from "@/stores/search-store";

export default function SearchPage() {
  const router = useRouter();
  const searchParams = useSearchParams();
  const urlQuery = searchParams.get("q")?.trim() ?? "";

  const [input, setInput] = useState("");
  const [localActive, setLocalActive] = useState("");
  const activeQuery = urlQuery.length >= 2 ? urlQuery : localActive;
  const displayInput = input || urlQuery;

  const addRecent = useSearchStore((s) => s.addRecentQuery);
  const recent = useSearchStore((s) => s.recentQueries);
  const { data, isLoading, isFetching, isError, refetch } = useGlobalSearch(
    activeQuery,
    activeQuery.length >= 2,
  );
  const { data: suggestions } = useSearchSuggestions(displayInput);

  const runSearch = () => {
    const next = displayInput.trim();
    if (next.length < 2) {
      return;
    }
    setLocalActive(next);
    addRecent(next);
    router.replace(`/search?q=${encodeURIComponent(next)}`, { scroll: false });
  };

  return (
    <ListLayout
      title="Kurumsal Arama"
      description="Tüm modüllerde anlık arama"
      breadcrumbs={[
        { label: "Ana Sayfa", href: "/dashboard" },
        { label: "Arama" },
      ]}
      maxWidth="full"
      className="max-w-4xl"
      actions={
        <Button variant="outline" asChild>
          <Link href="/search/advanced">Gelişmiş Arama</Link>
        </Button>
      }
      filters={
        <FilterBar>
          <SearchInput
            placeholder="Toplantı, görev, karar, belge ara..."
            value={displayInput}
            onChange={(e) => setInput(e.target.value)}
            onKeyDown={(e) => {
              if (e.key === "Enter" && displayInput.length >= 2) runSearch();
            }}
            className="flex-1"
          />
          <Button onClick={runSearch} disabled={displayInput.length < 2}>
            Ara
          </Button>
        </FilterBar>
      }
    >
      {displayInput.length >= 1 && suggestions && suggestions.length > 0 && !activeQuery && (
        <DashboardWidget title="Öneriler">
          <div className="flex flex-wrap gap-2">
            {suggestions.map((s) => (
              <Button
                key={s.text}
                variant="outline"
                size="sm"
                onClick={() => {
                  setInput(s.text);
                  setLocalActive(s.text);
                  router.replace(`/search?q=${encodeURIComponent(s.text)}`, { scroll: false });
                }}
              >
                {s.text}
              </Button>
            ))}
          </div>
        </DashboardWidget>
      )}

      {recent.length > 0 && !activeQuery && (
        <div className="flex flex-wrap gap-2">
          {recent.map((q) => (
            <Badge
              key={q}
              variant="secondary"
              className="cursor-pointer"
              onClick={() => {
                setInput(q);
                setLocalActive(q);
                router.replace(`/search?q=${encodeURIComponent(q)}`, { scroll: false });
              }}
            >
              {q}
            </Badge>
          ))}
        </div>
      )}

      <Toolbar
        left={
          <>
            <Button variant="ghost" asChild className="h-auto p-0 text-primary underline-offset-4 hover:underline">
              <Link href="/search/advanced">Gelişmiş Arama</Link>
            </Button>
            <Button variant="ghost" asChild className="h-auto p-0 text-primary underline-offset-4 hover:underline">
              <Link href="/search/history">Geçmiş</Link>
            </Button>
            <Button variant="ghost" asChild className="h-auto p-0 text-primary underline-offset-4 hover:underline">
              <Link href="/search/dashboard">Dashboard</Link>
            </Button>
          </>
        }
      />

      {(isLoading || isFetching) && activeQuery && <PageSkeleton rows={3} />}

      {isError && activeQuery && <ErrorState onRetry={() => void refetch()} />}

      {data && data.items.length === 0 && activeQuery && !isLoading && (
        <EmptyState
          icon={SearchIcon}
          title="Sonuç bulunamadı"
          description={`"${activeQuery}" için eşleşen kayıt yok.`}
        />
      )}

      {data && data.items.length > 0 && (
        <div className="space-y-3">
          <p className="text-sm text-muted-foreground">{data.totalCount} sonuç</p>
          {data.items.map((item) => {
            const href = resolveSearchResultHref(item);
            return href ? (
              <EntityCard
                key={item.indexEntryId}
                href={href}
                title={item.title}
                description={item.highlight ?? item.snippet}
                right={<Badge variant="outline">{item.entityType}</Badge>}
              />
            ) : (
              <EntityCard
                key={item.indexEntryId}
                title={item.title}
                description={item.highlight ?? item.snippet}
                right={<Badge variant="outline">{item.entityType}</Badge>}
              />
            );
          })}
        </div>
      )}
    </ListLayout>
  );
}
