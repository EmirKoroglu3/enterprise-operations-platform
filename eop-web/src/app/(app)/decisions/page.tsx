"use client";

import Link from "next/link";
import { useState } from "react";

import { ListLayout } from "@/components/layout/list-layout";
import { PageActions } from "@/components/layout/page-actions";
import { PermissionButton } from "@/components/auth/permission-button";
import { TableToolbar } from "@/components/layout/table-toolbar";
import { Button } from "@/components/ui/button";
import { EmptyState } from "@/components/ui/empty-state";
import { EntityCard } from "@/components/ui/entity-card";
import { ErrorState } from "@/components/ui/error-state";
import { PageSkeleton } from "@/components/ui/page-skeleton";
import { SearchInput } from "@/components/ui/search-input";
import { StatusChip } from "@/components/ui/status-chip";
import { useDebouncedValue } from "@/hooks/use-debounced-value";
import { useDecisionsSearch } from "@/hooks/use-decisions";
import { PERMISSIONS } from "@/lib/auth/permissions";
import { decisionPriorityLabels, decisionStatusLabels } from "@/lib/decision-labels";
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

export default function DecisionListPage() {
  const [keywords, setKeywords] = useState("");
  const debouncedKeywords = useDebouncedValue(keywords);
  const { data, isLoading, isError, refetch } = useDecisionsSearch({
    pageNumber: 1,
    pageSize: 20,
    filter: { keywords: debouncedKeywords || undefined },
  });

  const initialLoading = isLoading && !data;

  return (
    <ListLayout
      title="Kararlar"
      description="Kurumsal karar yönetimi"
      breadcrumbs={[
        { label: "Ana Sayfa", href: "/dashboard" },
        { label: "Kararlar" },
      ]}
      actions={
        <PageActions>
          <Button variant="outline" asChild>
            <Link href="/decisions/dashboard">Dashboard</Link>
          </Button>
          <PermissionButton permission={PERMISSIONS.decisions.manage} asChild>
            <Link href="/decisions/new">Yeni Karar</Link>
          </PermissionButton>
        </PageActions>
      }
      filters={
        <SearchInput
          placeholder="Anahtar kelime…"
          value={keywords}
          onChange={(e) => setKeywords(e.target.value)}
          containerClassName="flex-1"
        />
      }
    >
      {initialLoading ? (
        <PageSkeleton />
      ) : isError ? (
        <ErrorState onRetry={() => void refetch()} />
      ) : (
        <>
      {data?.items?.length ? (
        <TableToolbar meta={`${data.items.length} kayıt gösteriliyor`} />
      ) : null}

      {data?.items?.length === 0 ? (
        <EmptyState
          title="Henüz karar yok"
          description="Yeni bir karar oluşturarak başlayın."
          action={
            <Button asChild>
              <Link href="/decisions/new">Yeni Karar</Link>
            </Button>
          }
        />
      ) : (
        <div className="grid gap-3">
          {data?.items?.map((d) => (
            <EntityCard
              key={d.id}
              href={`/decisions/${d.id}`}
              title={d.title}
              meta={
                <span className="flex flex-wrap items-center gap-2">
                  <StatusChip
                    label={decisionStatusLabels[d.status]}
                    tone={decisionStatusTone(d.status)}
                  />
                  <span>{decisionPriorityLabels[d.priority]}</span>
                </span>
              }
              right={
                d.reviewDate ? (
                  <span className="text-xs text-muted-foreground">
                    İnceleme: {new Date(d.reviewDate).toLocaleDateString("tr-TR")}
                  </span>
                ) : null
              }
            />
          ))}
        </div>
      )}
        </>
      )}
    </ListLayout>
  );
}
