"use client";

import Link from "next/link";

import { ListLayout } from "@/components/layout/list-layout";
import { InfoPanel } from "@/components/layout/info-panel";
import { PageActions } from "@/components/layout/page-actions";
import { Button } from "@/components/ui/button";
import { DashboardWidget } from "@/components/ui/dashboard-widget";

export default function MicrosoftOutlookPage() {
  return (
    <ListLayout
      title="Outlook Calendar"
      description="EOP toplantılarını Outlook etkinliklerine eşler"
      breadcrumbs={[
        { label: "Ana Sayfa", href: "/dashboard" },
        { label: "Microsoft 365", href: "/microsoft" },
        { label: "Outlook" },
      ]}
      actions={
        <PageActions>
          <Button variant="outline" asChild>
            <Link href="/microsoft">Merkez</Link>
          </Button>
        </PageActions>
      }
    >
      <DashboardWidget title="Toplantı Senkronizasyonu">
        <InfoPanel tone="info">
          Toplantı detay sayfasından veya API üzerinden{" "}
          <code className="text-xs">POST /api/microsoft/outlook/meetings/{"{meetingId}"}/sync</code>{" "}
          ile senkronize edin.
        </InfoPanel>
      </DashboardWidget>
    </ListLayout>
  );
}
