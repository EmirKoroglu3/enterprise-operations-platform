"use client";

import Link from "next/link";
import { Plus } from "lucide-react";
import { useState } from "react";

import { AdminPagination } from "@/components/admin/admin-pagination";
import { PermissionButton } from "@/components/auth/permission-button";
import { ListLayout } from "@/components/layout/list-layout";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { DataTable } from "@/components/ui/data-table";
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
import { useAdminTenants } from "@/hooks/use-admin";
import { tenantPlanLabels, tenantStatusLabels } from "@/lib/admin-labels";
import { PERMISSIONS } from "@/lib/auth/permissions";

export default function AdminTenantsPage() {
  const [page, setPage] = useState(1);
  const [search, setSearch] = useState("");
  const [query, setQuery] = useState("");

  const { data, isLoading, isError, error, refetch } = useAdminTenants(page, query || undefined);

  return (
    <ListLayout
      title="Kiracılar"
      description="Tenant yönetimi ve iş takvimleri"
      breadcrumbs={[
        { label: "Yönetim", href: "/admin" },
        { label: "Kiracılar" },
      ]}
      actions={
        <div className="flex gap-2">
          <Button variant="outline" asChild>
            <Link href="/admin/tenants/calendars">İş Takvimleri</Link>
          </Button>
          <PermissionButton permission={PERMISSIONS.admin.tenantsManage} asChild>
            <Link href="/admin/tenants/new">
              <Plus className="mr-2 h-4 w-4" />
              Yeni Kiracı
            </Link>
          </PermissionButton>
        </div>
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
            placeholder="Ad veya slug ara..."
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
        <EmptyState title="Kiracı bulunamadı" description="Yeni bir kiracı oluşturun." />
      ) : null}

      {!isLoading && !isError && data && data.items.length > 0 ? (
        <>
          <DataTable>
            <TableHeader>
              <TableRow>
                <TableHead>Ad</TableHead>
                <TableHead>Slug</TableHead>
                <TableHead>Plan</TableHead>
                <TableHead>Durum</TableHead>
              </TableRow>
            </TableHeader>
            <TableBody>
              {data.items.map((tenant) => (
                <TableRow key={tenant.id}>
                  <TableCell>
                    <Link href={`/admin/tenants/${tenant.id}`} className="font-medium hover:underline">
                      {tenant.name}
                    </Link>
                  </TableCell>
                  <TableCell className="text-muted-foreground">{tenant.slug}</TableCell>
                  <TableCell>{tenantPlanLabels[tenant.planType]}</TableCell>
                  <TableCell>
                    <Badge variant="secondary">{tenantStatusLabels[tenant.status]}</Badge>
                  </TableCell>
                </TableRow>
              ))}
            </TableBody>
          </DataTable>
          <AdminPagination data={data} onPageChange={setPage} />
        </>
      ) : null}
    </ListLayout>
  );
}
