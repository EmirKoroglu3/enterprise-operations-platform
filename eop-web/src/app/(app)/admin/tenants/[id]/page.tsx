"use client";

import Link from "next/link";
import { useRouter } from "next/navigation";
import { Calendar, Plus, Trash2 } from "lucide-react";
import { useParams } from "next/navigation";
import { useState } from "react";

import { PermissionButton } from "@/components/auth/permission-button";
import { DetailLayout } from "@/components/layout/detail-layout";
import { PageActions } from "@/components/layout/page-actions";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { ConfirmDialog } from "@/components/ui/confirm-dialog";
import { DashboardWidget } from "@/components/ui/dashboard-widget";
import { ErrorState } from "@/components/ui/error-state";
import { FieldMessage } from "@/components/ui/field-message";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { PageSkeleton } from "@/components/ui/page-skeleton";
import {
  TableBody,
  TableCell,
  TableHead,
  TableHeader,
  TableRow,
} from "@/components/ui/table";
import { DataTable } from "@/components/ui/data-table";
import { useToast } from "@/components/ui/toast";
import {
  useActivateAdminTenant,
  useAdminTenant,
  useDeleteAdminTenant,
  useSuspendAdminTenant,
  useUpdateAdminTenant,
} from "@/hooks/use-admin";
import { tenantPlanLabels, tenantStatusLabels } from "@/lib/admin-labels";
import { ApiError } from "@/lib/api/client";
import { PERMISSIONS } from "@/lib/auth/permissions";
import { TenantStatus, type TenantDetail } from "@/types/admin";

function TenantDetailLoaded({ tenant, id }: { tenant: TenantDetail; id: string }) {
  const router = useRouter();
  const { toast } = useToast();
  const updateTenant = useUpdateAdminTenant(id);
  const deleteTenant = useDeleteAdminTenant();
  const suspendTenant = useSuspendAdminTenant(id);
  const activateTenant = useActivateAdminTenant(id);

  const [name, setName] = useState(tenant.name);
  const [configRows, setConfigRows] = useState(() =>
    Object.entries(tenant.configuration ?? {}).map(([key, value]) => ({ key, value })),
  );
  const [formError, setFormError] = useState<string | null>(null);
  const [deleteOpen, setDeleteOpen] = useState(false);
  const [suspendOpen, setSuspendOpen] = useState(false);

  const isActive = tenant.status === TenantStatus.Active;
  const isSuspended = tenant.status === TenantStatus.Suspended;

  async function handleSave(e: React.FormEvent) {
    e.preventDefault();
    setFormError(null);
    const configuration: Record<string, string> = {};
    for (const row of configRows) {
      if (row.key.trim()) configuration[row.key.trim()] = row.value;
    }
    try {
      await updateTenant.mutateAsync({ name: name.trim(), configuration });
      toast({ title: "Kiracı güncellendi", tone: "success" });
    } catch (err) {
      setFormError(err instanceof ApiError ? err.message : "Güncelleme başarısız");
    }
  }

  return (
    <DetailLayout
      title={tenant.name}
      description={`/${tenant.slug}`}
      breadcrumbs={[
        { label: "Yönetim", href: "/admin" },
        { label: "Kiracılar", href: "/admin/tenants" },
        { label: tenant.name },
      ]}
      headerMeta={
        <>
          <Badge variant="secondary">{tenantStatusLabels[tenant.status]}</Badge>
          <Badge variant="outline">{tenantPlanLabels[tenant.planType]}</Badge>
        </>
      }
      actions={
        <PageActions>
          {isActive ? (
            <PermissionButton
              permission={PERMISSIONS.admin.tenantsManage}
              variant="outline"
              onClick={() => setSuspendOpen(true)}
            >
              Askıya Al
            </PermissionButton>
          ) : null}
          {isSuspended ? (
            <PermissionButton
              permission={PERMISSIONS.admin.tenantsManage}
              variant="outline"
              onClick={async () => {
                try {
                  await activateTenant.mutateAsync();
                  toast({ title: "Kiracı etkinleştirildi", tone: "success" });
                } catch {
                  toast({ title: "Etkinleştirme başarısız", tone: "danger" });
                }
              }}
            >
              Etkinleştir
            </PermissionButton>
          ) : null}
          <PermissionButton
            permission={PERMISSIONS.admin.tenantsManage}
            variant="destructive"
            onClick={() => setDeleteOpen(true)}
          >
            <Trash2 className="mr-2 h-4 w-4" />
            Sil
          </PermissionButton>
          <Button variant="outline" asChild>
            <Link href="/admin/tenants/calendars">
              <Calendar className="mr-2 h-4 w-4" />
              İş Takvimleri
            </Link>
          </Button>
        </PageActions>
      }
    >
      <div className="space-y-6">
        <DashboardWidget title="Genel Bilgiler">
          <div className="grid gap-4 md:grid-cols-2">
            <DetailItem label="Kimlik" value={tenant.id} />
            <DetailItem label="Slug" value={tenant.slug} />
            <DetailItem label="Plan" value={tenantPlanLabels[tenant.planType]} />
            <DetailItem label="Durum" value={tenantStatusLabels[tenant.status]} />
            <DetailItem label="Üst Kiracı" value={tenant.parentTenantId ?? "—"} />
          </div>
        </DashboardWidget>

        <DashboardWidget title="Düzenle">
          <form onSubmit={(e) => void handleSave(e)} className="space-y-4">
            {formError ? <FieldMessage tone="error">{formError}</FieldMessage> : null}
            <div className="space-y-2">
              <Label htmlFor="tenantName">Ad</Label>
              <Input
                id="tenantName"
                value={name}
                onChange={(e) => setName(e.target.value)}
                disabled={updateTenant.isPending}
              />
            </div>

            <div className="space-y-2">
              <div className="flex items-center justify-between">
                <Label>Yapılandırma</Label>
                <Button
                  type="button"
                  variant="outline"
                  size="sm"
                  onClick={() => setConfigRows((rows) => [...rows, { key: "", value: "" }])}
                >
                  <Plus className="mr-1 h-4 w-4" />
                  Anahtar Ekle
                </Button>
              </div>
              {configRows.length === 0 ? (
                <p className="text-sm text-muted-foreground">Yapılandırma anahtarı tanımlı değil.</p>
              ) : (
                <div className="space-y-2">
                  {configRows.map((row, index) => (
                    <div key={index} className="flex gap-2">
                      <Input
                        placeholder="Anahtar"
                        value={row.key}
                        onChange={(e) =>
                          setConfigRows((rows) =>
                            rows.map((r, i) => (i === index ? { ...r, key: e.target.value } : r)),
                          )
                        }
                      />
                      <Input
                        placeholder="Değer"
                        value={row.value}
                        onChange={(e) =>
                          setConfigRows((rows) =>
                            rows.map((r, i) => (i === index ? { ...r, value: e.target.value } : r)),
                          )
                        }
                      />
                      <Button
                        type="button"
                        variant="ghost"
                        size="icon"
                        onClick={() => setConfigRows((rows) => rows.filter((_, i) => i !== index))}
                      >
                        <Trash2 className="h-4 w-4" />
                      </Button>
                    </div>
                  ))}
                </div>
              )}
            </div>

            <PermissionButton
              permission={PERMISSIONS.admin.tenantsManage}
              type="submit"
              disabled={updateTenant.isPending || !name.trim()}
            >
              Kaydet
            </PermissionButton>
          </form>
        </DashboardWidget>

        <DashboardWidget title="Mevcut Yapılandırma">
          {configRows.filter((r) => r.key.trim()).length === 0 ? (
            <p className="text-sm text-muted-foreground">Yapılandırma anahtarı tanımlı değil.</p>
          ) : (
            <DataTable>
              <TableHeader>
                <TableRow>
                  <TableHead>Anahtar</TableHead>
                  <TableHead>Değer</TableHead>
                </TableRow>
              </TableHeader>
              <TableBody>
                {configRows
                  .filter((r) => r.key.trim())
                  .map((row) => (
                    <TableRow key={row.key}>
                      <TableCell className="font-medium">{row.key}</TableCell>
                      <TableCell className="text-muted-foreground">{row.value}</TableCell>
                    </TableRow>
                  ))}
              </TableBody>
            </DataTable>
          )}
        </DashboardWidget>

        <DashboardWidget title="İş Takvimleri">
          <p className="mb-4 text-sm text-muted-foreground">
            Bu kiracıya ait iş günü ve tatil takvimlerini yönetin.
          </p>
          <Button asChild>
            <Link href="/admin/tenants/calendars">Takvimleri Yönet</Link>
          </Button>
        </DashboardWidget>
      </div>

      <ConfirmDialog
        open={deleteOpen}
        onOpenChange={setDeleteOpen}
        title="Kiracıyı Sil"
        description={`"${tenant.name}" kiracısı kalıcı olarak silinecek. Bu işlem geri alınamaz.`}
        confirmLabel="Sil"
        confirmVariant="destructive"
        onConfirm={async () => {
          try {
            await deleteTenant.mutateAsync(id);
            toast({ title: "Kiracı silindi", tone: "success" });
            router.push("/admin/tenants");
          } catch {
            toast({ title: "Silme başarısız", tone: "danger" });
          }
        }}
      />

      <ConfirmDialog
        open={suspendOpen}
        onOpenChange={setSuspendOpen}
        title="Kiracıyı Askıya Al"
        description={`"${tenant.name}" kiracısı askıya alınacak. Kullanıcılar erişemeyecek.`}
        confirmLabel="Askıya Al"
        onConfirm={async () => {
          try {
            await suspendTenant.mutateAsync();
            toast({ title: "Kiracı askıya alındı", tone: "success" });
            setSuspendOpen(false);
          } catch {
            toast({ title: "Askıya alma başarısız", tone: "danger" });
          }
        }}
      />
    </DetailLayout>
  );
}

function DetailItem({ label, value }: { label: string; value: string }) {
  return (
    <div>
      <p className="text-sm font-medium text-muted-foreground">{label}</p>
      <p className="mt-1 break-all font-mono text-sm">{value}</p>
    </div>
  );
}

export default function AdminTenantDetailPage() {
  const params = useParams<{ id: string }>();
  const id = params.id;
  const { data: tenant, isLoading, isError, error, refetch } = useAdminTenant(id);

  if (isLoading) return <PageSkeleton rows={6} />;

  if (isError || !tenant) {
    return (
      <ErrorState
        title="Kiracı bulunamadı"
        message={error instanceof Error ? error.message : "Kiracı yüklenemedi."}
        onRetry={() => void refetch()}
      />
    );
  }

  return <TenantDetailLoaded key={tenant.id} tenant={tenant} id={id} />;
}
