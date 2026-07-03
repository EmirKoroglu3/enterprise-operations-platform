"use client";

import Link from "next/link";
import { useState } from "react";

import { FilterBar } from "@/components/layout/filter-bar";
import { ListLayout } from "@/components/layout/list-layout";
import { PermissionButton } from "@/components/auth/permission-button";
import { TableToolbar } from "@/components/layout/table-toolbar";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { DataTable } from "@/components/ui/data-table";
import { EmptyState } from "@/components/ui/empty-state";
import { ErrorState } from "@/components/ui/error-state";
import { PageSkeleton } from "@/components/ui/page-skeleton";
import { SearchInput } from "@/components/ui/search-input";
import {
  TableBody,
  TableCell,
  TableHead,
  TableHeader,
  TableRow,
} from "@/components/ui/table";
import { useDebouncedValue } from "@/hooks/use-debounced-value";
import {
  useBackgroundJobMutations,
  useFailedBackgroundJobs,
} from "@/hooks/use-background-jobs";
import {
  backgroundJobExecutionBadgeVariant,
  backgroundJobExecutionStateLabels,
  backgroundJobPriorityBadgeVariant,
  backgroundJobPriorityLabels,
} from "@/lib/background-job-labels";
import { PERMISSIONS } from "@/lib/auth/permissions";
import { formatDateTime } from "@/lib/date";

export default function FailedJobsPage() {
  const [keywords, setKeywords] = useState("");
  const debouncedKeywords = useDebouncedValue(keywords);
  const [pageNumber, setPageNumber] = useState(1);
  const pageSize = 20;

  const { data, isLoading, isError, refetch } = useFailedBackgroundJobs({
    pageNumber,
    pageSize,
    keywords: debouncedKeywords || undefined,
  });
  const mutations = useBackgroundJobMutations();

  const initialLoading = isLoading && !data;

  const retry = async (id: string) => {
    await mutations.retry.mutateAsync(id);
  };

  return (
    <ListLayout
      title="Hatalı İşler"
      description="Başarısız arka plan işleri"
      breadcrumbs={[
        { label: "Ana Sayfa", href: "/dashboard" },
        { label: "Arka Plan İşleri", href: "/jobs" },
        { label: "Hatalı İşler" },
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
            <Link href="/jobs/retry-queue">Yeniden Deneme</Link>
          </Button>
        </>
      }
      filters={
        <FilterBar>
          <SearchInput
            placeholder="Anahtar kelime…"
            value={keywords}
            onChange={(e) => {
              setKeywords(e.target.value);
              setPageNumber(1);
            }}
            className="flex-1"
          />
        </FilterBar>
      }
    >
      {initialLoading ? (
        <PageSkeleton />
      ) : isError ? (
        <ErrorState title="Hatalı işler yüklenemedi" onRetry={() => void refetch()} />
      ) : (
        <>
      <TableToolbar meta={`Toplam: ${data?.totalCount ?? 0}`} />

      {data?.items?.length === 0 ? (
        <EmptyState title="Hatalı iş yok" description="Tüm işler başarıyla tamamlanmış." />
      ) : (
        <DataTable>
          <TableHeader>
            <TableRow>
              <TableHead>İş</TableHead>
              <TableHead>Durum</TableHead>
              <TableHead className="hidden sm:table-cell">Deneme</TableHead>
              <TableHead className="hidden md:table-cell">Hata</TableHead>
              <TableHead className="hidden lg:table-cell">Öncelik</TableHead>
              <TableHead className="hidden sm:table-cell">Bitiş</TableHead>
              <TableHead />
            </TableRow>
          </TableHeader>
          <TableBody>
            {data?.items?.map((job) => (
              <TableRow key={job.id}>
                <TableCell className="font-medium">
                  <div>
                    <p>{job.displayName ?? job.definitionKey}</p>
                    <p className="text-xs text-muted-foreground">{job.handlerKey}</p>
                  </div>
                </TableCell>
                <TableCell>
                  <Badge variant={backgroundJobExecutionBadgeVariant(job.state)}>
                    {backgroundJobExecutionStateLabels[job.state]}
                  </Badge>
                </TableCell>
                <TableCell className="hidden sm:table-cell">
                  {job.retryCount}/{job.maxRetries}
                </TableCell>
                <TableCell className="hidden max-w-xs truncate text-xs text-destructive md:table-cell">
                  {job.lastError ?? "—"}
                </TableCell>
                <TableCell className="hidden lg:table-cell">
                  <Badge variant={backgroundJobPriorityBadgeVariant(job.priority)}>
                    {backgroundJobPriorityLabels[job.priority]}
                  </Badge>
                </TableCell>
                <TableCell className="hidden text-muted-foreground sm:table-cell">
                  {job.endedAt ? formatDateTime(job.endedAt) : "—"}
                </TableCell>
                <TableCell>
                  <PermissionButton
                    size="sm"
                    variant="outline"
                    permission={PERMISSIONS.jobs.manage}
                    disabled={mutations.retry.isPending}
                    onClick={() => void retry(job.id)}
                  >
                    Yeniden Dene
                  </PermissionButton>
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
        </>
      )}
    </ListLayout>
  );
}
