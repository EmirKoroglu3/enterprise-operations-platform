"use client";

import { History, MessageSquare, Save, Send } from "lucide-react";
import { useEffect, useState } from "react";

import { RichTextEditor } from "@/components/agenda-minutes/rich-text-editor";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import {
  useMinutes,
  useMinutesAutoSave,
  useMinutesMutations,
  useMinutesVersions,
  usePendingFoundation,
} from "@/hooks/use-agenda-minutes";
import { minutesStatusLabels, priorityLabels } from "@/lib/agenda-minutes-labels";
import { formatDateTime } from "@/lib/date";
import { useLiveMeetingStore } from "@/stores/live-meeting-store";
import { MeetingPriority, MinutesStatus } from "@/types/agenda-minutes";

type MinutesEditorProps = {
  meetingId: string;
  currentUserId: string;
};

export function MinutesEditor({ meetingId, currentUserId }: MinutesEditorProps) {
  const { data: minutes, isLoading, isError } = useMinutes(meetingId);
  const { data: versions = [] } = useMinutesVersions(meetingId);
  const { decisions, actions } = usePendingFoundation(meetingId);
  const mutations = useMinutesMutations(meetingId);
  const isAutoSaving = useLiveMeetingStore((s) => s.isAutoSaving);
  const lastAutoSavedAt = useLiveMeetingStore((s) => s.lastAutoSavedAt);

  const [newSectionTitle, setNewSectionTitle] = useState("");
  const [editingSections, setEditingSections] = useState<
    Record<string, { title: string; contentHtml: string }>
  >({});

  const isDraft = minutes?.status === MinutesStatus.Draft;
  useMinutesAutoSave(meetingId, Boolean(minutes && isDraft));

  useEffect(() => {
    if (!minutes && !isLoading && !isError) {
      void mutations.ensure.mutateAsync();
    }
  }, [minutes, isLoading, isError, mutations.ensure]);

  if (isLoading) {
    return <p className="text-sm text-muted-foreground">Tutanak yükleniyor…</p>;
  }

  if (isError) {
    return <p className="text-destructive">Tutanak yüklenemedi.</p>;
  }

  const handleAddSection = async () => {
    if (!newSectionTitle.trim()) return;
    await mutations.addSection.mutateAsync({
      title: newSectionTitle.trim(),
      contentHtml: "<p></p>",
      orderIndex: minutes?.sections.length ?? 0,
    });
    setNewSectionTitle("");
  };

  const handleSaveSection = async (sectionId: string) => {
    const draft = editingSections[sectionId];
    if (!draft) return;
    await mutations.updateSection.mutateAsync({
      sectionId,
      title: draft.title,
      contentHtml: draft.contentHtml,
    });
    await mutations.autoSave.mutateAsync();
  };

  return (
    <div className="space-y-6">
      <div className="flex flex-wrap items-center justify-between gap-4">
        <div className="flex items-center gap-2">
          <h2 className="text-lg font-semibold">Toplantı Tutanağı</h2>
          <Badge variant="outline">
            {minutesStatusLabels[minutes?.status ?? 0]}
          </Badge>
          <span className="text-xs text-muted-foreground">
            v{minutes?.versionNumber ?? 1}
          </span>
        </div>
        <div className="flex flex-wrap items-center gap-2">
          {isAutoSaving ? (
            <span className="text-xs text-muted-foreground">Kaydediliyor…</span>
          ) : lastAutoSavedAt ? (
            <span className="text-xs text-muted-foreground">
              Son kayıt: {formatDateTime(lastAutoSavedAt)}
            </span>
          ) : null}
          {isDraft && (
            <>
              <Button
                size="sm"
                variant="outline"
                onClick={() => mutations.autoSave.mutate()}
              >
                <Save className="mr-1 h-4 w-4" />
                Kaydet
              </Button>
              <Button
                size="sm"
                onClick={() => mutations.publish.mutate()}
                disabled={mutations.publish.isPending}
              >
                <Send className="mr-1 h-4 w-4" />
                Yayınla
              </Button>
            </>
          )}
        </div>
      </div>

      {isDraft && (
        <div className="flex flex-col gap-2 rounded-lg border p-4 sm:flex-row">
          <Input
            placeholder="Yeni bölüm başlığı"
            value={newSectionTitle}
            onChange={(e) => setNewSectionTitle(e.target.value)}
          />
          <Button onClick={() => void handleAddSection()}>Bölüm Ekle</Button>
        </div>
      )}

      <div className="space-y-4">
        {minutes?.sections
          .sort((a, b) => a.orderIndex - b.orderIndex)
          .map((section) => {
            const draft = editingSections[section.id] ?? {
              title: section.title,
              contentHtml: section.contentHtml,
            };
            return (
              <Card key={section.id}>
                <CardHeader>
                  {isDraft ? (
                    <Input
                      value={draft.title}
                      onChange={(e) =>
                        setEditingSections((prev) => ({
                          ...prev,
                          [section.id]: { ...draft, title: e.target.value },
                        }))
                      }
                    />
                  ) : (
                    <CardTitle className="text-base">{section.title}</CardTitle>
                  )}
                </CardHeader>
                <CardContent className="space-y-4">
                  <RichTextEditor
                    value={draft.contentHtml}
                    onChange={(html) =>
                      setEditingSections((prev) => ({
                        ...prev,
                        [section.id]: { ...draft, contentHtml: html },
                      }))
                    }
                    disabled={!isDraft}
                  />

                  {section.speakerEntries.length > 0 && (
                    <div className="space-y-1">
                      <Label className="text-xs">Konuşmacı Notları</Label>
                      {section.speakerEntries.map((entry) => (
                        <div
                          key={entry.id}
                          className="rounded border-l-2 border-primary/40 pl-3 text-sm"
                        >
                          <span className="text-xs text-muted-foreground">
                            {formatDateTime(entry.notedAt)}
                          </span>
                          <p>{entry.note}</p>
                        </div>
                      ))}
                    </div>
                  )}

                  {section.comments.length > 0 && (
                    <div className="space-y-1">
                      <Label className="text-xs flex items-center gap-1">
                        <MessageSquare className="h-3 w-3" />
                        Yorumlar
                      </Label>
                      {section.comments.map((c) => (
                        <div key={c.id} className="rounded bg-muted p-2 text-sm">
                          {c.content}
                          {c.mentionedUserId && (
                            <span className="ml-1 text-primary">@mention</span>
                          )}
                        </div>
                      ))}
                    </div>
                  )}

                  {isDraft && (
                    <div className="flex flex-wrap gap-2">
                      <Button
                        size="sm"
                        variant="outline"
                        onClick={() => void handleSaveSection(section.id)}
                      >
                        Bölümü Kaydet
                      </Button>
                      <Button
                        size="sm"
                        variant="ghost"
                        onClick={() =>
                          mutations.addSpeakerNote.mutate({
                            sectionId: section.id,
                            speakerUserId: currentUserId,
                            note: "Konuşma notu",
                            notedAt: new Date().toISOString(),
                          })
                        }
                      >
                        Konuşmacı Notu
                      </Button>
                      <Button
                        size="sm"
                        variant="ghost"
                        onClick={() =>
                          mutations.addComment.mutate({
                            sectionId: section.id,
                            content: "Yorum eklendi",
                          })
                        }
                      >
                        Yorum
                      </Button>
                      <Button
                        size="sm"
                        variant="ghost"
                        onClick={() =>
                          mutations.createPendingDecision.mutate({
                            title: `Karar: ${draft.title}`,
                            minutesSectionId: section.id,
                          })
                        }
                      >
                        Bekleyen Karar
                      </Button>
                      <Button
                        size="sm"
                        variant="ghost"
                        onClick={() =>
                          mutations.createPendingAction.mutate({
                            title: `Aksiyon: ${draft.title}`,
                            responsibleUserId: currentUserId,
                            priority: MeetingPriority.Medium,
                            minutesSectionId: section.id,
                          })
                        }
                      >
                        Aksiyon Maddesi
                      </Button>
                      <Button
                        size="sm"
                        variant="ghost"
                        onClick={() =>
                          mutations.deleteSection.mutate(section.id)
                        }
                      >
                        Sil
                      </Button>
                    </div>
                  )}
                </CardContent>
              </Card>
            );
          })}
      </div>

      {versions.length > 0 && (
        <Card>
          <CardHeader>
            <CardTitle className="flex items-center gap-2 text-base">
              <History className="h-4 w-4" />
              Sürüm Geçmişi
            </CardTitle>
          </CardHeader>
          <CardContent className="space-y-2">
            {versions.map((v) => (
              <div
                key={v.id}
                className="flex items-center justify-between rounded border p-3"
              >
                <span className="text-sm">
                  Sürüm {v.versionNumber} — {formatDateTime(v.createdAt)}
                </span>
                {isDraft && (
                  <Button
                    size="sm"
                    variant="outline"
                    onClick={() => mutations.restoreVersion.mutate(v.id)}
                  >
                    Geri Yükle
                  </Button>
                )}
              </div>
            ))}
          </CardContent>
        </Card>
      )}

      {(decisions.data?.length ?? 0) > 0 && (
        <Card>
          <CardHeader>
            <CardTitle className="text-base">Bekleyen Kararlar (Faz 7)</CardTitle>
          </CardHeader>
          <CardContent className="space-y-2">
            {decisions.data?.map((d) => (
              <div key={d.id} className="rounded border p-2 text-sm">
                <p className="font-medium">{d.title}</p>
                {d.description && (
                  <p className="text-muted-foreground">{d.description}</p>
                )}
              </div>
            ))}
          </CardContent>
        </Card>
      )}

      {(actions.data?.length ?? 0) > 0 && (
        <Card>
          <CardHeader>
            <CardTitle className="text-base">Bekleyen Aksiyonlar (Faz 8)</CardTitle>
          </CardHeader>
          <CardContent className="space-y-2">
            {actions.data?.map((a) => (
              <div key={a.id} className="rounded border p-2 text-sm">
                <p className="font-medium">{a.title}</p>
                <Badge variant="outline" className="mt-1">
                  {priorityLabels[a.priority]}
                </Badge>
              </div>
            ))}
          </CardContent>
        </Card>
      )}
    </div>
  );
}
