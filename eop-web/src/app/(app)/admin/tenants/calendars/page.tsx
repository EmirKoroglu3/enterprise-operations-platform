"use client";

import Link from "next/link";
import { Pencil, Plus, Trash2 } from "lucide-react";
import { useState } from "react";

import { AdminPagination } from "@/components/admin/admin-pagination";
import { PermissionButton } from "@/components/auth/permission-button";
import { ListLayout } from "@/components/layout/list-layout";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { Checkbox } from "@/components/ui/checkbox";
import { ConfirmDialog } from "@/components/ui/confirm-dialog";
import { DataTable } from "@/components/ui/data-table";
import {
  Drawer,
  DrawerBody,
  DrawerContent,
  DrawerDescription,
  DrawerFooter,
  DrawerHeader,
  DrawerTitle,
} from "@/components/ui/drawer";
import { EmptyState } from "@/components/ui/empty-state";
import { ErrorState } from "@/components/ui/error-state";
import { FieldMessage } from "@/components/ui/field-message";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { Modal } from "@/components/ui/modal";
import { PageSkeleton } from "@/components/ui/page-skeleton";
import {
  TableBody,
  TableCell,
  TableHead,
  TableHeader,
  TableRow,
} from "@/components/ui/table";
import { useToast } from "@/components/ui/toast";
import {
  useAdminBusinessCalendar,
  useAdminBusinessCalendars,
  useCreateAdminBusinessCalendar,
  useDeleteAdminBusinessCalendar,
  useUpdateAdminBusinessCalendar,
} from "@/hooks/use-admin";
import { ApiError } from "@/lib/api/client";
import { PERMISSIONS } from "@/lib/auth/permissions";
import type { BusinessCalendarListItem } from "@/types/admin";

export default function AdminBusinessCalendarsPage() {
  const { toast } = useToast();
  const [page, setPage] = useState(1);
  const [createOpen, setCreateOpen] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const [name, setName] = useState("");
  const [timeZone, setTimeZone] = useState("Europe/Istanbul");
  const [isDefault, setIsDefault] = useState(false);

  const [editCalendar, setEditCalendar] = useState<BusinessCalendarListItem | null>(null);
  const [deleteId, setDeleteId] = useState<string | null>(null);

  const { data, isLoading, isError, error: loadError, refetch } = useAdminBusinessCalendars(page);
  const createCalendar = useCreateAdminBusinessCalendar();
  const deleteCalendar = useDeleteAdminBusinessCalendar();

  return (
    <ListLayout
      title="İş Takvimleri"
      description="İş günü, tatil ve çalışma saati takvimleri"
      breadcrumbs={[
        { label: "Yönetim", href: "/admin" },
        { label: "Kiracılar", href: "/admin/tenants" },
        { label: "İş Takvimleri" },
      ]}
      actions={
        <PermissionButton
          permission={PERMISSIONS.admin.tenantsManage}
          onClick={() => {
            setCreateOpen(true);
            setError(null);
          }}
        >
          <Plus className="mr-2 h-4 w-4" />
          Yeni Takvim
        </PermissionButton>
      }
    >
      {isLoading && <PageSkeleton rows={4} />}
      {isError ? (
        <ErrorState
          message={loadError instanceof Error ? loadError.message : "Yükleme hatası"}
          onRetry={() => void refetch()}
        />
      ) : null}

      {!isLoading && !isError && data?.items.length === 0 ? (
        <EmptyState title="Takvim bulunamadı" description="İlk iş takviminizi oluşturun." />
      ) : null}

      {!isLoading && !isError && data && data.items.length > 0 ? (
        <>
          <DataTable>
            <TableHeader>
              <TableRow>
                <TableHead>Ad</TableHead>
                <TableHead>Saat Dilimi</TableHead>
                <TableHead>Varsayılan</TableHead>
                <TableHead className="w-32" />
              </TableRow>
            </TableHeader>
            <TableBody>
              {data.items.map((cal) => (
                <TableRow key={cal.id}>
                  <TableCell className="font-medium">{cal.name}</TableCell>
                  <TableCell>{cal.timeZone}</TableCell>
                  <TableCell>
                    {cal.isDefault ? (
                      <Badge variant="default">Varsayılan</Badge>
                    ) : (
                      <span className="text-muted-foreground">—</span>
                    )}
                  </TableCell>
                  <TableCell>
                    <div className="flex gap-1">
                      <PermissionButton
                        permission={PERMISSIONS.admin.tenantsManage}
                        variant="ghost"
                        size="sm"
                        onClick={() => setEditCalendar(cal)}
                      >
                        <Pencil className="h-4 w-4" />
                      </PermissionButton>
                      <PermissionButton
                        permission={PERMISSIONS.admin.tenantsManage}
                        variant="ghost"
                        size="sm"
                        onClick={() => setDeleteId(cal.id)}
                      >
                        <Trash2 className="h-4 w-4 text-destructive" />
                      </PermissionButton>
                    </div>
                  </TableCell>
                </TableRow>
              ))}
            </TableBody>
          </DataTable>
          <AdminPagination data={data} onPageChange={setPage} />
        </>
      ) : null}

      <div className="pt-4">
        <Button variant="ghost" asChild>
          <Link href="/admin/tenants">← Kiracılara Dön</Link>
        </Button>
      </div>

      <Modal
        open={createOpen}
        onOpenChange={setCreateOpen}
        title="Yeni İş Takvimi"
        description="Çalışma günleri ve tatiller için takvim tanımı."
        footer={
          <Button
            disabled={createCalendar.isPending || !name.trim()}
            onClick={async () => {
              setError(null);
              try {
                await createCalendar.mutateAsync({
                  name: name.trim(),
                  timeZone,
                  isDefault,
                });
                toast({ title: "Takvim oluşturuldu", tone: "success" });
                setCreateOpen(false);
                setName("");
                setTimeZone("Europe/Istanbul");
                setIsDefault(false);
              } catch (err) {
                setError(err instanceof ApiError ? err.message : "Oluşturma başarısız");
              }
            }}
          >
            Oluştur
          </Button>
        }
      >
        {error ? <FieldMessage tone="error">{error}</FieldMessage> : null}
        <div className="grid gap-4">
          <div className="space-y-2">
            <Label htmlFor="calName">Takvim Adı</Label>
            <Input id="calName" value={name} onChange={(e) => setName(e.target.value)} />
          </div>
          <div className="space-y-2">
            <Label htmlFor="calTz">Saat Dilimi</Label>
            <Input id="calTz" value={timeZone} onChange={(e) => setTimeZone(e.target.value)} />
          </div>
          <label className="flex items-center gap-2 text-sm">
            <Checkbox checked={isDefault} onCheckedChange={(c) => setIsDefault(Boolean(c))} />
            Varsayılan takvim olarak ayarla
          </label>
        </div>
      </Modal>

      <Drawer open={Boolean(editCalendar)} onOpenChange={(o) => !o && setEditCalendar(null)}>
        <DrawerContent widthClassName="w-[480px] max-w-[92vw]">
          <DrawerHeader>
            <DrawerTitle>Takvim Düzenle</DrawerTitle>
            <DrawerDescription>{editCalendar?.name}</DrawerDescription>
          </DrawerHeader>
          {editCalendar ? (
            <CalendarEditForm calendar={editCalendar} onClose={() => setEditCalendar(null)} />
          ) : null}
        </DrawerContent>
      </Drawer>

      <ConfirmDialog
        open={Boolean(deleteId)}
        onOpenChange={(o) => !o && setDeleteId(null)}
        title="Takvimi Sil"
        description="Bu iş takvimi kalıcı olarak silinecek."
        confirmLabel="Sil"
        confirmVariant="destructive"
        onConfirm={async () => {
          if (!deleteId) return;
          try {
            await deleteCalendar.mutateAsync(deleteId);
            toast({ title: "Takvim silindi", tone: "success" });
            setDeleteId(null);
          } catch {
            toast({ title: "Silme başarısız", tone: "danger" });
          }
        }}
      />
    </ListLayout>
  );
}

function CalendarEditForm({
  calendar,
  onClose,
}: {
  calendar: BusinessCalendarListItem;
  onClose: () => void;
}) {
  const { data: calendarDetail, isLoading } = useAdminBusinessCalendar(calendar.id);

  if (isLoading || !calendarDetail) {
    return (
      <DrawerBody>
        <PageSkeleton rows={4} />
      </DrawerBody>
    );
  }

  return (
    <CalendarEditFields
      key={calendarDetail.id}
      calendarDetail={calendarDetail}
      onClose={onClose}
    />
  );
}

function CalendarEditFields({
  calendarDetail,
  onClose,
}: {
  calendarDetail: import("@/types/admin").BusinessCalendarDetail;
  onClose: () => void;
}) {
  const { toast } = useToast();
  const updateCalendar = useUpdateAdminBusinessCalendar(calendarDetail.id);

  const [editTimeZone, setEditTimeZone] = useState(calendarDetail.timeZone);
  const [editWorkingDays, setEditWorkingDays] = useState(calendarDetail.workingDays);
  const [editWorkDayStart, setEditWorkDayStart] = useState(calendarDetail.workDayStart);
  const [editWorkDayEnd, setEditWorkDayEnd] = useState(calendarDetail.workDayEnd);
  const [editError, setEditError] = useState<string | null>(null);

  return (
    <>
      <DrawerBody>
        {editError ? <FieldMessage tone="error">{editError}</FieldMessage> : null}
            <div className="grid gap-4">
              <div className="space-y-2">
                <Label htmlFor="editTz">Saat Dilimi</Label>
                <Input
                  id="editTz"
                  value={editTimeZone}
                  onChange={(e) => setEditTimeZone(e.target.value)}
                />
              </div>
              <div className="space-y-2">
                <Label htmlFor="editDays">Çalışma Günleri</Label>
                <Input
                  id="editDays"
                  value={editWorkingDays}
                  onChange={(e) => setEditWorkingDays(e.target.value)}
                  placeholder="1,2,3,4,5"
                />
                <p className="text-xs text-muted-foreground">1=Pazartesi, 7=Pazar</p>
              </div>
              <div className="grid gap-4 sm:grid-cols-2">
                <div className="space-y-2">
                  <Label htmlFor="editStart">Başlangıç</Label>
                  <Input
                    id="editStart"
                    value={editWorkDayStart}
                    onChange={(e) => setEditWorkDayStart(e.target.value)}
                  />
                </div>
                <div className="space-y-2">
                  <Label htmlFor="editEnd">Bitiş</Label>
                  <Input
                    id="editEnd"
                    value={editWorkDayEnd}
                    onChange={(e) => setEditWorkDayEnd(e.target.value)}
                  />
                </div>
              </div>
            </div>
      </DrawerBody>
      <DrawerFooter className="flex gap-2">
        <Button variant="outline" onClick={onClose}>
          İptal
        </Button>
        <Button
          disabled={updateCalendar.isPending}
          onClick={async () => {
            setEditError(null);
            try {
              await updateCalendar.mutateAsync({
                timeZone: editTimeZone,
                workingDays: editWorkingDays,
                workDayStart: editWorkDayStart,
                workDayEnd: editWorkDayEnd,
              });
              toast({ title: "Takvim güncellendi", tone: "success" });
              onClose();
            } catch (err) {
              setEditError(err instanceof ApiError ? err.message : "Güncelleme başarısız");
            }
          }}
        >
          Kaydet
        </Button>
      </DrawerFooter>
    </>
  );
}
