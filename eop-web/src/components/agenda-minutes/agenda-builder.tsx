"use client";

import { GripVertical, Lock, Play, Square } from "lucide-react";
import { useState } from "react";

import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { Textarea } from "@/components/ui/textarea";
import {
  useAgendaCatalog,
  useAgendaItems,
  useAgendaMutations,
} from "@/hooks/use-agenda-minutes";
import { agendaItemStatusLabels } from "@/lib/agenda-minutes-labels";
import type { AgendaItem } from "@/types/agenda-minutes";
import { AgendaItemStatus } from "@/types/agenda-minutes";

type AgendaBuilderProps = {
  meetingId: string;
  ownerUserId: string;
};

export function AgendaBuilder({ meetingId, ownerUserId }: AgendaBuilderProps) {
  const { data: items = [], isLoading } = useAgendaItems(meetingId);
  const { templates } = useAgendaCatalog(meetingId);
  const mutations = useAgendaMutations(meetingId);
  const [dragId, setDragId] = useState<string | null>(null);
  const [newTitle, setNewTitle] = useState("");
  const [newDuration, setNewDuration] = useState(15);

  const sorted = [...items].sort((a, b) => a.orderIndex - b.orderIndex);

  const handleDrop = async (targetId: string) => {
    if (!dragId || dragId === targetId) return;
    const reordered = [...sorted];
    const fromIdx = reordered.findIndex((i) => i.id === dragId);
    const toIdx = reordered.findIndex((i) => i.id === targetId);
    if (fromIdx < 0 || toIdx < 0) return;

    const [moved] = reordered.splice(fromIdx, 1);
    reordered.splice(toIdx, 0, moved);

    await mutations.reorder.mutateAsync(
      reordered.map((item, index) => ({
        agendaItemId: item.id,
        orderIndex: index,
      })),
    );
    setDragId(null);
  };

  const handleCreate = async () => {
    if (!newTitle.trim()) return;
    await mutations.create.mutateAsync({
      title: newTitle.trim(),
      orderIndex: sorted.length,
      estimatedDurationMinutes: newDuration,
      isPrivate: false,
    });
    setNewTitle("");
  };

  if (isLoading) {
    return <p className="text-sm text-muted-foreground">Gündem yükleniyor…</p>;
  }

  return (
    <div className="space-y-6">
      <div className="flex flex-wrap items-end gap-3">
        {templates.data && templates.data.length > 0 && (
          <div className="space-y-1">
            <Label>Şablon Uygula</Label>
            <select
              className="h-9 rounded-md border bg-background px-3 text-sm"
              defaultValue=""
              onChange={async (e) => {
                if (e.target.value) {
                  await mutations.applyTemplate.mutateAsync(e.target.value);
                  e.target.value = "";
                }
              }}
            >
              <option value="">Şablon seçin…</option>
              {templates.data.map((t) => (
                <option key={t.id} value={t.id}>
                  {t.name} ({t.itemCount} madde)
                </option>
              ))}
            </select>
          </div>
        )}
      </div>

      <div className="space-y-2 rounded-lg border p-4">
        <Label>Yeni Gündem Maddesi</Label>
        <div className="flex flex-col gap-2 sm:flex-row">
          <Input
            placeholder="Başlık"
            value={newTitle}
            onChange={(e) => setNewTitle(e.target.value)}
          />
          <Input
            type="number"
            min={1}
            className="sm:w-28"
            value={newDuration}
            onChange={(e) => setNewDuration(Number(e.target.value))}
            placeholder="dk"
          />
          <Button onClick={handleCreate} disabled={mutations.create.isPending}>
            Ekle
          </Button>
        </div>
      </div>

      <div className="space-y-2">
        {sorted.length === 0 && (
          <p className="text-sm text-muted-foreground">Henüz gündem maddesi yok.</p>
        )}
        {sorted.map((item) => (
          <AgendaItemRow
            key={item.id}
            item={item}
            ownerUserId={ownerUserId}
            meetingId={meetingId}
            isDragging={dragId === item.id}
            onDragStart={() => setDragId(item.id)}
            onDragOver={(e) => e.preventDefault()}
            onDrop={() => void handleDrop(item.id)}
            onStart={() => mutations.start.mutate(item.id)}
            onFinish={() => mutations.finish.mutate({ itemId: item.id })}
            onDelete={() => mutations.remove.mutate(item.id)}
          />
        ))}
      </div>
    </div>
  );
}

function AgendaItemRow({
  item,
  ownerUserId,
  meetingId,
  isDragging,
  onDragStart,
  onDragOver,
  onDrop,
  onStart,
  onFinish,
  onDelete,
}: {
  item: AgendaItem;
  ownerUserId: string;
  meetingId: string;
  isDragging: boolean;
  onDragStart: () => void;
  onDragOver: (e: React.DragEvent) => void;
  onDrop: () => void;
  onStart: () => void;
  onFinish: () => void;
  onDelete: () => void;
}) {
  const mutations = useAgendaMutations(meetingId);
  const [editing, setEditing] = useState(false);
  const [title, setTitle] = useState(item.title);
  const [notes, setNotes] = useState(item.notes ?? "");
  const [duration, setDuration] = useState(item.estimatedDurationMinutes);

  const save = async () => {
    await mutations.update.mutateAsync({
      itemId: item.id,
      title,
      notes,
      estimatedDurationMinutes: duration,
      ownerUserId,
      departmentId: item.departmentId,
      categoryId: item.categoryId,
      isPrivate: item.isPrivate,
      tagIds: item.tagIds,
      privateViewerUserIds: item.privateViewerUserIds,
    });
    setEditing(false);
  };

  return (
    <div
      draggable
      onDragStart={onDragStart}
      onDragOver={onDragOver}
      onDrop={onDrop}
      className={`flex gap-3 rounded-lg border p-4 transition-opacity ${
        isDragging ? "opacity-50" : ""
      }`}
    >
      <GripVertical className="mt-1 h-5 w-5 shrink-0 cursor-grab text-muted-foreground" />

      <div className="min-w-0 flex-1 space-y-2">
        <div className="flex flex-wrap items-center gap-2">
          {editing ? (
            <Input value={title} onChange={(e) => setTitle(e.target.value)} />
          ) : (
            <span className="font-medium">{item.title}</span>
          )}
          <Badge variant="outline">
            {agendaItemStatusLabels[item.status] ?? item.status}
          </Badge>
          {item.isPrivate && (
            <Badge variant="secondary">
              <Lock className="mr-1 h-3 w-3" />
              Özel
            </Badge>
          )}
          <span className="text-xs text-muted-foreground">
            {item.estimatedDurationMinutes} dk
            {item.actualDurationMinutes != null &&
              ` / ${item.actualDurationMinutes} dk gerçekleşen`}
          </span>
        </div>

        {editing && (
          <div className="space-y-2">
            <Textarea
              placeholder="Notlar"
              value={notes}
              onChange={(e) => setNotes(e.target.value)}
            />
            <Input
              type="number"
              min={1}
              value={duration}
              onChange={(e) => setDuration(Number(e.target.value))}
            />
          </div>
        )}

        {!editing && item.notes && (
          <p className="text-sm text-muted-foreground">{item.notes}</p>
        )}
      </div>

      <div className="flex shrink-0 flex-col gap-1">
        {item.status !== AgendaItemStatus.InProgress &&
          item.status !== AgendaItemStatus.Completed && (
            <Button size="sm" variant="outline" onClick={onStart}>
              <Play className="mr-1 h-3 w-3" />
              Başlat
            </Button>
          )}
        {item.status === AgendaItemStatus.InProgress && (
          <Button size="sm" variant="outline" onClick={onFinish}>
            <Square className="mr-1 h-3 w-3" />
            Bitir
          </Button>
        )}
        <Button
          size="sm"
          variant="ghost"
          onClick={() => (editing ? void save() : setEditing(true))}
        >
          {editing ? "Kaydet" : "Düzenle"}
        </Button>
        <Button size="sm" variant="ghost" onClick={onDelete}>
          Sil
        </Button>
      </div>
    </div>
  );
}
