"use client";

import { useState } from "react";

import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { Textarea } from "@/components/ui/textarea";
import {
  useAgendaItems,
  useDiscussionMutations,
  useDiscussions,
} from "@/hooks/use-agenda-minutes";
import { discussionStatusLabels } from "@/lib/agenda-minutes-labels";
import { DiscussionStatus } from "@/types/agenda-minutes";

type DiscussionPanelProps = {
  meetingId: string;
};

export function DiscussionPanel({ meetingId }: DiscussionPanelProps) {
  const { data: discussions = [], isLoading } = useDiscussions(meetingId);
  const { data: agenda = [] } = useAgendaItems(meetingId);
  const mutations = useDiscussionMutations(meetingId);

  const [title, setTitle] = useState("");
  const [summary, setSummary] = useState("");
  const [agendaItemId, setAgendaItemId] = useState("");

  const handleCreate = async () => {
    if (!title.trim()) return;
    await mutations.create.mutateAsync({
      title: title.trim(),
      summary: summary.trim() || undefined,
      agendaItemId: agendaItemId || undefined,
    });
    setTitle("");
    setSummary("");
    setAgendaItemId("");
  };

  if (isLoading) {
    return <p className="text-sm text-muted-foreground">Tartışmalar yükleniyor…</p>;
  }

  return (
    <div className="space-y-6">
      <Card>
        <CardHeader>
          <CardTitle>Yeni Tartışma</CardTitle>
        </CardHeader>
        <CardContent className="space-y-4">
          <div className="space-y-2">
            <Label>Başlık</Label>
            <Input value={title} onChange={(e) => setTitle(e.target.value)} />
          </div>
          <div className="space-y-2">
            <Label>Özet</Label>
            <Textarea value={summary} onChange={(e) => setSummary(e.target.value)} />
          </div>
          <div className="space-y-2">
            <Label>İlgili Gündem Maddesi</Label>
            <select
              className="h-9 w-full rounded-md border bg-background px-3 text-sm"
              value={agendaItemId}
              onChange={(e) => setAgendaItemId(e.target.value)}
            >
              <option value="">Seçiniz…</option>
              {agenda.map((item) => (
                <option key={item.id} value={item.id}>
                  {item.title}
                </option>
              ))}
            </select>
          </div>
          <Button onClick={() => void handleCreate()} disabled={mutations.create.isPending}>
            Tartışma Oluştur
          </Button>
        </CardContent>
      </Card>

      <div className="space-y-3">
        {discussions.length === 0 && (
          <p className="text-sm text-muted-foreground">Henüz tartışma yok.</p>
        )}
        {discussions.map((d) => (
          <Card key={d.id}>
            <CardContent className="flex flex-col gap-3 pt-6 sm:flex-row sm:items-start sm:justify-between">
              <div className="space-y-1">
                <div className="flex flex-wrap items-center gap-2">
                  <span className="font-medium">{d.title}</span>
                  <Badge variant="outline">
                    {discussionStatusLabels[d.status] ?? d.status}
                  </Badge>
                </div>
                {d.summary && (
                  <p className="text-sm text-muted-foreground">{d.summary}</p>
                )}
                {d.agendaItemId && (
                  <p className="text-xs text-muted-foreground">
                    Gündem:{" "}
                    {agenda.find((a) => a.id === d.agendaItemId)?.title ?? d.agendaItemId}
                  </p>
                )}
              </div>
              <select
                className="h-9 rounded-md border bg-background px-3 text-sm"
                value={d.status}
                onChange={(e) =>
                  mutations.update.mutate({
                    discussionId: d.id,
                    title: d.title,
                    summary: d.summary ?? undefined,
                    status: Number(e.target.value) as DiscussionStatus,
                  })
                }
              >
                {Object.entries(discussionStatusLabels).map(([value, label]) => (
                  <option key={value} value={value}>
                    {label}
                  </option>
                ))}
              </select>
            </CardContent>
          </Card>
        ))}
      </div>
    </div>
  );
}
