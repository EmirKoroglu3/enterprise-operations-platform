"use client";

import Link from "next/link";
import { Pencil } from "lucide-react";

import { ListLayout } from "@/components/layout/list-layout";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { DashboardWidget } from "@/components/ui/dashboard-widget";
import { PageSkeleton } from "@/components/ui/page-skeleton";
import { useDesignerLibrary } from "@/hooks/use-workflow-designer";

export default function WorkflowLibraryPage() {
  const { data: items, isLoading } = useDesignerLibrary();

  if (isLoading) return <PageSkeleton />;

  return (
    <ListLayout
      title="İş Akışı Kütüphanesi"
      description="Tüm kapsamlardaki şablonlar — sistem, kiracı, şirket, departman"
      breadcrumbs={[
        { label: "Ana Sayfa", href: "/dashboard" },
        { label: "İş Akışları", href: "/workflows" },
        { label: "Kütüphane" },
      ]}
      actions={
        <Button asChild>
          <Link href="/workflows/templates">Şablon Yönetimi</Link>
        </Button>
      }
    >
      <div className="grid gap-4 md:grid-cols-2 lg:grid-cols-3">
        {!items?.length ? (
          <DashboardWidget title="Kütüphane boş" className="md:col-span-2 lg:col-span-3">
            <p className="text-sm text-muted-foreground">
              Henüz kütüphane öğesi yok. Şablonlardan veya iş akışı detayından yeni sürüm oluşturun.
            </p>
            <Button className="mt-3" variant="outline" asChild>
              <Link href="/workflows/templates">Şablonlara Git</Link>
            </Button>
          </DashboardWidget>
        ) : null}
        {items?.map((item) => (
          <DashboardWidget
            key={item.id}
            title={item.name}
            description={[
              item.categoryName ?? "Kategori yok",
              item.isSystem ? "Sistem" : null,
            ]
              .filter(Boolean)
              .join(" · ")}
            actions={<Badge>{item.scope}</Badge>}
          >
            <p className="mb-3 text-sm text-muted-foreground line-clamp-2">
              {item.description ?? "Açıklama yok"}
            </p>
            <Button size="sm" variant="outline" asChild>
              <Link href="/workflows/templates">
                <Pencil className="mr-1 h-4 w-4" />
                Şablonları Yönet
              </Link>
            </Button>
          </DashboardWidget>
        ))}
      </div>
    </ListLayout>
  );
}
