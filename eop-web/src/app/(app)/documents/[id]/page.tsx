"use client";

import Link from "next/link";
import { use, useState } from "react";

import { PermissionButton } from "@/components/auth/permission-button";
import { DetailLayout } from "@/components/layout/detail-layout";
import { InfoPanel } from "@/components/layout/info-panel";
import { PageActions } from "@/components/layout/page-actions";
import { Button } from "@/components/ui/button";
import { DashboardWidget } from "@/components/ui/dashboard-widget";
import { DataTable } from "@/components/ui/data-table";
import { ErrorState } from "@/components/ui/error-state";
import { FieldMessage } from "@/components/ui/field-message";
import { PageSkeleton } from "@/components/ui/page-skeleton";
import { StatusChip } from "@/components/ui/status-chip";
import {
  TableBody,
  TableCell,
  TableHead,
  TableHeader,
  TableRow,
} from "@/components/ui/table";
import {
  useDocument,
  useDocumentMutations,
  useDocumentPreview,
} from "@/hooks/use-documents";
import {
  documentCheckoutStateLabels,
  documentPreviewTypeLabels,
  documentRelatedModuleLabels,
  formatFileSize,
} from "@/lib/document-labels";
import { compareDocumentVersions, downloadDocument } from "@/lib/api/documents";
import { PERMISSIONS } from "@/lib/auth/permissions";
import { formatDateTime } from "@/lib/date";
import type { DocumentVersionCompare } from "@/types/documents";
import { DocumentCheckoutState } from "@/types/documents";

type PageProps = { params: Promise<{ id: string }> };

export default function DocumentDetailPage({ params }: PageProps) {
  const { id } = use(params);
  const { data, isLoading, isError, refetch } = useDocument(id);
  const { data: preview } = useDocumentPreview(id);
  const mutations = useDocumentMutations();
  const [compareLeft, setCompareLeft] = useState<number | null>(null);
  const [compareResult, setCompareResult] = useState<DocumentVersionCompare | null>(null);

  if (isLoading) return <PageSkeleton />;
  if (isError) {
    return (
      <ErrorState
        title="Belge yüklenemedi"
        message="Belge bilgileri alınırken bir hata oluştu."
        onRetry={() => void refetch()}
      />
    );
  }
  if (!data) return <ErrorState title="Belge bulunamadı" message="İstenen belge kaydı bulunamadı." />;

  const checkout = data.checkout;

  return (
    <DetailLayout
      title={data.fileName}
      description={`v${data.versionLabel} • ${formatFileSize(data.sizeInBytes)} • ${data.contentType}`}
      breadcrumbs={[
        { label: "Ana Sayfa", href: "/dashboard" },
        { label: "Belgeler", href: "/documents" },
        { label: "Kütüphane", href: "/documents/library" },
        { label: data.fileName },
      ]}
      actions={
        <PageActions>
          <Button variant="outline" asChild>
            <Link href="/documents/library">Kütüphane</Link>
          </Button>
          <PermissionButton
            permission={PERMISSIONS.documents.read}
            variant="outline"
            onClick={() => void downloadDocument(id, data.fileName)}
          >
            İndir
          </PermissionButton>
          {checkout?.state === DocumentCheckoutState.Available && (
            <PermissionButton
              permission={PERMISSIONS.documents.manage}
              variant="outline"
              onClick={() => void mutations.checkout.mutateAsync(id)}
            >
              Çıkış Al
            </PermissionButton>
          )}
          {checkout?.state === DocumentCheckoutState.CheckedOut && (
            <PermissionButton
              permission={PERMISSIONS.documents.manage}
              variant="outline"
              onClick={() => void mutations.checkin.mutateAsync(id)}
            >
              Giriş Yap
            </PermissionButton>
          )}
          <PermissionButton
            permission={PERMISSIONS.documents.manage}
            variant="destructive"
            onClick={() => void mutations.delete.mutateAsync(id).then(() => window.history.back())}
          >
            Sil
          </PermissionButton>
        </PageActions>
      }
      headerMeta={
        checkout ? (
          <StatusChip
            label={documentCheckoutStateLabels[checkout.state]}
            tone={
              checkout.state === DocumentCheckoutState.Available ? "success" : "warning"
            }
          />
        ) : undefined
      }
      aside={
        <DashboardWidget title="Durum">
          <div className="space-y-2 text-sm">
            {preview && (
              <p>
                <span className="text-muted-foreground">Önizleme: </span>
                {documentPreviewTypeLabels[preview.previewType]}
                {!preview.isSupported && preview.message && (
                  <span className="text-muted-foreground"> ({preview.message})</span>
                )}
              </p>
            )}
            <p className="text-muted-foreground">Oluşturulma: {formatDateTime(data.createdAt)}</p>
          </div>
        </DashboardWidget>
      }
    >
      <DashboardWidget title="Metadata">
        <div className="space-y-2 text-sm">
          <p>
            <span className="text-muted-foreground">Modül: </span>
            {documentRelatedModuleLabels[data.metadata.relatedModule]}
          </p>
          {data.metadata.keywords && (
            <p>
              <span className="text-muted-foreground">Anahtar kelimeler: </span>
              {data.metadata.keywords}
            </p>
          )}
          {data.metadata.description && (
            <p>
              <span className="text-muted-foreground">Açıklama: </span>
              {data.metadata.description}
            </p>
          )}
          {data.tags.length > 0 && (
            <div className="flex flex-wrap gap-1 pt-2">
              {data.tags.map((t) => (
                <StatusChip key={t.id} label={t.name} tone="neutral" dot={false} />
              ))}
            </div>
          )}
        </div>
      </DashboardWidget>

      <DashboardWidget title="Versiyon Geçmişi">
        <DataTable>
          <TableHeader>
            <TableRow>
              <TableHead>Versiyon</TableHead>
              <TableHead>Tür</TableHead>
              <TableHead className="hidden sm:table-cell">Boyut</TableHead>
              <TableHead className="hidden md:table-cell">Tarih</TableHead>
              <TableHead className="hidden lg:table-cell">Yorum</TableHead>
              <TableHead>İşlem</TableHead>
            </TableRow>
          </TableHeader>
          <TableBody>
            {data.versions.map((v) => (
              <TableRow key={v.versionNumber}>
                <TableCell className="font-mono">v{v.versionLabel}</TableCell>
                <TableCell>
                  <StatusChip
                    label={v.isMajorVersion ? "Major" : "Minor"}
                    tone={v.isMajorVersion ? "info" : "neutral"}
                    dot={false}
                  />
                </TableCell>
                <TableCell className="hidden sm:table-cell">
                  {formatFileSize(v.sizeInBytes)}
                </TableCell>
                <TableCell className="hidden text-muted-foreground md:table-cell">
                  {formatDateTime(v.createdAt)}
                </TableCell>
                <TableCell className="hidden lg:table-cell">{v.comment ?? "—"}</TableCell>
                <TableCell>
                  <div className="flex flex-wrap gap-1">
                    <Button
                      variant="ghost"
                      size="sm"
                      onClick={() => void downloadDocument(id, data.fileName, v.versionNumber)}
                    >
                      İndir
                    </Button>
                    {v.versionNumber !== data.currentVersion && (
                      <Button
                        variant="ghost"
                        size="sm"
                        onClick={() =>
                          void mutations.restore.mutateAsync({
                            id,
                            versionNumber: v.versionNumber,
                          })
                        }
                      >
                        Geri Yükle
                      </Button>
                    )}
                    <Button
                      variant="ghost"
                      size="sm"
                      onClick={() => {
                        if (compareLeft === null) {
                          setCompareLeft(v.versionNumber);
                          setCompareResult(null);
                        } else if (compareLeft !== v.versionNumber) {
                          void compareDocumentVersions(id, compareLeft, v.versionNumber).then(
                            setCompareResult,
                          );
                          setCompareLeft(null);
                        }
                      }}
                    >
                      {compareLeft === v.versionNumber ? "Seçildi" : "Karşılaştır"}
                    </Button>
                  </div>
                </TableCell>
              </TableRow>
            ))}
          </TableBody>
        </DataTable>

        {compareLeft !== null && (
          <FieldMessage className="mt-3">
            Karşılaştırmak için ikinci bir versiyon seçin (v{compareLeft} seçili).
          </FieldMessage>
        )}

        {compareResult && (
          <InfoPanel title="Karşılaştırma Sonucu" tone="info" className="mt-4">
            <p>{compareResult.summary}</p>
            <p className="mt-2">
              v{compareResult.left.versionLabel} ({formatFileSize(compareResult.left.sizeInBytes)})
              {" → "}
              v{compareResult.right.versionLabel} ({formatFileSize(compareResult.right.sizeInBytes)})
            </p>
          </InfoPanel>
        )}
      </DashboardWidget>
    </DetailLayout>
  );
}
