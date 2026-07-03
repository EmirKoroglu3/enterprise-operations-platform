"use client";

import { createContext, useCallback, useContext, useMemo, useState } from "react";
import { X } from "lucide-react";

import { cn } from "@/lib/utils";

export type ToastTone = "neutral" | "success" | "warning" | "danger" | "info";

export type ToastItem = {
  id: string;
  title: string;
  message?: string;
  tone?: ToastTone;
  timeoutMs?: number;
};

type ToastContextValue = {
  toast: (t: Omit<ToastItem, "id">) => void;
  dismiss: (id: string) => void;
};

const ToastContext = createContext<ToastContextValue | null>(null);

function toneClasses(tone?: ToastTone) {
  switch (tone) {
    case "success":
      return "border-[hsl(var(--success))/0.25] bg-[hsl(var(--success))/0.08]";
    case "warning":
      return "border-[hsl(var(--warning))/0.25] bg-[hsl(var(--warning))/0.08]";
    case "danger":
      return "border-destructive/25 bg-destructive/10";
    case "info":
      return "border-primary/20 bg-primary/10";
    default:
      return "border-border/60 bg-card/90";
  }
}

export function ToastProvider({ children }: { children: React.ReactNode }) {
  const [items, setItems] = useState<ToastItem[]>([]);

  const dismiss = useCallback((id: string) => {
    setItems((prev) => prev.filter((x) => x.id !== id));
  }, []);

  const toast = useCallback(
    (t: Omit<ToastItem, "id">) => {
      const id = `${Date.now()}-${Math.random().toString(16).slice(2)}`;
      const item: ToastItem = { id, tone: "neutral", timeoutMs: 4500, ...t };
      setItems((prev) => [item, ...prev].slice(0, 3));
      const timeout = item.timeoutMs ?? 0;
      if (timeout > 0) {
        window.setTimeout(() => dismiss(id), timeout);
      }
    },
    [dismiss],
  );

  const value = useMemo(() => ({ toast, dismiss }), [toast, dismiss]);

  return (
    <ToastContext.Provider value={value}>
      {children}
      <div className="pointer-events-none fixed right-4 top-4 z-[100] flex w-[360px] max-w-[92vw] flex-col gap-2">
        {items.map((t) => (
          <div
            key={t.id}
            className={cn(
              "pointer-events-auto glass-panel rounded-xl border p-3 elevation-md animate-fade-in",
              toneClasses(t.tone),
            )}
            role="status"
            aria-live="polite"
          >
            <div className="flex items-start justify-between gap-3">
              <div className="min-w-0">
                <div className="font-medium">{t.title}</div>
                {t.message ? <div className="mt-0.5 text-sm text-muted-foreground">{t.message}</div> : null}
              </div>
              <button
                type="button"
                className="rounded-md p-1 text-muted-foreground hover:bg-accent hover:text-foreground"
                onClick={() => dismiss(t.id)}
                aria-label="Bildirimi kapat"
              >
                <X className="h-4 w-4" />
              </button>
            </div>
          </div>
        ))}
      </div>
    </ToastContext.Provider>
  );
}

export function useToast() {
  const ctx = useContext(ToastContext);
  if (!ctx) throw new Error("useToast must be used within ToastProvider");
  return ctx;
}

