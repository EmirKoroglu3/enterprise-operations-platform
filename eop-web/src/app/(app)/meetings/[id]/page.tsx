"use client";

import { useParams, useRouter } from "next/navigation";
import { useState } from "react";

import { DetailLayout } from "@/components/layout/detail-layout";
import { PageActions } from "@/components/layout/page-actions";
import { QuickActions } from "@/components/layout/quick-actions";
import {
  MeetingFormatBadge,
  MeetingPriorityBadge,
  MeetingStatusBadge,
} from "@/components/meetings/meeting-badges";
import { PermissionButton } from "@/components/auth/permission-button";
import { ParticipantPanel } from "@/components/meetings/participant-panel";
import { Button } from "@/components/ui/button";
import { DashboardWidget } from "@/components/ui/dashboard-widget";
import { EmptyState } from "@/components/ui/empty-state";
import { ErrorState } from "@/components/ui/error-state";
import { InfoPanel } from "@/components/layout/info-panel";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { Modal } from "@/components/ui/modal";
import { PageSkeleton } from "@/components/ui/page-skeleton";
import { StatusChip } from "@/components/ui/status-chip";
import { Tabs, TabsContent, TabsList, TabsTrigger } from "@/components/ui/tabs";
import { Textarea } from "@/components/ui/textarea";
import {
  useCancelMeeting,
  useDocuments,
  useDocumentMutations,
  useMeeting,
  usePublishMeeting,
  useRescheduleMeeting,
} from "@/hooks/use-meetings";
import { PERMISSIONS } from "@/lib/auth/permissions";
import { formatDateTime, fromDateTimeLocalValue, toDateTimeLocalValue } from "@/lib/date";
import {
  documentTypeLabels,
  meetingScopeLabels,
} from "@/lib/meeting-labels";
import { MeetingDocumentType, MeetingStatus } from "@/types/meetings";

export default function MeetingDetailPage() {
  const params = useParams<{ id: string }>();
  const router = useRouter();
  const id = params.id;

  const { data: meeting, isLoading, isError, refetch } = useMeeting(id);
  const { data: documents } = useDocuments(id);
  const publishMeeting = usePublishMeeting();
  const cancelMeeting = useCancelMeeting();
  const rescheduleMeeting = useRescheduleMeeting();
  const docMutations = useDocumentMutations(id);

  const [cancelOpen, setCancelOpen] = useState(false);
  const [rescheduleOpen, setRescheduleOpen] = useState(false);
  const [cancelReason, setCancelReason] = useState("");
  const [newStart, setNewStart] = useState("");
  const [newEnd, setNewEnd] = useState("");

  if (isLoading) {
    return <PageSkeleton rows={6} />;
  }

  if (isError || !meeting) {
    return (
      <ErrorState
        title="Toplantı bulunamadı"
        message="İstenen toplantı yüklenemedi veya mevcut değil."
        onRetry={() => void refetch()}
      />
    );
  }

  return (
    <DetailLayout
      title={meeting.title}
      description={`${formatDateTime(meeting.startAt, meeting.timeZone)} – ${formatDateTime(meeting.endAt, meeting.timeZone)}`}
      breadcrumbs={[
        { label: "Ana Sayfa", href: "/dashboard" },
        { label: "Toplantılar", href: "/meetings" },
        { label: meeting.title },
      ]}
      headerMeta={
        <>
          <MeetingStatusBadge status={meeting.status} />
          <MeetingPriorityBadge priority={meeting.priority} />
          <MeetingFormatBadge format={meeting.format} />
        </>
      }
      actions={
        <PageActions>
          {meeting.status === MeetingStatus.Draft && (
            <PermissionButton
              permission={PERMISSIONS.meetings.publish}
              disabled={publishMeeting.isPending}
              onClick={() => publishMeeting.mutate(id)}
            >
              Yayınla
            </PermissionButton>
          )}
          {meeting.status !== MeetingStatus.Cancelled && (
            <>
              <PermissionButton
                permission={PERMISSIONS.meetings.update}
                variant="outline"
                onClick={() => setRescheduleOpen(true)}
              >
                Yeniden Planla
              </PermissionButton>
              <PermissionButton
                permission={PERMISSIONS.meetings.update}
                variant="destructive"
                onClick={() => setCancelOpen(true)}
              >
                İptal Et
              </PermissionButton>
            </>
          )}
        </PageActions>
      }
      aside={
        <QuickActions
          items={[
            { href: `/meetings/${id}/edit`, title: "Düzenle" },
            { href: `/meetings/${id}/participants`, title: "Katılımcılar" },
            { href: `/meetings/${id}/agenda`, title: "Gündem" },
            { href: `/meetings/${id}/live`, title: "Canlı Toplantı" },
            { href: `/meetings/${id}/minutes`, title: "Tutanak" },
            { href: `/meetings/${id}/discussions`, title: "Tartışmalar" },
            { href: `/meetings/${id}/timeline`, title: "Zaman Çizelgesi" },
          ]}
        />
      }
    >
      <Tabs defaultValue="overview">
        <TabsList>
          <TabsTrigger value="overview">Genel Bakış</TabsTrigger>
          <TabsTrigger value="participants">Katılımcılar</TabsTrigger>
          <TabsTrigger value="documents">Belgeler</TabsTrigger>
        </TabsList>

        <TabsContent value="overview" className="mt-4">
          <DashboardWidget title="Detaylar">
            <div className="grid gap-4 md:grid-cols-2">
              <DetailItem label="Kapsam" value={meetingScopeLabels[meeting.scope]} />
              <DetailItem label="Saat Dilimi" value={meeting.timeZone} />
              <DetailItem label="Kapasite" value={meeting.capacity?.toString() ?? "—"} />
              <DetailItem
                label="Çevrimiçi URL"
                value={meeting.onlineMeetingUrl ?? "—"}
              />
              {meeting.description && (
                <div className="md:col-span-2">
                  <p className="text-sm font-medium text-muted-foreground">Açıklama</p>
                  <p className="mt-1">{meeting.description}</p>
                </div>
              )}
            </div>
            {meeting.cancellationReason && (
              <InfoPanel title="İptal Nedeni" tone="warning" className="mt-4">
                {meeting.cancellationReason}
              </InfoPanel>
            )}
          </DashboardWidget>
        </TabsContent>

        <TabsContent value="participants" className="mt-4">
          <DashboardWidget title="Katılımcılar">
            <ParticipantPanel meetingId={id} />
          </DashboardWidget>
        </TabsContent>

        <TabsContent value="documents" className="mt-4">
          <DashboardWidget
            title="Belgeler"
            actions={
              <Button
                size="sm"
                variant="outline"
                onClick={() =>
                  docMutations.add.mutate({
                    documentType: MeetingDocumentType.Attachment,
                    fileName: `belge-${Date.now()}.pdf`,
                    contentType: "application/pdf",
                    sizeInBytes: 1024,
                    storageKey: `meetings/${id}/${Date.now()}`,
                  })
                }
              >
                Örnek Belge Ekle
              </Button>
            }
          >
            {documents?.length === 0 && (
              <EmptyState
                title="Belge yok"
                description="Bu toplantıya henüz belge eklenmemiş."
              />
            )}
            <div className="space-y-3">
              {documents?.map((doc) => (
                <div
                  key={doc.id}
                  className="flex items-center justify-between rounded-lg border p-3"
                >
                  <div>
                    <p className="font-medium">{doc.fileName}</p>
                    <div className="mt-1 flex gap-2">
                      <StatusChip
                        label={documentTypeLabels[doc.documentType]}
                        tone="neutral"
                        dot={false}
                      />
                      <span className="text-xs text-muted-foreground">
                        {(doc.sizeInBytes / 1024).toFixed(1)} KB
                      </span>
                    </div>
                  </div>
                  <Button
                    size="sm"
                    variant="ghost"
                    onClick={() => docMutations.remove.mutate(doc.id)}
                  >
                    Kaldır
                  </Button>
                </div>
              ))}
            </div>
          </DashboardWidget>
        </TabsContent>
      </Tabs>

      <Modal
        open={cancelOpen}
        onOpenChange={setCancelOpen}
        title="Toplantıyı İptal Et"
        description="Bu işlem geri alınamaz. İsteğe bağlı iptal nedeni girebilirsiniz."
        footer={
          <Button
            variant="destructive"
            disabled={cancelMeeting.isPending}
            onClick={async () => {
              await cancelMeeting.mutateAsync({ id, reason: cancelReason });
              setCancelOpen(false);
            }}
          >
            İptal Et
          </Button>
        }
      >
        <div className="space-y-2">
          <Label htmlFor="cancelReason">İptal Nedeni</Label>
          <Textarea
            id="cancelReason"
            value={cancelReason}
            onChange={(e) => setCancelReason(e.target.value)}
          />
        </div>
      </Modal>

      <Modal
        open={rescheduleOpen}
        onOpenChange={setRescheduleOpen}
        title="Yeniden Planla"
        description="Yeni başlangıç ve bitiş zamanlarını seçin."
        footer={
          <Button
            disabled={rescheduleMeeting.isPending}
            onClick={async () => {
              const newId = await rescheduleMeeting.mutateAsync({
                id,
                newStartAt: fromDateTimeLocalValue(
                  newStart || toDateTimeLocalValue(meeting.startAt),
                ),
                newEndAt: fromDateTimeLocalValue(
                  newEnd || toDateTimeLocalValue(meeting.endAt),
                ),
              });
              setRescheduleOpen(false);
              router.push(`/meetings/${newId}`);
            }}
          >
            Yeniden Planla
          </Button>
        }
      >
        <div className="grid gap-4">
          <div className="space-y-2">
            <Label>Yeni Başlangıç</Label>
            <Input
              type="datetime-local"
              value={newStart || toDateTimeLocalValue(meeting.startAt)}
              onChange={(e) => setNewStart(e.target.value)}
            />
          </div>
          <div className="space-y-2">
            <Label>Yeni Bitiş</Label>
            <Input
              type="datetime-local"
              value={newEnd || toDateTimeLocalValue(meeting.endAt)}
              onChange={(e) => setNewEnd(e.target.value)}
            />
          </div>
        </div>
      </Modal>
    </DetailLayout>
  );
}

function DetailItem({ label, value }: { label: string; value: string }) {
  return (
    <div>
      <p className="text-sm font-medium text-muted-foreground">{label}</p>
      <p className="mt-1">{value}</p>
    </div>
  );
}
