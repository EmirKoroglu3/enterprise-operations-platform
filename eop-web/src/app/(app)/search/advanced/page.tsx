"use client";

import Link from "next/link";
import { useState } from "react";

import { FilterBar } from "@/components/layout/filter-bar";
import { FormLayout, FormSection } from "@/components/layout/form-layout";
import { ListLayout } from "@/components/layout/list-layout";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { EmptyState } from "@/components/ui/empty-state";
import { EntityCard } from "@/components/ui/entity-card";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { useSearchMutations } from "@/hooks/use-search";
import { resolveSearchResultHref } from "@/lib/search-routes";

import type { SearchEntityType, SearchFilter } from "@/types/search";

export default function AdvancedSearchPage() {
  const { advancedSearch } = useSearchMutations();
  const [query, setQuery] = useState("");
  const [entityType, setEntityType] = useState<SearchEntityType | "">("");
  const [status, setStatus] = useState("");
  const [result, setResult] = useState<Awaited<ReturnType<typeof import("@/lib/api/search").advancedSearch>> | null>(null);

  const runSearch = () => {
    const filter: SearchFilter = {
      status: status || undefined,
      entityTypes: entityType ? [entityType] : undefined,
    };
    advancedSearch.mutate(
      { query: query || undefined, filter },
      { onSuccess: (data) => setResult(data) },
    );
  };

  return (
    <ListLayout
      title="Gelişmiş Arama"
      description="Filtreler ve varlık türü seçimi"
      breadcrumbs={[
        { label: "Ana Sayfa", href: "/dashboard" },
        { label: "Arama", href: "/search" },
        { label: "Gelişmiş Arama" },
      ]}
      maxWidth="full"
      className="max-w-4xl"
      actions={
        <Button variant="outline" asChild>
          <Link href="/search">Basit Arama</Link>
        </Button>
      }
      filters={
        <FilterBar>
          <FormLayout
            actions={
              <Button onClick={runSearch} disabled={advancedSearch.isPending}>
                Ara
              </Button>
            }
          >
            <FormSection title="Filtreler">
              <div>
                <Label>Anahtar kelime</Label>
                <Input value={query} onChange={(e) => setQuery(e.target.value)} />
              </div>
              <div>
                <Label>Varlık türü</Label>
                <Input
                  placeholder="Meeting, Task, Decision..."
                  value={entityType}
                  onChange={(e) => setEntityType(e.target.value as SearchEntityType)}
                />
              </div>
              <div>
                <Label>Durum</Label>
                <Input value={status} onChange={(e) => setStatus(e.target.value)} />
              </div>
            </FormSection>
          </FormLayout>
        </FilterBar>
      }
    >
      {result && result.items.length === 0 && (
        <EmptyState title="Sonuç bulunamadı" description="Filtreleri değiştirerek tekrar deneyin." />
      )}

      {result && result.items.length > 0 && (
        <div className="space-y-3">
          <p className="text-sm text-muted-foreground">{result.totalCount} sonuç</p>
          {result.items.map((item) => {
            const href = resolveSearchResultHref(item);
            return href ? (
              <EntityCard
                key={item.indexEntryId}
                href={href}
                title={item.title}
                right={<Badge>{item.entityType}</Badge>}
              />
            ) : (
              <EntityCard
                key={item.indexEntryId}
                title={item.title}
                right={<Badge>{item.entityType}</Badge>}
              />
            );
          })}
        </div>
      )}
    </ListLayout>
  );
}
