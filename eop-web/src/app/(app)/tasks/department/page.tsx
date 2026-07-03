"use client";

import Link from "next/link";
import { useState } from "react";

import { ListLayout } from "@/components/layout/list-layout";
import { PageActions } from "@/components/layout/page-actions";
import { TableToolbar } from "@/components/layout/table-toolbar";
import { Button } from "@/components/ui/button";
import { EmptyState } from "@/components/ui/empty-state";
import { EntityCard } from "@/components/ui/entity-card";
import { PageSkeleton } from "@/components/ui/page-skeleton";
import { SearchInput } from "@/components/ui/search-input";
import { StatusChip } from "@/components/ui/status-chip";
import { Label } from "@/components/ui/label";
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/components/ui/select";
import { useDebouncedValue } from "@/hooks/use-debounced-value";
import { useDepartmentTasks } from "@/hooks/use-tasks";
import { useDepartments } from "@/hooks/use-meetings";
import { formatDate } from "@/lib/date";
import { taskPriorityLabels, taskStatusLabels } from "@/lib/task-labels";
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

export default function DepartmentTasksPage() {
  const departmentsQuery = useDepartments();
  const [departmentId, setDepartmentId] = useState("");
  const [keywords, setKeywords] = useState("");
  const debouncedKeywords = useDebouncedValue(keywords);
  const [status, setStatus] = useState<WorkTaskStatus | "">("");

  const { data, isLoading } = useDepartmentTasks(departmentId, {
    pageNumber: 1,
    pageSize: 20,
    keywords: debouncedKeywords || undefined,
    status: status === "" ? undefined : status,
  });

  const departments = departmentsQuery.data?.items ?? [];

  if (departmentsQuery.isLoading) return <PageSkeleton />;

  return (
    <ListLayout
      title="Departman Görevleri"
      description="Departmana göre görev görünümü"
      breadcrumbs={[
        { label: "Ana Sayfa", href: "/dashboard" },
        { label: "Görevler", href: "/tasks" },
        { label: "Departman Görevleri" },
      ]}
      actions={
        <PageActions>
          <Button variant="outline" asChild>
            <Link href="/tasks">Tüm Görevler</Link>
          </Button>
        </PageActions>
      }
      filters={
        departments.length === 0 ? (
          <p className="text-sm text-muted-foreground">
            Henüz departman tanımlı değil. Yönetim panelinden departman ekleyebilirsiniz.
          </p>
        ) : (
          <>
            <div className="space-y-2 sm:w-64">
              <Label>Departman</Label>
              <Select value={departmentId} onValueChange={setDepartmentId}>
                <SelectTrigger>
                  <SelectValue placeholder="Departman seçin" />
                </SelectTrigger>
                <SelectContent>
                  {departments.map((d) => (
                    <SelectItem key={d.id} value={d.id}>
                      {d.name}
                    </SelectItem>
                  ))}
                </SelectContent>
              </Select>
            </div>
            <SearchInput
              placeholder="Anahtar kelime…"
              value={keywords}
              onChange={(e) => setKeywords(e.target.value)}
              disabled={!departmentId}
              containerClassName="flex-1"
            />
            <select
              className="h-10 w-full rounded-md border bg-background px-3 text-sm sm:w-48"
              value={status === "" ? "" : String(status)}
              disabled={!departmentId}
              onChange={(e) =>
                setStatus(
                  e.target.value === "" ? "" : (Number(e.target.value) as WorkTaskStatus),
                )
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
        )
      }
    >
      {!departmentId ? (
        <EmptyState
          title="Departman seçin"
          description="Görevleri görmek için bir departman seçin."
        />
      ) : isLoading && !data ? (
        <PageSkeleton rows={4} />
      ) : data?.items?.length === 0 ? (
        <EmptyState
          title="Görev bulunamadı"
          description="Bu departmanda görev bulunamadı."
        />
      ) : (
        <>
          {data?.items?.length ? (
            <TableToolbar meta={`${data.items.length} kayıt gösteriliyor`} />
          ) : null}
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
        </>
      )}
    </ListLayout>
  );
}
