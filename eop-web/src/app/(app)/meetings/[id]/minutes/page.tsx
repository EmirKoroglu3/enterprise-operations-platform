"use client";

import Link from "next/link";
import { useParams } from "next/navigation";

import { MinutesEditor } from "@/components/agenda-minutes/minutes-editor";
import { DetailLayout } from "@/components/layout/detail-layout";
import { PageActions } from "@/components/layout/page-actions";
import { Button } from "@/components/ui/button";
import { DashboardWidget } from "@/components/ui/dashboard-widget";
import { ErrorState } from "@/components/ui/error-state";
import { PageSkeleton } from "@/components/ui/page-skeleton";
import { useMeeting } from "@/hooks/use-meetings";
import { useAuthStore } from "@/stores/auth-store";

export default function MinutesPage() {
  const params = useParams<{ id: string }>();
  const meetingId = params.id;
  const { data: meeting, isLoading, isError } = useMeeting(meetingId);
  const userId = useAuthStore((s) => s.userId);

  if (isLoading) return <PageSkeleton rows={6} />;

  if (isError || !meeting) {
    return (
      <ErrorState
        title="Toplantı bulunamadı"
        message="Tutanak editörü yüklenemedi."
      />
    );
  }

  return (
    <DetailLayout
      title="Tutanak Editörü"
      description={meeting.title}
      breadcrumbs={[
        { label: "Ana Sayfa", href: "/dashboard" },
        { label: "Toplantılar", href: "/meetings" },
        { label: meeting.title, href: `/meetings/${meetingId}` },
        { label: "Tutanak" },
      ]}
      actions={
        <PageActions>
          <Button variant="outline" asChild>
            <Link href={`/meetings/${meetingId}`}>Toplantıya Dön</Link>
          </Button>
        </PageActions>
      }
    >
      <DashboardWidget title="Tutanak">
        <MinutesEditor
          meetingId={meetingId}
          currentUserId={userId ?? meeting.organizerUserId}
        />
      </DashboardWidget>
    </DetailLayout>
  );
}
