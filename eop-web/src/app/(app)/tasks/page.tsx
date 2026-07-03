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
import { useTasksSearch } from "@/hooks/use-tasks";
import { PERMISSIONS } from "@/lib/auth/permissions";
import { formatDate } from "@/lib/date";
import {
  taskPriorityLabels,
  taskSourceLabels,
  taskStatusLabels,
} from "@/lib/task-labels";
import { WorkTaskStatus } from "@/types/tasks";

function taskStatusTone(
  status: WorkTaskStatus,
): "neutral" | "info" | "success" | "warning" | "danger" {
  switch (status) {
    case WorkTaskStatus.Done:
      return "success";
    case WorkTaskStatus.InProgress:
      return "info";
    case WorkTaskStatus.Blocked:
    case WorkTaskStatus.Cancelled:
      return "danger";
    case WorkTaskStatus.OnHold:
      return "warning";
    default:
      return "neutral";
  }
}

export default function TaskListPage() {
  const [keywords, setKeywords] = useState("");
  const debouncedKeywords = useDebouncedValue(keywords);
  const [status, setStatus] = useState<WorkTaskStatus | "">("");
  const { data, isLoading, isError, refetch } = useTasksSearch({
    pageNumber: 1,
    pageSize: 20,
    filter: {
      keywords: debouncedKeywords || undefined,
      status: status === "" ? undefined : status,
    },
  });

  const initialLoading = isLoading && !data;

  return (
    <ListLayout
      title="Görevler"
      description="Kurumsal görev ve aksiyon merkezi"
      breadcrumbs={[
        { label: "Ana Sayfa", href: "/dashboard" },
        { label: "Görevler" },
      ]}
      actions={
        <PageActions>
          <Button variant="outline" asChild>
            <Link href="/tasks/my">Görevlerim</Link>
          </Button>
          <Button variant="outline" asChild>
            <Link href="/tasks/board">Pano</Link>
          </Button>
          <Button variant="outline" asChild>
            <Link href="/tasks/calendar">Takvim</Link>
          </Button>
          <Button variant="outline" asChild>
            <Link href="/tasks/department">Departman</Link>
          </Button>
          <Button variant="outline" asChild>
            <Link href="/tasks/dashboard">Dashboard</Link>
          </Button>
          <PermissionButton permission={PERMISSIONS.tasks.manage} asChild>
            <Link href="/tasks/new">Yeni Görev</Link>
          </PermissionButton>
        </PageActions>
      }
      filters={
        <>
          <SearchInput
            placeholder="Anahtar kelime…"
            value={keywords}
            onChange={(e) => setKeywords(e.target.value)}
            containerClassName="flex-1"
          />
          <select
            className="h-10 rounded-lg border bg-background px-3 text-sm"
            value={status === "" ? "" : String(status)}
            onChange={(e) =>
              setStatus(e.target.value === "" ? "" : (Number(e.target.value) as WorkTaskStatus))
            }
          >
            <option value="">Tüm durumlar</option>
            {Object.entries(taskStatusLabels).map(([k, label]) => (
              <option key={k} value={k}>
                {label}
              </option>
            ))}
          </select>
        </>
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
          title="Henüz görev yok"
          description="İlk görevinizi oluşturun veya filtreleri temizleyin."
          action={
            <Button asChild>
              <Link href="/tasks/new">Yeni Görev</Link>
            </Button>
          }
        />
      ) : (
        <div className="grid gap-3">
          {data?.items?.map((task) => (
            <EntityCard
              key={task.id}
              href={`/tasks/${task.id}`}
              title={task.title}
              meta={
                <span className="flex flex-wrap items-center gap-2">
                  <StatusChip
                    label={taskStatusLabels[task.status]}
                    tone={taskStatusTone(task.status)}
                  />
                  <span>{taskPriorityLabels[task.priority]}</span>
                  <span>{taskSourceLabels[task.source]}</span>
                  {task.isOverdue ? (
                    <StatusChip label="Gecikmiş" tone="danger" />
                  ) : null}
                </span>
              }
              right={
                <div className="text-right text-xs text-muted-foreground">
                  {task.dueDate ? <p>Bitiş: {formatDate(task.dueDate)}</p> : null}
                  <p>İlerleme: %{task.progressPercent}</p>
                </div>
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
