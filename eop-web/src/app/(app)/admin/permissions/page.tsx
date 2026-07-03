"use client";

import { Plus } from "lucide-react";
import { useMemo, useState } from "react";

import { AdminPagination } from "@/components/admin/admin-pagination";
import { PermissionButton } from "@/components/auth/permission-button";
import { ListLayout } from "@/components/layout/list-layout";
import { Button } from "@/components/ui/button";
import { Checkbox } from "@/components/ui/checkbox";
import { DashboardWidget } from "@/components/ui/dashboard-widget";
import { DataTable } from "@/components/ui/data-table";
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
import { Tabs, TabsContent, TabsList, TabsTrigger } from "@/components/ui/tabs";
import { Textarea } from "@/components/ui/textarea";
import { useToast } from "@/components/ui/toast";
import {
  useAdminPermissionGroups,
  useAdminPermissionMatrix,
  useAdminPermissions,
  useCreateAdminPermission,
  useCreateAdminPermissionGroup,
} from "@/hooks/use-admin";
import { ApiError } from "@/lib/api/client";
import { PERMISSIONS } from "@/lib/auth/permissions";
import { PermissionGate } from "@/lib/auth/permission-gate";

export default function AdminPermissionsPage() {
  const { toast } = useToast();

  const [tab, setTab] = useState("list");
  const [page, setPage] = useState(1);
  const [groupPage, setGroupPage] = useState(1);
  const [search, setSearch] = useState("");
  const [query, setQuery] = useState("");

  const { data, isLoading, isError, error, refetch } = useAdminPermissions(page, query || undefined);
  const {
    data: groups,
    isLoading: groupsLoading,
    isError: groupsError,
    refetch: refetchGroups,
  } = useAdminPermissionGroups(groupPage, query || undefined);
  const {
    data: matrix,
    isLoading: matrixLoading,
    isError: matrixError,
    refetch: refetchMatrix,
  } = useAdminPermissionMatrix();

  const createPermission = useCreateAdminPermission();
  const createGroup = useCreateAdminPermissionGroup();

  const [createPermOpen, setCreatePermOpen] = useState(false);
  const [createGroupOpen, setCreateGroupOpen] = useState(false);
  const [formError, setFormError] = useState<string | null>(null);

  const [permCode, setPermCode] = useState("");
  const [permModule, setPermModule] = useState("");
  const [permResource, setPermResource] = useState("");
  const [permAction, setPermAction] = useState("");
  const [permDescription, setPermDescription] = useState("");

  const [groupName, setGroupName] = useState("");
  const [groupCode, setGroupCode] = useState("");
  const [groupDescription, setGroupDescription] = useState("");
  const [groupPermIds, setGroupPermIds] = useState<Set<string>>(new Set());

  const matrixColumns = useMemo(() => {
    if (!matrix) return [];
    return matrix.permissionCodes.slice(0, 12);
  }, [matrix]);

  return (
    <ListLayout
      title="İzinler"
      description="İzin kataloğu, gruplar ve rol matrisi"
      breadcrumbs={[
        { label: "Yönetim", href: "/admin" },
        { label: "İzinler" },
      ]}
      actions={
        <PermissionGate permission={PERMISSIONS.admin.permissionsManage}>
          <div className="flex gap-2">
            <PermissionButton
              permission={PERMISSIONS.admin.permissionsManage}
              variant="outline"
              onClick={() => {
                setCreateGroupOpen(true);
                setFormError(null);
              }}
            >
              <Plus className="mr-2 h-4 w-4" />
              Grup Oluştur
            </PermissionButton>
            <PermissionButton
              permission={PERMISSIONS.admin.permissionsManage}
              onClick={() => {
                setCreatePermOpen(true);
                setFormError(null);
              }}
            >
              <Plus className="mr-2 h-4 w-4" />
              İzin Oluştur
            </PermissionButton>
          </div>
        </PermissionGate>
      }
      filters={
        tab !== "matrix" ? (
          <form
            className="flex flex-col gap-2 sm:flex-row sm:items-center"
            onSubmit={(e) => {
              e.preventDefault();
              setPage(1);
              setGroupPage(1);
              setQuery(search);
            }}
          >
            <SearchInput
              className="flex-1"
              placeholder="Kod veya modül ara..."
              value={search}
              onChange={(e) => setSearch(e.target.value)}
            />
            <Button type="submit" variant="secondary">
              Ara
            </Button>
          </form>
        ) : undefined
      }
    >
      <Tabs value={tab} onValueChange={setTab}>
        <TabsList>
          <TabsTrigger value="list">İzin Listesi</TabsTrigger>
          <TabsTrigger value="groups">Gruplar</TabsTrigger>
          <TabsTrigger value="matrix">Matris Görünümü</TabsTrigger>
        </TabsList>

        <TabsContent value="list" className="mt-4">
          {isLoading && <PageSkeleton rows={5} />}
          {isError ? (
            <ErrorState
              message={error instanceof Error ? error.message : "Yükleme hatası"}
              onRetry={() => void refetch()}
            />
          ) : null}
          {!isLoading && !isError && data?.items.length === 0 ? (
            <EmptyState title="İzin bulunamadı" />
          ) : null}
          {!isLoading && !isError && data && data.items.length > 0 ? (
            <>
              <DataTable>
                <TableHeader>
                  <TableRow>
                    <TableHead>Kod</TableHead>
                    <TableHead>Modül</TableHead>
                    <TableHead>Kaynak</TableHead>
                    <TableHead>İşlem</TableHead>
                    <TableHead>Kategori</TableHead>
                    <TableHead>Açıklama</TableHead>
                  </TableRow>
                </TableHeader>
                <TableBody>
                  {data.items.map((perm) => (
                    <TableRow key={perm.id}>
                      <TableCell className="font-medium">{perm.code}</TableCell>
                      <TableCell>{perm.module}</TableCell>
                      <TableCell>{perm.resource}</TableCell>
                      <TableCell>{perm.action}</TableCell>
                      <TableCell>{perm.category}</TableCell>
                      <TableCell className="max-w-xs truncate text-muted-foreground">
                        {perm.description}
                      </TableCell>
                    </TableRow>
                  ))}
                </TableBody>
              </DataTable>
              <AdminPagination data={data} onPageChange={setPage} />
            </>
          ) : null}
        </TabsContent>

        <TabsContent value="groups" className="mt-4">
          {groupsLoading && <PageSkeleton rows={4} />}
          {groupsError ? (
            <ErrorState message="Gruplar yüklenemedi" onRetry={() => void refetchGroups()} />
          ) : null}
          {!groupsLoading && groups?.items.length === 0 ? (
            <EmptyState title="Grup bulunamadı" description="Yeni bir izin grubu oluşturun." />
          ) : null}
          {!groupsLoading && groups && groups.items.length > 0 ? (
            <>
              <DataTable>
                <TableHeader>
                  <TableRow>
                    <TableHead>Ad</TableHead>
                    <TableHead>Kod</TableHead>
                    <TableHead>İzin Sayısı</TableHead>
                  </TableRow>
                </TableHeader>
                <TableBody>
                  {groups.items.map((group) => (
                    <TableRow key={group.id}>
                      <TableCell className="font-medium">{group.name}</TableCell>
                      <TableCell>{group.code}</TableCell>
                      <TableCell>{group.permissionCount}</TableCell>
                    </TableRow>
                  ))}
                </TableBody>
              </DataTable>
              <AdminPagination data={groups} onPageChange={setGroupPage} />
            </>
          ) : null}
        </TabsContent>

        <TabsContent value="matrix" className="mt-4">
          {matrixLoading && <PageSkeleton rows={6} />}
          {matrixError ? (
            <ErrorState message="Matris yüklenemedi" onRetry={() => void refetchMatrix()} />
          ) : null}
          {!matrixLoading && matrix && matrix.rows.length === 0 ? (
            <EmptyState title="Matris boş" description="Henüz rol veya izin tanımı yok." />
          ) : null}
          {!matrixLoading && matrix && matrix.rows.length > 0 ? (
            <DashboardWidget title="Rol × İzin Matrisi">
              <p className="mb-4 text-sm text-muted-foreground">
                İlk {matrixColumns.length} izin gösteriliyor. Toplam {matrix.permissionCodes.length} izin.
              </p>
              <div className="overflow-x-auto">
                <table className="w-full min-w-[640px] border-collapse text-sm">
                  <thead>
                    <tr className="border-b">
                      <th className="sticky left-0 bg-card p-2 text-left font-medium">Rol</th>
                      {matrixColumns.map((code) => (
                        <th key={code} className="p-2 text-center font-normal text-muted-foreground">
                          <span className="block max-w-[80px] truncate text-xs" title={code}>
                            {code.split(".").pop()}
                          </span>
                        </th>
                      ))}
                    </tr>
                  </thead>
                  <tbody>
                    {matrix.rows.map((row) => (
                      <tr key={row.roleId} className="border-b">
                        <td className="sticky left-0 bg-card p-2 font-medium">{row.roleName}</td>
                        {matrixColumns.map((code) => (
                          <td key={code} className="p-2 text-center">
                            {row.permissions[code] ? (
                              <span className="inline-block h-2 w-2 rounded-full bg-primary" />
                            ) : (
                              <span className="inline-block h-2 w-2 rounded-full bg-muted" />
                            )}
                          </td>
                        ))}
                      </tr>
                    ))}
                  </tbody>
                </table>
              </div>
            </DashboardWidget>
          ) : null}
        </TabsContent>
      </Tabs>

      <Modal
        open={createPermOpen}
        onOpenChange={setCreatePermOpen}
        title="Yeni İzin"
        description="Kataloğa yeni bir izin kodu ekleyin."
        size="lg"
        footer={
          <Button
            disabled={createPermission.isPending}
            onClick={async () => {
              setFormError(null);
              try {
                await createPermission.mutateAsync({
                  code: permCode,
                  module: permModule,
                  resource: permResource,
                  action: permAction,
                  description: permDescription,
                });
                toast({ title: "İzin oluşturuldu", tone: "success" });
                setCreatePermOpen(false);
                setPermCode("");
                setPermModule("");
                setPermResource("");
                setPermAction("");
                setPermDescription("");
              } catch (err) {
                setFormError(err instanceof ApiError ? err.message : "Oluşturma başarısız");
              }
            }}
          >
            Oluştur
          </Button>
        }
      >
        {formError ? <FieldMessage tone="error">{formError}</FieldMessage> : null}
        <div className="grid gap-4 sm:grid-cols-2">
          <div className="space-y-2 sm:col-span-2">
            <Label htmlFor="permCode">Kod</Label>
            <Input id="permCode" value={permCode} onChange={(e) => setPermCode(e.target.value)} />
          </div>
          <div className="space-y-2">
            <Label htmlFor="permModule">Modül</Label>
            <Input id="permModule" value={permModule} onChange={(e) => setPermModule(e.target.value)} />
          </div>
          <div className="space-y-2">
            <Label htmlFor="permResource">Kaynak</Label>
            <Input id="permResource" value={permResource} onChange={(e) => setPermResource(e.target.value)} />
          </div>
          <div className="space-y-2">
            <Label htmlFor="permAction">İşlem</Label>
            <Input id="permAction" value={permAction} onChange={(e) => setPermAction(e.target.value)} />
          </div>
          <div className="space-y-2 sm:col-span-2">
            <Label htmlFor="permDescription">Açıklama</Label>
            <Textarea
              id="permDescription"
              value={permDescription}
              onChange={(e) => setPermDescription(e.target.value)}
              rows={2}
            />
          </div>
        </div>
      </Modal>

      <Modal
        open={createGroupOpen}
        onOpenChange={setCreateGroupOpen}
        title="Yeni İzin Grubu"
        description="Birden fazla izni tek grupta toplayın."
        size="lg"
        footer={
          <Button
            disabled={createGroup.isPending || groupPermIds.size === 0}
            onClick={async () => {
              setFormError(null);
              try {
                await createGroup.mutateAsync({
                  name: groupName,
                  code: groupCode,
                  description: groupDescription || null,
                  permissionIds: [...groupPermIds],
                });
                toast({ title: "Grup oluşturuldu", tone: "success" });
                setCreateGroupOpen(false);
                setGroupName("");
                setGroupCode("");
                setGroupDescription("");
                setGroupPermIds(new Set());
              } catch (err) {
                setFormError(err instanceof ApiError ? err.message : "Oluşturma başarısız");
              }
            }}
          >
            Oluştur
          </Button>
        }
      >
        {formError ? <FieldMessage tone="error">{formError}</FieldMessage> : null}
        <div className="grid gap-4">
          <div className="grid gap-4 sm:grid-cols-2">
            <div className="space-y-2">
              <Label htmlFor="groupName">Grup Adı</Label>
              <Input id="groupName" value={groupName} onChange={(e) => setGroupName(e.target.value)} />
            </div>
            <div className="space-y-2">
              <Label htmlFor="groupCode">Kod</Label>
              <Input id="groupCode" value={groupCode} onChange={(e) => setGroupCode(e.target.value)} />
            </div>
          </div>
          <div className="space-y-2">
            <Label htmlFor="groupDescription">Açıklama</Label>
            <Textarea
              id="groupDescription"
              value={groupDescription}
              onChange={(e) => setGroupDescription(e.target.value)}
              rows={2}
            />
          </div>
          <div>
            <Label className="mb-2 block">İzinler ({groupPermIds.size} seçili)</Label>
            {data?.items.length ? (
              <div className="max-h-48 space-y-2 overflow-y-auto rounded-lg border p-3">
                {data.items.map((perm) => (
                  <label key={perm.id} className="flex items-center gap-2 text-sm">
                    <Checkbox
                      checked={groupPermIds.has(perm.id)}
                      onCheckedChange={(c) => {
                        const next = new Set(groupPermIds);
                        if (c) next.add(perm.id);
                        else next.delete(perm.id);
                        setGroupPermIds(next);
                      }}
                    />
                    {perm.code}
                  </label>
                ))}
              </div>
            ) : (
              <p className="text-sm text-muted-foreground">İzin listesi yükleniyor…</p>
            )}
          </div>
        </div>
      </Modal>
    </ListLayout>
  );
}
