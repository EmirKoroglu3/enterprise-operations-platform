"use client";

import Link from "next/link";

import { ListLayout } from "@/components/layout/list-layout";
import { InfoPanel } from "@/components/layout/info-panel";
import { PageActions } from "@/components/layout/page-actions";
import { Button } from "@/components/ui/button";
import { DashboardWidget } from "@/components/ui/dashboard-widget";
import { useMicrosoftDashboard } from "@/hooks/use-microsoft";

export default function MicrosoftTeamsPage() {
  const { data } = useMicrosoftDashboard();

  return (
    <ListLayout
      title="Microsoft Teams"
      description="Sohbet, kanal ve bildirim entegrasyonu"
      breadcrumbs={[
        { label: "Ana Sayfa", href: "/dashboard" },
        { label: "Microsoft 365", href: "/microsoft" },
        { label: "Teams" },
      ]}
      actions={
        <PageActions>
          <Button variant="outline" asChild>
            <Link href="/microsoft">Merkez</Link>
          </Button>
        </PageActions>
      }
    >
      <DashboardWidget title="Teams Aktivitesi">
        <InfoPanel tone="info">
          API çağrıları (24s): {data?.apiCallsLast24h ?? 0}. Teams mesajları Graph API üzerinden
          gönderilir.
        </InfoPanel>
      </DashboardWidget>
    </ListLayout>
  );
}
