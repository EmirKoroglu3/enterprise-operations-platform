"use client";

import Link from "next/link";
import { Plus } from "lucide-react";
import { useState } from "react";

import { PermissionButton } from "@/components/auth/permission-button";
import { ListLayout } from "@/components/layout/list-layout";
import { TableToolbar } from "@/components/layout/table-toolbar";
import {
  MeetingFormatBadge,
  MeetingPriorityBadge,
  MeetingStatusBadge,
} from "@/components/meetings/meeting-badges";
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
import { useMeetings } from "@/hooks/use-meetings";
import { PERMISSIONS } from "@/lib/auth/permissions";
import { formatDateTime } from "@/lib/date";

export default function MeetingsPage() {
  const [page, setPage] = useState(1);
  const [search, setSearch] = useState("");
  const [query, setQuery] = useState("");

  const { data, isLoading, isError, error, refetch } = useMeetings(page, query || undefined);

  return (
    <ListLayout
      title="Toplantılar"
      description="Tüm toplantıları görüntüleyin ve yönetin"
      breadcrumbs={[
        { label: "Ana Sayfa", href: "/dashboard" },
        { label: "Toplantılar" },
      ]}
      actions={
        <PermissionButton permission={PERMISSIONS.meetings.create} asChild>
          <Link href="/meetings/new">
            <Plus className="mr-2 h-4 w-4" />
            Yeni Toplantı
          </Link>
        </PermissionButton>
      }
      filters={
        <form
          className="flex flex-col gap-2 sm:flex-row sm:items-center"
          onSubmit={(e) => {
            e.preventDefault();
            setPage(1);
            setQuery(search);
          }}
        >
          <SearchInput
            className="flex-1"
            placeholder="Toplantı ara..."
            value={search}
            onChange={(e) => setSearch(e.target.value)}
          />
          <Button type="submit" variant="secondary" className="sm:w-auto">
            Ara
          </Button>
        </form>
      }
    >
      {isLoading && <PageSkeleton rows={4} />}

      {isError ? (
        <ErrorState
          message={error instanceof Error ? error.message : "Yükleme hatası"}
          onRetry={() => void refetch()}
        />
      ) : null}

      {!isLoading && !isError && data && data.items.length === 0 ? (
        <EmptyState
          title="Toplantı bulunamadı"
          description="Yeni bir toplantı oluşturarak başlayın veya arama terimini değiştirin."
          action={
            <Button asChild>
              <Link href="/meetings/new">Yeni Toplantı</Link>
            </Button>
          }
        />
      ) : null}

      {!isLoading && !isError && data && data.items.length > 0 && (
        <>
          <DataTable>
            <TableHeader>
              <TableRow>
                <TableHead>Başlık</TableHead>
                <TableHead>Durum</TableHead>
                <TableHead>Öncelik</TableHead>
                <TableHead>Format</TableHead>
                <TableHead>Başlangıç</TableHead>
                <TableHead>Bitiş</TableHead>
              </TableRow>
            </TableHeader>
            <TableBody>
              {data.items.map((meeting) => (
                <TableRow key={meeting.id}>
                  <TableCell>
                    <Link
                      href={`/meetings/${meeting.id}`}
                      className="font-medium hover:underline"
                    >
                      {meeting.title}
                    </Link>
                  </TableCell>
                  <TableCell>
                    <MeetingStatusBadge status={meeting.status} />
                  </TableCell>
                  <TableCell>
                    <MeetingPriorityBadge priority={meeting.priority} />
                  </TableCell>
                  <TableCell>
                    <MeetingFormatBadge format={meeting.format} />
                  </TableCell>
                  <TableCell>{formatDateTime(meeting.startAt)}</TableCell>
                  <TableCell>{formatDateTime(meeting.endAt)}</TableCell>
                </TableRow>
              ))}
            </TableBody>
          </DataTable>

          <TableToolbar
            meta={`Toplam ${data.totalCount} toplantı`}
            right={
              <>
                <Button
                  variant="outline"
                  size="sm"
                  disabled={!data.hasPreviousPage}
                  onClick={() => setPage((p) => p - 1)}
                >
                  Önceki
                </Button>
                <Button
                  variant="outline"
                  size="sm"
                  disabled={!data.hasNextPage}
                  onClick={() => setPage((p) => p + 1)}
                >
                  Sonraki
                </Button>
              </>
            }
          />
        </>
      )}
    </ListLayout>
  );
}
