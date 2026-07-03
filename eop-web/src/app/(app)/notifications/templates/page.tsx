"use client";

import Link from "next/link";

import { ListLayout } from "@/components/layout/list-layout";
import { PageActions } from "@/components/layout/page-actions";
import { TableToolbar } from "@/components/layout/table-toolbar";
import { Button } from "@/components/ui/button";
import { DataTable } from "@/components/ui/data-table";
import { EmptyState } from "@/components/ui/empty-state";
import { PageSkeleton } from "@/components/ui/page-skeleton";
import { StatusChip } from "@/components/ui/status-chip";
import {
  TableBody,
  TableCell,
  TableHead,
  TableHeader,
  TableRow,
} from "@/components/ui/table";
import { useNotificationTemplates } from "@/hooks/use-notifications";
import { formatDateTime } from "@/lib/date";

export default function NotificationTemplatesPage() {
  const { data, isLoading } = useNotificationTemplates();

  if (isLoading) return <PageSkeleton />;

  return (
    <ListLayout
      title="Bildirim Şablonları"
      description="Kurumsal bildirim şablonları"
      breadcrumbs={[
        { label: "Ana Sayfa", href: "/dashboard" },
        { label: "Bildirimler", href: "/notifications" },
        { label: "Şablonlar" },
      ]}
      actions={
        <PageActions>
          <Button variant="outline" asChild>
            <Link href="/notifications">Merkez</Link>
          </Button>
        </PageActions>
      }
    >
      <TableToolbar meta={data?.length ? `${data.length} şablon` : undefined} />

      {!data?.length ? (
        <EmptyState title="Henüz şablon yok" />
      ) : (
        <DataTable>
          <TableHeader>
            <TableRow>
              <TableHead>Kod</TableHead>
              <TableHead>Ad</TableHead>
              <TableHead className="hidden sm:table-cell">Konu</TableHead>
              <TableHead>Durum</TableHead>
              <TableHead className="hidden md:table-cell">Oluşturulma</TableHead>
            </TableRow>
          </TableHeader>
          <TableBody>
            {data.map((t) => (
              <TableRow key={t.id}>
                <TableCell className="font-mono text-xs">{t.code}</TableCell>
                <TableCell className="font-medium">{t.name}</TableCell>
                <TableCell className="hidden max-w-xs truncate sm:table-cell">
                  {t.subject}
                </TableCell>
                <TableCell>
                  <StatusChip
                    label={t.isActive ? "Aktif" : "Pasif"}
                    tone={t.isActive ? "success" : "neutral"}
                  />
                </TableCell>
                <TableCell className="hidden text-muted-foreground md:table-cell">
                  {formatDateTime(t.createdAt)}
                </TableCell>
              </TableRow>
            ))}
          </TableBody>
        </DataTable>
      )}
    </ListLayout>
  );
}
