"use client";

import Link from "next/link";
import { ChevronLeft, ChevronRight } from "lucide-react";

import { DashboardLayout } from "@/components/layout/dashboard-layout";
import { PageActions } from "@/components/layout/page-actions";
import { MeetingFormatBadge, MeetingStatusBadge } from "@/components/meetings/meeting-badges";
import { Button } from "@/components/ui/button";
import { DashboardWidget } from "@/components/ui/dashboard-widget";
import { PageSkeleton } from "@/components/ui/page-skeleton";
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/components/ui/select";
import { Tabs, TabsList, TabsTrigger } from "@/components/ui/tabs";
import { useCalendar } from "@/hooks/use-meetings";
import {
  addDays,
  formatDate,
  formatTime,
  isSameDay,
  startOfMonth,
  startOfWeek,
} from "@/lib/date";
import { calendarScopeLabels, calendarViewLabels } from "@/lib/meeting-labels";
import { cn } from "@/lib/utils";
import { useCalendarStore } from "@/stores/calendar-store";
import type { CalendarEvent } from "@/types/meetings";
import { CalendarScope, CalendarView } from "@/types/meetings";

export default function CalendarPage() {
  const scope = useCalendarStore((s) => s.scope);
  const view = useCalendarStore((s) => s.view);
  const referenceDate = useCalendarStore((s) => s.referenceDate);
  const setScope = useCalendarStore((s) => s.setScope);
  const setView = useCalendarStore((s) => s.setView);
  const navigatePrevious = useCalendarStore((s) => s.navigatePrevious);
  const navigateNext = useCalendarStore((s) => s.navigateNext);
  const navigateToday = useCalendarStore((s) => s.navigateToday);

  const { data: events, isLoading } = useCalendar(scope, view, referenceDate);
  const refDate = new Date(referenceDate);

  const title = getCalendarTitle(refDate, view);

  return (
    <DashboardLayout
      title="Takvim"
      description="Kişisel, departman ve şirket takvim görünümleri"
      breadcrumbs={[
        { label: "Ana Sayfa", href: "/dashboard" },
        { label: "Toplantılar", href: "/meetings" },
        { label: "Takvim" },
      ]}
      actions={
        <PageActions>
          <Select
            value={String(scope)}
            onValueChange={(v) => setScope(Number(v) as CalendarScope)}
          >
            <SelectTrigger className="w-[160px]">
              <SelectValue />
            </SelectTrigger>
            <SelectContent>
              {Object.entries(calendarScopeLabels).map(([k, label]) => (
                <SelectItem key={k} value={k}>
                  {label}
                </SelectItem>
              ))}
            </SelectContent>
          </Select>
          <Tabs
            value={String(view)}
            onValueChange={(v) => setView(Number(v) as CalendarView)}
          >
            <TabsList>
              {Object.entries(calendarViewLabels).map(([k, label]) => (
                <TabsTrigger key={k} value={k}>
                  {label}
                </TabsTrigger>
              ))}
            </TabsList>
          </Tabs>
        </PageActions>
      }
    >
      <div className="lg:col-span-12">
        <DashboardWidget
          title={title}
          actions={
            <PageActions>
              <Button variant="outline" size="sm" onClick={navigateToday}>
                Bugün
              </Button>
              <Button variant="outline" size="icon" onClick={navigatePrevious}>
                <ChevronLeft className="h-4 w-4" />
              </Button>
              <Button variant="outline" size="icon" onClick={navigateNext}>
                <ChevronRight className="h-4 w-4" />
              </Button>
            </PageActions>
          }
        >
          {isLoading ? (
            <PageSkeleton rows={6} />
          ) : view === CalendarView.Month ? (
            <MonthGrid referenceDate={refDate} events={events ?? []} />
          ) : view === CalendarView.Week ? (
            <WeekGrid referenceDate={refDate} events={events ?? []} />
          ) : (
            <DayList referenceDate={refDate} events={events ?? []} />
          )}
        </DashboardWidget>
      </div>
    </DashboardLayout>
  );
}

function getCalendarTitle(date: Date, view: CalendarView): string {
  if (view === CalendarView.Month) {
    return new Intl.DateTimeFormat("tr-TR", {
      month: "long",
      year: "numeric",
    }).format(date);
  }
  if (view === CalendarView.Week) {
    const start = startOfWeek(date);
    const end = addDays(start, 6);
    return `${formatDate(start.toISOString())} – ${formatDate(end.toISOString())}`;
  }
  return formatDate(date.toISOString());
}

function MonthGrid({
  referenceDate,
  events,
}: {
  referenceDate: Date;
  events: CalendarEvent[];
}) {
  const monthStart = startOfMonth(referenceDate);
  const gridStart = startOfWeek(monthStart);
  const days = Array.from({ length: 42 }, (_, i) => addDays(gridStart, i));

  return (
    <div className="grid grid-cols-7 gap-px overflow-hidden rounded-lg border bg-border">
      {["Pzt", "Sal", "Çar", "Per", "Cum", "Cmt", "Paz"].map((d) => (
        <div
          key={d}
          className="bg-muted/50 p-2 text-center text-xs font-medium text-muted-foreground"
        >
          {d}
        </div>
      ))}
      {days.map((day) => {
        const dayEvents = events.filter((e) =>
          isSameDay(new Date(e.startAt), day),
        );
        const inMonth = day.getMonth() === referenceDate.getMonth();

        return (
          <div
            key={day.toISOString()}
            className={cn(
              "min-h-24 bg-background p-2",
              !inMonth && "bg-muted/20 text-muted-foreground",
            )}
          >
            <div className="mb-1 text-xs font-medium">{day.getDate()}</div>
            <div className="space-y-1">
              {dayEvents.slice(0, 3).map((event) => (
                <EventChip key={event.id} event={event} />
              ))}
              {dayEvents.length > 3 && (
                <p className="text-[10px] text-muted-foreground">
                  +{dayEvents.length - 3} daha
                </p>
              )}
            </div>
          </div>
        );
      })}
    </div>
  );
}

function WeekGrid({
  referenceDate,
  events,
}: {
  referenceDate: Date;
  events: CalendarEvent[];
}) {
  const start = startOfWeek(referenceDate);
  const days = Array.from({ length: 7 }, (_, i) => addDays(start, i));

  return (
    <div className="grid gap-4 md:grid-cols-7">
      {days.map((day) => {
        const dayEvents = events.filter((e) =>
          isSameDay(new Date(e.startAt), day),
        );
        return (
          <div key={day.toISOString()} className="rounded-lg border p-3">
            <p className="mb-3 text-sm font-semibold">
              {formatDate(day.toISOString())}
            </p>
            <div className="space-y-2">
              {dayEvents.length === 0 && (
                <p className="text-xs text-muted-foreground">Etkinlik yok</p>
              )}
              {dayEvents.map((event) => (
                <EventCard key={event.id} event={event} />
              ))}
            </div>
          </div>
        );
      })}
    </div>
  );
}

function DayList({
  referenceDate,
  events,
}: {
  referenceDate: Date;
  events: CalendarEvent[];
}) {
  const dayEvents = events.filter((e) =>
    isSameDay(new Date(e.startAt), referenceDate),
  );

  return (
    <div className="space-y-3">
      {dayEvents.length === 0 && (
        <p className="text-sm text-muted-foreground">
          Bu gün için planlanmış toplantı yok.
        </p>
      )}
      {dayEvents.map((event) => (
        <EventCard key={event.id} event={event} detailed />
      ))}
    </div>
  );
}

function EventChip({ event }: { event: CalendarEvent }) {
  return (
    <Link
      href={`/meetings/${event.id}`}
      className="block truncate rounded px-1.5 py-0.5 text-[10px] font-medium text-white"
      style={{ backgroundColor: event.color ?? "#334155" }}
    >
      {formatTime(event.startAt)} {event.title}
    </Link>
  );
}

function EventCard({
  event,
  detailed = false,
}: {
  event: CalendarEvent;
  detailed?: boolean;
}) {
  return (
    <Link
      href={`/meetings/${event.id}`}
      className="block rounded-lg border p-3 transition-colors hover:bg-muted/50"
      style={{ borderLeftWidth: 4, borderLeftColor: event.color ?? "#334155" }}
    >
      <div className="flex flex-wrap items-center gap-2">
        <p className="font-medium">{event.title}</p>
        <MeetingStatusBadge status={event.status} />
        {detailed && <MeetingFormatBadge format={event.format} />}
      </div>
      <p className="mt-1 text-sm text-muted-foreground">
        {formatTime(event.startAt)} – {formatTime(event.endAt)}
      </p>
    </Link>
  );
}
