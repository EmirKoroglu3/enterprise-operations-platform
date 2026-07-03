"use client";

import Link from "next/link";
import { PenLine, Workflow as WorkflowIcon } from "lucide-react";
import { useState } from "react";

import { FilterBar } from "@/components/layout/filter-bar";
import { ListLayout } from "@/components/layout/list-layout";
import { PermissionButton } from "@/components/auth/permission-button";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { EmptyState } from "@/components/ui/empty-state";
import { EntityCard } from "@/components/ui/entity-card";
import { ErrorState } from "@/components/ui/error-state";
import { Input } from "@/components/ui/input";
import { PageSkeleton } from "@/components/ui/page-skeleton";
import { useDebouncedValue } from "@/hooks/use-debounced-value";
import { useWorkflowsSearch } from "@/hooks/use-workflows";
import { PERMISSIONS } from "@/lib/auth/permissions";
import { formatDateTime } from "@/lib/date";
import { workflowLifecycleStateLabels } from "@/lib/workflow-labels";
import { WorkflowLifecycleState } from "@/types/workflows";

export default function WorkflowsListPage() {
  const [keywords, setKeywords] = useState("");
  const debouncedKeywords = useDebouncedValue(keywords);
  const [publishedState, setPublishedState] = useState<WorkflowLifecycleState | "">("");

  const { data, isLoading, isError, refetch } = useWorkflowsSearch({
    pageNumber: 1,
    pageSize: 20,
    filter: {
      keywords: debouncedKeywords || undefined,
      publishedState: publishedState === "" ? undefined : publishedState,
    },
  });

  const initialLoading = isLoading && !data;

  return (
    <ListLayout
      title="İş Akışları"
      description="Kurumsal süreç otomasyonu, onay akışları ve görsel tasarımcı"
      breadcrumbs={[
        { label: "Ana Sayfa", href: "/dashboard" },
        { label: "İş Akışları" },
      ]}
      actions={
        <>
          <PermissionButton permission={PERMISSIONS.workflows.designerRead} variant="outline" asChild>
            <Link href="/workflows/library">
              <PenLine className="mr-2 h-4 w-4" />
              Kütüphane / Tasarımcı
            </Link>
          </PermissionButton>
          <PermissionButton permission={PERMISSIONS.workflows.approve} variant="outline" asChild>
            <Link href="/workflows/approvals">Onay Kuyruğu</Link>
          </PermissionButton>
          <Button variant="outline" asChild>
            <Link href="/workflows/library">Kütüphane</Link>
          </Button>
          <PermissionButton permission={PERMISSIONS.workflows.designerSimulate} variant="outline" asChild>
            <Link href="/workflows/simulator">Simülatör</Link>
          </PermissionButton>
          <PermissionButton permission={PERMISSIONS.workflows.designerRead} variant="outline" asChild>
            <Link href="/workflows/versions">Sürümler</Link>
          </PermissionButton>
        </>
      }
      filters={
        <FilterBar>
          <Input
            placeholder="Ad veya kod ile ara…"
            value={keywords}
            onChange={(e) => setKeywords(e.target.value)}
            className="sm:max-w-xs"
            aria-label="İş akışı ara"
          />
          <select
            className="h-10 rounded-lg border bg-background px-3 text-sm"
            value={publishedState === "" ? "" : String(publishedState)}
            onChange={(e) =>
              setPublishedState(
                e.target.value === "" ? "" : (Number(e.target.value) as WorkflowLifecycleState),
              )
            }
            aria-label="Durum filtresi"
          >
            <option value="">Tüm durumlar</option>
            {Object.entries(workflowLifecycleStateLabels).map(([k, label]) => (
              <option key={k} value={k}>
                {label}
              </option>
            ))}
          </select>
        </FilterBar>
      }
    >
      {initialLoading ? (
        <PageSkeleton />
      ) : isError ? (
        <ErrorState onRetry={() => void refetch()} />
      ) : data?.items?.length === 0 ? (
        <EmptyState
          icon={WorkflowIcon}
          title="Henüz iş akışı yok"
          description="Görsel tasarımcı ile ilk iş akışınızı oluşturun veya kütüphaneden bir şablon kullanın."
          action={
            <Button asChild>
              <Link href="/workflows/library">Kütüphaneyi Aç</Link>
            </Button>
          }
        />
      ) : (
        <div className="grid gap-3">
          {data?.items?.map((wf) => {
            const publishedVersion = wf.publishedVersionId
              ? "Yayında"
              : workflowLifecycleStateLabels[WorkflowLifecycleState.Draft];

            return (
              <EntityCard
                key={wf.id}
                href={`/workflows/${wf.id}`}
                title={wf.name}
                description={`Kod: ${wf.code} • ${formatDateTime(wf.createdAt)}`}
                right={
                  <>
                    <Badge variant={wf.isActive ? "default" : "secondary"}>
                      {wf.isActive ? "Aktif" : "Pasif"}
                    </Badge>
                    <Badge variant="outline">{publishedVersion}</Badge>
                  </>
                }
              />
            );
          })}
        </div>
      )}
    </ListLayout>
  );
}
