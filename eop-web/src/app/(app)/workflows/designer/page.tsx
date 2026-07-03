"use client";

import Link from "next/link";
import { useSearchParams } from "next/navigation";
import { useCallback, useEffect, useMemo } from "react";
import { ArrowLeft, Redo2, Save, Undo2, Wand2 } from "lucide-react";

import { WorkflowDesignerCanvas } from "@/components/workflows/workflow-designer-canvas";
import { Toolbar } from "@/components/layout/toolbar";
import { Button } from "@/components/ui/button";
import { DashboardWidget } from "@/components/ui/dashboard-widget";
import { ErrorState } from "@/components/ui/error-state";
import { PageSkeleton } from "@/components/ui/page-skeleton";
import {
  useDesignerCanvas,
  useDesignerKeyboardShortcuts,
  useSaveDesignerCanvas,
  useValidateDesigner,
} from "@/hooks/use-workflow-designer";
import { useWorkflow } from "@/hooks/use-workflows";
import { resolveDesignerVersionId } from "@/lib/workflow-designer-routes";
import { useWorkflowDesignerStore } from "@/stores/workflow-designer-store";

export default function WorkflowDesignerPage() {
  const params = useSearchParams();
  const workflowId = params.get("workflowId") ?? undefined;
  const explicitVersionId = params.get("versionId") ?? undefined;

  const { data: workflow, isLoading: workflowLoading } = useWorkflow(
    workflowId && !explicitVersionId ? workflowId : "",
  );

  const versionId = useMemo(
    () => resolveDesignerVersionId(workflow, explicitVersionId),
    [workflow, explicitVersionId],
  );

  const { data: canvas, isLoading, error } = useDesignerCanvas(versionId);
  const saveMutation = useSaveDesignerCanvas(versionId ?? "");
  const validate = useValidateDesigner(versionId);
  const isDirty = useWorkflowDesignerStore((s) => s.isDirty);
  const undo = useWorkflowDesignerStore((s) => s.undo);
  const redo = useWorkflowDesignerStore((s) => s.redo);

  const handleSave = useCallback(
    (auto = false) => {
      if (!versionId) return;
      saveMutation.mutate({ isAutoSave: auto, changeSummary: auto ? "Auto-save" : "Manual save" });
    },
    [versionId, saveMutation],
  );

  useDesignerKeyboardShortcuts(versionId ?? "", () => handleSave(false));

  useEffect(() => {
    if (!versionId || !isDirty) return;
    const t = setInterval(() => handleSave(true), 30000);
    return () => clearInterval(t);
  }, [versionId, isDirty, handleSave]);

  const showLoading = (workflowId && !explicitVersionId && workflowLoading) || (versionId && isLoading);

  return (
    <div className="flex h-[calc(100vh-4rem)] flex-col gap-4 p-4">
      <Toolbar
        left={
          <>
            <Button variant="ghost" size="sm" asChild>
              <Link href="/workflows">
                <ArrowLeft className="mr-1 h-4 w-4" />
                İş Akışları
              </Link>
            </Button>
            <span className="text-xl font-semibold">Görsel Tasarımcı</span>
            {canvas && (
              <span className="text-sm text-muted-foreground">
                v{canvas.versionNumber} · {canvas.state}
              </span>
            )}
          </>
        }
        right={
          <>
            <Button variant="outline" size="sm" onClick={undo} title="Ctrl+Z">
              <Undo2 className="h-4 w-4" />
            </Button>
            <Button variant="outline" size="sm" onClick={redo} title="Ctrl+Y">
              <Redo2 className="h-4 w-4" />
            </Button>
            <Button
              variant="outline"
              size="sm"
              disabled={!versionId}
              onClick={() => versionId && validate.refetch()}
            >
              <Wand2 className="mr-1 h-4 w-4" />
              Doğrula
            </Button>
            <Button size="sm" disabled={!versionId || saveMutation.isPending} onClick={() => handleSave(false)}>
              <Save className="mr-1 h-4 w-4" />
              Kaydet
            </Button>
          </>
        }
      />

      {error && (
        <ErrorState title="Tasarım yüklenemedi" message="İş akışı tasarımı yüklenirken hata oluştu." />
      )}

      {validate.data && (
        <DashboardWidget title={`Doğrulama: ${validate.data.isValid ? "Geçerli" : "Sorunlar var"}`}>
          <div className="max-h-32 overflow-auto text-sm">
            {validate.data.issues.map((i: { code: string; message: string; severity: string }, idx: number) => (
              <p key={idx} className={i.severity === "Error" ? "text-destructive" : "text-amber-600"}>
                [{i.code}] {i.message}
              </p>
            ))}
          </div>
        </DashboardWidget>
      )}

      <div className="min-h-0 flex-1">
        {showLoading ? (
          <PageSkeleton rows={6} />
        ) : !versionId ? (
          <DashboardWidget title="İş Akışı Versiyonu Gerekli">
            <p className="text-muted-foreground">
              Tasarımcıyı açmak için bir iş akışı detayından taslak sürüm oluşturun veya URL&apos;de{" "}
              <code className="mx-1">?workflowId=</code> veya <code className="mx-1">?versionId=</code>{" "}
              parametresi kullanın.
            </p>
            <Button className="mt-4" variant="outline" asChild>
              <Link href="/workflows">İş Akışlarına Dön</Link>
            </Button>
          </DashboardWidget>
        ) : (
          <WorkflowDesignerCanvas />
        )}
      </div>

      <p className="text-xs text-muted-foreground">
        Kısayollar: Ctrl+Z/Y geri/ileri · Ctrl+C/V kopyala/yapıştır · Ctrl+S kaydet · Shift+sürükle çoklu seçim
      </p>
    </div>
  );
}
