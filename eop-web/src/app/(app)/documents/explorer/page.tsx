"use client";

import Link from "next/link";
import { FolderOpen } from "lucide-react";

import { ListLayout } from "@/components/layout/list-layout";
import { PageActions } from "@/components/layout/page-actions";
import { Button } from "@/components/ui/button";
import { DashboardWidget } from "@/components/ui/dashboard-widget";
import { EmptyState } from "@/components/ui/empty-state";
import { PageSkeleton } from "@/components/ui/page-skeleton";
import { useDocumentFolders } from "@/hooks/use-documents";
import { useDocumentsStore } from "@/stores/documents-store";

export default function FolderExplorerPage() {
  const currentFolderId = useDocumentsStore((s) => s.currentFolderId);
  const setCurrentFolderId = useDocumentsStore((s) => s.setCurrentFolderId);
  const { data, isLoading } = useDocumentFolders(currentFolderId);

  if (isLoading) return <PageSkeleton />;

  return (
    <ListLayout
      title="Klasör Gezgini"
      description="Hiyerarşik klasör yapısı"
      breadcrumbs={[
        { label: "Ana Sayfa", href: "/dashboard" },
        { label: "Belgeler", href: "/documents" },
        { label: "Klasör Gezgini" },
      ]}
      actions={
        <PageActions>
          <Button variant="outline" asChild>
            <Link href="/documents">Merkez</Link>
          </Button>
        </PageActions>
      }
    >
      {currentFolderId && (
        <Button variant="ghost" size="sm" onClick={() => setCurrentFolderId(undefined)}>
          ← Kök klasöre dön
        </Button>
      )}

      <DashboardWidget title="Klasörler">
        {!data?.items.length ? (
          <EmptyState icon={FolderOpen} title="Bu seviyede klasör yok" />
        ) : (
          <div className="space-y-2">
            {data.items.map((folder) => (
              <button
                key={folder.id}
                type="button"
                className="flex w-full items-center justify-between rounded-xl border bg-card p-4 text-left elevation-sm transition-all hover:border-primary/30 hover:elevation-md"
                onClick={() => setCurrentFolderId(folder.id)}
              >
                <div>
                  <p className="font-medium">{folder.name}</p>
                  <p className="text-xs text-muted-foreground">{folder.path}</p>
                </div>
                <span className="text-muted-foreground">→</span>
              </button>
            ))}
          </div>
        )}
      </DashboardWidget>

      <DashboardWidget title="Bu Klasördeki Belgeler">
        <Button asChild>
          <Link href="/documents/library">Kütüphanede görüntüle</Link>
        </Button>
      </DashboardWidget>
    </ListLayout>
  );
}
