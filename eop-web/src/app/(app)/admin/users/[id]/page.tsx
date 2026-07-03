"use client";

import { useParams } from "next/navigation";
import { useState } from "react";

import { PermissionButton } from "@/components/auth/permission-button";
import { DetailLayout } from "@/components/layout/detail-layout";
import { PageActions } from "@/components/layout/page-actions";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { ConfirmDialog } from "@/components/ui/confirm-dialog";
import { DashboardWidget } from "@/components/ui/dashboard-widget";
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
import { PageSkeleton } from "@/components/ui/page-skeleton";
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/components/ui/select";
import { Tabs, TabsContent, TabsList, TabsTrigger } from "@/components/ui/tabs";
import {
  TableBody,
  TableCell,
  TableHead,
  TableHeader,
  TableRow,
} from "@/components/ui/table";
import { DataTable } from "@/components/ui/data-table";
import { useToast } from "@/components/ui/toast";
import {
  useAdminUser,
  useAdminUserLoginHistory,
  useAdminUserSessions,
  useForceAdminUserPasswordChange,
  useResetAdminUserPassword,
  useRevokeAdminUserSession,
  useUpdateAdminUser,
} from "@/hooks/use-admin";
import { userStatusLabels } from "@/lib/admin-labels";
import { ApiError } from "@/lib/api/client";
import { PERMISSIONS } from "@/lib/auth/permissions";
import { formatDateTime } from "@/lib/date";
import { UserStatus } from "@/types/admin";
import type { UserDetail } from "@/types/admin";
import { AdminPagination } from "@/components/admin/admin-pagination";

function AdminUserDetailLoaded({ user, id }: { user: UserDetail; id: string }) {

  const { toast } = useToast();
  const { data: sessions, isLoading: sessionsLoading } = useAdminUserSessions(id);
  const [historyPage, setHistoryPage] = useState(1);
  const { data: loginHistory, isLoading: historyLoading } = useAdminUserLoginHistory(id, historyPage);

  const updateUser = useUpdateAdminUser(id);
  const resetPassword = useResetAdminUserPassword(id);
  const forcePasswordChange = useForceAdminUserPasswordChange(id);
  const revokeSession = useRevokeAdminUserSession(id);

  const [firstName, setFirstName] = useState(user.firstName);
  const [lastName, setLastName] = useState(user.lastName);
  const [status, setStatus] = useState(String(user.status));
  const [preferredLanguage, setPreferredLanguage] = useState(user.preferredLanguage);
  const [timeZone, setTimeZone] = useState(user.timeZone);
  const [profileError, setProfileError] = useState<string | null>(null);

  const [resetDrawerOpen, setResetDrawerOpen] = useState(false);
  const [newPassword, setNewPassword] = useState("");
  const [resetError, setResetError] = useState<string | null>(null);

  const [lockConfirmOpen, setLockConfirmOpen] = useState(false);
  const [revokeSessionId, setRevokeSessionId] = useState<string | null>(null);

  const isLocked = user.status === UserStatus.Locked;

  async function handleProfileSave(e: React.FormEvent) {
    e.preventDefault();
    setProfileError(null);
    try {
      await updateUser.mutateAsync({
        firstName,
        lastName,
        status: Number(status) as UserStatus,
        preferredLanguage,
        timeZone,
        avatarUrl: user?.avatarUrl,
      });
      toast({ title: "Profil güncellendi", tone: "success" });
    } catch (err) {
      setProfileError(err instanceof ApiError ? err.message : "Güncelleme başarısız");
    }
  }

  async function toggleLock() {
    const newStatus = isLocked ? UserStatus.Active : UserStatus.Locked;
    await updateUser.mutateAsync({
      firstName: user!.firstName,
      lastName: user!.lastName,
      status: newStatus,
      preferredLanguage: user!.preferredLanguage,
      timeZone: user!.timeZone,
      avatarUrl: user!.avatarUrl,
    });
    toast({
      title: newStatus === UserStatus.Locked ? "Hesap kilitlendi" : "Hesap kilidi açıldı",
      tone: "success",
    });
    setLockConfirmOpen(false);
  }

  return (
    <DetailLayout
      title={`${user.firstName} ${user.lastName}`}
      description={user.email}
      breadcrumbs={[
        { label: "Yönetim", href: "/admin" },
        { label: "Kullanıcılar", href: "/admin/users" },
        { label: user.email },
      ]}
      headerMeta={
        <>
          <Badge variant={user.status === UserStatus.Active ? "default" : "secondary"}>
            {userStatusLabels[user.status]}
          </Badge>
          {user.mustChangePassword ? (
            <Badge variant="destructive">Parola değişimi gerekli</Badge>
          ) : null}
        </>
      }
      actions={
        <PageActions>
          <PermissionButton
            permission={PERMISSIONS.admin.usersUpdate}
            variant="outline"
            onClick={() => setResetDrawerOpen(true)}
          >
            Parola Sıfırla
          </PermissionButton>
          <PermissionButton
            permission={PERMISSIONS.admin.usersUpdate}
            variant="outline"
            disabled={forcePasswordChange.isPending}
            onClick={async () => {
              await forcePasswordChange.mutateAsync();
              toast({ title: "Parola değişimi zorunlu kılındı", tone: "success" });
            }}
          >
            Parola Değişimi Zorla
          </PermissionButton>
          <PermissionButton
            permission={PERMISSIONS.admin.usersUpdate}
            variant={isLocked ? "default" : "destructive"}
            onClick={() => setLockConfirmOpen(true)}
          >
            {isLocked ? "Kilidi Aç" : "Hesabı Kilitle"}
          </PermissionButton>
        </PageActions>
      }
    >
      <Tabs defaultValue="profile">
        <TabsList>
          <TabsTrigger value="profile">Profil</TabsTrigger>
          <TabsTrigger value="sessions">Oturumlar</TabsTrigger>
          <TabsTrigger value="history">Giriş Geçmişi</TabsTrigger>
        </TabsList>

        <TabsContent value="profile" className="mt-4">
          <DashboardWidget title="Profil Düzenle">
            <form className="grid gap-4" onSubmit={(e) => void handleProfileSave(e)}>
              {profileError ? <FieldMessage tone="error">{profileError}</FieldMessage> : null}
              <div className="grid gap-4 sm:grid-cols-2">
                <div className="space-y-2">
                  <Label htmlFor="firstName">Ad</Label>
                  <Input id="firstName" value={firstName} onChange={(e) => setFirstName(e.target.value)} />
                </div>
                <div className="space-y-2">
                  <Label htmlFor="lastName">Soyad</Label>
                  <Input id="lastName" value={lastName} onChange={(e) => setLastName(e.target.value)} />
                </div>
              </div>
              <div className="grid gap-4 sm:grid-cols-2">
                <div className="space-y-2">
                  <Label htmlFor="status">Durum</Label>
                  <Select value={status} onValueChange={setStatus}>
                    <SelectTrigger id="status">
                      <SelectValue />
                    </SelectTrigger>
                    <SelectContent>
                      {Object.entries(userStatusLabels).map(([value, label]) => (
                        <SelectItem key={value} value={value}>
                          {label}
                        </SelectItem>
                      ))}
                    </SelectContent>
                  </Select>
                </div>
                <div className="space-y-2">
                  <Label htmlFor="language">Dil</Label>
                  <Input
                    id="language"
                    value={preferredLanguage}
                    onChange={(e) => setPreferredLanguage(e.target.value)}
                  />
                </div>
              </div>
              <div className="space-y-2">
                <Label htmlFor="timeZone">Saat Dilimi</Label>
                <Input id="timeZone" value={timeZone} onChange={(e) => setTimeZone(e.target.value)} />
              </div>
              {user.roles.length > 0 ? (
                <div>
                  <p className="text-sm font-medium text-muted-foreground">Roller</p>
                  <div className="mt-2 flex flex-wrap gap-2">
                    {user.roles.map((role) => (
                      <Badge key={role} variant="secondary">
                        {role}
                      </Badge>
                    ))}
                  </div>
                </div>
              ) : null}
              <div className="text-sm text-muted-foreground">
                Son giriş: {user.lastLoginAt ? formatDateTime(user.lastLoginAt) : "—"}
              </div>
              <PermissionButton permission={PERMISSIONS.admin.usersUpdate} type="submit" disabled={updateUser.isPending}>
                {updateUser.isPending ? "Kaydediliyor…" : "Kaydet"}
              </PermissionButton>
            </form>
          </DashboardWidget>
        </TabsContent>

        <TabsContent value="sessions" className="mt-4">
          <DashboardWidget title="Aktif Oturumlar">
            {sessionsLoading ? <PageSkeleton rows={3} /> : null}
            {!sessionsLoading && (!sessions || sessions.length === 0) ? (
              <EmptyState title="Oturum yok" description="Bu kullanıcıya ait aktif oturum bulunamadı." />
            ) : null}
            {!sessionsLoading && sessions && sessions.length > 0 ? (
              <DataTable>
                <TableHeader>
                  <TableRow>
                    <TableHead>IP Adresi</TableHead>
                    <TableHead>Tarayıcı</TableHead>
                    <TableHead>Başlangıç</TableHead>
                    <TableHead>Bitiş</TableHead>
                    <TableHead>Durum</TableHead>
                    <TableHead className="w-24" />
                  </TableRow>
                </TableHeader>
                <TableBody>
                  {sessions.map((session) => (
                    <TableRow key={session.id}>
                      <TableCell>{session.ipAddress ?? "—"}</TableCell>
                      <TableCell className="max-w-[200px] truncate text-muted-foreground">
                        {session.userAgent ?? "—"}
                      </TableCell>
                      <TableCell>{formatDateTime(session.startedAt)}</TableCell>
                      <TableCell>{formatDateTime(session.expiresAt)}</TableCell>
                      <TableCell>
                        <Badge variant={session.isActive ? "default" : "secondary"}>
                          {session.isActive ? "Aktif" : "Sona erdi"}
                        </Badge>
                      </TableCell>
                      <TableCell>
                        {session.isActive ? (
                          <PermissionButton
                            permission={PERMISSIONS.admin.usersUpdate}
                            variant="ghost"
                            size="sm"
                            onClick={() => setRevokeSessionId(session.id)}
                          >
                            Sonlandır
                          </PermissionButton>
                        ) : null}
                      </TableCell>
                    </TableRow>
                  ))}
                </TableBody>
              </DataTable>
            ) : null}
          </DashboardWidget>
        </TabsContent>

        <TabsContent value="history" className="mt-4">
          <DashboardWidget title="Giriş Geçmişi">
            {historyLoading ? <PageSkeleton rows={4} /> : null}
            {!historyLoading && loginHistory?.items.length === 0 ? (
              <EmptyState title="Kayıt yok" description="Giriş geçmişi bulunamadı." />
            ) : null}
            {!historyLoading && loginHistory && loginHistory.items.length > 0 ? (
              <>
                <DataTable>
                  <TableHeader>
                    <TableRow>
                      <TableHead>Tarih</TableHead>
                      <TableHead>Sonuç</TableHead>
                      <TableHead>IP Adresi</TableHead>
                      <TableHead>Not</TableHead>
                    </TableRow>
                  </TableHeader>
                  <TableBody>
                    {loginHistory.items.map((entry) => (
                      <TableRow key={entry.id}>
                        <TableCell>{formatDateTime(entry.occurredAt)}</TableCell>
                        <TableCell>
                          <Badge variant={entry.succeeded ? "default" : "destructive"}>
                            {entry.succeeded ? "Başarılı" : "Başarısız"}
                          </Badge>
                        </TableCell>
                        <TableCell>{entry.ipAddress ?? "—"}</TableCell>
                        <TableCell className="text-muted-foreground">
                          {entry.failureReason ?? "—"}
                        </TableCell>
                      </TableRow>
                    ))}
                  </TableBody>
                </DataTable>
                <AdminPagination data={loginHistory} onPageChange={setHistoryPage} />
              </>
            ) : null}
          </DashboardWidget>
        </TabsContent>
      </Tabs>

      <Drawer open={resetDrawerOpen} onOpenChange={setResetDrawerOpen}>
        <DrawerContent>
          <DrawerHeader>
            <DrawerTitle>Parola Sıfırla</DrawerTitle>
            <DrawerDescription>
              {user.email} için yeni bir parola belirleyin.
            </DrawerDescription>
          </DrawerHeader>
          <DrawerBody>
            {resetError ? <FieldMessage tone="error">{resetError}</FieldMessage> : null}
            <div className="space-y-2">
              <Label htmlFor="newPassword">Yeni Parola</Label>
              <Input
                id="newPassword"
                type="password"
                minLength={8}
                value={newPassword}
                onChange={(e) => setNewPassword(e.target.value)}
              />
            </div>
          </DrawerBody>
          <DrawerFooter className="flex gap-2">
            <Button variant="outline" onClick={() => setResetDrawerOpen(false)}>
              İptal
            </Button>
            <Button
              disabled={resetPassword.isPending || newPassword.length < 8}
              onClick={async () => {
                setResetError(null);
                try {
                  await resetPassword.mutateAsync(newPassword);
                  toast({ title: "Parola sıfırlandı", tone: "success" });
                  setResetDrawerOpen(false);
                  setNewPassword("");
                } catch (err) {
                  setResetError(err instanceof ApiError ? err.message : "Sıfırlama başarısız");
                }
              }}
            >
              Sıfırla
            </Button>
          </DrawerFooter>
        </DrawerContent>
      </Drawer>

      <ConfirmDialog
        open={lockConfirmOpen}
        onOpenChange={setLockConfirmOpen}
        title={isLocked ? "Hesabın kilidini aç" : "Hesabı kilitle"}
        description={
          isLocked
            ? "Kullanıcı tekrar giriş yapabilecek."
            : "Kullanıcı giriş yapamayacak, mevcut oturumlar etkilenebilir."
        }
        confirmVariant={isLocked ? "default" : "destructive"}
        confirmLabel={isLocked ? "Kilidi Aç" : "Kilitle"}
        onConfirm={toggleLock}
      />

      <ConfirmDialog
        open={Boolean(revokeSessionId)}
        onOpenChange={(o) => !o && setRevokeSessionId(null)}
        title="Oturumu sonlandır"
        description="Bu oturum anında kapatılacak."
        confirmVariant="destructive"
        confirmLabel="Sonlandır"
        onConfirm={async () => {
          if (!revokeSessionId) return;
          await revokeSession.mutateAsync(revokeSessionId);
          toast({ title: "Oturum sonlandırıldı", tone: "success" });
          setRevokeSessionId(null);
        }}
      />
    </DetailLayout>
  );
}

export default function AdminUserDetailPage() {
  const params = useParams<{ id: string }>();
  const id = params.id;
  const { data: user, isLoading, isError, error, refetch } = useAdminUser(id);

  if (isLoading) return <PageSkeleton rows={6} />;

  if (isError || !user) {
    return (
      <ErrorState
        title="Kullanıcı bulunamadı"
        message={error instanceof Error ? error.message : "Kullanıcı yüklenemedi."}
        onRetry={() => void refetch()}
      />
    );
  }

  return <AdminUserDetailLoaded key={user.id} user={user} id={id} />;
}
