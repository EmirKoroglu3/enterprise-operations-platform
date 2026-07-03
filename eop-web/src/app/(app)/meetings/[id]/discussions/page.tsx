"use client";

import Link from "next/link";
import { useParams } from "next/navigation";

import { DiscussionPanel } from "@/components/agenda-minutes/discussion-panel";
import { DetailLayout } from "@/components/layout/detail-layout";
import { PageActions } from "@/components/layout/page-actions";
import { Button } from "@/components/ui/button";
import { DashboardWidget } from "@/components/ui/dashboard-widget";
import { ErrorState } from "@/components/ui/error-state";
import { PageSkeleton } from "@/components/ui/page-skeleton";
import { useMeeting } from "@/hooks/use-meetings";

export default function DiscussionsPage() {
  const params = useParams<{ id: string }>();
  const meetingId = params.id;
  const { data: meeting, isLoading, isError } = useMeeting(meetingId);

  if (isLoading) return <PageSkeleton rows={6} />;

  if (isError || !meeting) {
    return (
      <ErrorState
        title="Toplantı bulunamadı"
        message="Tartışma paneli yüklenemedi."
      />
    );
  }

  return (
    <DetailLayout
      title="Tartışma Paneli"
      description={meeting.title}
      breadcrumbs={[
        { label: "Ana Sayfa", href: "/dashboard" },
        { label: "Toplantılar", href: "/meetings" },
        { label: meeting.title, href: `/meetings/${meetingId}` },
        { label: "Tartışmalar" },
      ]}
      actions={
        <PageActions>
          <Button variant="outline" asChild>
            <Link href={`/meetings/${meetingId}`}>Toplantıya Dön</Link>
          </Button>
        </PageActions>
      }
    >
      <DashboardWidget title="Tartışmalar">
        <DiscussionPanel meetingId={meetingId} />
      </DashboardWidget>
    </DetailLayout>
  );
}
