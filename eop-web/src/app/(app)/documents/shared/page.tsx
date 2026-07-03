"use client";

import Link from "next/link";
import { Share2 } from "lucide-react";

import { ListLayout } from "@/components/layout/list-layout";
import { PageActions } from "@/components/layout/page-actions";
import { Button } from "@/components/ui/button";
import { ActivityFeed } from "@/components/ui/activity-feed";
import { EmptyState } from "@/components/ui/empty-state";
import { PageSkeleton } from "@/components/ui/page-skeleton";
import { StatusChip } from "@/components/ui/status-chip";
import { useSharedDocuments } from "@/hooks/use-documents";
import { documentShareStatusLabels } from "@/lib/document-labels";
import { formatDateTime } from "@/lib/date";

export default function SharedDocumentsPage() {
  const { data, isLoading } = useSharedDocuments();

  if (isLoading) return <PageSkeleton />;

  return (
    <ListLayout
      title="Paylaşılan Belgeler"
      description="Sizinle paylaşılan belgeler"
      breadcrumbs={[
        { label: "Ana Sayfa", href: "/dashboard" },
        { label: "Belgeler", href: "/documents" },
        { label: "Paylaşılanlar" },
      ]}
      actions={
        <PageActions>
          <Button variant="outline" asChild>
            <Link href="/documents">Merkez</Link>
          </Button>
        </PageActions>
      }
    >
      {!data?.length ? (
        <EmptyState icon={Share2} title="Paylaşılan belge yok" />
      ) : (
        <ActivityFeed
          items={data.map((item) => ({
            id: item.shareLinkId,
            title: (
              <Link href={`/documents/${item.storedFileId}`} className="hover:underline">
                {item.fileName}
              </Link>
            ),
            description: `${formatDateTime(item.sharedAt)}${item.expiresAt ? ` • Bitiş: ${formatDateTime(item.expiresAt)}` : ""}`,
            right: (
              <StatusChip label={documentShareStatusLabels[item.status]} tone="neutral" dot={false} />
            ),
          }))}
        />
      )}
    </ListLayout>
  );
}
