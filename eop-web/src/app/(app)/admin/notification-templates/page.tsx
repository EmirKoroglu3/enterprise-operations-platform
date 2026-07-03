"use client";

import { Eye, Pencil, Plus, Trash2 } from "lucide-react";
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
import { SearchInput } from "@/components/ui/search-input";
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/components/ui/select";
import {
  TableBody,
  TableCell,
  TableHead,
  TableHeader,
  TableRow,
} from "@/components/ui/table";
import { Textarea } from "@/components/ui/textarea";
import { useToast } from "@/components/ui/toast";
import {
  useAdminNotificationTemplate,
  useAdminNotificationTemplates,
  useCreateAdminNotificationTemplate,
  useDeleteAdminNotificationTemplate,
  useUpdateAdminNotificationTemplate,
} from "@/hooks/use-admin";
import { notificationTemplateTypeLabels } from "@/lib/admin-labels";
import { ApiError } from "@/lib/api/client";
import { PERMISSIONS } from "@/lib/auth/permissions";
import { NotificationTemplateType, type NotificationTemplateListItem } from "@/types/admin";

export default function AdminNotificationTemplatesPage() {
  const { toast } = useToast();
  const [page, setPage] = useState(1);
  const [search, setSearch] = useState("");
  const [query, setQuery] = useState("");
  const [typeFilter, setTypeFilter] = useState<string>("");

  const appliedType = typeFilter !== "" ? (Number(typeFilter) as NotificationTemplateType) : undefined;
  const { data, isLoading, isError, error, refetch } = useAdminNotificationTemplates(
    page,
    query || undefined,
    appliedType,
  );
  const createTemplate = useCreateAdminNotificationTemplate();
  const deleteTemplate = useDeleteAdminNotificationTemplate();

  const [createOpen, setCreateOpen] = useState(false);
  const [editTemplate, setEditTemplate] = useState<NotificationTemplateListItem | null>(null);
  const [previewId, setPreviewId] = useState<string | null>(null);
  const [deleteId, setDeleteId] = useState<string | null>(null);
  const [formError, setFormError] = useState<string | null>(null);

  const [templateType, setTemplateType] = useState<string>(String(NotificationTemplateType.Email));
  const [code, setCode] = useState("");
  const [name, setName] = useState("");
  const [subject, setSubject] = useState("");
  const [body, setBody] = useState("");

  const { data: previewDetail, isLoading: previewLoading } = useAdminNotificationTemplate(
    previewId ?? "",
  );

  function resetForm() {
    setTemplateType(String(NotificationTemplateType.Email));
    setCode("");
    setName("");
    setSubject("");
    setBody("");
    setFormError(null);
  }

  return (
    <ListLayout
      title="Bildirim Şablonları"
      description="E-posta, sistem ve webhook bildirim şablonları"
      breadcrumbs={[
        { label: "Yönetim", href: "/admin" },
        { label: "Bildirim Şablonları" },
      ]}
      actions={
        <PermissionButton
          permission={PERMISSIONS.admin.notificationsManage}
          onClick={() => {
            resetForm();
            setCreateOpen(true);
          }}
        >
          <Plus className="mr-2 h-4 w-4" />
          Yeni Şablon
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
            placeholder="Kod veya ad ara..."
            value={search}
            onChange={(e) => setSearch(e.target.value)}
          />
          <Select value={typeFilter || "__all__"} onValueChange={(v) => setTypeFilter(v === "__all__" ? "" : v)}>
            <SelectTrigger className="w-full sm:w-40">
              <SelectValue placeholder="Tür" />
            </SelectTrigger>
            <SelectContent>
              <SelectItem value="__all__">Tüm türler</SelectItem>
              {Object.entries(notificationTemplateTypeLabels).map(([value, label]) => (
                <SelectItem key={value} value={value}>
                  {label}
                </SelectItem>
              ))}
            </SelectContent>
          </Select>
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
        <EmptyState title="Şablon bulunamadı" description="Yeni bir bildirim şablonu oluşturun." />
      ) : null}

      {!isLoading && !isError && data && data.items.length > 0 ? (
        <>
          <DataTable>
            <TableHeader>
              <TableRow>
                <TableHead>Kod</TableHead>
                <TableHead>Ad</TableHead>
                <TableHead>Tür</TableHead>
                <TableHead>Durum</TableHead>
                <TableHead className="w-36" />
              </TableRow>
            </TableHeader>
            <TableBody>
              {data.items.map((tpl) => (
                <TableRow key={tpl.id}>
                  <TableCell className="font-medium">{tpl.code}</TableCell>
                  <TableCell>{tpl.name}</TableCell>
                  <TableCell>{notificationTemplateTypeLabels[tpl.templateType]}</TableCell>
                  <TableCell>
                    <Badge variant={tpl.isActive ? "default" : "secondary"}>
                      {tpl.isActive ? "Aktif" : "Pasif"}
                    </Badge>
                  </TableCell>
                  <TableCell>
                    <div className="flex gap-1">
                      <Button variant="ghost" size="sm" onClick={() => setPreviewId(tpl.id)}>
                        <Eye className="h-4 w-4" />
                      </Button>
                      <PermissionButton
                        permission={PERMISSIONS.admin.notificationsManage}
                        variant="ghost"
                        size="sm"
                        onClick={() => setEditTemplate(tpl)}
                      >
                        <Pencil className="h-4 w-4" />
                      </PermissionButton>
                      <PermissionButton
                        permission={PERMISSIONS.admin.notificationsManage}
                        variant="ghost"
                        size="sm"
                        onClick={() => setDeleteId(tpl.id)}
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

      <Drawer open={createOpen} onOpenChange={(o) => { setCreateOpen(o); if (!o) resetForm(); }}>
        <DrawerContent widthClassName="w-[520px] max-w-[92vw]">
          <DrawerHeader>
            <DrawerTitle>Yeni Bildirim Şablonu</DrawerTitle>
            <DrawerDescription>E-posta veya sistem bildirimi için şablon tanımı.</DrawerDescription>
          </DrawerHeader>
          <DrawerBody>
            {formError ? <FieldMessage tone="error">{formError}</FieldMessage> : null}
            <div className="grid gap-4">
              <div className="space-y-2">
                <Label htmlFor="tplType">Tür</Label>
                <Select value={templateType} onValueChange={setTemplateType}>
                  <SelectTrigger id="tplType">
                    <SelectValue />
                  </SelectTrigger>
                  <SelectContent>
                    {Object.entries(notificationTemplateTypeLabels).map(([value, label]) => (
                      <SelectItem key={value} value={value}>
                        {label}
                      </SelectItem>
                    ))}
                  </SelectContent>
                </Select>
              </div>
              <div className="grid gap-4 sm:grid-cols-2">
                <div className="space-y-2">
                  <Label htmlFor="tplCode">Kod</Label>
                  <Input id="tplCode" value={code} onChange={(e) => setCode(e.target.value)} />
                </div>
                <div className="space-y-2">
                  <Label htmlFor="tplName">Ad</Label>
                  <Input id="tplName" value={name} onChange={(e) => setName(e.target.value)} />
                </div>
              </div>
              <div className="space-y-2">
                <Label htmlFor="tplSubject">Konu</Label>
                <Input id="tplSubject" value={subject} onChange={(e) => setSubject(e.target.value)} />
              </div>
              <div className="space-y-2">
                <Label htmlFor="tplBody">İçerik</Label>
                <Textarea id="tplBody" value={body} onChange={(e) => setBody(e.target.value)} rows={8} />
              </div>
            </div>
          </DrawerBody>
          <DrawerFooter className="flex gap-2">
            <Button variant="outline" onClick={() => setCreateOpen(false)}>
              İptal
            </Button>
            <Button
              disabled={createTemplate.isPending}
              onClick={async () => {
                setFormError(null);
                try {
                  await createTemplate.mutateAsync({
                    templateType: Number(templateType) as NotificationTemplateType,
                    code,
                    name,
                    subject,
                    body,
                  });
                  toast({ title: "Şablon oluşturuldu", tone: "success" });
                  setCreateOpen(false);
                  resetForm();
                } catch (err) {
                  setFormError(err instanceof ApiError ? err.message : "Oluşturma başarısız");
                }
              }}
            >
              Oluştur
            </Button>
          </DrawerFooter>
        </DrawerContent>
      </Drawer>

      <Drawer open={Boolean(editTemplate)} onOpenChange={(o) => !o && setEditTemplate(null)}>
        <DrawerContent widthClassName="w-[520px] max-w-[92vw]">
          <DrawerHeader>
            <DrawerTitle>Şablon Düzenle</DrawerTitle>
            <DrawerDescription>{editTemplate?.code}</DrawerDescription>
          </DrawerHeader>
          {editTemplate ? (
            <TemplateEditForm template={editTemplate} onClose={() => setEditTemplate(null)} />
          ) : null}
        </DrawerContent>
      </Drawer>

      <Modal
        open={Boolean(previewId)}
        onOpenChange={(o) => !o && setPreviewId(null)}
        title="Şablon Önizleme"
        description={
          previewDetail
            ? `${previewDetail.code} · ${previewDetail.name}`
            : previewLoading
              ? "Yükleniyor..."
              : undefined
        }
        size="lg"
        footer={
          <Button variant="outline" onClick={() => setPreviewId(null)}>
            Kapat
          </Button>
        }
      >
        {previewLoading ? (
          <PageSkeleton rows={4} />
        ) : previewDetail ? (
          <div className="space-y-4">
            <div>
              <p className="text-sm font-medium text-muted-foreground">Konu</p>
              <p className="mt-1">{previewDetail.subject}</p>
            </div>
            <div>
              <p className="text-sm font-medium text-muted-foreground">İçerik</p>
              <div
                className="mt-2 rounded-lg border bg-muted/30 p-4 text-sm"
                dangerouslySetInnerHTML={{ __html: previewDetail.body }}
              />
            </div>
          </div>
        ) : (
          <ErrorState message="Şablon yüklenemedi" />
        )}
      </Modal>

      <ConfirmDialog
        open={Boolean(deleteId)}
        onOpenChange={(o) => !o && setDeleteId(null)}
        title="Şablonu Sil"
        description="Bu bildirim şablonu kalıcı olarak silinecek."
        confirmLabel="Sil"
        confirmVariant="destructive"
        onConfirm={async () => {
          if (!deleteId) return;
          try {
            await deleteTemplate.mutateAsync(deleteId);
            toast({ title: "Şablon silindi", tone: "success" });
            setDeleteId(null);
          } catch {
            toast({ title: "Silme başarısız", tone: "danger" });
          }
        }}
      />
    </ListLayout>
  );
}

function TemplateEditForm({
  template,
  onClose,
}: {
  template: NotificationTemplateListItem;
  onClose: () => void;
}) {
  const { data: detail, isLoading } = useAdminNotificationTemplate(template.id);

  if (isLoading || !detail) {
    return (
      <DrawerBody>
        <PageSkeleton rows={5} />
      </DrawerBody>
    );
  }

  return <TemplateEditFields key={detail.id} detail={detail} onClose={onClose} />;
}

function TemplateEditFields({
  detail,
  onClose,
}: {
  detail: import("@/types/admin").NotificationTemplateDetail;
  onClose: () => void;
}) {
  const { toast } = useToast();
  const updateTemplate = useUpdateAdminNotificationTemplate(detail.id);

  const [name, setName] = useState(detail.name);
  const [subject, setSubject] = useState(detail.subject);
  const [body, setBody] = useState(detail.body);
  const [isActive, setIsActive] = useState(detail.isActive);
  const [formError, setFormError] = useState<string | null>(null);

  return (
    <>
      <DrawerBody>
        {formError ? <FieldMessage tone="error">{formError}</FieldMessage> : null}
            <div className="grid gap-4">
              <div className="space-y-2">
                <Label htmlFor="editName">Ad</Label>
                <Input id="editName" value={name} onChange={(e) => setName(e.target.value)} />
              </div>
              <div className="space-y-2">
                <Label htmlFor="editSubject">Konu</Label>
                <Input id="editSubject" value={subject} onChange={(e) => setSubject(e.target.value)} />
              </div>
              <div className="space-y-2">
                <Label htmlFor="editBody">İçerik</Label>
                <Textarea id="editBody" value={body} onChange={(e) => setBody(e.target.value)} rows={8} />
              </div>
              <label className="flex items-center gap-2 text-sm">
                <Checkbox checked={isActive} onCheckedChange={(c) => setIsActive(Boolean(c))} />
                Aktif
              </label>
            </div>
      </DrawerBody>
      <DrawerFooter className="flex gap-2">
        <Button variant="outline" onClick={onClose}>
          İptal
        </Button>
        <Button
          disabled={updateTemplate.isPending}
          onClick={async () => {
            setFormError(null);
            try {
              await updateTemplate.mutateAsync({ name, subject, body, isActive });
              toast({ title: "Şablon güncellendi", tone: "success" });
              onClose();
            } catch (err) {
              setFormError(err instanceof ApiError ? err.message : "Güncelleme başarısız");
            }
          }}
        >
          Kaydet
        </Button>
      </DrawerFooter>
    </>
  );
}
