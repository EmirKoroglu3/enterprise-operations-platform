"use client";

import Link from "next/link";
import { useState } from "react";

import { ListLayout } from "@/components/layout/list-layout";
import { PageActions } from "@/components/layout/page-actions";
import { TableToolbar } from "@/components/layout/table-toolbar";
import { Button } from "@/components/ui/button";
import { DataTable } from "@/components/ui/data-table";
import { EmptyState } from "@/components/ui/empty-state";
import { PageSkeleton } from "@/components/ui/page-skeleton";
import { SearchInput } from "@/components/ui/search-input";
import { StatusChip } from "@/components/ui/status-chip";
import {
  TableBody,
  TableCell,
  TableHead,
  TableHeader,
  TableRow,
} from "@/components/ui/table";
import { useDebouncedValue } from "@/hooks/use-debounced-value";
import { useDocumentsSearch } from "@/hooks/use-documents";
import {
  documentCheckoutStateLabels,
  formatFileSize,
} from "@/lib/document-labels";
import { formatDateTime } from "@/lib/date";
import { useDocumentsStore } from "@/stores/documents-store";
import { DocumentCheckoutState } from "@/types/documents";

export default function DocumentLibraryPage() {
  const [pageNumber, setPageNumber] = useState(1);
  const pageSize = 20;
  const storeKeywords = useDocumentsStore((s) => s.searchKeywords);
  const setStoreKeywords = useDocumentsStore((s) => s.setSearchKeywords);
  const [keywords, setKeywords] = useState(storeKeywords);
  const debouncedKeywords = useDebouncedValue(keywords);
  const folderId = useDocumentsStore((s) => s.currentFolderId);

  const { data, isLoading } = useDocumentsSearch({
    pageNumber,
    pageSize,
    filter: { keywords: debouncedKeywords || undefined, folderId },
  });

  const initialLoading = isLoading && !data;

  return (
    <ListLayout
      title="Belge Kütüphanesi"
      description="Tüm kurumsal belgeler"
      breadcrumbs={[
        { label: "Ana Sayfa", href: "/dashboard" },
        { label: "Belgeler", href: "/documents" },
        { label: "Kütüphane" },
      ]}
      actions={
        <PageActions>
          <Button variant="outline" asChild>
            <Link href="/documents">Merkez</Link>
          </Button>
          <Button asChild>
            <Link href="/documents/upload">Yükle</Link>
          </Button>
        </PageActions>
      }
      filters={
        <SearchInput
          placeholder="Dosya adı, anahtar kelime…"
          value={keywords}
          onChange={(e) => {
            setKeywords(e.target.value);
            setStoreKeywords(e.target.value);
            setPageNumber(1);
          }}
          className="sm:max-w-md"
        />
      }
    >
      {initialLoading ? (
        <PageSkeleton />
      ) : (
        <>
      <TableToolbar meta={`Toplam: ${data?.totalCount ?? 0}`} />

      {!data?.items.length ? (
        <EmptyState title="Belge bulunamadı" description="Arama kriterlerinizi değiştirmeyi deneyin." />
      ) : (
        <>
          <DataTable>
            <TableHeader>
              <TableRow>
                <TableHead>Dosya</TableHead>
                <TableHead className="hidden sm:table-cell">Versiyon</TableHead>
                <TableHead className="hidden md:table-cell">Boyut</TableHead>
                <TableHead className="hidden lg:table-cell">Durum</TableHead>
                <TableHead className="hidden sm:table-cell">Tarih</TableHead>
                <TableHead />
              </TableRow>
            </TableHeader>
            <TableBody>
              {data.items.map((doc) => (
                <TableRow key={doc.id}>
                  <TableCell className="font-medium">
                    <Link href={`/documents/${doc.id}`} className="hover:underline">
                      {doc.fileName}
                    </Link>
                    {doc.isFavorite && (
                      <StatusChip label="★" tone="info" className="ml-2" dot={false} />
                    )}
                  </TableCell>
                  <TableCell className="hidden sm:table-cell">v{doc.versionLabel}</TableCell>
                  <TableCell className="hidden md:table-cell">
                    {formatFileSize(doc.sizeInBytes)}
                  </TableCell>
                  <TableCell className="hidden lg:table-cell">
                    <StatusChip
                      label={documentCheckoutStateLabels[doc.checkoutState]}
                      tone={
                        doc.checkoutState === DocumentCheckoutState.Available
                          ? "success"
                          : "warning"
                      }
                    />
                  </TableCell>
                  <TableCell className="hidden text-muted-foreground sm:table-cell">
                    {formatDateTime(doc.createdAt)}
                  </TableCell>
                  <TableCell>
                    <Button variant="outline" size="sm" asChild>
                      <Link href={`/documents/${doc.id}`}>Detay</Link>
                    </Button>
                  </TableCell>
                </TableRow>
              ))}
            </TableBody>
          </DataTable>

          {data.totalPages > 1 && (
            <TableToolbar
              right={
                <>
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
                </>
              }
            />
          )}
        </>
      )}
        </>
      )}
    </ListLayout>
  );
}
