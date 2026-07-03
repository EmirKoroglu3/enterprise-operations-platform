"use client";

import { Pause, Play, Square } from "lucide-react";
import Link from "next/link";

import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card";
import {
  useAgendaItems,
  useSession,
  useSessionMutations,
} from "@/hooks/use-agenda-minutes";
import {
  agendaItemStatusLabels,
  sessionStatusLabels,
} from "@/lib/agenda-minutes-labels";
import { formatDateTime } from "@/lib/date";
import { MeetingSessionStatus } from "@/types/agenda-minutes";

type LiveMeetingScreenProps = {
  meetingId: string;
};

function formatDuration(seconds: number): string {
  const h = Math.floor(seconds / 3600);
  const m = Math.floor((seconds % 3600) / 60);
  const s = seconds % 60;
  if (h > 0) return `${h}s ${m}dk ${s}sn`;
  if (m > 0) return `${m}dk ${s}sn`;
  return `${s}sn`;
}

export function LiveMeetingScreen({ meetingId }: LiveMeetingScreenProps) {
  const { data: session, isLoading: sessionLoading } = useSession(meetingId);
  const { data: agenda = [] } = useAgendaItems(meetingId);
  const mutations = useSessionMutations(meetingId);

  const currentItem = agenda.find(
    (a) => a.id === session?.currentAgendaItemId,
  );
  const inProgress = agenda.filter((a) => a.status === 2);

  if (sessionLoading) {
    return <p className="text-sm text-muted-foreground">Oturum yükleniyor…</p>;
  }

  const status = session?.status ?? MeetingSessionStatus.NotStarted;

  return (
    <div className="space-y-6">
      <Card>
        <CardHeader className="flex flex-row items-center justify-between">
          <CardTitle>Canlı Toplantı Oturumu</CardTitle>
          <Badge variant={status === MeetingSessionStatus.InProgress ? "default" : "outline"}>
            {sessionStatusLabels[status] ?? status}
          </Badge>
        </CardHeader>
        <CardContent className="space-y-4">
          <div className="grid gap-4 sm:grid-cols-3">
            <Stat label="Başlangıç" value={
              session?.actualStartAt
                ? formatDateTime(session.actualStartAt)
                : "—"
            } />
            <Stat label="Bitiş" value={
              session?.actualEndAt
                ? formatDateTime(session.actualEndAt)
                : "—"
            } />
            <Stat
              label="Toplam Süre"
              value={formatDuration(session?.totalDurationSeconds ?? 0)}
            />
          </div>

          <div className="flex flex-wrap gap-2">
            {(status === MeetingSessionStatus.NotStarted ||
              status === MeetingSessionStatus.Finished) && (
              <Button
                onClick={() => mutations.start.mutate()}
                disabled={mutations.start.isPending}
              >
                <Play className="mr-2 h-4 w-4" />
                Toplantıyı Başlat
              </Button>
            )}
            {status === MeetingSessionStatus.InProgress && (
              <Button
                variant="outline"
                onClick={() => mutations.pause.mutate()}
                disabled={mutations.pause.isPending}
              >
                <Pause className="mr-2 h-4 w-4" />
                Duraklat
              </Button>
            )}
            {status === MeetingSessionStatus.Paused && (
              <Button
                onClick={() => mutations.resume.mutate()}
                disabled={mutations.resume.isPending}
              >
                <Play className="mr-2 h-4 w-4" />
                Devam Et
              </Button>
            )}
            {(status === MeetingSessionStatus.InProgress ||
              status === MeetingSessionStatus.Paused) && (
              <Button
                variant="destructive"
                onClick={() => mutations.finish.mutate()}
                disabled={mutations.finish.isPending}
              >
                <Square className="mr-2 h-4 w-4" />
                Toplantıyı Bitir
              </Button>
            )}
          </div>
        </CardContent>
      </Card>

      {currentItem && (
        <Card>
          <CardHeader>
            <CardTitle className="text-lg">Aktif Gündem Maddesi</CardTitle>
          </CardHeader>
          <CardContent>
            <p className="font-medium">{currentItem.title}</p>
            <p className="text-sm text-muted-foreground">
              {currentItem.estimatedDurationMinutes} dk tahmini
            </p>
          </CardContent>
        </Card>
      )}

      <Card>
        <CardHeader className="flex flex-row items-center justify-between">
          <CardTitle className="text-lg">Gündem Durumu</CardTitle>
          <Button variant="outline" size="sm" asChild>
            <Link href={`/meetings/${meetingId}/agenda`}>Gündem Düzenle</Link>
          </Button>
        </CardHeader>
        <CardContent className="space-y-2">
          {inProgress.length > 0 ? (
            inProgress.map((item) => (
              <div key={item.id} className="flex items-center justify-between rounded border p-3">
                <span>{item.title}</span>
                <Badge>{agendaItemStatusLabels[item.status]}</Badge>
              </div>
            ))
          ) : (
            <p className="text-sm text-muted-foreground">
              Devam eden gündem maddesi yok.
            </p>
          )}
        </CardContent>
      </Card>

      <div className="flex flex-wrap gap-2">
        <Button variant="outline" asChild>
          <Link href={`/meetings/${meetingId}/minutes`}>Tutanak</Link>
        </Button>
        <Button variant="outline" asChild>
          <Link href={`/meetings/${meetingId}/discussions`}>Tartışmalar</Link>
        </Button>
        <Button variant="outline" asChild>
          <Link href={`/meetings/${meetingId}/timeline`}>Zaman Çizelgesi</Link>
        </Button>
      </div>
    </div>
  );
}

function Stat({ label, value }: { label: string; value: string }) {
  return (
    <div>
      <p className="text-xs font-medium text-muted-foreground">{label}</p>
      <p className="mt-1 text-sm">{value}</p>
    </div>
  );
}
