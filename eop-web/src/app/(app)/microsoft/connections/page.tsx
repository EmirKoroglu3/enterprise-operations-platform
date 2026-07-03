"use client";

import Link from "next/link";

import { ListLayout } from "@/components/layout/list-layout";
import { PageActions } from "@/components/layout/page-actions";
import { PermissionButton } from "@/components/auth/permission-button";
import { Button } from "@/components/ui/button";
import { ActivityFeed } from "@/components/ui/activity-feed";
import { DashboardWidget } from "@/components/ui/dashboard-widget";
import { ErrorState } from "@/components/ui/error-state";
import { EmptyState } from "@/components/ui/empty-state";
import { PageSkeleton } from "@/components/ui/page-skeleton";
import { StatusChip } from "@/components/ui/status-chip";
import {
  useMicrosoftConfig,
  useMicrosoftConnections,
  useMicrosoftMutations,
} from "@/hooks/use-microsoft";
import { PERMISSIONS } from "@/lib/auth/permissions";
import { microsoftConnectionStatusLabels } from "@/lib/microsoft-labels";
import { formatDateTime } from "@/lib/date";

export default function MicrosoftConnectionsPage() {
  const { data: config, isLoading: configLoading, isError: configError, refetch: refetchConfig } =
    useMicrosoftConfig();
  const {
    data: connections,
    isLoading: connLoading,
    isError: connError,
    refetch: refetchConnections,
  } = useMicrosoftConnections();
  const mutations = useMicrosoftMutations();

  if (configLoading || connLoading) return <PageSkeleton />;

  if (configError || connError) {
    return (
      <ErrorState
        title="Bağlantılar yüklenemedi"
        onRetry={() => {
          void refetchConfig();
          void refetchConnections();
        }}
      />
    );
  }

  return (
    <ListLayout
      title="Microsoft Bağlantıları"
      description="Hesap bağlantıları ve yapılandırma"
      breadcrumbs={[
        { label: "Ana Sayfa", href: "/dashboard" },
        { label: "Microsoft 365", href: "/microsoft" },
        { label: "Bağlantılar" },
      ]}
      actions={
        <PageActions>
          <PermissionButton
            permission={PERMISSIONS.microsoft.connect}
            onClick={() => void mutations.connect.mutateAsync()}
          >
            Microsoft Hesabı Bağla
          </PermissionButton>
          <Button variant="outline" asChild>
            <Link href="/microsoft">Merkez</Link>
          </Button>
        </PageActions>
      }
    >
      {config && (
        <DashboardWidget title="Tenant Yapılandırması">
          <div className="space-y-2 text-sm">
            <p>
              <span className="text-muted-foreground">Tenant ID: </span>
              {config.microsoftTenantId || "—"}
            </p>
            <p>
              <span className="text-muted-foreground">Client ID: </span>
              {config.clientId || "—"}
            </p>
            <p>
              <span className="text-muted-foreground">Redirect URI: </span>
              {config.redirectUri || "—"}
            </p>
            <StatusChip
              label={config.isEnabled ? "Etkin" : "Devre Dışı"}
              tone={config.isEnabled ? "success" : "neutral"}
            />
          </div>
        </DashboardWidget>
      )}

      <DashboardWidget title="Kullanıcı Bağlantıları">
        {!connections?.length ? (
          <EmptyState title="Bağlı hesap yok" />
        ) : (
          <ActivityFeed
            items={connections.map((c) => ({
              id: c.id,
              title: c.microsoftUserPrincipalName,
              description: `Token: ${formatDateTime(c.accessTokenExpiresAt)}${c.isDefault ? " • Varsayılan" : ""}`,
              right: (
                <div className="flex flex-wrap items-center gap-2">
                  <StatusChip
                    label={microsoftConnectionStatusLabels[c.status]}
                    tone="info"
                    dot={false}
                  />
                  <Button
                    size="sm"
                    variant="outline"
                    onClick={() => void mutations.refreshConnection.mutateAsync(c.id)}
                  >
                    Yenile
                  </Button>
                  <Button
                    size="sm"
                    variant="destructive"
                    onClick={() => void mutations.disconnect.mutateAsync(c.id)}
                  >
                    Kes
                  </Button>
                </div>
              ),
            }))}
          />
        )}
      </DashboardWidget>
    </ListLayout>
  );
}
