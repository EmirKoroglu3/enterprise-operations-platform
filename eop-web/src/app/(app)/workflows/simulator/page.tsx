"use client";

import Link from "next/link";
import { useSearchParams } from "next/navigation";
import { useState } from "react";
import { Play, StepForward } from "lucide-react";

import { DetailLayout } from "@/components/layout/detail-layout";
import { FilterBar } from "@/components/layout/filter-bar";
import { Button } from "@/components/ui/button";
import { DashboardWidget } from "@/components/ui/dashboard-widget";
import { Input } from "@/components/ui/input";
import { Timeline } from "@/components/ui/timeline";
import {
  useAdvanceSimulation,
  useStartSimulation,
  useWorkflowSimulation,
} from "@/hooks/use-workflow-designer";

export default function WorkflowSimulatorPage() {
  const params = useSearchParams();
  const [versionId, setVersionId] = useState(params.get("versionId") ?? "");
  const [sessionId, setSessionId] = useState<string | undefined>();
  const start = useStartSimulation();
  const advance = useAdvanceSimulation();
  const { data: session } = useWorkflowSimulation(sessionId);

  return (
    <DetailLayout
      title="İş Akışı Simülatörü"
      description="Adım adım görsel yürütme önizlemesi (motoru çalıştırmaz)"
      breadcrumbs={[
        { label: "Ana Sayfa", href: "/dashboard" },
        { label: "İş Akışları", href: "/workflows" },
        { label: "Simülatör" },
      ]}
      actions={
        <Button variant="ghost" asChild>
          <Link href="/workflows/designer">Tasarımcı</Link>
        </Button>
      }
    >
      <DashboardWidget title="Simülasyon Başlat">
        <FilterBar>
          <Input
            placeholder="Workflow Version ID"
            value={versionId}
            onChange={(e) => setVersionId(e.target.value)}
            className="max-w-md flex-1"
          />
          <Button
            disabled={!versionId || start.isPending}
            onClick={() =>
              start.mutate(versionId, {
                onSuccess: (s) => setSessionId(s.id),
              })
            }
          >
            <Play className="mr-2 h-4 w-4" />
            Başlat
          </Button>
          {sessionId && (
            <Button
              variant="outline"
              disabled={advance.isPending}
              onClick={() => advance.mutate(sessionId)}
            >
              <StepForward className="mr-2 h-4 w-4" />
              Sonraki Adım
            </Button>
          )}
        </FilterBar>
      </DashboardWidget>

      {session && (
        <DashboardWidget
          title={`Zaman Çizelgesi · ${session.status} · Adım ${session.currentStepIndex + 1}/${session.timeline.length}`}
        >
          <Timeline
            items={session.timeline.map((step: { stepIndex: number; nodeType: string; nodeName: string; action: string }) => ({
              id: String(step.stepIndex),
              title: `${step.stepIndex + 1}. ${step.nodeType} — ${step.nodeName}`,
              description: step.action,
              tone: step.stepIndex === session.currentStepIndex ? "info" : "neutral",
            }))}
          />
        </DashboardWidget>
      )}
    </DetailLayout>
  );
}
