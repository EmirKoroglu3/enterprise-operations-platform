"use client";

import Link from "next/link";
import { useParams } from "next/navigation";

import { LiveMeetingScreen } from "@/components/agenda-minutes/live-meeting-screen";
import { DetailLayout } from "@/components/layout/detail-layout";
import { PageActions } from "@/components/layout/page-actions";
import { Button } from "@/components/ui/button";
import { DashboardWidget } from "@/components/ui/dashboard-widget";
import { ErrorState } from "@/components/ui/error-state";
import { PageSkeleton } from "@/components/ui/page-skeleton";
import { useMeeting } from "@/hooks/use-meetings";

export default function LiveMeetingPage() {
  const params = useParams<{ id: string }>();
  const meetingId = params.id;
  const { data: meeting, isLoading, isError } = useMeeting(meetingId);

  if (isLoading) return <PageSkeleton rows={6} />;

  if (isError || !meeting) {
    return (
      <ErrorState
        title="Toplantı bulunamadı"
        message="Canlı toplantı ekranı yüklenemedi."
      />
    );
  }

  return (
    <DetailLayout
      title="Canlı Toplantı"
      description={meeting.title}
      breadcrumbs={[
        { label: "Ana Sayfa", href: "/dashboard" },
        { label: "Toplantılar", href: "/meetings" },
        { label: meeting.title, href: `/meetings/${meetingId}` },
        { label: "Canlı Toplantı" },
      ]}
      actions={
        <PageActions>
          <Button variant="outline" asChild>
            <Link href={`/meetings/${meetingId}`}>Toplantıya Dön</Link>
          </Button>
        </PageActions>
      }
      maxWidth="full"
    >
      <DashboardWidget title="Canlı Oturum">
        <LiveMeetingScreen meetingId={meetingId} />
      </DashboardWidget>
    </DetailLayout>
  );
}
