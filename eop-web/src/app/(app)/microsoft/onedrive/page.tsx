"use client";

import Link from "next/link";

import { ListLayout } from "@/components/layout/list-layout";
import { InfoPanel } from "@/components/layout/info-panel";
import { PageActions } from "@/components/layout/page-actions";
import { Button } from "@/components/ui/button";
import { DashboardWidget } from "@/components/ui/dashboard-widget";
import { useMicrosoftMutations } from "@/hooks/use-microsoft";

export default function MicrosoftOneDrivePage() {
  const mutations = useMicrosoftMutations();

  return (
    <ListLayout
      title="OneDrive"
      description="Klasör eşleme ve dosya senkronizasyonu"
      breadcrumbs={[
        { label: "Ana Sayfa", href: "/dashboard" },
        { label: "Microsoft 365", href: "/microsoft" },
        { label: "OneDrive" },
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
          Artımlı veya tam senkronizasyon arka plan kuyruğu üzerinden yürütülür.
        </InfoPanel>
        <Button onClick={() => void mutations.syncOneDrive.mutateAsync()}>Senkronizasyon Başlat</Button>
      </DashboardWidget>
    </ListLayout>
  );
}
