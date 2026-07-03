"use client";

import Link from "next/link";
import { GripVertical } from "lucide-react";
import { useCallback } from "react";

import { ListLayout } from "@/components/layout/list-layout";
import { PageActions } from "@/components/layout/page-actions";
import { Button } from "@/components/ui/button";
import { DashboardWidget } from "@/components/ui/dashboard-widget";
import { EmptyState } from "@/components/ui/empty-state";
import { ErrorState } from "@/components/ui/error-state";
import { PageSkeleton } from "@/components/ui/page-skeleton";
import { StatusChip } from "@/components/ui/status-chip";
import { useTaskBoard, useTaskMutations } from "@/hooks/use-tasks";
import { formatDate } from "@/lib/date";
import { taskPriorityLabels, taskStatusLabels } from "@/lib/task-labels";
import { cn } from "@/lib/utils";
import { useTaskBoardStore } from "@/stores/task-board-store";
import type { TaskBoardCard, TaskBoardColumn } from "@/types/tasks";

export default function TaskBoardPage() {
  const { data: board, isLoading, isError, refetch } = useTaskBoard();
  const mutations = useTaskMutations();
  const draggingTaskId = useTaskBoardStore((s) => s.draggingTaskId);
  const targetColumnId = useTaskBoardStore((s) => s.targetColumnId);
  const startDrag = useTaskBoardStore((s) => s.startDrag);
  const setTargetColumn = useTaskBoardStore((s) => s.setTargetColumn);
  const endDrag = useTaskBoardStore((s) => s.endDrag);

  const handleDrop = useCallback(
    async (column: TaskBoardColumn, dropIndex: number) => {
      if (!draggingTaskId) return;
      await mutations.moveKanban.mutateAsync({
        id: draggingTaskId,
        columnId: column.columnId ?? null,
        orderIndex: dropIndex,
      });
      endDrag();
    },
    [draggingTaskId, mutations.moveKanban, endDrag],
  );

  if (isLoading) return <PageSkeleton />;
  if (isError || !board) {
    return <ErrorState title="Pano yüklenemedi" onRetry={() => void refetch()} />;
  }

  const columns = [...board.columns].sort((a, b) => a.orderIndex - b.orderIndex);

  return (
    <ListLayout
      title="Görev Panosu"
      description="Kanban görünümü — sürükle bırak ile taşıyın"
      breadcrumbs={[
        { label: "Ana Sayfa", href: "/dashboard" },
        { label: "Görevler", href: "/tasks" },
        { label: "Pano" },
      ]}
      maxWidth="full"
      actions={
        <PageActions>
          <Button variant="outline" asChild>
            <Link href="/tasks">Liste</Link>
          </Button>
          <Button asChild>
            <Link href="/tasks/new">Yeni Görev</Link>
          </Button>
        </PageActions>
      }
    >
      {columns.length === 0 ? (
        <EmptyState
          title="Pano boş"
          description="Henüz kanban sütunu tanımlanmamış."
          action={
            <Button asChild>
              <Link href="/tasks/new">Yeni Görev</Link>
            </Button>
          }
        />
      ) : (
        <div className="flex gap-4 overflow-x-auto pb-4">
          {columns.map((column) => (
            <BoardColumn
              key={column.columnId ?? column.name}
              column={column}
              isDropTarget={targetColumnId === (column.columnId ?? null)}
              draggingTaskId={draggingTaskId}
              onDragStart={(taskId) => startDrag(taskId, column.columnId ?? null)}
              onDragEnter={() => setTargetColumn(column.columnId ?? null)}
              onDrop={(index) => void handleDrop(column, index)}
              onDragEnd={endDrag}
            />
          ))}
        </div>
      )}
    </ListLayout>
  );
}

type BoardColumnProps = {
  column: TaskBoardColumn;
  isDropTarget: boolean;
  draggingTaskId: string | null;
  onDragStart: (taskId: string) => void;
  onDragEnter: () => void;
  onDrop: (index: number) => void;
  onDragEnd: () => void;
};

function BoardColumn({
  column,
  isDropTarget,
  draggingTaskId,
  onDragStart,
  onDragEnter,
  onDrop,
  onDragEnd,
}: BoardColumnProps) {
  const cards = [...column.cards].sort((a, b) => a.kanbanOrderIndex - b.kanbanOrderIndex);
  const statusLabel =
    column.mappedStatus != null ? taskStatusLabels[column.mappedStatus] : null;

  return (
    <DashboardWidget
      title={column.name}
      description={statusLabel ?? undefined}
      className={cn(
        "w-72 shrink-0 transition-colors",
        isDropTarget && "ring-2 ring-primary",
      )}
      contentClassName="space-y-2"
      actions={<StatusChip label={String(cards.length)} dot={false} tone="neutral" />}
    >
      <div
        onDragOver={(e) => {
          e.preventDefault();
          onDragEnter();
        }}
        onDrop={(e) => {
          e.preventDefault();
          onDrop(cards.length);
        }}
      >
        {cards.length === 0 ? (
          <p className="rounded border border-dashed p-4 text-center text-xs text-muted-foreground">
            Görev yok
          </p>
        ) : null}
        {cards.map((card, index) => (
          <BoardCard
            key={card.taskId}
            card={card}
            isDragging={draggingTaskId === card.taskId}
            onDragStart={() => onDragStart(card.taskId)}
            onDragEnd={onDragEnd}
            onDragOver={(e) => {
              e.preventDefault();
              e.stopPropagation();
              onDragEnter();
            }}
            onDrop={(e) => {
              e.preventDefault();
              e.stopPropagation();
              onDrop(index);
            }}
          />
        ))}
      </div>
    </DashboardWidget>
  );
}

type BoardCardProps = {
  card: TaskBoardCard;
  isDragging: boolean;
  onDragStart: () => void;
  onDragEnd: () => void;
  onDragOver: (e: React.DragEvent) => void;
  onDrop: (e: React.DragEvent) => void;
};

function BoardCard({
  card,
  isDragging,
  onDragStart,
  onDragEnd,
  onDragOver,
  onDrop,
}: BoardCardProps) {
  return (
    <div
      draggable
      onDragStart={onDragStart}
      onDragEnd={onDragEnd}
      onDragOver={onDragOver}
      onDrop={onDrop}
      className={cn(
        "rounded-lg border bg-background p-3 shadow-sm transition-opacity",
        isDragging && "opacity-50",
      )}
    >
      <div className="flex items-start gap-2">
        <GripVertical className="mt-0.5 h-4 w-4 shrink-0 cursor-grab text-muted-foreground" />
        <div className="min-w-0 flex-1">
          <Link
            href={`/tasks/${card.taskId}`}
            className="block text-sm font-medium hover:underline"
            onClick={(e) => e.stopPropagation()}
          >
            {card.title}
          </Link>
          <div className="mt-2 flex flex-wrap gap-1">
            <StatusChip label={taskPriorityLabels[card.priority]} tone="neutral" />
            {card.isOverdue ? <StatusChip label="Gecikmiş" tone="danger" /> : null}
          </div>
          <div className="mt-2 flex items-center justify-between text-[10px] text-muted-foreground">
            <span>%{card.progressPercent}</span>
            {card.dueDate ? <span>{formatDate(card.dueDate)}</span> : null}
          </div>
        </div>
      </div>
    </div>
  );
}
