"use client";

import Link from "next/link";
import { useParams } from "next/navigation";

import { DetailLayout } from "@/components/layout/detail-layout";
import { PageActions } from "@/components/layout/page-actions";
import { ParticipantPanel } from "@/components/meetings/participant-panel";
import { Button } from "@/components/ui/button";
import { DashboardWidget } from "@/components/ui/dashboard-widget";
import { ErrorState } from "@/components/ui/error-state";
import { PageSkeleton } from "@/components/ui/page-skeleton";
import { useMeeting } from "@/hooks/use-meetings";

export default function MeetingParticipantsPage() {
  const params = useParams<{ id: string }>();
  const id = params.id;
  const { data: meeting, isLoading, isError } = useMeeting(id);

  if (isLoading) {
    return <PageSkeleton rows={6} />;
  }

  if (isError || !meeting) {
    return (
      <ErrorState
        title="Toplantı bulunamadı"
        message="Katılımcı yönetimi yüklenemedi."
      />
    );
  }

  return (
    <DetailLayout
      title="Katılımcı Yönetimi"
      description={meeting.title}
      breadcrumbs={[
        { label: "Ana Sayfa", href: "/dashboard" },
        { label: "Toplantılar", href: "/meetings" },
        { label: meeting.title, href: `/meetings/${id}` },
        { label: "Katılımcılar" },
      ]}
      actions={
        <PageActions>
          <Button variant="outline" asChild>
            <Link href={`/meetings/${id}`}>Toplantıya Dön</Link>
          </Button>
        </PageActions>
      }
    >
      <DashboardWidget title="Katılımcılar">
        <ParticipantPanel meetingId={id} />
      </DashboardWidget>
    </DetailLayout>
  );
}
