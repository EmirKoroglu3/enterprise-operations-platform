"use client";

import Link from "next/link";
import { useParams } from "next/navigation";
import { useState } from "react";

import { PermissionButton } from "@/components/auth/permission-button";
import { DetailLayout } from "@/components/layout/detail-layout";
import { InfoPanel } from "@/components/layout/info-panel";
import { PageActions } from "@/components/layout/page-actions";
import { ActivityFeed } from "@/components/ui/activity-feed";
import { Button } from "@/components/ui/button";
import { DashboardWidget } from "@/components/ui/dashboard-widget";
import { ErrorState } from "@/components/ui/error-state";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { PageSkeleton } from "@/components/ui/page-skeleton";
import { StatusChip } from "@/components/ui/status-chip";
import { Tabs, TabsContent, TabsList, TabsTrigger } from "@/components/ui/tabs";
import { Textarea } from "@/components/ui/textarea";
import { Timeline } from "@/components/ui/timeline";
import { useDecision, useDecisionMutations } from "@/hooks/use-decisions";
import { usePermission } from "@/hooks/use-permission";
import {
  decisionApprovalModeLabels,
  decisionPriorityLabels,
  decisionStatusLabels,
} from "@/lib/decision-labels";
import { PERMISSIONS } from "@/lib/auth/permissions";
import { formatDateTime } from "@/lib/date";
import { DecisionPriority, DecisionStatus } from "@/types/decisions";

function decisionStatusTone(
  status: DecisionStatus,
): "neutral" | "info" | "success" | "warning" | "danger" {
  switch (status) {
    case DecisionStatus.Approved:
      return "success";
    case DecisionStatus.Rejected:
      return "danger";
    case DecisionStatus.Proposed:
      return "info";
    case DecisionStatus.Cancelled:
      return "warning";
    default:
      return "neutral";
  }
}

export default function DecisionDetailPage() {
  const params = useParams<{ id: string }>();
  const id = params.id;
  const { data: decision, isLoading, isError } = useDecision(id);
  const mutations = useDecisionMutations();
  const canApprove = usePermission(PERMISSIONS.decisions.approve);

  const [editing, setEditing] = useState(false);
  const [title, setTitle] = useState("");
  const [summary, setSummary] = useState("");
  const [priority, setPriority] = useState<DecisionPriority>(DecisionPriority.Medium);
  const [rejectReason, setRejectReason] = useState("");
  const [cancelReason, setCancelReason] = useState("");
  const [approveNote, setApproveNote] = useState("");

  if (isLoading) return <PageSkeleton />;
  if (isError || !decision) {
    return <ErrorState title="Karar bulunamadı" message="Karar yüklenemedi veya mevcut değil." />;
  }

  const save = async () => {
    await mutations.update.mutateAsync({
      id,
      payload: {
        title,
        summary,
        priority,
        ownerUserId: decision.ownerUserId,
        sponsorUserId: decision.sponsorUserId ?? null,
        responsibleDepartmentId: decision.responsibleDepartmentId ?? null,
        committeeId: decision.committeeId ?? null,
        businessJustification: decision.businessJustification ?? null,
        expectedBenefits: decision.expectedBenefits ?? null,
        risks: decision.risks ?? null,
        cost: decision.cost ?? null,
        budget: decision.budget ?? null,
        businessImpact: decision.businessImpact ?? null,
        technicalImpact: decision.technicalImpact ?? null,
        dueDate: decision.dueDate ?? null,
        reviewDate: decision.reviewDate ?? null,
      },
    });
    setEditing(false);
  };

  return (
    <DetailLayout
      title={decision.title}
      description={`${decisionPriorityLabels[decision.priority]} • ${decisionApprovalModeLabels[decision.approvalMode]}`}
      breadcrumbs={[
        { label: "Ana Sayfa", href: "/dashboard" },
        { label: "Kararlar", href: "/decisions" },
        { label: decision.title },
      ]}
      headerMeta={
        <StatusChip
          label={decisionStatusLabels[decision.status]}
          tone={decisionStatusTone(decision.status)}
        />
      }
      actions={
        <PageActions>
          <Button variant="outline" asChild>
            <Link href="/decisions">Liste</Link>
          </Button>
          <PermissionButton
            permission={PERMISSIONS.decisions.manage}
            variant="outline"
            onClick={() => {
              if (!editing) {
                setTitle(decision.title);
                setSummary(decision.summary ?? "");
                setPriority(decision.priority);
              }
              setEditing((v) => !v);
            }}
          >
            {editing ? "İptal" : "Düzenle"}
          </PermissionButton>
          {editing ? (
            <PermissionButton
              permission={PERMISSIONS.decisions.manage}
              onClick={() => void save()}
              disabled={mutations.update.isPending}
            >
              Kaydet
            </PermissionButton>
          ) : null}
          <Button variant="outline" asChild>
            <Link href={`/decisions/${id}/approve`}>Onay Ekranı</Link>
          </Button>
        </PageActions>
      }
    >
      <Tabs defaultValue="details">
        <TabsList>
          <TabsTrigger value="details">Detaylar</TabsTrigger>
          <TabsTrigger value="approvals">Onaylar</TabsTrigger>
          <TabsTrigger value="timeline">Zaman Çizelgesi</TabsTrigger>
        </TabsList>

        <TabsContent value="details" className="mt-4">
          <DashboardWidget title="Detaylar">
            <div className="space-y-4">
              <div className="space-y-2">
                <Label>Başlık</Label>
                <Input
                  value={editing ? title : decision.title}
                  onChange={(e) => setTitle(e.target.value)}
                  disabled={!editing}
                />
              </div>
              <div className="space-y-2">
                <Label>Özet</Label>
                <Textarea
                  value={editing ? summary : (decision.summary ?? "")}
                  onChange={(e) => setSummary(e.target.value)}
                  disabled={!editing}
                />
              </div>
              <div className="space-y-2">
                <Label>Öncelik</Label>
                <select
                  className="h-9 w-full rounded-md border bg-background px-3 text-sm"
                  value={editing ? priority : decision.priority}
                  disabled={!editing}
                  onChange={(e) => setPriority(Number(e.target.value) as DecisionPriority)}
                >
                  <option value={DecisionPriority.Low}>Düşük</option>
                  <option value={DecisionPriority.Medium}>Orta</option>
                  <option value={DecisionPriority.High}>Yüksek</option>
                  <option value={DecisionPriority.Critical}>Kritik</option>
                </select>
              </div>
            </div>
          </DashboardWidget>
        </TabsContent>

        <TabsContent value="approvals" className="mt-4">
          <DashboardWidget title="Yaşam Döngüsü">
            <div className="space-y-4">
              <div className="flex flex-wrap gap-2">
                <PermissionButton
                  permission={PERMISSIONS.decisions.manage}
                  variant="outline"
                  onClick={() => mutations.propose.mutate(id)}
                  disabled={mutations.propose.isPending}
                >
                  Öner
                </PermissionButton>
                <PermissionButton
                  permission={PERMISSIONS.decisions.approve}
                  onClick={() => mutations.approve.mutate({ id, note: approveNote || undefined })}
                  disabled={!canApprove || mutations.approve.isPending}
                >
                  Onayla
                </PermissionButton>
                <Input
                  placeholder="Onay notu (opsiyonel)"
                  value={approveNote}
                  onChange={(e) => setApproveNote(e.target.value)}
                />
              </div>

              <div className="grid gap-4 sm:grid-cols-2">
                <div className="space-y-2">
                  <Label>Reddet</Label>
                  <Textarea value={rejectReason} onChange={(e) => setRejectReason(e.target.value)} />
                  <PermissionButton
                    permission={PERMISSIONS.decisions.approve}
                    variant="destructive"
                    onClick={() => mutations.reject.mutate({ id, reason: rejectReason })}
                    disabled={!rejectReason || mutations.reject.isPending}
                  >
                    Reddet
                  </PermissionButton>
                </div>
                <div className="space-y-2">
                  <Label>İptal</Label>
                  <Textarea value={cancelReason} onChange={(e) => setCancelReason(e.target.value)} />
                  <PermissionButton
                    permission={PERMISSIONS.decisions.manage}
                    variant="outline"
                    onClick={() => mutations.cancel.mutate({ id, reason: cancelReason })}
                    disabled={!cancelReason || mutations.cancel.isPending}
                  >
                    İptal Et
                  </PermissionButton>
                </div>
              </div>

              {decision.approvalSteps.length > 0 ? (
                <InfoPanel title="Onay Adımları">
                  <div className="space-y-2">
                    {decision.approvalSteps.map((s, idx) => (
                      <div key={idx}>
                        Seviye {s.level} • Grup {s.parallelGroup} • Onaylayan: {s.approverUserId}
                      </div>
                    ))}
                  </div>
                </InfoPanel>
              ) : null}

              {decision.approvals.length > 0 ? (
                <ActivityFeed
                  items={decision.approvals.map((a, idx) => ({
                    id: String(idx),
                    title: a.isApproved ? "Onay" : "Red",
                    actor: a.approverUserId,
                    time: formatDateTime(a.occurredAt),
                    description: a.note ?? undefined,
                  }))}
                />
              ) : null}
            </div>
          </DashboardWidget>
        </TabsContent>

        <TabsContent value="timeline" className="mt-4">
          <DashboardWidget title="Zaman Çizelgesi">
            {decision.timeline.length === 0 ? (
              <p className="text-sm text-muted-foreground">Henüz geçiş yok.</p>
            ) : (
              <Timeline
                items={decision.timeline.map((t, idx) => ({
                  id: String(idx),
                  title: `${decisionStatusLabels[t.fromStatus]} → ${decisionStatusLabels[t.toStatus]}`,
                  time: formatDateTime(t.occurredAt),
                  description: t.reason,
                  tone: decisionStatusTone(t.toStatus),
                }))}
              />
            )}
          </DashboardWidget>
        </TabsContent>
      </Tabs>
    </DetailLayout>
  );
}
