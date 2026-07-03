"use client";

import { Download } from "lucide-react";
import { useMemo, useState } from "react";

import { AdminPagination } from "@/components/admin/admin-pagination";
import { PermissionButton } from "@/components/auth/permission-button";
import { FilterBar } from "@/components/layout/filter-bar";
import { ListLayout } from "@/components/layout/list-layout";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import {
  Drawer,
  DrawerBody,
  DrawerContent,
  DrawerDescription,
  DrawerHeader,
  DrawerTitle,
} from "@/components/ui/drawer";
import { EmptyState } from "@/components/ui/empty-state";
import { ErrorState } from "@/components/ui/error-state";
import { Input } from "@/components/ui/input";
import { PageSkeleton } from "@/components/ui/page-skeleton";
import { SearchInput } from "@/components/ui/search-input";
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/components/ui/select";
import { Timeline } from "@/components/ui/timeline";
import { useToast } from "@/components/ui/toast";
import { AuditAction, useAdminAuditLog, useAdminAuditLogs } from "@/hooks/use-admin";
import { auditActionLabels } from "@/lib/admin-labels";
import { exportAdminAuditLogs } from "@/lib/api/admin";
import { PERMISSIONS } from "@/lib/auth/permissions";
import { formatDateTime } from "@/lib/date";
export default function AdminAuditPage() {
  const { toast } = useToast();

  const [page, setPage] = useState(1);
  const [search, setSearch] = useState("");
  const [userId, setUserId] = useState("");
  const [entityType, setEntityType] = useState("");
  const [action, setAction] = useState<string>("");
  const [from, setFrom] = useState("");
  const [to, setTo] = useState("");
  const [applied, setApplied] = useState({
    search: "",
    userId: "",
    entityType: "",
    action: undefined as AuditAction | undefined,
    from: "",
    to: "",
  });

  const filters = useMemo(
    () => ({
      pageNumber: page,
      pageSize: 20,
      search: applied.search || undefined,
      userId: applied.userId || undefined,
      entityType: applied.entityType || undefined,
      action: applied.action,
      from: applied.from || undefined,
      to: applied.to || undefined,
    }),
    [page, applied],
  );

  const { data, isLoading, isError, error, refetch } = useAdminAuditLogs(filters);

  const [detailLogId, setDetailLogId] = useState<string | null>(null);
  const [exporting, setExporting] = useState(false);

  function applyFilters(e: React.FormEvent) {
    e.preventDefault();
    setPage(1);
    setApplied({
      search,
      userId,
      entityType,
      action: action !== "" ? (Number(action) as AuditAction) : undefined,
      from,
      to,
    });
  }

  async function handleExport() {
    setExporting(true);
    try {
      const blob = await exportAdminAuditLogs({
        search: applied.search || undefined,
        userId: applied.userId || undefined,
        entityType: applied.entityType || undefined,
        action: applied.action,
        from: applied.from || undefined,
        to: applied.to || undefined,
      });
      const url = URL.createObjectURL(blob);
      const a = document.createElement("a");
      a.href = url;
      a.download = `audit-export-${new Date().toISOString().slice(0, 10)}.csv`;
      a.click();
      URL.revokeObjectURL(url);
      toast({ title: "CSV indirildi", tone: "success" });
    } catch {
      toast({ title: "Dışa aktarma başarısız", tone: "danger" });
    } finally {
      setExporting(false);
    }
  }

  const timelineItems = useMemo(() => {
    if (!data?.items) return [];
    return data.items.map((log) => ({
      id: log.id,
      title: auditActionLabels[log.action] ?? String(log.action),
      description: `${log.entityType}${log.entityId ? ` · ${log.entityId}` : ""}`,
      time: formatDateTime(log.timestamp),
      tone: log.action === AuditAction.LoginFailed ? ("danger" as const) : ("neutral" as const),
      right: (
        <Button variant="ghost" size="sm" onClick={() => setDetailLogId(log.id)}>
          Detay
        </Button>
      ),
    }));
  }, [data]);

  return (
    <ListLayout
      title="Denetim Kayıtları"
      description="Platform aktivite günlüğü ve güvenlik olayları"
      breadcrumbs={[
        { label: "Yönetim", href: "/admin" },
        { label: "Denetim" },
      ]}
      actions={
        <PermissionButton
          permission={PERMISSIONS.admin.auditExport}
          variant="outline"
          disabled={exporting}
          onClick={() => void handleExport()}
        >
          <Download className="mr-2 h-4 w-4" />
          CSV İndir
        </PermissionButton>
      }
      filters={
        <form onSubmit={applyFilters}>
          <FilterBar>
            <SearchInput
              className="flex-1"
              placeholder="Ara..."
              value={search}
              onChange={(e) => setSearch(e.target.value)}
            />
            <Input
              className="w-full sm:w-40"
              placeholder="Kullanıcı ID"
              value={userId}
              onChange={(e) => setUserId(e.target.value)}
            />
            <Input
              className="w-full sm:w-36"
              placeholder="Varlık türü"
              value={entityType}
              onChange={(e) => setEntityType(e.target.value)}
            />
            <Select value={action || "__all__"} onValueChange={(v) => setAction(v === "__all__" ? "" : v)}>
              <SelectTrigger className="w-full sm:w-44">
                <SelectValue placeholder="İşlem" />
              </SelectTrigger>
              <SelectContent>
                <SelectItem value="__all__">Tüm işlemler</SelectItem>
                {Object.entries(auditActionLabels).map(([value, label]) => (
                  <SelectItem key={value} value={value}>
                    {label}
                  </SelectItem>
                ))}
              </SelectContent>
            </Select>
            <div className="flex gap-2">
              <Input type="date" value={from} onChange={(e) => setFrom(e.target.value)} aria-label="Başlangıç" />
              <Input type="date" value={to} onChange={(e) => setTo(e.target.value)} aria-label="Bitiş" />
            </div>
            <Button type="submit" variant="secondary">
              Filtrele
            </Button>
          </FilterBar>
        </form>
      }
    >
      {isLoading && <PageSkeleton rows={6} />}
      {isError ? (
        <ErrorState
          message={error instanceof Error ? error.message : "Yükleme hatası"}
          onRetry={() => void refetch()}
        />
      ) : null}

      {!isLoading && !isError && data?.items.length === 0 ? (
        <EmptyState title="Kayıt bulunamadı" description="Filtreleri değiştirmeyi deneyin." />
      ) : null}

      {!isLoading && !isError && data && data.items.length > 0 ? (
        <>
          <Timeline items={timelineItems} />
          <AdminPagination data={data} onPageChange={setPage} />
        </>
      ) : null}

      <Drawer open={Boolean(detailLogId)} onOpenChange={(o) => !o && setDetailLogId(null)}>
        <DrawerContent widthClassName="w-[560px] max-w-[92vw]">
          {detailLogId ? <AuditDetailDrawer logId={detailLogId} /> : null}
        </DrawerContent>
      </Drawer>
    </ListLayout>
  );
}

function AuditDetailDrawer({ logId }: { logId: string }) {
  const { data: log, isLoading, isError } = useAdminAuditLog(logId);

  return (
    <>
      <DrawerHeader>
        <DrawerTitle>Denetim Detayı</DrawerTitle>
        <DrawerDescription>Kayıt kimliği: {logId}</DrawerDescription>
      </DrawerHeader>
      <DrawerBody>
        {isLoading ? (
          <PageSkeleton rows={6} />
        ) : isError || !log ? (
          <ErrorState message="Denetim kaydı yüklenemedi" />
        ) : (
          <dl className="grid gap-4 text-sm">
            <DetailRow label="İşlem">
              <Badge variant="secondary">{auditActionLabels[log.action]}</Badge>
            </DetailRow>
            <DetailRow label="Zaman">{formatDateTime(log.timestamp)}</DetailRow>
            <DetailRow label="Kullanıcı ID">{log.userId ?? "—"}</DetailRow>
            <DetailRow label="Varlık Türü">{log.entityType}</DetailRow>
            <DetailRow label="Varlık ID">{log.entityId ?? "—"}</DetailRow>
            {log.ipAddress ? <DetailRow label="IP Adresi">{log.ipAddress}</DetailRow> : null}
            {log.userAgent ? <DetailRow label="User Agent">{log.userAgent}</DetailRow> : null}
            {log.correlationId ? <DetailRow label="Korelasyon ID">{log.correlationId}</DetailRow> : null}
            <DetailRow label="Eski Değerler">
              <JsonBlock value={log.oldValues} />
            </DetailRow>
            <DetailRow label="Yeni Değerler">
              <JsonBlock value={log.newValues} />
            </DetailRow>
          </dl>
        )}
      </DrawerBody>
    </>
  );
}

function JsonBlock({ value }: { value?: string | null }) {
  if (!value) {
    return <span className="text-muted-foreground">—</span>;
  }

  let formatted = value;
  try {
    formatted = JSON.stringify(JSON.parse(value), null, 2);
  } catch {
    // keep raw string
  }

  return (
    <pre className="mt-1 max-h-48 overflow-auto rounded-lg border bg-muted/30 p-3 font-mono text-xs">
      {formatted}
    </pre>
  );
}

function DetailRow({ label, children }: { label: string; children: React.ReactNode }) {
  return (
    <div>
      <dt className="font-medium text-muted-foreground">{label}</dt>
      <dd className="mt-1">{children}</dd>
    </div>
  );
}
