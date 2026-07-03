"use client";

import Link from "next/link";
import { useSearchParams } from "next/navigation";
import { useState } from "react";
import { GitCompare, History } from "lucide-react";

import { DetailLayout } from "@/components/layout/detail-layout";
import { FilterBar } from "@/components/layout/filter-bar";
import { Button } from "@/components/ui/button";
import { DashboardWidget } from "@/components/ui/dashboard-widget";
import { Input } from "@/components/ui/input";
import { Timeline } from "@/components/ui/timeline";
import { useDesignerSnapshots } from "@/hooks/use-workflow-designer";
import { compareWorkflowVersions } from "@/lib/api/workflow-designer";

export default function WorkflowVersionsPage() {
  const params = useSearchParams();
  const versionId = params.get("versionId") ?? undefined;
  const { data: snapshots } = useDesignerSnapshots(versionId);
  const [leftId, setLeftId] = useState("");
  const [rightId, setRightId] = useState("");
  const [diff, setDiff] = useState<Awaited<ReturnType<typeof compareWorkflowVersions>> | null>(null);

  return (
    <DetailLayout
      title="Sürüm Geçmişi & Karşılaştırma"
      description="Taslak, yayınlanmış, arşivlenmiş sürümler ve diff görüntüleyici"
      breadcrumbs={[
        { label: "Ana Sayfa", href: "/dashboard" },
        { label: "İş Akışları", href: "/workflows" },
        { label: "Sürüm Geçmişi" },
      ]}
      actions={
        <Button variant="outline" asChild>
          <Link href="/workflows/designer">Tasarımcıya dön</Link>
        </Button>
      }
    >
      {versionId && (
        <DashboardWidget
          title="Tasarım Anlık Görüntüleri"
          actions={<History className="h-4 w-4 text-muted-foreground" />}
        >
          {snapshots?.length === 0 && (
            <p className="text-sm text-muted-foreground">Henüz anlık görüntü yok.</p>
          )}
          <Timeline
            items={(snapshots ?? []).map((s) => ({
              id: s.id,
              title: `Rev ${s.revisionNumber}${s.isAutoSave ? " (otomatik)" : ""}`,
              description: s.changeSummary ?? "—",
              time: new Date(s.createdAt).toLocaleString("tr-TR"),
            }))}
          />
        </DashboardWidget>
      )}

      <DashboardWidget
        title="Sürüm Karşılaştırma"
        actions={<GitCompare className="h-4 w-4 text-muted-foreground" />}
      >
        <FilterBar>
          <Input placeholder="Sol sürüm ID" value={leftId} onChange={(e) => setLeftId(e.target.value)} />
          <Input placeholder="Sağ sürüm ID" value={rightId} onChange={(e) => setRightId(e.target.value)} />
          <Button
            disabled={!leftId || !rightId}
            onClick={async () => setDiff(await compareWorkflowVersions(leftId, rightId))}
          >
            Karşılaştır
          </Button>
        </FilterBar>
        {diff && (
          <div className="mt-4 grid gap-4 md:grid-cols-2">
            <div>
              <p className="mb-2 font-medium">Düğüm değişiklikleri</p>
              {diff.nodeChanges.map((c: { changeType: string; summary?: string | null }, i: number) => (
                <p key={i} className="text-sm">
                  {c.changeType}: {c.summary}
                </p>
              ))}
            </div>
            <div>
              <p className="mb-2 font-medium">Bağlantı değişiklikleri</p>
              {diff.edgeChanges.map((c: { changeType: string; summary?: string | null }, i: number) => (
                <p key={i} className="text-sm">
                  {c.changeType}: {c.summary}
                </p>
              ))}
            </div>
          </div>
        )}
      </DashboardWidget>
    </DetailLayout>
  );
}
