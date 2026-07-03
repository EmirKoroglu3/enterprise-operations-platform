"use client";

import Link from "next/link";
import { useParams } from "next/navigation";
import { useMemo, useState } from "react";

import { PermissionButton } from "@/components/auth/permission-button";
import { DetailLayout } from "@/components/layout/detail-layout";
import { FormLayout, FormSection } from "@/components/layout/form-layout";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { DashboardWidget } from "@/components/ui/dashboard-widget";
import { ErrorState } from "@/components/ui/error-state";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { PageSkeleton } from "@/components/ui/page-skeleton";
import { Tabs, TabsContent, TabsList, TabsTrigger } from "@/components/ui/tabs";
import { Textarea } from "@/components/ui/textarea";
import { useWorkflow, useWorkflowMutations } from "@/hooks/use-workflows";
import { PERMISSIONS } from "@/lib/auth/permissions";
import { formatDateTime } from "@/lib/date";
import { buildDesignerHref, resolveDesignerVersionId } from "@/lib/workflow-designer-routes";
import { workflowLifecycleStateLabels } from "@/lib/workflow-labels";
import { WorkflowLifecycleState } from "@/types/workflows";

export default function WorkflowDetailPage() {
  const params = useParams<{ id: string }>();
  const id = params.id;

  const { data: workflow, isLoading, isError, refetch } = useWorkflow(id);
  const mutations = useWorkflowMutations();

  const [editing, setEditing] = useState(false);
  const [name, setName] = useState("");
  const [code, setCode] = useState("");
  const [description, setDescription] = useState("");
  const [draftChangeLog, setDraftChangeLog] = useState("");

  const versionsSorted = useMemo(() => {
    const v = workflow?.versions ?? [];
    return [...v].sort((a, b) => b.versionNumber - a.versionNumber);
  }, [workflow?.versions]);

  const publishedVersion = useMemo(
    () => versionsSorted.find((v) => v.id === workflow?.publishedVersionId) ?? null,
    [versionsSorted, workflow?.publishedVersionId],
  );

  if (isLoading) return <PageSkeleton />;
  if (isError || !workflow) {
    return (
      <ErrorState
        title="İş akışı bulunamadı"
        message="Bu iş akışı mevcut değil veya erişim izniniz yok."
        onRetry={() => void refetch()}
      />
    );
  }

  const save = async () => {
    await mutations.updateWorkflow.mutateAsync({
      id,
      payload: {
        name,
        code,
        description: description || null,
        categoryId: workflow.categoryId ?? null,
        isActive: workflow.isActive,
      },
    });
    setEditing(false);
  };

  const createDraft = async () => {
    await mutations.createDraftVersion.mutateAsync({
      workflowId: id,
      changelog: draftChangeLog || null,
    });
    setDraftChangeLog("");
  };

  return (
    <DetailLayout
      title={workflow.name}
      description={`Kod: ${workflow.code}`}
      breadcrumbs={[
        { label: "Ana Sayfa", href: "/dashboard" },
        { label: "İş Akışları", href: "/workflows" },
        { label: workflow.name },
      ]}
      actions={
        <>
          <Button variant="outline" asChild>
            <Link href="/workflows">Liste</Link>
          </Button>
          <Button variant="outline" asChild>
            <Link href={buildDesignerHref(id, resolveDesignerVersionId(workflow))}>Tasarımcı</Link>
          </Button>
          <Button
            variant="outline"
            onClick={() => {
              if (!editing) {
                setName(workflow.name);
                setCode(workflow.code);
                setDescription(workflow.description ?? "");
              }
              setEditing((v) => !v);
            }}
          >
            {editing ? "İptal" : "Düzenle"}
          </Button>
          {editing && (
            <Button onClick={() => void save()} disabled={mutations.updateWorkflow.isPending}>
              Kaydet
            </Button>
          )}
        </>
      }
      headerMeta={
        <>
          <Badge variant={workflow.isActive ? "default" : "secondary"}>
            {workflow.isActive ? "Aktif" : "Pasif"}
          </Badge>
          {publishedVersion && (
            <Badge variant="outline">
              Yayın: v{publishedVersion.versionNumber} ({workflowLifecycleStateLabels[publishedVersion.state]})
            </Badge>
          )}
        </>
      }
    >
      <Tabs defaultValue="details">
        <TabsList>
          <TabsTrigger value="details">Detaylar</TabsTrigger>
          <TabsTrigger value="versions">Versiyonlar ({versionsSorted.length})</TabsTrigger>
          <TabsTrigger value="publish">Yayın</TabsTrigger>
        </TabsList>

        <TabsContent value="details">
          <DashboardWidget title="Tanım Bilgileri">
            <FormLayout
              actions={
                <>
                  {workflow.isActive ? (
                    <PermissionButton
                      permission={PERMISSIONS.workflows.manage}
                      variant="outline"
                      onClick={() => mutations.deactivateWorkflow.mutate(id)}
                      disabled={mutations.deactivateWorkflow.isPending}
                    >
                      Pasifleştir
                    </PermissionButton>
                  ) : (
                    <PermissionButton
                      permission={PERMISSIONS.workflows.manage}
                      variant="outline"
                      onClick={() => mutations.activateWorkflow.mutate(id)}
                      disabled={mutations.activateWorkflow.isPending}
                    >
                      Aktifleştir
                    </PermissionButton>
                  )}
                  <PermissionButton
                    permission={PERMISSIONS.workflows.manage}
                    variant="destructive"
                    onClick={() => mutations.deleteWorkflow.mutate(id)}
                    disabled={mutations.deleteWorkflow.isPending}
                  >
                    Sil
                  </PermissionButton>
                </>
              }
            >
              <FormSection title="Temel Bilgiler">
                <div className="space-y-2">
                  <Label htmlFor="wf-name">Ad</Label>
                  <Input
                    id="wf-name"
                    value={editing ? name : workflow.name}
                    onChange={(e) => setName(e.target.value)}
                    disabled={!editing}
                  />
                </div>
                <div className="space-y-2">
                  <Label htmlFor="wf-code">Kod</Label>
                  <Input
                    id="wf-code"
                    value={editing ? code : workflow.code}
                    onChange={(e) => setCode(e.target.value)}
                    disabled={!editing}
                  />
                </div>
                <div className="space-y-2">
                  <Label htmlFor="wf-desc">Açıklama</Label>
                  <Textarea
                    id="wf-desc"
                    value={editing ? description : (workflow.description ?? "")}
                    onChange={(e) => setDescription(e.target.value)}
                    disabled={!editing}
                  />
                </div>
                <div className="text-sm">
                  <span className="text-muted-foreground">Oluşturulma: </span>
                  {formatDateTime(workflow.createdAt)}
                </div>
              </FormSection>
            </FormLayout>
          </DashboardWidget>
        </TabsContent>

        <TabsContent value="versions">
          <DashboardWidget title="Versiyon Geçmişi">
            {versionsSorted.length === 0 ? (
              <p className="text-sm text-muted-foreground">Henüz versiyon yok.</p>
            ) : (
              <div className="space-y-2">
                {versionsSorted.map((v) => (
                  <div
                    key={v.id}
                    className="flex flex-col gap-2 rounded-lg border p-4 text-sm sm:flex-row sm:items-center sm:justify-between"
                  >
                    <div className="min-w-0">
                      <div className="flex flex-wrap items-center gap-2">
                        <span className="font-medium">v{v.versionNumber}</span>
                        <Badge variant="outline">{workflowLifecycleStateLabels[v.state]}</Badge>
                        {v.id === workflow.publishedVersionId && <Badge>Yayında</Badge>}
                      </div>
                      <div className="mt-1 text-xs text-muted-foreground">
                        {v.nodeCount} düğüm • {v.edgeCount} bağlantı • {formatDateTime(v.createdAt)}
                      </div>
                      {v.changelog && (
                        <p className="mt-1 text-xs text-muted-foreground">{v.changelog}</p>
                      )}
                    </div>
                    <div className="flex flex-wrap gap-2">
                      <Button variant="outline" size="sm" asChild>
                        <Link href={`/workflows/designer?workflowId=${id}&versionId=${v.id}`}>
                          Düzenle
                        </Link>
                      </Button>
                      <PermissionButton
                        permission={PERMISSIONS.workflows.manage}
                        variant="outline"
                        size="sm"
                        onClick={() =>
                          mutations.publishVersion.mutate({
                            workflowId: id,
                            workflowVersionId: v.id,
                          })
                        }
                        disabled={
                          mutations.publishVersion.isPending ||
                          v.state === WorkflowLifecycleState.Published
                        }
                      >
                        Yayınla
                      </PermissionButton>
                    </div>
                  </div>
                ))}
              </div>
            )}
          </DashboardWidget>
        </TabsContent>

        <TabsContent value="publish">
          <div className="grid gap-6 lg:grid-cols-2">
            <DashboardWidget title="Taslak Versiyon Oluştur">
              <FormLayout
                actions={
                  <Button onClick={() => void createDraft()} disabled={mutations.createDraftVersion.isPending}>
                    Taslak Oluştur
                  </Button>
                }
              >
                <FormSection title="Taslak">
                  <div className="space-y-2">
                    <Label htmlFor="changelog">Değişiklik Notu</Label>
                    <Input
                      id="changelog"
                      value={draftChangeLog}
                      onChange={(e) => setDraftChangeLog(e.target.value)}
                      placeholder="Örn: Onay adımı eklendi"
                    />
                  </div>
                  <p className="text-xs text-muted-foreground">
                    Oluşturulan taslağı görsel tasarımcıda düzenleyebilirsiniz.
                  </p>
                </FormSection>
              </FormLayout>
            </DashboardWidget>

            <DashboardWidget title="Yayın Durumu">
              <div className="space-y-3 text-sm">
                <div className="flex items-center justify-between rounded-lg border p-3">
                  <span className="text-muted-foreground">Yayınlı Versiyon</span>
                  <span className="font-medium">
                    {publishedVersion ? `v${publishedVersion.versionNumber}` : "—"}
                  </span>
                </div>
                {publishedVersion && (
                  <Button
                    variant="outline"
                    onClick={() => mutations.unpublishWorkflow.mutate(id)}
                    disabled={mutations.unpublishWorkflow.isPending}
                  >
                    Yayından Kaldır
                  </Button>
                )}
                <div className="flex flex-wrap gap-2 pt-2">
                  <Button variant="outline" asChild>
                    <Link href="/workflows/templates">Şablonlar</Link>
                  </Button>
                  <Button variant="outline" asChild>
                    <Link href="/workflows/approvals">Onay Kuyruğu</Link>
                  </Button>
                </div>
              </div>
            </DashboardWidget>
          </div>
        </TabsContent>
      </Tabs>
    </DetailLayout>
  );
}
