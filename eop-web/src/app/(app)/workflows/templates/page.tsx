"use client";

import Link from "next/link";
import { Download, LayoutTemplate, Plus } from "lucide-react";

import { ListLayout } from "@/components/layout/list-layout";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { DashboardWidget } from "@/components/ui/dashboard-widget";
import { PageSkeleton } from "@/components/ui/page-skeleton";
import { useDesignerTemplates } from "@/hooks/use-workflow-designer";
import { exportDesignerTemplate } from "@/lib/api/workflow-designer";

export default function WorkflowDesignerTemplatesPage() {
  const { data: templates, isLoading } = useDesignerTemplates();

  if (isLoading) return <PageSkeleton />;

  return (
    <ListLayout
      title="Şablon Kütüphanesi"
      description="Kiracı, şirket, departman ve sistem şablonları"
      breadcrumbs={[
        { label: "Ana Sayfa", href: "/dashboard" },
        { label: "İş Akışları", href: "/workflows" },
        { label: "Şablonlar" },
      ]}
      actions={
        <>
          <Button variant="outline" asChild>
            <Link href="/workflows/library">
              <LayoutTemplate className="mr-2 h-4 w-4" />
              Kütüphane
            </Link>
          </Button>
          <Button asChild>
            <Link href="/workflows/designer">
              <Plus className="mr-2 h-4 w-4" />
              Tasarımcı
            </Link>
          </Button>
        </>
      }
    >
      <div className="grid gap-4 md:grid-cols-2 xl:grid-cols-3">
        {templates?.map((t) => (
          <DashboardWidget
            key={t.id}
            title={t.name}
            description={t.description ?? "Açıklama yok"}
            actions={<Badge variant="secondary">{t.scope}</Badge>}
          >
            <Button
              size="sm"
              variant="outline"
              onClick={async () => {
                const exp = await exportDesignerTemplate(t.id);
                const blob = new Blob([exp.graphJson], { type: "application/json" });
                const url = URL.createObjectURL(blob);
                const a = document.createElement("a");
                a.href = url;
                a.download = `${exp.name}.json`;
                a.click();
              }}
            >
              <Download className="mr-1 h-4 w-4" />
              Dışa Aktar
            </Button>
          </DashboardWidget>
        ))}
      </div>
    </ListLayout>
  );
}
