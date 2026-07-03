"use client";

import Link from "next/link";
import {
  Activity,
  Building2,
  HardDrive,
  Shield,
  Users,
  UserX,
} from "lucide-react";

import { PermissionButton } from "@/components/auth/permission-button";
import { DashboardLayout } from "@/components/layout/dashboard-layout";
import { PageActions } from "@/components/layout/page-actions";
import { ActivityFeed } from "@/components/ui/activity-feed";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { DashboardWidget } from "@/components/ui/dashboard-widget";
import { ErrorState } from "@/components/ui/error-state";
import { PageSkeleton } from "@/components/ui/page-skeleton";
import { StatCard } from "@/components/ui/stat-card";
import { Timeline } from "@/components/ui/timeline";
import {
  useAdminAuditLogs,
  useAdminOverview,
  usePlatformHealth,
} from "@/hooks/use-admin";
import { formatBytes } from "@/lib/admin-labels";
import { auditActionLabels } from "@/lib/admin-labels";
import { PERMISSIONS } from "@/lib/auth/permissions";
import { formatDateTime } from "@/lib/date";

export default function AdminDashboardPage() {
  const { data: stats, isLoading: statsLoading, isError: statsError, refetch: refetchStats } =
    useAdminOverview();
  const { data: health, isLoading: healthLoading } = usePlatformHealth();
  const { data: recentAudit, isLoading: auditLoading } = useAdminAuditLogs({
    pageNumber: 1,
    pageSize: 8,
  });

  if (statsLoading) return <PageSkeleton rows={6} />;
  if (statsError) {
    return (
      <ErrorState
        title="Yönetim özeti yüklenemedi"
        message="İstatistikler alınamadı. İzinlerinizi veya API bağlantısını kontrol edin."
        onRetry={() => void refetchStats()}
      />
    );
  }

  const healthOk = health?.status?.toLowerCase() === "healthy";

  return (
    <DashboardLayout
      title="Yönetim Merkezi"
      description="Platform genel bakış, istatistikler ve hızlı işlemler"
      breadcrumbs={[
        { label: "Ana Sayfa", href: "/dashboard" },
        { label: "Yönetim" },
      ]}
      actions={
        <PageActions>
          <PermissionButton permission={PERMISSIONS.admin.usersCreate} asChild>
            <Link href="/admin/users/new">Yeni Kullanıcı</Link>
          </PermissionButton>
          <Button variant="outline" asChild>
            <Link href="/admin/audit">Denetim Kayıtları</Link>
          </Button>
        </PageActions>
      }
    >
      <StatCard
        className="lg:col-span-3"
        title="Kullanıcılar"
        value={stats?.userCount ?? 0}
        icon={Users}
      />
      <StatCard
        className="lg:col-span-3"
        title="Kiracılar"
        value={stats?.tenantCount ?? 0}
        icon={Building2}
      />
      <StatCard
        className="lg:col-span-3"
        title="Aktif Oturumlar"
        value={stats?.activeSessions ?? 0}
        icon={Activity}
      />
      <StatCard
        className="lg:col-span-3"
        title="Başarısız Giriş"
        value={stats?.failedLoginCount ?? 0}
        icon={UserX}
      />
      <StatCard
        className="lg:col-span-4"
        title="Roller"
        value={stats?.roleCount ?? 0}
        icon={Shield}
      />
      <StatCard
        className="lg:col-span-4"
        title="Depolama"
        value={formatBytes(stats?.storageBytes ?? 0)}
        icon={HardDrive}
      />
      <DashboardWidget title="Sistem Sağlığı" className="lg:col-span-4">
        {healthLoading ? (
          <p className="text-sm text-muted-foreground">Kontrol ediliyor…</p>
        ) : (
          <div className="space-y-2">
            <Badge variant={healthOk ? "default" : "destructive"}>
              {health?.status ?? "Bilinmiyor"}
            </Badge>
            {health?.checks ? (
              <ul className="space-y-1 text-sm text-muted-foreground">
                {Object.entries(health.checks).map(([name, check]) => (
                  <li key={name} className="flex justify-between gap-2">
                    <span>{name}</span>
                    <span>{check.status}</span>
                  </li>
                ))}
              </ul>
            ) : null}
          </div>
        )}
      </DashboardWidget>

      <DashboardWidget title="Son Aktivite" className="lg:col-span-8">
        {auditLoading ? (
          <PageSkeleton rows={3} />
        ) : recentAudit?.items.length ? (
          <Timeline
            items={recentAudit.items.map((log) => ({
              id: log.id,
              title: auditActionLabels[log.action] ?? String(log.action),
              description: `${log.entityType}${log.entityId ? ` · ${log.entityId.slice(0, 8)}` : ""}`,
              time: formatDateTime(log.timestamp),
            }))}
          />
        ) : (
          <p className="text-sm text-muted-foreground">Henüz denetim kaydı yok.</p>
        )}
      </DashboardWidget>

      <DashboardWidget title="Hızlı Erişim" className="lg:col-span-4">
        <ActivityFeed
          items={[
            {
              id: "users",
              title: "Kullanıcı Yönetimi",
              description: "Hesaplar ve oturumlar",
              right: (
                <Button variant="ghost" size="sm" asChild>
                  <Link href="/admin/users">Git</Link>
                </Button>
              ),
            },
            {
              id: "roles",
              title: "Roller",
              description: "İzin matrisi ve klonlama",
              right: (
                <Button variant="ghost" size="sm" asChild>
                  <Link href="/admin/roles">Git</Link>
                </Button>
              ),
            },
            {
              id: "org",
              title: "Organizasyon",
              description: "Şirket ve departman yapısı",
              right: (
                <Button variant="ghost" size="sm" asChild>
                  <Link href="/admin/organization">Git</Link>
                </Button>
              ),
            },
            {
              id: "settings",
              title: "Sistem Ayarları",
              description: "Güvenlik ve politika",
              right: (
                <Button variant="ghost" size="sm" asChild>
                  <Link href="/admin/settings">Git</Link>
                </Button>
              ),
            },
          ]}
        />
      </DashboardWidget>
    </DashboardLayout>
  );
}
