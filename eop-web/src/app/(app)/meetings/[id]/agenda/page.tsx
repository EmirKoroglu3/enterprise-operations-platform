"use client";

import Link from "next/link";
import { useParams } from "next/navigation";

import { AgendaBuilder } from "@/components/agenda-minutes/agenda-builder";
import { DetailLayout } from "@/components/layout/detail-layout";
import { PageActions } from "@/components/layout/page-actions";
import { Button } from "@/components/ui/button";
import { DashboardWidget } from "@/components/ui/dashboard-widget";
import { ErrorState } from "@/components/ui/error-state";
import { PageSkeleton } from "@/components/ui/page-skeleton";
import { useMeeting } from "@/hooks/use-meetings";
import { useAuthStore } from "@/stores/auth-store";

export default function AgendaPage() {
  const params = useParams<{ id: string }>();
  const meetingId = params.id;
  const { data: meeting, isLoading, isError } = useMeeting(meetingId);
  const userId = useAuthStore((s) => s.userId);

  if (isLoading) return <PageSkeleton rows={6} />;

  if (isError || !meeting) {
    return (
      <ErrorState
        title="Toplantı bulunamadı"
        message="Gündem oluşturucu yüklenemedi."
      />
    );
  }

  return (
    <DetailLayout
      title="Gündem Oluşturucu"
      description={meeting.title}
      breadcrumbs={[
        { label: "Ana Sayfa", href: "/dashboard" },
        { label: "Toplantılar", href: "/meetings" },
        { label: meeting.title, href: `/meetings/${meetingId}` },
        { label: "Gündem" },
      ]}
      actions={
        <PageActions>
          <Button variant="outline" asChild>
            <Link href={`/meetings/${meetingId}`}>Toplantıya Dön</Link>
          </Button>
          <Button variant="outline" asChild>
            <Link href={`/meetings/${meetingId}/live`}>Canlı Toplantı</Link>
          </Button>
        </PageActions>
      }
    >
      <DashboardWidget title="Gündem Maddeleri">
        <AgendaBuilder
          meetingId={meetingId}
          ownerUserId={userId ?? meeting.organizerUserId}
        />
      </DashboardWidget>
    </DetailLayout>
  );
}
