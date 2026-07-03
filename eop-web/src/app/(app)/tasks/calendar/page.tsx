"use client";

import Link from "next/link";
import { ChevronLeft, ChevronRight } from "lucide-react";
import { useState } from "react";

import { ListLayout } from "@/components/layout/list-layout";
import { PageActions } from "@/components/layout/page-actions";
import { Button } from "@/components/ui/button";
import { DashboardWidget } from "@/components/ui/dashboard-widget";
import { PageSkeleton } from "@/components/ui/page-skeleton";
import { StatusChip } from "@/components/ui/status-chip";
import { Tabs, TabsList, TabsTrigger } from "@/components/ui/tabs";
import { useTaskCalendar } from "@/hooks/use-tasks";
import {
  addDays,
  formatDate,
  formatTime,
  isSameDay,
  startOfMonth,
  startOfWeek,
} from "@/lib/date";
import {
  calendarViewModeLabels,
  taskPriorityLabels,
  taskStatusLabels,
} from "@/lib/task-labels";
import { cn } from "@/lib/utils";
import { CalendarViewMode } from "@/types/tasks";
import type { TaskCalendarEvent } from "@/types/tasks";

export default function TaskCalendarPage() {
  const [view, setView] = useState<CalendarViewMode>(CalendarViewMode.Week);
  const [referenceDate, setReferenceDate] = useState(() => new Date().toISOString());

  const { data: events = [], isLoading } = useTaskCalendar({
    view,
    referenceDate,
  });

  const refDate = new Date(referenceDate);
  const title = getCalendarTitle(refDate, view);

  const navigate = (direction: -1 | 1) => {
    const next = new Date(refDate);
    if (view === CalendarViewMode.Month) {
      next.setMonth(next.getMonth() + direction);
    } else if (view === CalendarViewMode.Week) {
      next.setDate(next.getDate() + direction * 7);
    } else {
      next.setDate(next.getDate() + direction);
    }
    setReferenceDate(next.toISOString());
  };

  return (
    <ListLayout
      title="Görev Takvimi"
      description="Görevlerin zaman çizelgesi"
      breadcrumbs={[
        { label: "Ana Sayfa", href: "/dashboard" },
        { label: "Görevler", href: "/tasks" },
        { label: "Takvim" },
      ]}
      actions={
        <PageActions>
          <Tabs
            value={String(view)}
            onValueChange={(v) => setView(Number(v) as CalendarViewMode)}
          >
            <TabsList>
              <TabsTrigger value={String(CalendarViewMode.Day)}>
                {calendarViewModeLabels[CalendarViewMode.Day]}
              </TabsTrigger>
              <TabsTrigger value={String(CalendarViewMode.Week)}>
                {calendarViewModeLabels[CalendarViewMode.Week]}
              </TabsTrigger>
              <TabsTrigger value={String(CalendarViewMode.Month)}>
                {calendarViewModeLabels[CalendarViewMode.Month]}
              </TabsTrigger>
            </TabsList>
          </Tabs>
          <Button variant="outline" asChild>
            <Link href="/tasks">Liste</Link>
          </Button>
        </PageActions>
      }
    >
      <DashboardWidget
        title={title}
        actions={
          <div className="flex items-center gap-2">
            <Button
              variant="outline"
              size="sm"
              onClick={() => setReferenceDate(new Date().toISOString())}
            >
              Bugün
            </Button>
            <Button variant="outline" size="icon" onClick={() => navigate(-1)}>
              <ChevronLeft className="h-4 w-4" />
            </Button>
            <Button variant="outline" size="icon" onClick={() => navigate(1)}>
              <ChevronRight className="h-4 w-4" />
            </Button>
          </div>
        }
      >
        {isLoading ? (
          <PageSkeleton rows={3} />
        ) : view === CalendarViewMode.Month ? (
          <MonthGrid referenceDate={refDate} events={events} />
        ) : view === CalendarViewMode.Week ? (
          <WeekGrid referenceDate={refDate} events={events} />
        ) : (
          <DayList referenceDate={refDate} events={events} />
        )}
      </DashboardWidget>
    </ListLayout>
  );
}

function getCalendarTitle(date: Date, view: CalendarViewMode): string {
  if (view === CalendarViewMode.Month) {
    return new Intl.DateTimeFormat("tr-TR", { month: "long", year: "numeric" }).format(date);
  }
  if (view === CalendarViewMode.Week) {
    const start = startOfWeek(date);
    const end = addDays(start, 6);
    return `${formatDate(start.toISOString())} – ${formatDate(end.toISOString())}`;
  }
  return formatDate(date.toISOString());
}

function eventsForDay(events: TaskCalendarEvent[], day: Date) {
  return events.filter((e) => isSameDay(new Date(e.start), day));
}

function MonthGrid({
  referenceDate,
  events,
}: {
  referenceDate: Date;
  events: TaskCalendarEvent[];
}) {
  const monthStart = startOfMonth(referenceDate);
  const gridStart = startOfWeek(monthStart);
  const days = Array.from({ length: 42 }, (_, i) => addDays(gridStart, i));

  return (
    <div className="grid grid-cols-7 gap-px overflow-hidden rounded-lg border bg-border">
      {["Pzt", "Sal", "Çar", "Per", "Cum", "Cmt", "Paz"].map((d) => (
        <div key={d} className="bg-muted p-2 text-center text-xs font-medium">
          {d}
        </div>
      ))}
      {days.map((day) => {
        const dayEvents = eventsForDay(events, day);
        const inMonth = day.getMonth() === referenceDate.getMonth();
        return (
          <div
            key={day.toISOString()}
            className={cn(
              "min-h-24 bg-background p-1",
              !inMonth && "bg-muted/40 text-muted-foreground",
            )}
          >
            <span className="text-xs font-medium">{day.getDate()}</span>
            <div className="mt-1 space-y-0.5">
              {dayEvents.slice(0, 3).map((e) => (
                <CalendarEventChip key={e.taskId} event={e} compact />
              ))}
              {dayEvents.length > 3 ? (
                <span className="text-[10px] text-muted-foreground">
                  +{dayEvents.length - 3} daha
                </span>
              ) : null}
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
  events: TaskCalendarEvent[];
}) {
  const weekStart = startOfWeek(referenceDate);
  const days = Array.from({ length: 7 }, (_, i) => addDays(weekStart, i));

  return (
    <div className="grid gap-4 md:grid-cols-7">
      {days.map((day) => {
        const dayEvents = eventsForDay(events, day);
        return (
          <div key={day.toISOString()} className="rounded-lg border p-2">
            <p className="mb-2 text-xs font-semibold">{formatDate(day.toISOString())}</p>
            <div className="space-y-1">
              {dayEvents.length === 0 ? (
                <p className="text-[10px] text-muted-foreground">—</p>
              ) : (
                dayEvents.map((e) => <CalendarEventChip key={e.taskId} event={e} />)
              )}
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
  events: TaskCalendarEvent[];
}) {
  const dayEvents = eventsForDay(events, referenceDate);

  return (
    <div className="space-y-2">
      {dayEvents.length === 0 ? (
        <p className="text-sm text-muted-foreground">Bu gün için görev yok.</p>
      ) : (
        dayEvents.map((e) => (
          <Link
            key={e.taskId}
            href={`/tasks/${e.taskId}`}
            className="flex items-center justify-between rounded-lg border p-3 hover:bg-accent"
          >
            <div>
              <p className="font-medium">{e.title}</p>
              <p className="text-xs text-muted-foreground">
                {taskStatusLabels[e.status]} • {taskPriorityLabels[e.priority]}
              </p>
            </div>
            <div className="flex items-center gap-2 text-right text-xs text-muted-foreground">
              {e.isAllDay ? (
                <span>Tüm gün</span>
              ) : (
                <span>
                  {formatTime(e.start)} – {formatTime(e.end)}
                </span>
              )}
              {e.isOverdue ? <StatusChip label="Gecikmiş" tone="danger" /> : null}
            </div>
          </Link>
        ))
      )}
    </div>
  );
}

function CalendarEventChip({
  event,
  compact,
}: {
  event: TaskCalendarEvent;
  compact?: boolean;
}) {
  return (
    <Link
      href={`/tasks/${event.taskId}`}
      className={cn(
        "block truncate rounded px-1 py-0.5 text-[10px] hover:opacity-80",
        event.isOverdue ? "bg-destructive/15 text-destructive" : "bg-primary/10 text-primary",
      )}
      title={event.title}
    >
      {compact ? event.title.slice(0, 20) : event.title}
      {!compact && !event.isAllDay ? (
        <span className="ml-1 opacity-70">{formatTime(event.start)}</span>
      ) : null}
    </Link>
  );
}
