"use client";

import { Badge } from "@/components/ui/badge";
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card";
import { useTimeline } from "@/hooks/use-agenda-minutes";
import { timelineEventLabels } from "@/lib/agenda-minutes-labels";
import { formatDateTime } from "@/lib/date";

type MeetingTimelineProps = {
  meetingId: string;
};

export function MeetingTimeline({ meetingId }: MeetingTimelineProps) {
  const { data: events = [], isLoading } = useTimeline(meetingId);

  if (isLoading) {
    return <p className="text-sm text-muted-foreground">Zaman çizelgesi yükleniyor…</p>;
  }

  const sorted = [...events].sort(
    (a, b) => new Date(b.occurredAt).getTime() - new Date(a.occurredAt).getTime(),
  );

  return (
    <Card>
      <CardHeader>
        <CardTitle>Toplantı Zaman Çizelgesi</CardTitle>
      </CardHeader>
      <CardContent>
        {sorted.length === 0 ? (
          <p className="text-sm text-muted-foreground">Henüz olay kaydı yok.</p>
        ) : (
          <ol className="relative border-l border-border pl-6">
            {sorted.map((event) => (
              <li key={event.id} className="mb-6 ml-2">
                <span className="absolute -left-1.5 mt-1.5 h-3 w-3 rounded-full border border-background bg-primary" />
                <div className="flex flex-wrap items-center gap-2">
                  <Badge variant="outline">
                    {timelineEventLabels[event.eventType] ?? event.eventType}
                  </Badge>
                  <time className="text-xs text-muted-foreground">
                    {formatDateTime(event.occurredAt)}
                  </time>
                </div>
                <p className="mt-1 text-sm">{event.description}</p>
              </li>
            ))}
          </ol>
        )}
      </CardContent>
    </Card>
  );
}
