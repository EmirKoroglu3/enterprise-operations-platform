"use client";

import Link from "next/link";
import { Plus } from "lucide-react";
import { useMemo, useState } from "react";

import { AdminPagination } from "@/components/admin/admin-pagination";
import { PermissionButton } from "@/components/auth/permission-button";
import { ListLayout } from "@/components/layout/list-layout";
import { TableToolbar } from "@/components/layout/table-toolbar";
import { ActionMenu } from "@/components/ui/action-menu";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { Checkbox } from "@/components/ui/checkbox";
import { ConfirmDialog } from "@/components/ui/confirm-dialog";
import { DataTable } from "@/components/ui/data-table";
import { DropdownMenuItem } from "@/components/ui/dropdown-menu";
import { EmptyState } from "@/components/ui/empty-state";
import { ErrorState } from "@/components/ui/error-state";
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
import { useAdminUsers, useDeleteAdminUser } from "@/hooks/use-admin";
import { userStatusLabels } from "@/lib/admin-labels";
import { PERMISSIONS } from "@/lib/auth/permissions";
import { formatDateTime } from "@/lib/date";
import { UserStatus } from "@/types/admin";

type SortKey = "email" | "lastName" | "status";

export default function AdminUsersPage() {
  const [page, setPage] = useState(1);
  const [search, setSearch] = useState("");
  const [query, setQuery] = useState("");
  const [sortKey, setSortKey] = useState<SortKey>("email");
  const [sortAsc, setSortAsc] = useState(true);
  const [selected, setSelected] = useState<Set<string>>(new Set());
  const [deleteId, setDeleteId] = useState<string | null>(null);

  const { data, isLoading, isError, error, refetch } = useAdminUsers(page, query || undefined);
  const deleteUser = useDeleteAdminUser();
  const { toast } = useToast();

  const sortedItems = useMemo(() => {
    if (!data?.items) return [];
    const items = [...data.items];
    items.sort((a, b) => {
      const av = sortKey === "status" ? a.status : sortKey === "lastName" ? a.lastName : a.email;
      const bv = sortKey === "status" ? b.status : sortKey === "lastName" ? b.lastName : b.email;
      const cmp = String(av).localeCompare(String(bv), "tr");
      return sortAsc ? cmp : -cmp;
    });
    return items;
  }, [data, sortKey, sortAsc]);

  function toggleSort(key: SortKey) {
    if (sortKey === key) setSortAsc((v) => !v);
    else {
      setSortKey(key);
      setSortAsc(true);
    }
  }

  function toggleAll(checked: boolean) {
    if (!data?.items) return;
    setSelected(checked ? new Set(data.items.map((u) => u.id)) : new Set());
  }

  async function bulkDelete() {
    const ids = [...selected];
    for (const id of ids) {
      await deleteUser.mutateAsync(id);
    }
    toast({ title: `${ids.length} kullanıcı silindi`, tone: "success" });
    setSelected(new Set());
  }

  return (
    <ListLayout
      title="Kullanıcılar"
      description="Hesap yönetimi, oturumlar ve giriş geçmişi"
      breadcrumbs={[
        { label: "Yönetim", href: "/admin" },
        { label: "Kullanıcılar" },
      ]}
      actions={
        <PermissionButton permission={PERMISSIONS.admin.usersCreate} asChild>
          <Link href="/admin/users/new">
            <Plus className="mr-2 h-4 w-4" />
            Yeni Kullanıcı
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
            placeholder="E-posta veya ad ara..."
            value={search}
            onChange={(e) => setSearch(e.target.value)}
          />
          <Button type="submit" variant="secondary">
            Ara
          </Button>
        </form>
      }
    >
      {selected.size > 0 ? (
        <TableToolbar
          meta={`${selected.size} seçili`}
          right={
            <PermissionButton permission={PERMISSIONS.admin.usersDelete} asChild>
              <Button variant="destructive" size="sm" onClick={() => void bulkDelete()}>
                Seçilenleri Sil
              </Button>
            </PermissionButton>
          }
        />
      ) : null}

      {isLoading && <PageSkeleton rows={5} />}
      {isError ? (
        <ErrorState
          message={error instanceof Error ? error.message : "Yükleme hatası"}
          onRetry={() => void refetch()}
        />
      ) : null}

      {!isLoading && !isError && data?.items.length === 0 ? (
        <EmptyState title="Kullanıcı bulunamadı" description="Arama kriterlerini değiştirin veya yeni kullanıcı ekleyin." />
      ) : null}

      {!isLoading && !isError && data && data.items.length > 0 ? (
        <>
          <DataTable>
            <TableHeader>
              <TableRow>
                <TableHead className="w-10">
                  <Checkbox
                    checked={selected.size === data.items.length && data.items.length > 0}
                    onCheckedChange={(c) => toggleAll(Boolean(c))}
                    aria-label="Tümünü seç"
                  />
                </TableHead>
                <TableHead>
                  <button type="button" className="font-medium" onClick={() => toggleSort("email")}>
                    E-posta {sortKey === "email" ? (sortAsc ? "↑" : "↓") : ""}
                  </button>
                </TableHead>
                <TableHead>
                  <button type="button" className="font-medium" onClick={() => toggleSort("lastName")}>
                    Ad Soyad {sortKey === "lastName" ? (sortAsc ? "↑" : "↓") : ""}
                  </button>
                </TableHead>
                <TableHead>
                  <button type="button" className="font-medium" onClick={() => toggleSort("status")}>
                    Durum {sortKey === "status" ? (sortAsc ? "↑" : "↓") : ""}
                  </button>
                </TableHead>
                <TableHead>Son Giriş</TableHead>
                <TableHead className="w-12" />
              </TableRow>
            </TableHeader>
            <TableBody>
              {sortedItems.map((user) => (
                <TableRow key={user.id}>
                  <TableCell>
                    <Checkbox
                      checked={selected.has(user.id)}
                      onCheckedChange={(c) => {
                        const next = new Set(selected);
                        if (c) next.add(user.id);
                        else next.delete(user.id);
                        setSelected(next);
                      }}
                      aria-label={`${user.email} seç`}
                    />
                  </TableCell>
                  <TableCell>
                    <Link href={`/admin/users/${user.id}`} className="font-medium hover:underline">
                      {user.email}
                    </Link>
                  </TableCell>
                  <TableCell>
                    {user.firstName} {user.lastName}
                  </TableCell>
                  <TableCell>
                    <Badge variant={user.status === UserStatus.Active ? "default" : "secondary"}>
                      {userStatusLabels[user.status]}
                    </Badge>
                  </TableCell>
                  <TableCell className="text-muted-foreground">
                    {user.lastLoginAt ? formatDateTime(user.lastLoginAt) : "—"}
                  </TableCell>
                  <TableCell>
                    <ActionMenu>
                      <DropdownMenuItem asChild>
                        <Link href={`/admin/users/${user.id}`}>Detay</Link>
                      </DropdownMenuItem>
                      <PermissionButton permission={PERMISSIONS.admin.usersDelete} asChild>
                        <DropdownMenuItem onClick={() => setDeleteId(user.id)}>Sil</DropdownMenuItem>
                      </PermissionButton>
                    </ActionMenu>
                  </TableCell>
                </TableRow>
              ))}
            </TableBody>
          </DataTable>
          <AdminPagination data={data} onPageChange={setPage} />
        </>
      ) : null}

      <ConfirmDialog
        open={Boolean(deleteId)}
        onOpenChange={(o) => !o && setDeleteId(null)}
        title="Kullanıcıyı sil"
        description="Bu işlem geri alınamaz."
        confirmVariant="destructive"
        confirmLabel="Sil"
        onConfirm={async () => {
          if (!deleteId) return;
          await deleteUser.mutateAsync(deleteId);
          toast({ title: "Kullanıcı silindi", tone: "success" });
          setDeleteId(null);
        }}
      />
    </ListLayout>
  );
}
