"use client";

import { useRouter } from "next/navigation";
import { useState } from "react";

import { DetailLayout } from "@/components/layout/detail-layout";
import { FormLayout, FormSection } from "@/components/layout/form-layout";
import {
  MeetingForm,
  formValuesToCreatePayload,
} from "@/components/meetings/meeting-form";
import { FieldMessage } from "@/components/ui/field-message";
import { useCreateMeeting } from "@/hooks/use-meetings";
import { ApiError } from "@/lib/api/client";

export default function NewMeetingPage() {
  const router = useRouter();
  const createMeeting = useCreateMeeting();
  const [error, setError] = useState<string | null>(null);

  return (
    <DetailLayout
      title="Yeni Toplantı"
      description="Taslak olarak kaydedilir, yayınlamak için detay sayfasını kullanın"
      breadcrumbs={[
        { label: "Ana Sayfa", href: "/dashboard" },
        { label: "Toplantılar", href: "/meetings" },
        { label: "Yeni Toplantı" },
      ]}
      maxWidth="7xl"
    >
      <FormLayout>
        <FormSection title="Toplantı Bilgileri">
          {error ? <FieldMessage tone="error">{error}</FieldMessage> : null}
          <MeetingForm
            submitLabel="Oluştur"
            isSubmitting={createMeeting.isPending}
            onSubmit={async (values) => {
              setError(null);
              try {
                const id = await createMeeting.mutateAsync(
                  formValuesToCreatePayload(values),
                );
                router.push(`/meetings/${id}`);
              } catch (e) {
                setError(
                  e instanceof ApiError ? e.message : "Oluşturma başarısız",
                );
              }
            }}
          />
        </FormSection>
      </FormLayout>
    </DetailLayout>
  );
}
