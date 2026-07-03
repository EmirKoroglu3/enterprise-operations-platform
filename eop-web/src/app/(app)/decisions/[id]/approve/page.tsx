"use client";

import Link from "next/link";
import { useParams } from "next/navigation";
import { useState } from "react";

import { DetailLayout } from "@/components/layout/detail-layout";
import { FormLayout, FormSection } from "@/components/layout/form-layout";
import { PageActions } from "@/components/layout/page-actions";
import { Button } from "@/components/ui/button";
import { ErrorState } from "@/components/ui/error-state";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { PageSkeleton } from "@/components/ui/page-skeleton";
import { StatusChip } from "@/components/ui/status-chip";
import { Textarea } from "@/components/ui/textarea";
import { useDecision, useDecisionMutations } from "@/hooks/use-decisions";
import { decisionStatusLabels } from "@/lib/decision-labels";
import { DecisionStatus } from "@/types/decisions";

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

export default function DecisionApprovalPage() {
  const params = useParams<{ id: string }>();
  const id = params.id;
  const { data: decision, isLoading, isError } = useDecision(id);
  const mutations = useDecisionMutations();
  const [note, setNote] = useState("");
  const [reason, setReason] = useState("");

  if (isLoading) return <PageSkeleton />;
  if (isError || !decision) {
    return <ErrorState title="Karar bulunamadı" message="Karar yüklenemedi veya mevcut değil." />;
  }

  return (
    <DetailLayout
      title="Karar Onayı"
      description={decision.title}
      breadcrumbs={[
        { label: "Ana Sayfa", href: "/dashboard" },
        { label: "Kararlar", href: "/decisions" },
        { label: decision.title, href: `/decisions/${id}` },
        { label: "Onay" },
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
            <Link href={`/decisions/${id}`}>Detay</Link>
          </Button>
        </PageActions>
      }
    >
      <FormLayout>
        <FormSection title="Onayla">
          <div className="space-y-2">
            <Label htmlFor="note">Not (opsiyonel)</Label>
            <Input id="note" value={note} onChange={(e) => setNote(e.target.value)} />
          </div>
          <Button
            onClick={() => mutations.approve.mutate({ id, note: note || undefined })}
            disabled={mutations.approve.isPending}
          >
            Onayla
          </Button>
        </FormSection>

        <FormSection title="Reddet">
          <div className="space-y-2">
            <Label htmlFor="reason">Gerekçe</Label>
            <Textarea id="reason" value={reason} onChange={(e) => setReason(e.target.value)} />
          </div>
          <Button
            variant="destructive"
            onClick={() => mutations.reject.mutate({ id, reason })}
            disabled={!reason || mutations.reject.isPending}
          >
            Reddet
          </Button>
        </FormSection>
      </FormLayout>
    </DetailLayout>
  );
}
