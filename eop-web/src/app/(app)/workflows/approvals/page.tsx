"use client";

import Link from "next/link";
import { ClipboardCheck } from "lucide-react";
import { useMemo, useState } from "react";

import { DetailLayout } from "@/components/layout/detail-layout";
import { FormLayout, FormSection } from "@/components/layout/form-layout";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { DashboardWidget } from "@/components/ui/dashboard-widget";
import { EmptyState } from "@/components/ui/empty-state";
import { ErrorState } from "@/components/ui/error-state";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { PageSkeleton } from "@/components/ui/page-skeleton";
import { Textarea } from "@/components/ui/textarea";
import { useWorkflowApprovalsQueue, useWorkflowMutations } from "@/hooks/use-workflows";
import { formatDateTime } from "@/lib/date";
import { useAuthStore } from "@/stores/auth-store";

export default function WorkflowApprovalsPage() {
  const userId = useAuthStore((s) => s.userId);
  const [note, setNote] = useState("");
  const [reason, setReason] = useState("");
  const [selectedApprovalId, setSelectedApprovalId] = useState<string | null>(null);

  const { data, isLoading, isError, refetch } = useWorkflowApprovalsQueue();
  const mutations = useWorkflowMutations();

  const selected = useMemo(() => {
    return data?.find((a) => a.approvalRequestId === selectedApprovalId) ?? null;
  }, [data, selectedApprovalId]);

  if (isLoading) return <PageSkeleton />;
  if (isError) return <ErrorState onRetry={() => void refetch()} />;

  const approve = async () => {
    if (!selected || !userId) return;
    await mutations.approve.mutateAsync({
      workflowInstanceId: selected.workflowInstanceId,
      approvalRequestId: selected.approvalRequestId,
      approverUserId: userId,
      note: note.trim() || null,
    });
    setNote("");
    setSelectedApprovalId(null);
  };

  const reject = async () => {
    if (!selected || !userId || !reason.trim()) return;
    await mutations.reject.mutateAsync({
      workflowInstanceId: selected.workflowInstanceId,
      approvalRequestId: selected.approvalRequestId,
      approverUserId: userId,
      reason: reason.trim(),
    });
    setReason("");
    setSelectedApprovalId(null);
  };

  return (
    <DetailLayout
      title="Onay Kuyruğu"
      description="Bekleyen iş akışı onay talepleri"
      breadcrumbs={[
        { label: "Ana Sayfa", href: "/dashboard" },
        { label: "İş Akışları", href: "/workflows" },
        { label: "Onay Kuyruğu" },
      ]}
      actions={
        <Button variant="outline" asChild>
          <Link href="/workflows">İş Akışları</Link>
        </Button>
      }
      aside={
        <DashboardWidget title="İşlem">
          {!selected ? (
            <p className="text-sm text-muted-foreground">İşlem için bir öğe seçin.</p>
          ) : !userId ? (
            <p className="text-sm text-destructive">Oturum bilgisi eksik. Lütfen yeniden giriş yapın.</p>
          ) : (
            <FormLayout
              actions={
                <>
                  <Button onClick={() => void approve()} disabled={mutations.approve.isPending} className="w-full sm:w-auto">
                    Onayla
                  </Button>
                  <Button
                    variant="destructive"
                    onClick={() => void reject()}
                    disabled={mutations.reject.isPending || !reason.trim()}
                    className="w-full sm:w-auto"
                  >
                    Reddet
                  </Button>
                </>
              }
            >
              <FormSection title="Onay Talebi">
                <div className="rounded-lg bg-muted/50 p-3 text-sm">
                  <div className="font-medium">Onay Talebi</div>
                  <div className="text-xs text-muted-foreground">
                    {formatDateTime(selected.createdAt)}
                  </div>
                </div>
                <div className="space-y-2">
                  <Label htmlFor="approve-note">Onay Notu (opsiyonel)</Label>
                  <Input id="approve-note" value={note} onChange={(e) => setNote(e.target.value)} />
                </div>
                <div className="space-y-2">
                  <Label htmlFor="reject-reason">Red Nedeni</Label>
                  <Textarea id="reject-reason" value={reason} onChange={(e) => setReason(e.target.value)} />
                </div>
              </FormSection>
            </FormLayout>
          )}
        </DashboardWidget>
      }
    >
      <DashboardWidget title={`Bekleyen Öğeler (${data?.length ?? 0})`}>
        {data?.length === 0 ? (
          <EmptyState
            icon={ClipboardCheck}
            title="Kuyruk boş"
            description="Şu anda onay bekleyen iş akışı talebi bulunmuyor."
          />
        ) : (
          <div className="space-y-2">
            {data?.map((a) => (
              <button
                key={a.approvalRequestId}
                type="button"
                className="w-full rounded-lg border p-4 text-left text-sm transition-colors hover:border-primary/30 hover:bg-accent/50"
                onClick={() => setSelectedApprovalId(a.approvalRequestId)}
              >
                <div className="flex flex-wrap items-center justify-between gap-2">
                  <div className="min-w-0">
                    <p className="truncate font-medium">
                      {a.primaryLink.objectType} • {a.primaryLink.objectId.slice(0, 8)}…
                    </p>
                    <p className="text-xs text-muted-foreground">
                      {formatDateTime(a.createdAt)}
                      {a.dueAt ? ` • Son: ${formatDateTime(a.dueAt)}` : ""}
                    </p>
                  </div>
                  <div className="flex items-center gap-2">
                    <Badge variant="outline">Bekliyor</Badge>
                    <Button variant="outline" size="sm" asChild onClick={(e) => e.stopPropagation()}>
                      <Link href={`/workflows/executions/${a.workflowInstanceId}`}>Çalıştırma</Link>
                    </Button>
                  </div>
                </div>
              </button>
            ))}
          </div>
        )}
      </DashboardWidget>
    </DetailLayout>
  );
}
