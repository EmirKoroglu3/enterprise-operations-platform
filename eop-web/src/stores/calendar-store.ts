import { create } from "zustand";

import { CalendarScope, CalendarView } from "@/types/meetings";

type CalendarState = {
  scope: CalendarScope;
  view: CalendarView;
  referenceDate: string;
  setScope: (scope: CalendarScope) => void;
  setView: (view: CalendarView) => void;
  setReferenceDate: (date: string) => void;
  navigatePrevious: () => void;
  navigateNext: () => void;
  navigateToday: () => void;
};

function shiftDate(iso: string, view: CalendarView, direction: -1 | 1): string {
  const date = new Date(iso);
  if (view === CalendarView.Month) {
    date.setMonth(date.getMonth() + direction);
  } else if (view === CalendarView.Week) {
    date.setDate(date.getDate() + direction * 7);
  } else {
    date.setDate(date.getDate() + direction);
  }
  return date.toISOString();
}

export const useCalendarStore = create<CalendarState>((set, get) => ({
  scope: CalendarScope.Personal,
  view: CalendarView.Month,
  referenceDate: new Date().toISOString(),
  setScope: (scope) => set({ scope }),
  setView: (view) => set({ view }),
  setReferenceDate: (referenceDate) => set({ referenceDate }),
  navigatePrevious: () => {
    const { referenceDate, view } = get();
    set({ referenceDate: shiftDate(referenceDate, view, -1) });
  },
  navigateNext: () => {
    const { referenceDate, view } = get();
    set({ referenceDate: shiftDate(referenceDate, view, 1) });
  },
  navigateToday: () => set({ referenceDate: new Date().toISOString() }),
}));
