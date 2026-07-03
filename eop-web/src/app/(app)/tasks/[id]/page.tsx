"use client";

import Link from "next/link";
import { useParams } from "next/navigation";
import { useState } from "react";

import { PermissionButton } from "@/components/auth/permission-button";
import { DetailLayout } from "@/components/layout/detail-layout";
import { InfoPanel } from "@/components/layout/info-panel";
import { PageActions } from "@/components/layout/page-actions";
import { ActivityFeed } from "@/components/ui/activity-feed";
import { Button } from "@/components/ui/button";
import { DashboardWidget } from "@/components/ui/dashboard-widget";
import { ErrorState } from "@/components/ui/error-state";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { PageSkeleton } from "@/components/ui/page-skeleton";
import { StatusChip } from "@/components/ui/status-chip";
import { Tabs, TabsContent, TabsList, TabsTrigger } from "@/components/ui/tabs";
import { Textarea } from "@/components/ui/textarea";
import { useTask, useTaskMutations } from "@/hooks/use-tasks";
import { PermissionGate } from "@/lib/auth/permission-gate";
import { PERMISSIONS } from "@/lib/auth/permissions";
import { formatDateTime } from "@/lib/date";
import {
  taskActivityTypeLabels,
  taskPriorityLabels,
  taskSourceLabels,
  taskStatusLabels,
} from "@/lib/task-labels";
import { WorkTaskPriority, WorkTaskStatus } from "@/types/tasks";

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

export default function TaskDetailPage() {
  const params = useParams<{ id: string }>();
  const id = params.id;
  const { data: task, isLoading, isError } = useTask(id);
  const mutations = useTaskMutations();

  const [editing, setEditing] = useState(false);
  const [title, setTitle] = useState("");
  const [description, setDescription] = useState("");
  const [priority, setPriority] = useState<WorkTaskPriority>(WorkTaskPriority.Medium);
  const [progressPercent, setProgressPercent] = useState(0);
  const [newComment, setNewComment] = useState("");
  const [cancelReason, setCancelReason] = useState("");
  const [statusDraft, setStatusDraft] = useState<WorkTaskStatus | null>(null);

  if (isLoading) return <PageSkeleton />;
  if (isError || !task) {
    return <ErrorState title="Görev bulunamadı" message="Görev yüklenemedi veya mevcut değil." />;
  }

  const selectedStatus = statusDraft ?? task.status;

  const save = async () => {
    await mutations.update.mutateAsync({
      id,
      payload: {
        title,
        description: description || null,
        priority,
        typeId: task.typeId ?? null,
        categoryId: task.categoryId ?? null,
        responsibleUserId: task.responsibleUserId ?? null,
        responsibleDepartmentId: task.responsibleDepartmentId ?? null,
        responsibleTeamId: task.responsibleTeamId ?? null,
        startDate: task.startDate ?? null,
        dueDate: task.dueDate ?? null,
        plannedHours: task.plannedHours ?? null,
        estimatedHours: task.estimatedHours ?? null,
        actualHours: task.actualHours ?? null,
        remainingHours: task.remainingHours ?? null,
        progressPercent,
      },
    });
    setEditing(false);
  };

  const addComment = async () => {
    if (!newComment.trim()) return;
    await mutations.addComment.mutateAsync({ id, content: newComment.trim() });
    setNewComment("");
  };

  return (
    <DetailLayout
      title={task.title}
      description={`${taskPriorityLabels[task.priority]} • ${taskSourceLabels[task.source]}`}
      breadcrumbs={[
        { label: "Ana Sayfa", href: "/dashboard" },
        { label: "Görevler", href: "/tasks" },
        { label: task.title },
      ]}
      headerMeta={
        <>
          <StatusChip
            label={taskStatusLabels[task.status]}
            tone={taskStatusTone(task.status)}
          />
          {task.isOverdue ? <StatusChip label="Gecikmiş" tone="danger" /> : null}
        </>
      }
      actions={
        <PageActions>
          <Button variant="outline" asChild>
            <Link href="/tasks">Liste</Link>
          </Button>
          <PermissionButton
            permission={PERMISSIONS.tasks.manage}
            variant="outline"
            onClick={() => {
              if (!editing) {
                setTitle(task.title);
                setDescription(task.description ?? "");
                setPriority(task.priority);
                setProgressPercent(task.progressPercent);
              }
              setEditing((v) => !v);
            }}
          >
            {editing ? "İptal" : "Düzenle"}
          </PermissionButton>
          {editing ? (
            <PermissionButton
              permission={PERMISSIONS.tasks.manage}
              onClick={() => void save()}
              disabled={mutations.update.isPending}
            >
              Kaydet
            </PermissionButton>
          ) : null}
        </PageActions>
      }
      aside={
        task.subtasks.length > 0 ? (
          <DashboardWidget title="Alt Görevler">
            <div className="space-y-2">
              {task.subtasks.map((s) => (
                <Link
                  key={s.id}
                  href={`/tasks/${s.id}`}
                  className="block rounded border p-2 text-sm hover:bg-accent"
                >
                  {s.title} — {taskStatusLabels[s.status]} (%{s.progressPercent})
                </Link>
              ))}
            </div>
          </DashboardWidget>
        ) : undefined
      }
    >
      <Tabs defaultValue="details">
        <TabsList>
          <TabsTrigger value="details">Detaylar</TabsTrigger>
          <TabsTrigger value="checklist">Kontrol Listesi</TabsTrigger>
          <TabsTrigger value="comments">Yorumlar</TabsTrigger>
          <TabsTrigger value="activity">Aktivite</TabsTrigger>
        </TabsList>

        <TabsContent value="details" className="mt-4">
          <DashboardWidget title="Detaylar">
            <div className="space-y-4">
              <div className="space-y-2">
                <Label>Başlık</Label>
                <Input
                  value={editing ? title : task.title}
                  onChange={(e) => setTitle(e.target.value)}
                  disabled={!editing}
                />
              </div>
              <div className="space-y-2">
                <Label>Açıklama</Label>
                <Textarea
                  value={editing ? description : (task.description ?? "")}
                  onChange={(e) => setDescription(e.target.value)}
                  disabled={!editing}
                />
              </div>
              <div className="grid gap-4 sm:grid-cols-2">
                <div className="space-y-2">
                  <Label>Öncelik</Label>
                  <select
                    className="h-9 w-full rounded-md border bg-background px-3 text-sm"
                    value={editing ? priority : task.priority}
                    disabled={!editing}
                    onChange={(e) => setPriority(Number(e.target.value) as WorkTaskPriority)}
                  >
                    {Object.entries(taskPriorityLabels).map(([k, label]) => (
                      <option key={k} value={k}>
                        {label}
                      </option>
                    ))}
                  </select>
                </div>
                <div className="space-y-2">
                  <Label>İlerleme (%)</Label>
                  <Input
                    type="number"
                    min={0}
                    max={100}
                    value={editing ? progressPercent : task.progressPercent}
                    disabled={!editing}
                    onChange={(e) => setProgressPercent(Number(e.target.value))}
                  />
                </div>
              </div>
              <div className="grid gap-4 text-sm sm:grid-cols-2">
                {task.dueDate ? (
                  <div>
                    <span className="text-muted-foreground">Bitiş: </span>
                    {formatDateTime(task.dueDate)}
                  </div>
                ) : null}
                {task.startDate ? (
                  <div>
                    <span className="text-muted-foreground">Başlangıç: </span>
                    {formatDateTime(task.startDate)}
                  </div>
                ) : null}
                {task.completedAt ? (
                  <div>
                    <span className="text-muted-foreground">Tamamlanma: </span>
                    {formatDateTime(task.completedAt)}
                  </div>
                ) : null}
              </div>

              <PermissionGate permission={PERMISSIONS.tasks.manage}>
                <InfoPanel title="Durum Değiştir" tone="info">
                  <div className="space-y-3">
                    <div className="flex flex-wrap gap-2">
                      <select
                        className="h-9 rounded-md border bg-background px-3 text-sm"
                        value={selectedStatus}
                        onChange={(e) =>
                          setStatusDraft(Number(e.target.value) as WorkTaskStatus)
                        }
                      >
                        {Object.entries(taskStatusLabels).map(([k, label]) => (
                          <option key={k} value={k}>
                            {label}
                          </option>
                        ))}
                      </select>
                      <Button
                        variant="outline"
                        onClick={() =>
                          mutations.setStatus.mutate(
                            { id, status: selectedStatus },
                            { onSuccess: () => setStatusDraft(null) },
                          )
                        }
                        disabled={mutations.setStatus.isPending || selectedStatus === task.status}
                      >
                        Durumu Güncelle
                      </Button>
                    </div>
                    <div className="space-y-2">
                      <Label>İptal Nedeni</Label>
                      <Textarea value={cancelReason} onChange={(e) => setCancelReason(e.target.value)} />
                      <Button
                        variant="destructive"
                        onClick={() => mutations.cancel.mutate({ id, reason: cancelReason })}
                        disabled={!cancelReason || mutations.cancel.isPending}
                      >
                        Görevi İptal Et
                      </Button>
                    </div>
                  </div>
                </InfoPanel>
              </PermissionGate>
            </div>
          </DashboardWidget>
        </TabsContent>

        <TabsContent value="checklist" className="mt-4">
          <DashboardWidget title="Kontrol Listesi">
            {task.checklistItems.length === 0 ? (
              <p className="text-sm text-muted-foreground">Kontrol listesi öğesi yok.</p>
            ) : (
              <div className="space-y-2">
                {task.checklistItems
                  .sort((a, b) => a.orderIndex - b.orderIndex)
                  .map((item) => (
                    <div
                      key={item.id}
                      className="flex items-center gap-2 rounded border p-2 text-sm"
                    >
                      <input type="checkbox" checked={item.isCompleted} readOnly />
                      <span className={item.isCompleted ? "line-through text-muted-foreground" : ""}>
                        {item.title}
                      </span>
                    </div>
                  ))}
              </div>
            )}
          </DashboardWidget>
        </TabsContent>

        <TabsContent value="comments" className="mt-4">
          <DashboardWidget title="Yorumlar">
            <div className="space-y-4">
              <div className="space-y-2">
                <Textarea
                  placeholder="Yorum yazın…"
                  value={newComment}
                  onChange={(e) => setNewComment(e.target.value)}
                />
                <Button
                  onClick={() => void addComment()}
                  disabled={!newComment.trim() || mutations.addComment.isPending}
                >
                  Yorum Ekle
                </Button>
              </div>
              {task.comments.length === 0 ? (
                <p className="text-sm text-muted-foreground">Henüz yorum yok.</p>
              ) : (
                <ActivityFeed
                  items={task.comments.map((c) => ({
                    id: c.id,
                    title: c.content,
                    time: formatDateTime(c.createdAt),
                  }))}
                />
              )}
            </div>
          </DashboardWidget>
        </TabsContent>

        <TabsContent value="activity" className="mt-4">
          <DashboardWidget title="Son Aktiviteler">
            {task.recentActivity.length === 0 ? (
              <p className="text-sm text-muted-foreground">Aktivite kaydı yok.</p>
            ) : (
              <ActivityFeed
                items={task.recentActivity.map((a, idx) => ({
                  id: String(idx),
                  title: taskActivityTypeLabels[a.activityType],
                  time: formatDateTime(a.occurredAt),
                  description: a.message,
                }))}
              />
            )}
          </DashboardWidget>
        </TabsContent>
      </Tabs>
    </DetailLayout>
  );
}
