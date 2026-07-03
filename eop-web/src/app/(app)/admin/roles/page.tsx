"use client";

import Link from "next/link";
import { Copy, Plus } from "lucide-react";
import { useRouter } from "next/navigation";
import { useState } from "react";

import { AdminPagination } from "@/components/admin/admin-pagination";
import { PermissionButton } from "@/components/auth/permission-button";
import { ListLayout } from "@/components/layout/list-layout";
import { ActionMenu } from "@/components/ui/action-menu";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { ConfirmDialog } from "@/components/ui/confirm-dialog";
import { DataTable } from "@/components/ui/data-table";
import { DropdownMenuItem } from "@/components/ui/dropdown-menu";
import { EmptyState } from "@/components/ui/empty-state";
import { ErrorState } from "@/components/ui/error-state";
import { FieldMessage } from "@/components/ui/field-message";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { Modal } from "@/components/ui/modal";
import { PageSkeleton } from "@/components/ui/page-skeleton";
import { SearchInput } from "@/components/ui/search-input";
import {
  TableBody,
  TableCell,
  TableHead,
  TableHeader,
  TableRow,
} from "@/components/ui/table";
import { useToast } from "@/components/ui/toast";
import { useAdminRoles, useCloneAdminRole, useDeleteAdminRole } from "@/hooks/use-admin";
import { roleScopeLabels } from "@/lib/admin-labels";
import { ApiError } from "@/lib/api/client";
import { PERMISSIONS } from "@/lib/auth/permissions";

export default function AdminRolesPage() {
  const router = useRouter();
  const { toast } = useToast();

  const [page, setPage] = useState(1);
  const [search, setSearch] = useState("");
  const [query, setQuery] = useState("");
  const [deleteId, setDeleteId] = useState<string | null>(null);
  const [cloneRoleId, setCloneRoleId] = useState<string | null>(null);
  const [cloneName, setCloneName] = useState("");
  const [cloneError, setCloneError] = useState<string | null>(null);

  const { data, isLoading, isError, error, refetch } = useAdminRoles(page, query || undefined);
  const deleteRole = useDeleteAdminRole();
  const cloneRole = useCloneAdminRole(cloneRoleId ?? "");

  return (
    <ListLayout
      title="Roller"
      description="Rol tanımları, izin atamaları ve klonlama"
      breadcrumbs={[
        { label: "Yönetim", href: "/admin" },
        { label: "Roller" },
      ]}
      actions={
        <PermissionButton permission={PERMISSIONS.admin.rolesManage} asChild>
          <Link href="/admin/roles/new">
            <Plus className="mr-2 h-4 w-4" />
            Yeni Rol
          </Link>
        </PermissionButton>
      }
      filters={
        <form
          className="flex flex-col gap-2 sm:flex-row sm:items-center"
          onSubmit={(e) => {
            e.preventDefault();
            setPage(1);
            setQuery(search);
          }}
        >
          <SearchInput
            className="flex-1"
            placeholder="Rol adı ara..."
            value={search}
            onChange={(e) => setSearch(e.target.value)}
          />
          <Button type="submit" variant="secondary">
            Ara
          </Button>
        </form>
      }
    >
      {isLoading && <PageSkeleton rows={5} />}
      {isError ? (
        <ErrorState
          message={error instanceof Error ? error.message : "Yükleme hatası"}
          onRetry={() => void refetch()}
        />
      ) : null}

      {!isLoading && !isError && data?.items.length === 0 ? (
        <EmptyState title="Rol bulunamadı" description="Arama kriterlerini değiştirin veya yeni rol ekleyin." />
      ) : null}

      {!isLoading && !isError && data && data.items.length > 0 ? (
        <>
          <DataTable>
            <TableHeader>
              <TableRow>
                <TableHead>Rol Adı</TableHead>
                <TableHead>Kapsam</TableHead>
                <TableHead>İzin Sayısı</TableHead>
                <TableHead>Tür</TableHead>
                <TableHead className="w-12" />
              </TableRow>
            </TableHeader>
            <TableBody>
              {data.items.map((role) => (
                <TableRow key={role.id}>
                  <TableCell>
                    <Link href={`/admin/roles/${role.id}`} className="font-medium hover:underline">
                      {role.name}
                    </Link>
                    {role.description ? (
                      <p className="text-xs text-muted-foreground">{role.description}</p>
                    ) : null}
                  </TableCell>
                  <TableCell>{roleScopeLabels[role.scope]}</TableCell>
                  <TableCell>{role.permissionCount}</TableCell>
                  <TableCell>
                    <Badge variant={role.isSystem ? "secondary" : "default"}>
                      {role.isSystem ? "Sistem" : "Özel"}
                    </Badge>
                  </TableCell>
                  <TableCell>
                    <ActionMenu>
                      <DropdownMenuItem asChild>
                        <Link href={`/admin/roles/${role.id}`}>Detay</Link>
                      </DropdownMenuItem>
                      <PermissionButton permission={PERMISSIONS.admin.rolesManage} asChild>
                        <DropdownMenuItem
                          onClick={() => {
                            setCloneRoleId(role.id);
                            setCloneName(`${role.name} (Kopya)`);
                            setCloneError(null);
                          }}
                        >
                          <Copy className="mr-2 h-4 w-4" />
                          Klonla
                        </DropdownMenuItem>
                      </PermissionButton>
                      {!role.isSystem ? (
                        <PermissionButton permission={PERMISSIONS.admin.rolesManage} asChild>
                          <DropdownMenuItem onClick={() => setDeleteId(role.id)}>Sil</DropdownMenuItem>
                        </PermissionButton>
                      ) : null}
                    </ActionMenu>
                  </TableCell>
                </TableRow>
              ))}
            </TableBody>
          </DataTable>
          <AdminPagination data={data} onPageChange={setPage} />
        </>
      ) : null}

      <Modal
        open={Boolean(cloneRoleId)}
        onOpenChange={(o) => {
          if (!o) {
            setCloneRoleId(null);
            setCloneName("");
            setCloneError(null);
          }
        }}
        title="Rol Klonla"
        description="Mevcut rolün izinleriyle yeni bir rol oluşturun."
        footer={
          <Button
            disabled={cloneRole.isPending || !cloneName.trim()}
            onClick={async () => {
              if (!cloneRoleId) return;
              setCloneError(null);
              try {
                const newId = await cloneRole.mutateAsync({ newName: cloneName.trim() });
                toast({ title: "Rol klonlandı", tone: "success" });
                setCloneRoleId(null);
                router.push(`/admin/roles/${newId}`);
              } catch (err) {
                setCloneError(err instanceof ApiError ? err.message : "Klonlama başarısız");
              }
            }}
          >
            Klonla
          </Button>
        }
      >
        {cloneError ? <FieldMessage tone="error">{cloneError}</FieldMessage> : null}
        <div className="space-y-2">
          <Label htmlFor="cloneName">Yeni Rol Adı</Label>
          <Input id="cloneName" value={cloneName} onChange={(e) => setCloneName(e.target.value)} />
        </div>
      </Modal>

      <ConfirmDialog
        open={Boolean(deleteId)}
        onOpenChange={(o) => !o && setDeleteId(null)}
        title="Rolü sil"
        description="Bu rol kalıcı olarak silinecek."
        confirmVariant="destructive"
        confirmLabel="Sil"
        onConfirm={async () => {
          if (!deleteId) return;
          await deleteRole.mutateAsync(deleteId);
          toast({ title: "Rol silindi", tone: "success" });
          setDeleteId(null);
        }}
      />
    </ListLayout>
  );
}
