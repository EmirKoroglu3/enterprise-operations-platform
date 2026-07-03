"use client";

import Link from "next/link";

import { ListLayout } from "@/components/layout/list-layout";
import { InfoPanel } from "@/components/layout/info-panel";
import { PageActions } from "@/components/layout/page-actions";
import { Button } from "@/components/ui/button";
import { DashboardWidget } from "@/components/ui/dashboard-widget";
import { useMicrosoftMutations } from "@/hooks/use-microsoft";

export default function MicrosoftSharePointPage() {
  const mutations = useMicrosoftMutations();

  return (
    <ListLayout
      title="SharePoint"
      description="EOP belgeleri ↔ SharePoint senkronizasyonu"
      breadcrumbs={[
        { label: "Ana Sayfa", href: "/dashboard" },
        { label: "Microsoft 365", href: "/microsoft" },
        { label: "SharePoint" },
      ]}
      actions={
        <PageActions>
          <Button variant="outline" asChild>
            <Link href="/microsoft">Merkez</Link>
          </Button>
        </PageActions>
      }
    >
      <DashboardWidget title="Senkronizasyon">
        <InfoPanel tone="info" className="mb-4">
          Klasör, metadata, versiyon ve izin senkronizasyonu arka plan işleri ile çalışır.
        </InfoPanel>
        <Button onClick={() => void mutations.syncSharePoint.mutateAsync()}>Senkronizasyon Başlat</Button>
      </DashboardWidget>
    </ListLayout>
  );
}
