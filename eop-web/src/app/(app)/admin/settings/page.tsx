"use client";

import { Plus, Trash2 } from "lucide-react";
import { useState } from "react";

import { AdminPagination } from "@/components/admin/admin-pagination";
import { PermissionButton } from "@/components/auth/permission-button";
import { ListLayout } from "@/components/layout/list-layout";
import { Button } from "@/components/ui/button";
import { ConfirmDialog } from "@/components/ui/confirm-dialog";
import { DataTable } from "@/components/ui/data-table";
import { EmptyState } from "@/components/ui/empty-state";
import { ErrorState } from "@/components/ui/error-state";
import { FieldMessage } from "@/components/ui/field-message";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { Modal } from "@/components/ui/modal";
import { PageSkeleton } from "@/components/ui/page-skeleton";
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
  useAdminSettings,
  useCreateAdminSetting,
  useDeleteAdminSetting,
  useUpdateAdminSetting,
} from "@/hooks/use-admin";
import { settingCategoryLabels } from "@/lib/admin-labels";
import { ApiError } from "@/lib/api/client";
import { PERMISSIONS } from "@/lib/auth/permissions";
import { SettingCategory, type SettingListItem } from "@/types/admin";

export default function AdminSettingsPage() {
  const { toast } = useToast();
  const [page, setPage] = useState(1);
  const [category, setCategory] = useState<string>("");
  const [appliedCategory, setAppliedCategory] = useState<SettingCategory | undefined>(undefined);

  const { data, isLoading, isError, error, refetch } = useAdminSettings(page, appliedCategory);
  const createSetting = useCreateAdminSetting();
  const updateSetting = useUpdateAdminSetting();
  const deleteSetting = useDeleteAdminSetting();

  const [createOpen, setCreateOpen] = useState(false);
  const [editSetting, setEditSetting] = useState<SettingListItem | null>(null);
  const [deleteId, setDeleteId] = useState<string | null>(null);
  const [formError, setFormError] = useState<string | null>(null);

  const [formCategory, setFormCategory] = useState<string>(String(SettingCategory.Security));
  const [formKey, setFormKey] = useState("");
  const [formValue, setFormValue] = useState("");

  function resetForm() {
    setFormCategory(String(SettingCategory.Security));
    setFormKey("");
    setFormValue("");
    setFormError(null);
  }

  function openCreate() {
    resetForm();
    setCreateOpen(true);
  }

  function openEdit(setting: SettingListItem) {
    setFormCategory(String(setting.category));
    setFormKey(setting.key);
    setFormValue(setting.value);
    setFormError(null);
    setEditSetting(setting);
  }

  return (
    <ListLayout
      title="Sistem Ayarları"
      description="Güvenlik, kimlik doğrulama ve platform yapılandırması"
      breadcrumbs={[
        { label: "Yönetim", href: "/admin" },
        { label: "Ayarlar" },
      ]}
      actions={
        <PermissionButton permission={PERMISSIONS.admin.settingsManage} onClick={openCreate}>
          <Plus className="mr-2 h-4 w-4" />
          Yeni Ayar
        </PermissionButton>
      }
      filters={
        <form
          className="flex flex-col gap-2 sm:flex-row sm:items-center"
          onSubmit={(e) => {
            e.preventDefault();
            setPage(1);
            setAppliedCategory(category !== "" ? (Number(category) as SettingCategory) : undefined);
          }}
        >
          <Select value={category || "__all__"} onValueChange={(v) => setCategory(v === "__all__" ? "" : v)}>
            <SelectTrigger className="w-full sm:w-64">
              <SelectValue placeholder="Kategori" />
            </SelectTrigger>
            <SelectContent>
              <SelectItem value="__all__">Tüm kategoriler</SelectItem>
              {Object.entries(settingCategoryLabels).map(([value, label]) => (
                <SelectItem key={value} value={value}>
                  {label}
                </SelectItem>
              ))}
            </SelectContent>
          </Select>
          <Button type="submit" variant="secondary">
            Filtrele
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
        <EmptyState title="Ayar bulunamadı" description="Yeni bir sistem ayarı ekleyin." />
      ) : null}

      {!isLoading && !isError && data && data.items.length > 0 ? (
        <>
          <DataTable>
            <TableHeader>
              <TableRow>
                <TableHead>Kategori</TableHead>
                <TableHead>Anahtar</TableHead>
                <TableHead>Değer</TableHead>
                <TableHead className="w-36" />
              </TableRow>
            </TableHeader>
            <TableBody>
              {data.items.map((setting) => (
                <TableRow key={setting.id}>
                  <TableCell>{settingCategoryLabels[setting.category]}</TableCell>
                  <TableCell className="font-medium">{setting.key}</TableCell>
                  <TableCell className="max-w-md truncate text-muted-foreground">
                    {setting.value}
                  </TableCell>
                  <TableCell>
                    <div className="flex gap-1">
                      <PermissionButton
                        permission={PERMISSIONS.admin.settingsManage}
                        variant="ghost"
                        size="sm"
                        onClick={() => openEdit(setting)}
                      >
                        Düzenle
                      </PermissionButton>
                      <PermissionButton
                        permission={PERMISSIONS.admin.settingsManage}
                        variant="ghost"
                        size="sm"
                        onClick={() => setDeleteId(setting.id)}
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

      <Modal
        open={createOpen}
        onOpenChange={(o) => {
          setCreateOpen(o);
          if (!o) resetForm();
        }}
        title="Yeni Ayar"
        description="Platform yapılandırmasına yeni bir anahtar-değer çifti ekleyin."
        size="lg"
        footer={
          <Button
            disabled={createSetting.isPending}
            onClick={async () => {
              setFormError(null);
              try {
                await createSetting.mutateAsync({
                  category: Number(formCategory) as SettingCategory,
                  key: formKey,
                  value: formValue,
                });
                toast({ title: "Ayar oluşturuldu", tone: "success" });
                setCreateOpen(false);
                resetForm();
              } catch (err) {
                setFormError(err instanceof ApiError ? err.message : "Oluşturma başarısız");
              }
            }}
          >
            Oluştur
          </Button>
        }
      >
        <SettingFormFields
          formError={formError}
          formCategory={formCategory}
          setFormCategory={setFormCategory}
          formKey={formKey}
          setFormKey={setFormKey}
          formValue={formValue}
          setFormValue={setFormValue}
          keyEditable
        />
      </Modal>

      <Modal
        open={Boolean(editSetting)}
        onOpenChange={(o) => !o && setEditSetting(null)}
        title="Ayarı Düzenle"
        description={editSetting?.key}
        size="lg"
        footer={
          <Button
            disabled={updateSetting.isPending}
            onClick={async () => {
              if (!editSetting) return;
              setFormError(null);
              try {
                await updateSetting.mutateAsync({
                  id: editSetting.id,
                  payload: { value: formValue },
                });
                toast({ title: "Ayar güncellendi", tone: "success" });
                setEditSetting(null);
              } catch (err) {
                setFormError(err instanceof ApiError ? err.message : "Güncelleme başarısız");
              }
            }}
          >
            Kaydet
          </Button>
        }
      >
        <SettingFormFields
          formError={formError}
          formCategory={formCategory}
          setFormCategory={setFormCategory}
          formKey={formKey}
          setFormKey={setFormKey}
          formValue={formValue}
          setFormValue={setFormValue}
          keyEditable={false}
        />
      </Modal>

      <ConfirmDialog
        open={Boolean(deleteId)}
        onOpenChange={(o) => !o && setDeleteId(null)}
        title="Ayarı Sil"
        description="Bu sistem ayarı kalıcı olarak silinecek."
        confirmLabel="Sil"
        confirmVariant="destructive"
        onConfirm={async () => {
          if (!deleteId) return;
          try {
            await deleteSetting.mutateAsync(deleteId);
            toast({ title: "Ayar silindi", tone: "success" });
            setDeleteId(null);
          } catch {
            toast({ title: "Silme başarısız", tone: "danger" });
          }
        }}
      />
    </ListLayout>
  );
}

function SettingFormFields({
  formError,
  formCategory,
  setFormCategory,
  formKey,
  setFormKey,
  formValue,
  setFormValue,
  keyEditable,
}: {
  formError: string | null;
  formCategory: string;
  setFormCategory: (v: string) => void;
  formKey: string;
  setFormKey: (v: string) => void;
  formValue: string;
  setFormValue: (v: string) => void;
  keyEditable: boolean;
}) {
  return (
    <div className="grid gap-4">
      {formError ? <FieldMessage tone="error">{formError}</FieldMessage> : null}
      <div className="space-y-2">
        <Label htmlFor="settingCategory">Kategori</Label>
        <Select value={formCategory} onValueChange={setFormCategory} disabled={!keyEditable}>
          <SelectTrigger id="settingCategory">
            <SelectValue />
          </SelectTrigger>
          <SelectContent>
            {Object.entries(settingCategoryLabels).map(([value, label]) => (
              <SelectItem key={value} value={value}>
                {label}
              </SelectItem>
            ))}
          </SelectContent>
        </Select>
      </div>
      <div className="space-y-2">
        <Label htmlFor="settingKey">Anahtar</Label>
        <Input
          id="settingKey"
          value={formKey}
          onChange={(e) => setFormKey(e.target.value)}
          disabled={!keyEditable}
        />
      </div>
      <div className="space-y-2">
        <Label htmlFor="settingValue">Değer</Label>
        <Textarea
          id="settingValue"
          value={formValue}
          onChange={(e) => setFormValue(e.target.value)}
          rows={4}
        />
      </div>
    </div>
  );
}
