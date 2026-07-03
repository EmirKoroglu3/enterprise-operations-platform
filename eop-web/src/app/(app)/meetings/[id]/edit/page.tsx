"use client";

import Link from "next/link";
import { useParams, useRouter } from "next/navigation";
import { useMemo, useState } from "react";

import { DetailLayout } from "@/components/layout/detail-layout";
import { PageActions } from "@/components/layout/page-actions";
import { FormLayout, FormSection } from "@/components/layout/form-layout";
import {
  MeetingForm,
  formValuesToUpdatePayload,
  meetingToFormValues,
} from "@/components/meetings/meeting-form";
import { Button } from "@/components/ui/button";
import { ConfirmDialog } from "@/components/ui/confirm-dialog";
import { FieldMessage } from "@/components/ui/field-message";
import { ErrorState } from "@/components/ui/error-state";
import { PageSkeleton } from "@/components/ui/page-skeleton";
import { useDeleteMeeting, useMeeting, useUpdateMeeting } from "@/hooks/use-meetings";
import { ApiError } from "@/lib/api/client";

export default function EditMeetingPage() {
  const params = useParams<{ id: string }>();
  const router = useRouter();
  const id = params.id;

  const { data: meeting, isLoading, isError, refetch } = useMeeting(id);
  const updateMeeting = useUpdateMeeting(id);
  const deleteMeeting = useDeleteMeeting();
  const [error, setError] = useState<string | null>(null);
  const [deleteOpen, setDeleteOpen] = useState(false);

  const initialValues = useMemo(
    () => (meeting ? meetingToFormValues(meeting) : undefined),
    [meeting],
  );

  if (isLoading) {
    return <PageSkeleton rows={6} />;
  }

  if (isError || !meeting || !initialValues) {
    return (
      <ErrorState
        title="Toplantı yüklenemedi"
        message="Toplantı bulunamadı veya düzenleme için yüklenemedi."
        onRetry={() => void refetch()}
      />
    );
  }

  return (
    <DetailLayout
      title="Toplantıyı Düzenle"
      description={meeting?.title}
      breadcrumbs={[
        { label: "Ana Sayfa", href: "/dashboard" },
        { label: "Toplantılar", href: "/meetings" },
        { label: meeting?.title ?? "Toplantı", href: `/meetings/${id}` },
        { label: "Düzenle" },
      ]}
      actions={
        <PageActions>
          <Button variant="outline" asChild>
            <Link href={`/meetings/${id}`}>Geri</Link>
          </Button>
        </PageActions>
      }
      maxWidth="7xl"
    >
      <FormLayout>
        <FormSection title="Toplantı Bilgileri">
          {error ? <FieldMessage tone="error">{error}</FieldMessage> : null}
          <MeetingForm
            key={meeting?.id}
            initialValues={initialValues}
            submitLabel="Kaydet"
            isSubmitting={updateMeeting.isPending}
            onSubmit={async (values) => {
              setError(null);
              try {
                await updateMeeting.mutateAsync(formValuesToUpdatePayload(values));
                router.push(`/meetings/${id}`);
              } catch (e) {
                setError(
                  e instanceof ApiError ? e.message : "Güncelleme başarısız",
                );
              }
            }}
          />
        </FormSection>

        <FormSection
          title="Tehlikeli Bölge"
          description="Bu işlem geri alınamaz."
          className="border-destructive/50"
        >
          <Button
            variant="destructive"
            disabled={deleteMeeting.isPending}
            onClick={() => setDeleteOpen(true)}
          >
            Toplantıyı Sil
          </Button>
        </FormSection>
      </FormLayout>

      <ConfirmDialog
        open={deleteOpen}
        onOpenChange={setDeleteOpen}
        title="Toplantıyı Sil"
        description="Bu toplantıyı silmek istediğinize emin misiniz? Bu işlem geri alınamaz."
        confirmLabel="Sil"
        confirmVariant="destructive"
        onConfirm={async () => {
          await deleteMeeting.mutateAsync(id);
          router.push("/meetings");
        }}
      />
    </DetailLayout>
  );
}
