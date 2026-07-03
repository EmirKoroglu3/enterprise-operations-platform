"use client";

import Link from "next/link";
import { useState } from "react";

import { ListLayout } from "@/components/layout/list-layout";
import { TableToolbar } from "@/components/layout/table-toolbar";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { DataTable } from "@/components/ui/data-table";
import { EmptyState } from "@/components/ui/empty-state";
import { ErrorState } from "@/components/ui/error-state";
import { PageSkeleton } from "@/components/ui/page-skeleton";
import {
  TableBody,
  TableCell,
  TableHead,
  TableHeader,
  TableRow,
} from "@/components/ui/table";
import {
  useBackgroundJobMutations,
  useBackgroundJobRetryQueue,
} from "@/hooks/use-background-jobs";
import {
  backgroundJobPriorityBadgeVariant,
  backgroundJobPriorityLabels,
  backgroundJobRetryBackoffTypeLabels,
} from "@/lib/background-job-labels";
import { formatDateTime } from "@/lib/date";

export default function RetryQueuePage() {
  const [pageNumber, setPageNumber] = useState(1);
  const pageSize = 20;

  const { data, isLoading, isError, refetch } = useBackgroundJobRetryQueue({ pageNumber, pageSize });
  const mutations = useBackgroundJobMutations();

  if (isLoading) return <PageSkeleton />;
  if (isError) {
    return <ErrorState title="Yeniden deneme kuyruğu yüklenemedi" onRetry={() => void refetch()} />;
  }

  const retry = async (executionId: string) => {
    await mutations.retry.mutateAsync(executionId);
  };

  return (
    <ListLayout
      title="Yeniden Deneme Kuyruğu"
      description="Bekleyen yeniden deneme işlemleri"
      breadcrumbs={[
        { label: "Ana Sayfa", href: "/dashboard" },
        { label: "Arka Plan İşleri", href: "/jobs" },
        { label: "Yeniden Deneme" },
      ]}
      actions={
        <>
          <Button variant="outline" asChild>
            <Link href="/jobs">Dashboard</Link>
          </Button>
          <Button variant="outline" asChild>
            <Link href="/jobs/scheduler">Zamanlayıcı</Link>
          </Button>
          <Button variant="outline" asChild>
            <Link href="/jobs/failed">Hatalı İşler</Link>
          </Button>
        </>
      }
    >
      <TableToolbar meta={`Toplam: ${data?.totalCount ?? 0}`} />

      {data?.items?.length === 0 ? (
        <EmptyState title="Kuyruk boş" description="Bekleyen yeniden deneme işlemi yok." />
      ) : (
        <DataTable>
          <TableHeader>
            <TableRow>
              <TableHead>İş</TableHead>
              <TableHead className="hidden sm:table-cell">Deneme</TableHead>
              <TableHead className="hidden md:table-cell">Backoff</TableHead>
              <TableHead>Sonraki Deneme</TableHead>
              <TableHead className="hidden lg:table-cell">Öncelik</TableHead>
              <TableHead className="hidden md:table-cell">Son Hata</TableHead>
              <TableHead />
            </TableRow>
          </TableHeader>
          <TableBody>
            {data?.items?.map((item) => (
              <TableRow key={item.id}>
                <TableCell className="font-medium">
                  <div>
                    <p>{item.displayName ?? item.definitionKey}</p>
                    <p className="text-xs text-muted-foreground">{item.handlerKey}</p>
                  </div>
                </TableCell>
                <TableCell className="hidden sm:table-cell">
                  {item.retryCount}/{item.maxRetries}
                </TableCell>
                <TableCell className="hidden md:table-cell">
                  <Badge variant="outline">
                    {backgroundJobRetryBackoffTypeLabels[item.backoffType]}
                  </Badge>
                </TableCell>
                <TableCell className="text-muted-foreground">
                  {formatDateTime(item.nextRetryAt)}
                </TableCell>
                <TableCell className="hidden lg:table-cell">
                  <Badge variant={backgroundJobPriorityBadgeVariant(item.priority)}>
                    {backgroundJobPriorityLabels[item.priority]}
                  </Badge>
                </TableCell>
                <TableCell className="hidden max-w-xs truncate text-xs text-destructive md:table-cell">
                  {item.lastError ?? "—"}
                </TableCell>
                <TableCell>
                  <Button
                    size="sm"
                    variant="outline"
                    disabled={mutations.retry.isPending}
                    onClick={() => void retry(item.executionId)}
                  >
                    Şimdi Dene
                  </Button>
                </TableCell>
              </TableRow>
            ))}
          </TableBody>
        </DataTable>
      )}

      {data && data.totalPages > 1 && (
        <div className="flex items-center justify-center gap-2">
          <Button
            variant="outline"
            size="sm"
            disabled={!data.hasPreviousPage}
            onClick={() => setPageNumber((p) => Math.max(1, p - 1))}
          >
            Önceki
          </Button>
          <span className="text-sm text-muted-foreground">
            {data.pageNumber} / {data.totalPages}
          </span>
          <Button
            variant="outline"
            size="sm"
            disabled={!data.hasNextPage}
            onClick={() => setPageNumber((p) => p + 1)}
          >
            Sonraki
          </Button>
        </div>
      )}
    </ListLayout>
  );
}
