"use client";

import Link from "next/link";

import { DashboardLayout } from "@/components/layout/dashboard-layout";
import { PageActions } from "@/components/layout/page-actions";
import { Button } from "@/components/ui/button";
import { ActivityFeed } from "@/components/ui/activity-feed";
import { DashboardWidget } from "@/components/ui/dashboard-widget";
import { EmptyState } from "@/components/ui/empty-state";
import { ErrorState } from "@/components/ui/error-state";
import { PageSkeleton } from "@/components/ui/page-skeleton";
import { StatCard } from "@/components/ui/stat-card";
import { StatusChip } from "@/components/ui/status-chip";
import { useDocumentDashboard } from "@/hooks/use-documents";
import { documentAuditActionLabels, formatFileSize } from "@/lib/document-labels";
import { formatDateTime } from "@/lib/date";

export default function DocumentDashboardPage() {
  const { data, isLoading } = useDocumentDashboard();

  if (isLoading) return <PageSkeleton />;
  if (!data) return <ErrorState title="Dashboard yüklenemedi" message="Belge dashboard verisi alınamadı." />;

  return (
    <DashboardLayout
      title="Belge Dashboard"
      description="Depolama ve aktivite özeti"
      breadcrumbs={[
        { label: "Ana Sayfa", href: "/dashboard" },
        { label: "Belgeler", href: "/documents" },
        { label: "Dashboard" },
      ]}
      actions={
        <PageActions>
          <Button variant="outline" asChild>
            <Link href="/documents">Merkez</Link>
          </Button>
        </PageActions>
      }
      stats={
        <>
          <StatCard title="Belgeler" value={data.totalDocuments} />
          <StatCard title="Depolama" value={formatFileSize(data.totalStorageBytes)} />
          <StatCard title="Favoriler" value={data.favoritesCount} />
          <StatCard title="Son Erişim" value={data.recentAccessCount} />
        </>
      }
    >
      <div className="lg:col-span-6">
        <DashboardWidget title="Son Belgeler">
          {data.recentDocuments.length === 0 ? (
            <EmptyState title="Kayıt yok" />
          ) : (
            <ActivityFeed
              items={data.recentDocuments.map((doc) => ({
                id: doc.id,
                title: (
                  <Link href={`/documents/${doc.id}`} className="hover:underline">
                    {doc.fileName}
                  </Link>
                ),
                right: <span className="text-sm text-muted-foreground">{formatFileSize(doc.sizeInBytes)}</span>,
              }))}
            />
          )}
        </DashboardWidget>
      </div>

      <div className="lg:col-span-6">
        <DashboardWidget title="En Çok İndirilen">
          {data.mostDownloaded.length === 0 ? (
            <EmptyState title="Kayıt yok" />
          ) : (
            <ActivityFeed
              items={data.mostDownloaded.map((item) => ({
                id: item.documentId,
                title: (
                  <Link href={`/documents/${item.documentId}`} className="hover:underline">
                    {item.fileName}
                  </Link>
                ),
                right: <StatusChip label={`${item.downloadCount} indirme`} tone="neutral" dot={false} />,
              }))}
            />
          )}
        </DashboardWidget>
      </div>

      <div className="lg:col-span-6">
        <DashboardWidget title="Belge Aktivitesi">
          {data.recentAudit.length === 0 ? (
            <EmptyState title="Kayıt yok" />
          ) : (
            <ActivityFeed
              items={data.recentAudit.map((entry) => ({
                id: entry.id,
                title: documentAuditActionLabels[entry.action],
                time: formatDateTime(entry.performedAt),
              }))}
            />
          )}
        </DashboardWidget>
      </div>

      <div className="lg:col-span-6">
        <DashboardWidget title="Versiyon Aktivitesi">
          {data.versionActivity.length === 0 ? (
            <EmptyState title="Kayıt yok" />
          ) : (
            <ActivityFeed
              items={data.versionActivity.map((entry) => ({
                id: entry.id,
                title: (
                  <Link href={`/documents/${entry.storedFileId}`} className="hover:underline">
                    Belge
                  </Link>
                ),
                time: formatDateTime(entry.performedAt),
              }))}
            />
          )}
        </DashboardWidget>
      </div>
    </DashboardLayout>
  );
}
