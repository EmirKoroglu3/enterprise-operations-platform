"use client";

import Link from "next/link";
import { FileText, FolderOpen, LayoutDashboard, Share2, Upload } from "lucide-react";

import { DashboardLayout } from "@/components/layout/dashboard-layout";
import { PageActions } from "@/components/layout/page-actions";
import { QuickActions } from "@/components/layout/quick-actions";
import { Button } from "@/components/ui/button";
import { ActivityFeed } from "@/components/ui/activity-feed";
import { DashboardWidget } from "@/components/ui/dashboard-widget";
import { ErrorState } from "@/components/ui/error-state";
import { PageSkeleton } from "@/components/ui/page-skeleton";
import { StatCard } from "@/components/ui/stat-card";
import { StatusChip } from "@/components/ui/status-chip";
import { useDocumentDashboard } from "@/hooks/use-documents";
import { PERMISSIONS } from "@/lib/auth/permissions";
import { formatFileSize } from "@/lib/document-labels";
import { useDocumentsStore } from "@/stores/documents-store";

const links = [
  { href: "/documents/library", title: "Belge Kütüphanesi", icon: FileText, permission: PERMISSIONS.documents.read },
  { href: "/documents/explorer", title: "Klasör Gezgini", icon: FolderOpen, permission: PERMISSIONS.documents.read },
  { href: "/documents/upload", title: "Yükleme Merkezi", icon: Upload, permission: PERMISSIONS.documents.manage },
  { href: "/documents/shared", title: "Paylaşılanlar", icon: Share2, permission: PERMISSIONS.documents.share },
  { href: "/documents/dashboard", title: "Dashboard", icon: LayoutDashboard, permission: PERMISSIONS.documents.read },
];

export default function DocumentsHubPage() {
  const { data, isLoading, isError, refetch } = useDocumentDashboard();
  const autoRefresh = useDocumentsStore((s) => s.autoRefresh);
  const toggleAutoRefresh = useDocumentsStore((s) => s.toggleAutoRefresh);

  if (isLoading) return <PageSkeleton />;
  if (isError) return <ErrorState onRetry={() => void refetch()} />;

  return (
    <DashboardLayout
      title="Belgeler"
      description="Kurumsal belge deposu, paylaşım ve sürüm yönetimi"
      breadcrumbs={[
        { label: "Ana Sayfa", href: "/dashboard" },
        { label: "Belgeler" },
      ]}
      actions={
        <PageActions>
          <Button
            variant={autoRefresh ? "default" : "outline"}
            size="sm"
            onClick={toggleAutoRefresh}
          >
            {autoRefresh ? "Otomatik Yenileme: Açık" : "Otomatik Yenileme: Kapalı"}
          </Button>
        </PageActions>
      }
      stats={
        <>
          <StatCard title="Toplam Belge" value={data?.totalDocuments ?? 0} />
          <StatCard title="Klasörler" value={data?.totalFolders ?? 0} />
          <StatCard title="Çıkış Yapılmış" value={data?.checkedOutCount ?? 0} />
          <StatCard title="Aktif Paylaşım" value={data?.sharedLinksActive ?? 0} />
        </>
      }
    >
      <div className="lg:col-span-12">
        <QuickActions items={links} className="sm:grid-cols-2 lg:grid-cols-3" />
      </div>

      {data && data.recentDocuments.length > 0 && (
        <div className="lg:col-span-12">
          <DashboardWidget
            title="Son Belgeler"
            actions={
              <Button variant="ghost" size="sm" asChild>
                <Link href="/documents/library">Tümünü gör</Link>
              </Button>
            }
          >
            <ActivityFeed
              items={data.recentDocuments.slice(0, 5).map((doc) => ({
                id: doc.id,
                title: (
                  <Link href={`/documents/${doc.id}`} className="hover:underline">
                    {doc.fileName}
                  </Link>
                ),
                description: `v${doc.versionLabel} • ${formatFileSize(doc.sizeInBytes)}`,
                right: doc.isFavorite ? <StatusChip label="Favori" tone="info" /> : undefined,
              }))}
            />
          </DashboardWidget>
        </div>
      )}
    </DashboardLayout>
  );
}
