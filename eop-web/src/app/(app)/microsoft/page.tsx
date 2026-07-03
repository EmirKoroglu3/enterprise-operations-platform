"use client";

import Link from "next/link";
import {
  Cloud,
  HardDrive,
  LayoutDashboard,
  Link2,
  Mail,
  MessageSquare,
  Settings,
} from "lucide-react";

import { DashboardLayout } from "@/components/layout/dashboard-layout";
import { PageActions } from "@/components/layout/page-actions";
import { QuickActions } from "@/components/layout/quick-actions";
import { Button } from "@/components/ui/button";
import { ErrorState } from "@/components/ui/error-state";
import { PageSkeleton } from "@/components/ui/page-skeleton";
import { StatCard } from "@/components/ui/stat-card";
import { StatusChip } from "@/components/ui/status-chip";
import { useMicrosoftDashboard } from "@/hooks/use-microsoft";
import { useMicrosoftStore } from "@/stores/microsoft-store";

const links = [
  { href: "/microsoft/dashboard", title: "Dashboard", icon: LayoutDashboard },
  { href: "/microsoft/connections", title: "Bağlantılar", icon: Link2 },
  { href: "/microsoft/teams", title: "Teams", icon: MessageSquare },
  { href: "/microsoft/outlook", title: "Outlook", icon: Mail },
  { href: "/microsoft/sharepoint", title: "SharePoint", icon: Cloud },
  { href: "/microsoft/onedrive", title: "OneDrive", icon: HardDrive },
];

export default function MicrosoftHubPage() {
  const { data, isLoading, isError, refetch } = useMicrosoftDashboard();
  const autoRefresh = useMicrosoftStore((s) => s.autoRefresh);
  const toggleAutoRefresh = useMicrosoftStore((s) => s.toggleAutoRefresh);

  if (isLoading) return <PageSkeleton />;
  if (isError) return <ErrorState onRetry={() => void refetch()} />;

  return (
    <DashboardLayout
      title="Microsoft 365"
      description="Graph entegrasyon merkezi"
      breadcrumbs={[
        { label: "Ana Sayfa", href: "/dashboard" },
        { label: "Microsoft 365" },
      ]}
      actions={
        <PageActions>
          <Button variant={autoRefresh ? "default" : "outline"} size="sm" onClick={toggleAutoRefresh}>
            {autoRefresh ? "Otomatik Yenileme: Açık" : "Otomatik Yenileme: Kapalı"}
          </Button>
          <Button variant="outline" size="sm" asChild>
            <Link href="/microsoft/connections">
              <Settings className="mr-2 h-4 w-4" />
              Yapılandırma
            </Link>
          </Button>
        </PageActions>
      }
      stats={
        <>
          <StatCard
            title="Yapılandırma"
            value={
              <StatusChip
                label={data?.isConfigured ? "Aktif" : "Pasif"}
                tone={data?.isConfigured ? "success" : "neutral"}
              />
            }
          />
          <StatCard title="Bağlantılar" value={data?.activeConnections ?? 0} />
          <StatCard title="Bekleyen Sync" value={data?.pendingSyncJobs ?? 0} />
          <StatCard title="API (24s)" value={data?.apiCallsLast24h ?? 0} />
        </>
      }
    >
      <div className="lg:col-span-12">
        <QuickActions items={links} className="sm:grid-cols-2 lg:grid-cols-3" />
      </div>
    </DashboardLayout>
  );
}
