"use client";

import { useParams } from "next/navigation";
import { useMemo, useState } from "react";

import { PermissionButton } from "@/components/auth/permission-button";
import { DetailLayout } from "@/components/layout/detail-layout";
import { InfoPanel } from "@/components/layout/info-panel";
import { Badge } from "@/components/ui/badge";
import { Checkbox } from "@/components/ui/checkbox";
import { DashboardWidget } from "@/components/ui/dashboard-widget";
import { EmptyState } from "@/components/ui/empty-state";
import { ErrorState } from "@/components/ui/error-state";
import { FieldMessage } from "@/components/ui/field-message";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { PageSkeleton } from "@/components/ui/page-skeleton";
import { SearchInput } from "@/components/ui/search-input";
import { Textarea } from "@/components/ui/textarea";
import { useToast } from "@/components/ui/toast";
import {
  useAdminPermissionCatalog,
  useAdminRole,
  useAssignAdminRolePermissions,
  useUpdateAdminRole,
} from "@/hooks/use-admin";
import { roleScopeLabels } from "@/lib/admin-labels";
import { ApiError } from "@/lib/api/client";
import { PERMISSIONS } from "@/lib/auth/permissions";
import { PermissionGate } from "@/lib/auth/permission-gate";
import type { PermissionListItem, RoleDetail } from "@/types/admin";

function RoleDetailLoaded({
  role,
  id,
  permissions,
  permissionsLoading,
}: {
  role: RoleDetail;
  id: string;
  permissions: PermissionListItem[];
  permissionsLoading: boolean;
}) {
  const { toast } = useToast();
  const updateRole = useUpdateAdminRole(id);
  const assignPermissions = useAssignAdminRolePermissions(id);

  const [description, setDescription] = useState(role.description ?? "");
  const [permSearch, setPermSearch] = useState("");
  const [selectedIds, setSelectedIds] = useState(
    () =>
      new Set(
        permissions.filter((p) => role.permissions.includes(p.code)).map((p) => p.id),
      ),
  );
  const [profileError, setProfileError] = useState<string | null>(null);
  const [permError, setPermError] = useState<string | null>(null);

  const filteredPermissions = useMemo(() => {
    const q = permSearch.toLowerCase();
    if (!q) return permissions;
    return permissions.filter(
      (p) =>
        p.code.toLowerCase().includes(q) ||
        p.module.toLowerCase().includes(q) ||
        p.description.toLowerCase().includes(q),
    );
  }, [permissions, permSearch]);

  const groupedPermissions = useMemo(() => {
    const groups = new Map<string, typeof filteredPermissions>();
    for (const p of filteredPermissions) {
      const key = p.module || "Diğer";
      const list = groups.get(key) ?? [];
      list.push(p);
      groups.set(key, list);
    }
    return [...groups.entries()].sort(([a], [b]) => a.localeCompare(b, "tr"));
  }, [filteredPermissions]);

  const readOnly = role.isSystem;

  async function handleDescriptionSave(e: React.FormEvent) {
    e.preventDefault();
    setProfileError(null);
    try {
      await updateRole.mutateAsync({ description: description || null });
      toast({ title: "Rol güncellendi", tone: "success" });
    } catch (err) {
      setProfileError(err instanceof ApiError ? err.message : "Güncelleme başarısız");
    }
  }

  async function handlePermissionsSave() {
    setPermError(null);
    try {
      await assignPermissions.mutateAsync({ permissionIds: [...selectedIds] });
      toast({ title: "İzinler kaydedildi", tone: "success" });
    } catch (err) {
      setPermError(err instanceof ApiError ? err.message : "Kaydetme başarısız");
    }
  }

  function togglePermission(permId: string, checked: boolean) {
    if (readOnly) return;
    const next = new Set(selectedIds);
    if (checked) next.add(permId);
    else next.delete(permId);
    setSelectedIds(next);
  }

  return (
    <DetailLayout
      title={role.name}
      description={role.description ?? "Rol detayları ve izin atamaları"}
      breadcrumbs={[
        { label: "Yönetim", href: "/admin" },
        { label: "Roller", href: "/admin/roles" },
        { label: role.name },
      ]}
      headerMeta={
        <>
          <Badge variant={role.isSystem ? "secondary" : "default"}>
            {role.isSystem ? "Sistem Rolü" : "Özel Rol"}
          </Badge>
          <Badge variant="outline">{roleScopeLabels[role.scope]}</Badge>
          <Badge variant="outline">{role.permissions.length} izin</Badge>
        </>
      }
    >
      {readOnly ? (
        <InfoPanel title="Salt okunur" tone="warning" className="mb-4">
          Sistem rolleri düzenlenemez. İzinleri görüntüleyebilirsiniz.
        </InfoPanel>
      ) : null}

      <div className="space-y-6">
        <DashboardWidget title="Rol Bilgileri">
          <form className="grid gap-4" onSubmit={(e) => void handleDescriptionSave(e)}>
            {profileError ? <FieldMessage tone="error">{profileError}</FieldMessage> : null}
            <div className="space-y-2">
              <Label htmlFor="roleName">Rol Adı</Label>
              <Input id="roleName" value={role.name} disabled />
            </div>
            <div className="space-y-2">
              <Label htmlFor="description">Açıklama</Label>
              <Textarea
                id="description"
                value={description}
                onChange={(e) => setDescription(e.target.value)}
                disabled={readOnly}
                rows={2}
              />
            </div>
            {!readOnly ? (
              <PermissionButton
                permission={PERMISSIONS.admin.rolesManage}
                type="submit"
                disabled={updateRole.isPending}
              >
                {updateRole.isPending ? "Kaydediliyor…" : "Kaydet"}
              </PermissionButton>
            ) : null}
          </form>
        </DashboardWidget>

        <DashboardWidget
          title="İzin Atamaları"
          actions={
            !readOnly ? (
              <PermissionButton
                permission={PERMISSIONS.admin.rolesManage}
                size="sm"
                disabled={assignPermissions.isPending}
                onClick={() => void handlePermissionsSave()}
              >
                İzinleri Kaydet
              </PermissionButton>
            ) : null
          }
        >
          {permError ? <FieldMessage tone="error">{permError}</FieldMessage> : null}
          <SearchInput
            placeholder="İzin ara..."
            value={permSearch}
            onChange={(e) => setPermSearch(e.target.value)}
            className="mb-4"
          />
          {permissionsLoading ? <PageSkeleton rows={4} /> : null}
          {!permissionsLoading && filteredPermissions.length === 0 ? (
            <EmptyState title="İzin bulunamadı" description="Arama kriterlerini değiştirin." />
          ) : null}
          {!permissionsLoading && groupedPermissions.length > 0 ? (
            <div className="space-y-6">
              {groupedPermissions.map(([module, perms]) => (
                <div key={module}>
                  <h3 className="mb-2 text-sm font-semibold text-muted-foreground">{module}</h3>
                  <div className="grid gap-2 sm:grid-cols-2">
                    {perms.map((perm) => (
                      <label
                        key={perm.id}
                        className="flex cursor-pointer items-start gap-3 rounded-lg border p-3 hover:bg-muted/40"
                      >
                        <Checkbox
                          checked={selectedIds.has(perm.id)}
                          onCheckedChange={(c) => togglePermission(perm.id, Boolean(c))}
                          disabled={readOnly}
                          className="mt-0.5"
                        />
                        <div className="min-w-0">
                          <p className="text-sm font-medium">{perm.code}</p>
                          <p className="text-xs text-muted-foreground">{perm.description}</p>
                        </div>
                      </label>
                    ))}
                  </div>
                </div>
              ))}
            </div>
          ) : null}
        </DashboardWidget>

        <PermissionGate permission={PERMISSIONS.admin.permissionsManage}>
          <DashboardWidget title="Atanmış İzin Kodları">
            {role.permissions.length === 0 ? (
              <p className="text-sm text-muted-foreground">Henüz izin atanmamış.</p>
            ) : (
              <div className="flex flex-wrap gap-2">
                {role.permissions.map((code) => (
                  <Badge key={code} variant="secondary">
                    {code}
                  </Badge>
                ))}
              </div>
            )}
          </DashboardWidget>
        </PermissionGate>
      </div>
    </DetailLayout>
  );
}

export default function AdminRoleDetailPage() {
  const params = useParams<{ id: string }>();
  const id = params.id;

  const { data: role, isLoading, isError, error, refetch } = useAdminRole(id);
  const { data: permissionsData, isLoading: permissionsLoading } = useAdminPermissionCatalog();

  if (isLoading) return <PageSkeleton rows={6} />;

  if (isError || !role) {
    return (
      <ErrorState
        title="Rol bulunamadı"
        message={error instanceof Error ? error.message : "Rol yüklenemedi."}
        onRetry={() => void refetch()}
      />
    );
  }

  return (
    <RoleDetailLoaded
      key={`${role.id}-${permissionsData?.length ?? 0}`}
      role={role}
      id={id}
      permissions={permissionsData ?? []}
      permissionsLoading={permissionsLoading}
    />
  );
}
