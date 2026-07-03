"use client";

import { Download, Folder, FolderOpen, FolderPlus, Trash2, Upload } from "lucide-react";
import { useRef, useState } from "react";

import { AdminPagination } from "@/components/admin/admin-pagination";
import { PermissionButton } from "@/components/auth/permission-button";
import { ListLayout } from "@/components/layout/list-layout";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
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
  TableBody,
  TableCell,
  TableHead,
  TableHeader,
  TableRow,
} from "@/components/ui/table";
import { useToast } from "@/components/ui/toast";
import {
  useAdminFile,
  useAdminFiles,
  useAdminFolders,
  useCreateAdminFolder,
  useDeleteAdminFile,
  useDeleteAdminFolder,
  useGrantAdminFileAccess,
  useUploadAdminFile,
} from "@/hooks/use-admin";
import { formatBytes } from "@/lib/admin-labels";
import { downloadAdminFile } from "@/lib/api/admin";
import { ApiError } from "@/lib/api/client";
import { PERMISSIONS } from "@/lib/auth/permissions";
import { formatDateTime } from "@/lib/date";
import type { FileListItem, FolderListItem } from "@/types/admin";

export default function AdminFilesPage() {
  const { toast } = useToast();
  const fileInputRef = useRef<HTMLInputElement>(null);

  const [page, setPage] = useState(1);
  const [search, setSearch] = useState("");
  const [query, setQuery] = useState("");
  const [currentFolderId, setCurrentFolderId] = useState<string | undefined>(undefined);
  const [folderPath, setFolderPath] = useState<{ id?: string; name: string }[]>([
    { name: "Kök" },
  ]);

  const { data: folders, isLoading: foldersLoading } = useAdminFolders(1, currentFolderId);
  const { data: files, isLoading: filesLoading, isError, error, refetch } = useAdminFiles(
    page,
    query || undefined,
    currentFolderId,
  );
  const uploadFile = useUploadAdminFile();
  const createFolder = useCreateAdminFolder();
  const deleteFile = useDeleteAdminFile();
  const deleteFolder = useDeleteAdminFolder();

  const [detailFileId, setDetailFileId] = useState<string | null>(null);
  const [downloadingId, setDownloadingId] = useState<string | null>(null);
  const [folderModalOpen, setFolderModalOpen] = useState(false);
  const [newFolderName, setNewFolderName] = useState("");
  const [folderError, setFolderError] = useState<string | null>(null);
  const [deleteTarget, setDeleteTarget] = useState<
    { type: "file"; id: string; name: string } | { type: "folder"; id: string; name: string } | null
  >(null);

  const isLoading = foldersLoading || filesLoading;

  function navigateToFolder(folder: FolderListItem) {
    setCurrentFolderId(folder.id);
    setFolderPath((prev) => [...prev, { id: folder.id, name: folder.name }]);
    setPage(1);
    setQuery("");
    setSearch("");
  }

  function navigateToBreadcrumb(index: number) {
    const target = folderPath[index];
    setCurrentFolderId(target.id);
    setFolderPath(folderPath.slice(0, index + 1));
    setPage(1);
  }

  async function handleUpload(e: React.ChangeEvent<HTMLInputElement>) {
    const file = e.target.files?.[0];
    if (!file) return;
    try {
      await uploadFile.mutateAsync({ file, folderId: currentFolderId });
      toast({ title: "Dosya yüklendi", tone: "success" });
    } catch {
      toast({ title: "Yükleme başarısız", tone: "danger" });
    }
    e.target.value = "";
  }

  async function handleDownload(file: FileListItem) {
    setDownloadingId(file.id);
    try {
      const blob = await downloadAdminFile(file.id);
      const url = URL.createObjectURL(blob);
      const a = document.createElement("a");
      a.href = url;
      a.download = file.fileName;
      a.click();
      URL.revokeObjectURL(url);
      toast({ title: "Dosya indirildi", tone: "success" });
    } catch {
      toast({ title: "İndirme başarısız", tone: "danger" });
    } finally {
      setDownloadingId(null);
    }
  }

  return (
    <ListLayout
      title="Dosya Yönetimi"
      description="Klasörler, yükleme ve dosya meta verileri"
      breadcrumbs={[
        { label: "Yönetim", href: "/admin" },
        { label: "Dosyalar" },
      ]}
      actions={
        <>
          <input
            ref={fileInputRef}
            type="file"
            className="hidden"
            onChange={(e) => void handleUpload(e)}
          />
          <PermissionButton
            permission={PERMISSIONS.admin.filesManage}
            variant="outline"
            onClick={() => {
              setNewFolderName("");
              setFolderError(null);
              setFolderModalOpen(true);
            }}
          >
            <FolderPlus className="mr-2 h-4 w-4" />
            Klasör Oluştur
          </PermissionButton>
          <PermissionButton
            permission={PERMISSIONS.admin.filesManage}
            onClick={() => fileInputRef.current?.click()}
            disabled={uploadFile.isPending}
          >
            <Upload className="mr-2 h-4 w-4" />
            Yükle
          </PermissionButton>
        </>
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
            placeholder="Dosya adı ara..."
            value={search}
            onChange={(e) => setSearch(e.target.value)}
          />
          <Button type="submit" variant="secondary">
            Ara
          </Button>
        </form>
      }
    >
      <nav className="mb-4 flex flex-wrap items-center gap-1 text-sm">
        {folderPath.map((crumb, index) => (
          <span key={crumb.id ?? "root"} className="flex items-center gap-1">
            {index > 0 ? <span className="text-muted-foreground">/</span> : null}
            <button
              type="button"
              className="hover:underline"
              onClick={() => navigateToBreadcrumb(index)}
            >
              {crumb.name}
            </button>
          </span>
        ))}
      </nav>

      {isLoading && <PageSkeleton rows={5} />}
      {isError ? (
        <ErrorState
          message={error instanceof Error ? error.message : "Yükleme hatası"}
          onRetry={() => void refetch()}
        />
      ) : null}

      {!isLoading && !isError && folders?.items.length ? (
        <div className="mb-6 grid gap-2 sm:grid-cols-2 md:grid-cols-3 lg:grid-cols-4">
          {folders.items.map((folder) => (
            <div
              key={folder.id}
              className="group relative flex items-center gap-3 rounded-xl border bg-card p-4"
            >
              <button
                type="button"
                className="flex min-w-0 flex-1 items-center gap-3 text-left hover:opacity-80"
                onClick={() => navigateToFolder(folder)}
              >
                <FolderOpen className="h-8 w-8 shrink-0 text-primary" />
                <div className="min-w-0">
                  <p className="truncate font-medium">{folder.name}</p>
                  <p className="truncate text-xs text-muted-foreground">{folder.path}</p>
                </div>
              </button>
              <PermissionButton
                permission={PERMISSIONS.admin.filesManage}
                variant="ghost"
                size="icon"
                className="shrink-0 opacity-0 group-hover:opacity-100"
                onClick={() => setDeleteTarget({ type: "folder", id: folder.id, name: folder.name })}
              >
                <Trash2 className="h-4 w-4 text-destructive" />
              </PermissionButton>
            </div>
          ))}
        </div>
      ) : null}

      {!isLoading && !isError && !files?.items.length && !folders?.items.length ? (
        <EmptyState
          title="Bu klasör boş"
          description="Dosya yükleyin veya alt klasörlere gidin."
          icon={Folder}
        />
      ) : null}

      {!isLoading && !isError && files && files.items.length > 0 ? (
        <>
          <DataTable>
            <TableHeader>
              <TableRow>
                <TableHead>Dosya Adı</TableHead>
                <TableHead>Tür</TableHead>
                <TableHead>Boyut</TableHead>
                <TableHead>Sürüm</TableHead>
                <TableHead className="w-36" />
              </TableRow>
            </TableHeader>
            <TableBody>
              {files.items.map((file) => (
                <TableRow key={file.id}>
                  <TableCell>
                    <button
                      type="button"
                      className="font-medium hover:underline"
                      onClick={() => setDetailFileId(file.id)}
                    >
                      {file.fileName}
                    </button>
                  </TableCell>
                  <TableCell className="text-muted-foreground">{file.contentType}</TableCell>
                  <TableCell>{formatBytes(file.sizeInBytes)}</TableCell>
                  <TableCell>
                    <Badge variant="outline">v{file.currentVersion}</Badge>
                  </TableCell>
                  <TableCell>
                    <div className="flex gap-1">
                      <Button
                        variant="ghost"
                        size="sm"
                        disabled={downloadingId === file.id}
                        onClick={() => void handleDownload(file)}
                      >
                        <Download className="h-4 w-4" />
                      </Button>
                      <Button variant="ghost" size="sm" onClick={() => setDetailFileId(file.id)}>
                        Detay
                      </Button>
                      <PermissionButton
                        permission={PERMISSIONS.admin.filesManage}
                        variant="ghost"
                        size="sm"
                        onClick={() =>
                          setDeleteTarget({ type: "file", id: file.id, name: file.fileName })
                        }
                      >
                        <Trash2 className="h-4 w-4 text-destructive" />
                      </PermissionButton>
                    </div>
                  </TableCell>
                </TableRow>
              ))}
            </TableBody>
          </DataTable>
          <AdminPagination data={files} onPageChange={setPage} />
        </>
      ) : null}

      <Drawer open={Boolean(detailFileId)} onOpenChange={(o) => !o && setDetailFileId(null)}>
        <DrawerContent widthClassName="w-[520px] max-w-[92vw]">
          {detailFileId ? (
            <FileDetailDrawer fileId={detailFileId} onClose={() => setDetailFileId(null)} />
          ) : null}
        </DrawerContent>
      </Drawer>

      <Modal
        open={folderModalOpen}
        onOpenChange={setFolderModalOpen}
        title="Yeni Klasör"
        description="Mevcut konumda yeni bir klasör oluşturun."
        footer={
          <Button
            disabled={createFolder.isPending || !newFolderName.trim()}
            onClick={async () => {
              setFolderError(null);
              try {
                await createFolder.mutateAsync({
                  name: newFolderName.trim(),
                  parentFolderId: currentFolderId ?? null,
                });
                toast({ title: "Klasör oluşturuldu", tone: "success" });
                setFolderModalOpen(false);
                setNewFolderName("");
              } catch (err) {
                setFolderError(err instanceof ApiError ? err.message : "Oluşturma başarısız");
              }
            }}
          >
            Oluştur
          </Button>
        }
      >
        {folderError ? <FieldMessage tone="error">{folderError}</FieldMessage> : null}
        <div className="space-y-2">
          <Label htmlFor="folderName">Klasör Adı</Label>
          <Input
            id="folderName"
            value={newFolderName}
            onChange={(e) => setNewFolderName(e.target.value)}
          />
        </div>
      </Modal>

      <ConfirmDialog
        open={Boolean(deleteTarget)}
        onOpenChange={(o) => !o && setDeleteTarget(null)}
        title={deleteTarget?.type === "folder" ? "Klasörü Sil" : "Dosyayı Sil"}
        description={`"${deleteTarget?.name}" kalıcı olarak silinecek.`}
        confirmLabel="Sil"
        confirmVariant="destructive"
        onConfirm={async () => {
          if (!deleteTarget) return;
          try {
            if (deleteTarget.type === "file") {
              await deleteFile.mutateAsync(deleteTarget.id);
              if (detailFileId === deleteTarget.id) setDetailFileId(null);
            } else {
              await deleteFolder.mutateAsync(deleteTarget.id);
            }
            toast({
              title: deleteTarget.type === "folder" ? "Klasör silindi" : "Dosya silindi",
              tone: "success",
            });
            setDeleteTarget(null);
          } catch {
            toast({ title: "Silme başarısız", tone: "danger" });
          }
        }}
      />
    </ListLayout>
  );
}

function FileDetailDrawer({ fileId, onClose }: { fileId: string; onClose: () => void }) {
  const { toast } = useToast();
  const { data: file, isLoading, isError } = useAdminFile(fileId);
  const grantAccess = useGrantAdminFileAccess(fileId);

  const [userId, setUserId] = useState("");
  const [roleId, setRoleId] = useState("");
  const [permission, setPermission] = useState("read");
  const [accessError, setAccessError] = useState<string | null>(null);

  return (
    <>
      <DrawerHeader>
        <DrawerTitle>{file?.fileName ?? "Dosya Detayı"}</DrawerTitle>
        <DrawerDescription>Dosya meta verileri ve erişim yönetimi</DrawerDescription>
      </DrawerHeader>
      <DrawerBody>
        {isLoading ? (
          <PageSkeleton rows={6} />
        ) : isError || !file ? (
          <ErrorState message="Dosya detayı yüklenemedi" />
        ) : (
          <div className="space-y-6">
            <dl className="grid gap-4 text-sm">
              <MetaRow label="Kimlik" value={file.id} />
              <MetaRow label="İçerik Türü" value={file.contentType} />
              <MetaRow label="Boyut" value={formatBytes(file.sizeInBytes)} />
              <MetaRow label="Güncel Sürüm" value={`v${file.currentVersion}`} />
              <MetaRow label="Klasör ID" value={file.folderId ?? "Kök"} />
            </dl>

            {file.versions.length > 0 ? (
              <div>
                <p className="mb-2 text-sm font-medium">Sürüm Geçmişi</p>
                <div className="space-y-2">
                  {file.versions.map((v) => (
                    <div
                      key={v.versionNumber}
                      className="flex items-center justify-between rounded-lg border px-3 py-2 text-sm"
                    >
                      <span>v{v.versionNumber}</span>
                      <span className="text-muted-foreground">{formatBytes(v.sizeInBytes)}</span>
                      <span className="text-xs text-muted-foreground">
                        {formatDateTime(v.createdAt)}
                      </span>
                    </div>
                  ))}
                </div>
              </div>
            ) : null}

            <div className="border-t pt-4">
              <p className="mb-3 text-sm font-medium">Erişim İzni Ver</p>
              {accessError ? <FieldMessage tone="error">{accessError}</FieldMessage> : null}
              <div className="grid gap-3">
                <div className="space-y-2">
                  <Label htmlFor="accessUserId">Kullanıcı ID</Label>
                  <Input
                    id="accessUserId"
                    value={userId}
                    onChange={(e) => setUserId(e.target.value)}
                    placeholder="Opsiyonel"
                  />
                </div>
                <div className="space-y-2">
                  <Label htmlFor="accessRoleId">Rol ID</Label>
                  <Input
                    id="accessRoleId"
                    value={roleId}
                    onChange={(e) => setRoleId(e.target.value)}
                    placeholder="Opsiyonel"
                  />
                </div>
                <div className="space-y-2">
                  <Label htmlFor="accessPerm">İzin</Label>
                  <Input
                    id="accessPerm"
                    value={permission}
                    onChange={(e) => setPermission(e.target.value)}
                    placeholder="read, write, delete..."
                  />
                </div>
                <PermissionButton
                  permission={PERMISSIONS.admin.filesManage}
                  disabled={grantAccess.isPending || (!userId.trim() && !roleId.trim())}
                  onClick={async () => {
                    setAccessError(null);
                    try {
                      await grantAccess.mutateAsync({
                        userId: userId.trim() || null,
                        roleId: roleId.trim() || null,
                        permission,
                      });
                      toast({ title: "Erişim izni verildi", tone: "success" });
                      setUserId("");
                      setRoleId("");
                    } catch (err) {
                      setAccessError(err instanceof ApiError ? err.message : "İzin verme başarısız");
                    }
                  }}
                >
                  İzin Ver
                </PermissionButton>
              </div>
            </div>
          </div>
        )}
      </DrawerBody>
      <DrawerFooter>
        <Button variant="outline" onClick={onClose}>
          Kapat
        </Button>
      </DrawerFooter>
    </>
  );
}

function MetaRow({ label, value }: { label: string; value: string }) {
  return (
    <div>
      <dt className="font-medium text-muted-foreground">{label}</dt>
      <dd className="mt-1 break-all font-mono text-xs">{value}</dd>
    </div>
  );
}
