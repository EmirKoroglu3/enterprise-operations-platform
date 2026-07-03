"use client";

import Link from "next/link";
import { useRouter } from "next/navigation";
import { useState } from "react";

import { DetailLayout } from "@/components/layout/detail-layout";
import { FormLayout, FormSection } from "@/components/layout/form-layout";
import { PageActions } from "@/components/layout/page-actions";
import { Button } from "@/components/ui/button";
import { FieldMessage } from "@/components/ui/field-message";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { Textarea } from "@/components/ui/textarea";
import { useDecisionMutations } from "@/hooks/use-decisions";
import { useToast } from "@/components/ui/toast";
import { DecisionApprovalMode, DecisionPriority } from "@/types/decisions";
import { useAuthStore } from "@/stores/auth-store";

export default function NewDecisionPage() {
  const router = useRouter();
  const userId = useAuthStore((s) => s.userId);
  const mutations = useDecisionMutations();
  const { toast } = useToast();
  const [title, setTitle] = useState("");
  const [summary, setSummary] = useState("");
  const [priority, setPriority] = useState<DecisionPriority>(DecisionPriority.Medium);
  const [approvalMode, setApprovalMode] = useState<DecisionApprovalMode>(DecisionApprovalMode.Single);

  const create = async () => {
    if (!title.trim()) {
      toast({ title: "Başlık gerekli", tone: "warning" });
      return;
    }
    try {
      const id = await mutations.create.mutateAsync({
        title: title.trim(),
        summary: summary.trim() || undefined,
        ownerUserId: userId ?? "",
        priority,
        approvalMode,
      });
      toast({ title: "Karar oluşturuldu", tone: "success" });
      router.push(`/decisions/${id}`);
    } catch (err) {
      toast({
        title: "Karar oluşturulamadı",
        message: err instanceof Error ? err.message : "Beklenmeyen hata",
        tone: "danger",
      });
    }
  };

  return (
    <DetailLayout
      title="Yeni Karar"
      description="Taslak karar oluştur"
      breadcrumbs={[
        { label: "Ana Sayfa", href: "/dashboard" },
        { label: "Kararlar", href: "/decisions" },
        { label: "Yeni Karar" },
      ]}
      actions={
        <PageActions>
          <Button variant="outline" asChild>
            <Link href="/decisions">Geri</Link>
          </Button>
        </PageActions>
      }
    >
      <FormLayout
        actions={
          <>
            <Button variant="outline" asChild>
              <Link href="/decisions">İptal</Link>
            </Button>
            <Button
              onClick={() => void create()}
              disabled={mutations.create.isPending || !title || !userId}
            >
              Oluştur
            </Button>
          </>
        }
      >
        <FormSection title="Detaylar">
          <div className="space-y-2">
            <Label htmlFor="title">Başlık</Label>
            <Input id="title" value={title} onChange={(e) => setTitle(e.target.value)} />
          </div>
          <div className="space-y-2">
            <Label htmlFor="summary">Özet</Label>
            <Textarea id="summary" value={summary} onChange={(e) => setSummary(e.target.value)} />
          </div>
          <div className="grid gap-4 sm:grid-cols-2">
            <div className="space-y-2">
              <Label htmlFor="priority">Öncelik</Label>
              <select
                id="priority"
                className="h-9 w-full rounded-md border bg-background px-3 text-sm"
                value={priority}
                onChange={(e) => setPriority(Number(e.target.value) as DecisionPriority)}
              >
                <option value={DecisionPriority.Low}>Düşük</option>
                <option value={DecisionPriority.Medium}>Orta</option>
                <option value={DecisionPriority.High}>Yüksek</option>
                <option value={DecisionPriority.Critical}>Kritik</option>
              </select>
            </div>
            <div className="space-y-2">
              <Label htmlFor="approvalMode">Onay Modu</Label>
              <select
                id="approvalMode"
                className="h-9 w-full rounded-md border bg-background px-3 text-sm"
                value={approvalMode}
                onChange={(e) => setApprovalMode(Number(e.target.value) as DecisionApprovalMode)}
              >
                <option value={DecisionApprovalMode.Single}>Tek Onay</option>
                <option value={DecisionApprovalMode.MultiLevelSequential}>Çok Seviye (Sıralı)</option>
                <option value={DecisionApprovalMode.MultiLevelParallel}>Çok Seviye (Paralel)</option>
              </select>
            </div>
          </div>
          {summary ? (
            <FieldMessage>
              Not: Özet kaydı için karar oluşturulduktan sonra &quot;Düzenle&quot; ile güncelleyebilirsiniz.
            </FieldMessage>
          ) : null}
        </FormSection>
      </FormLayout>
    </DetailLayout>
  );
}
