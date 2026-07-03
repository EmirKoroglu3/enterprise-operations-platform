"use client";

import Link from "next/link";
import { useParams } from "next/navigation";
import { useEffect, useMemo } from "react";

import { DetailLayout } from "@/components/layout/detail-layout";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { DashboardWidget } from "@/components/ui/dashboard-widget";
import { ErrorState } from "@/components/ui/error-state";
import { PageSkeleton } from "@/components/ui/page-skeleton";
import { Tabs, TabsContent, TabsList, TabsTrigger } from "@/components/ui/tabs";
import { Timeline } from "@/components/ui/timeline";
import { useWorkflowInstance } from "@/hooks/use-workflows";
import { formatDateTime } from "@/lib/date";
import {
  workflowEventTypeLabels,
  workflowRunBadgeVariant,
  workflowRunStatusLabels,
} from "@/lib/workflow-labels";
import { useWorkflowExecutionStore } from "@/stores/workflow-execution-store";

function safeJsonPretty(raw?: string | null) {
  if (!raw) return "";
  try {
    return JSON.stringify(JSON.parse(raw), null, 2);
  } catch {
    return raw;
  }
}

export default function WorkflowExecutionPage() {
  const params = useParams<{ instanceId: string }>();
  const instanceId = params.instanceId;

  const { data: instance, isLoading, isError, refetch } = useWorkflowInstance(instanceId);

  const selectedNodeId = useWorkflowExecutionStore((s) => s.selectedStepId);
  const setSelectedNode = useWorkflowExecutionStore((s) => s.setSelectedStep);
  const showRawJson = useWorkflowExecutionStore((s) => s.showRawJson);
  const toggleRawJson = useWorkflowExecutionStore((s) => s.toggleRawJson);
  const clear = useWorkflowExecutionStore((s) => s.clear);

  useEffect(() => {
    clear();
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [instanceId]);

  const selectedStep = useMemo(() => {
    if (!instance) return null;
    const id = selectedNodeId ?? instance.currentNodeId ?? null;
    return instance.steps.find((s) => s.nodeId === id) ?? null;
  }, [instance, selectedNodeId]);

  if (isLoading) return <PageSkeleton />;
  if (isError || !instance) {
    return (
      <ErrorState
        title="Çalıştırma bulunamadı"
        message="Bu çalıştırma kaydı mevcut değil veya erişim izniniz yok."
        onRetry={() => void refetch()}
      />
    );
  }

  return (
    <DetailLayout
      title="Çalıştırma Detayı"
      description={instance.id}
      breadcrumbs={[
        { label: "Ana Sayfa", href: "/dashboard" },
        { label: "İş Akışları", href: "/workflows" },
        { label: "Çalıştırma" },
      ]}
      actions={
        <>
          <Badge variant={workflowRunBadgeVariant(instance.status)}>
            {workflowRunStatusLabels[instance.status]}
          </Badge>
          <Button variant="outline" asChild>
            <Link href={`/workflows/${instance.workflowDefinitionId}`}>İş Akışı</Link>
          </Button>
          <Button variant="outline" onClick={toggleRawJson}>
            {showRawJson ? "Özet" : "JSON"}
          </Button>
        </>
      }
      aside={
        <DashboardWidget title="Adımlar">
          {instance.steps.length === 0 ? (
            <p className="text-sm text-muted-foreground">Adım kaydı yok.</p>
          ) : (
            <div className="space-y-2">
              {instance.steps.map((s) => (
                <button
                  key={s.id}
                  type="button"
                  onClick={() => setSelectedNode(s.nodeId)}
                  className="w-full rounded-lg border p-3 text-left text-sm transition-colors hover:bg-accent/50"
                >
                  <div className="flex items-center justify-between gap-2">
                    <span className="truncate font-medium font-mono text-xs">{s.nodeId.slice(0, 8)}…</span>
                    {s.exitedAt ? (
                      <Badge variant="default">Tamamlandı</Badge>
                    ) : (
                      <Badge variant="secondary">Aktif</Badge>
                    )}
                  </div>
                  <div className="mt-1 text-xs text-muted-foreground">
                    {formatDateTime(s.enteredAt)}
                  </div>
                </button>
              ))}
            </div>
          )}
        </DashboardWidget>
      }
    >
      <DashboardWidget title="Özet">
        <div className="grid gap-3 text-sm sm:grid-cols-2">
          <div>
            <span className="text-muted-foreground">Başlangıç: </span>
            {formatDateTime(instance.createdAt)}
          </div>
          <div>
            <span className="text-muted-foreground">Mevcut düğüm: </span>
            {instance.currentNodeId?.slice(0, 8) ?? "—"}…
          </div>
          <div>
            <span className="text-muted-foreground">Versiyon: </span>
            {instance.workflowVersionId.slice(0, 8)}…
          </div>
          <div>
            <span className="text-muted-foreground">Bağlı nesne: </span>
            {instance.linkedObjects[0] ? `${instance.linkedObjects[0].objectType}` : "—"}
          </div>
        </div>
      </DashboardWidget>

      <Tabs defaultValue="step">
        <TabsList>
          <TabsTrigger value="step">Seçili Adım</TabsTrigger>
          <TabsTrigger value="events">Olaylar</TabsTrigger>
          <TabsTrigger value="approvals">Onaylar</TabsTrigger>
          <TabsTrigger value="variables">Değişkenler</TabsTrigger>
        </TabsList>

        <TabsContent value="step">
          <DashboardWidget title="Adım Detayı">
            {!selectedStep ? (
              <p className="text-muted-foreground">Bir adım seçin.</p>
            ) : (
              <div className="space-y-3 text-sm">
                <div className="font-mono text-xs">{selectedStep.nodeId}</div>
                <div className="grid gap-2 sm:grid-cols-2">
                  <div>
                    <span className="text-muted-foreground">Giriş: </span>
                    {formatDateTime(selectedStep.enteredAt)}
                  </div>
                  <div>
                    <span className="text-muted-foreground">Çıkış: </span>
                    {selectedStep.exitedAt ? formatDateTime(selectedStep.exitedAt) : "—"}
                  </div>
                </div>
                {selectedStep.note && (
                  <div className="rounded-lg border bg-muted/30 p-3">{selectedStep.note}</div>
                )}
              </div>
            )}
          </DashboardWidget>
        </TabsContent>

        <TabsContent value="events">
          <DashboardWidget title="Olay Geçmişi">
            {instance.events.length === 0 ? (
              <p className="text-sm text-muted-foreground">Olay kaydı yok.</p>
            ) : (
              <Timeline
                items={instance.events.map((e) => ({
                  id: e.id,
                  title: e.message,
                  description: workflowEventTypeLabels[e.eventType],
                  time: formatDateTime(e.occurredAt),
                }))}
              />
            )}
          </DashboardWidget>
        </TabsContent>

        <TabsContent value="approvals">
          <DashboardWidget title="Onay Talepleri">
            {instance.approvals.length === 0 ? (
              <p className="text-sm text-muted-foreground">Onay talebi yok.</p>
            ) : (
              <Timeline
                items={instance.approvals.map((a) => ({
                  id: a.id,
                  title: a.nodeId.slice(0, 8) + "…",
                  description: `Karar: ${a.decision}`,
                  time: formatDateTime(a.createdAt),
                }))}
              />
            )}
          </DashboardWidget>
        </TabsContent>

        <TabsContent value="variables">
          <DashboardWidget title="Değişkenler">
            <pre className="max-h-96 overflow-auto rounded-lg border bg-muted/30 p-4 font-mono text-xs">
              {showRawJson
                ? (instance.variablesJson ?? "{}")
                : safeJsonPretty(instance.variablesJson)}
            </pre>
          </DashboardWidget>
        </TabsContent>
      </Tabs>
    </DetailLayout>
  );
}
