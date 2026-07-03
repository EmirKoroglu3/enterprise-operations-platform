"use client";

import { useState } from "react";

import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/components/ui/select";
import {
  Table,
  TableBody,
  TableCell,
  TableHead,
  TableHeader,
  TableRow,
} from "@/components/ui/table";
import { Tabs, TabsContent, TabsList, TabsTrigger } from "@/components/ui/tabs";
import {
  useDepartments,
  useParticipantMutations,
  useParticipants,
  useUsers,
} from "@/hooks/use-meetings";
import {
  attendanceRequirementLabels,
  invitationStatusLabels,
  participantRoleLabels,
  participantSourceLabels,
} from "@/lib/meeting-labels";
import {
  AttendanceRequirement,
  InvitationStatus,
  ParticipantRole,
  ParticipantSource,
} from "@/types/meetings";

type ParticipantPanelProps = {
  meetingId: string;
  readOnly?: boolean;
};

export function ParticipantPanel({
  meetingId,
  readOnly = false,
}: ParticipantPanelProps) {
  const { data: participants, isLoading } = useParticipants(meetingId);
  const mutations = useParticipantMutations(meetingId);
  const usersQuery = useUsers();
  const departmentsQuery = useDepartments();

  const [userId, setUserId] = useState("");
  const [departmentId, setDepartmentId] = useState("");
  const [externalEmail, setExternalEmail] = useState("");
  const [externalName, setExternalName] = useState("");
  const [role, setRole] = useState(String(ParticipantRole.Participant));
  const [requirement, setRequirement] = useState(
    String(AttendanceRequirement.Optional),
  );
  const [error, setError] = useState<string | null>(null);

  function participantDisplayName(p: NonNullable<typeof participants>[number]) {
    if (p.source === ParticipantSource.External) {
      return p.externalName || p.externalEmail || "Harici";
    }
    if (p.source === ParticipantSource.User && p.userId) {
      const user = usersQuery.data?.items.find((u) => u.id === p.userId);
      if (user) return `${user.firstName} ${user.lastName}`;
      return p.userId.slice(0, 8);
    }
    if (p.source === ParticipantSource.Department && p.departmentId) {
      const dept = departmentsQuery.data?.items.find(
        (d) => d.id === p.departmentId,
      );
      return dept?.name ?? p.departmentId.slice(0, 8);
    }
    return "Katılımcı";
  }

  if (isLoading) {
    return <p className="text-sm text-muted-foreground">Yükleniyor...</p>;
  }

  return (
    <div className="space-y-6">
      {!readOnly && (
        <Tabs defaultValue="user">
          <TabsList>
            <TabsTrigger value="user">Kullanıcı</TabsTrigger>
            <TabsTrigger value="department">Departman</TabsTrigger>
            <TabsTrigger value="external">Harici</TabsTrigger>
          </TabsList>

          <TabsContent value="user" className="space-y-4">
            <div className="grid gap-4 md:grid-cols-2">
              <div className="space-y-2">
                <Label>Kullanıcı</Label>
                <Select value={userId} onValueChange={setUserId}>
                  <SelectTrigger>
                    <SelectValue placeholder="Kullanıcı seçin" />
                  </SelectTrigger>
                  <SelectContent>
                    {usersQuery.data?.items.map((u) => (
                      <SelectItem key={u.id} value={u.id}>
                        {u.firstName} {u.lastName} ({u.email})
                      </SelectItem>
                    ))}
                  </SelectContent>
                </Select>
              </div>
              <RoleFields
                role={role}
                setRole={setRole}
                requirement={requirement}
                setRequirement={setRequirement}
              />
            </div>
            <Button
              type="button"
              disabled={!userId || mutations.addUser.isPending}
              onClick={async () => {
                setError(null);
                try {
                  await mutations.addUser.mutateAsync({
                    userId,
                    role: Number(role) as ParticipantRole,
                    attendanceRequirement: Number(
                      requirement,
                    ) as AttendanceRequirement,
                  });
                  setUserId("");
                } catch (e) {
                  setError(e instanceof Error ? e.message : "Hata oluştu");
                }
              }}
            >
              Kullanıcı Ekle
            </Button>
          </TabsContent>

          <TabsContent value="department" className="space-y-4">
            <div className="grid gap-4 md:grid-cols-2">
              <div className="space-y-2">
                <Label>Departman</Label>
                <Select value={departmentId} onValueChange={setDepartmentId}>
                  <SelectTrigger>
                    <SelectValue placeholder="Departman seçin" />
                  </SelectTrigger>
                  <SelectContent>
                    {departmentsQuery.data?.items.map((d) => (
                      <SelectItem key={d.id} value={d.id}>
                        {d.name}
                      </SelectItem>
                    ))}
                  </SelectContent>
                </Select>
              </div>
              <RoleFields
                role={role}
                setRole={setRole}
                requirement={requirement}
                setRequirement={setRequirement}
              />
            </div>
            <Button
              type="button"
              disabled={!departmentId || mutations.addDepartment.isPending}
              onClick={async () => {
                setError(null);
                try {
                  await mutations.addDepartment.mutateAsync({
                    departmentId,
                    role: Number(role) as ParticipantRole,
                    attendanceRequirement: Number(
                      requirement,
                    ) as AttendanceRequirement,
                  });
                  setDepartmentId("");
                } catch (e) {
                  setError(e instanceof Error ? e.message : "Hata oluştu");
                }
              }}
            >
              Departman Ekle
            </Button>
          </TabsContent>

          <TabsContent value="external" className="space-y-4">
            <div className="grid gap-4 md:grid-cols-2">
              <div className="space-y-2">
                <Label htmlFor="externalEmail">E-posta</Label>
                <Input
                  id="externalEmail"
                  type="email"
                  value={externalEmail}
                  onChange={(e) => setExternalEmail(e.target.value)}
                />
              </div>
              <div className="space-y-2">
                <Label htmlFor="externalName">Ad</Label>
                <Input
                  id="externalName"
                  value={externalName}
                  onChange={(e) => setExternalName(e.target.value)}
                />
              </div>
              <RoleFields
                role={role}
                setRole={setRole}
                requirement={requirement}
                setRequirement={setRequirement}
              />
            </div>
            <Button
              type="button"
              disabled={!externalEmail || mutations.addExternal.isPending}
              onClick={async () => {
                setError(null);
                try {
                  await mutations.addExternal.mutateAsync({
                    email: externalEmail,
                    name: externalName || undefined,
                    role: Number(role) as ParticipantRole,
                    attendanceRequirement: Number(
                      requirement,
                    ) as AttendanceRequirement,
                  });
                  setExternalEmail("");
                  setExternalName("");
                } catch (e) {
                  setError(e instanceof Error ? e.message : "Hata oluştu");
                }
              }}
            >
              Harici Katılımcı Ekle
            </Button>
          </TabsContent>
        </Tabs>
      )}

      {error && <p className="text-sm text-destructive">{error}</p>}

      <Table>
        <TableHeader>
          <TableRow>
            <TableHead>Ad</TableHead>
            <TableHead>Kaynak</TableHead>
            <TableHead>Rol</TableHead>
            <TableHead>Katılım</TableHead>
            <TableHead>Davet</TableHead>
            <TableHead className="text-right">İşlemler</TableHead>
          </TableRow>
        </TableHeader>
        <TableBody>
          {participants?.length === 0 && (
            <TableRow>
              <TableCell colSpan={6} className="text-center text-muted-foreground">
                Henüz katılımcı yok
              </TableCell>
            </TableRow>
          )}
          {participants?.map((p) => (
            <TableRow key={p.id}>
              <TableCell className="font-medium">
                {participantDisplayName(p)}
              </TableCell>
              <TableCell>
                <Badge variant="outline">
                  {participantSourceLabels[p.source]}
                </Badge>
              </TableCell>
              <TableCell>{participantRoleLabels[p.role]}</TableCell>
              <TableCell>
                {attendanceRequirementLabels[p.attendanceRequirement]}
              </TableCell>
              <TableCell>
                {invitationStatusLabels[p.invitationStatus]}
              </TableCell>
              <TableCell className="text-right">
                <div className="flex flex-wrap justify-end gap-1">
                  <Button
                    size="sm"
                    variant="outline"
                    disabled={mutations.respond.isPending}
                    onClick={() =>
                      mutations.respond.mutate({
                        participantId: p.id,
                        status: InvitationStatus.Accepted,
                      })
                    }
                  >
                    Kabul
                  </Button>
                  <Button
                    size="sm"
                    variant="outline"
                    disabled={mutations.checkIn.isPending}
                    onClick={() => mutations.checkIn.mutate(p.id)}
                  >
                    Check-in
                  </Button>
                  {!readOnly && (
                    <Button
                      size="sm"
                      variant="ghost"
                      disabled={mutations.remove.isPending}
                      onClick={() => mutations.remove.mutate(p.id)}
                    >
                      Kaldır
                    </Button>
                  )}
                </div>
              </TableCell>
            </TableRow>
          ))}
        </TableBody>
      </Table>
    </div>
  );
}

function RoleFields({
  role,
  setRole,
  requirement,
  setRequirement,
}: {
  role: string;
  setRole: (v: string) => void;
  requirement: string;
  setRequirement: (v: string) => void;
}) {
  return (
    <>
      <div className="space-y-2">
        <Label>Rol</Label>
        <Select value={role} onValueChange={setRole}>
          <SelectTrigger>
            <SelectValue />
          </SelectTrigger>
          <SelectContent>
            {Object.entries(participantRoleLabels).map(([k, label]) => (
              <SelectItem key={k} value={k}>
                {label}
              </SelectItem>
            ))}
          </SelectContent>
        </Select>
      </div>
      <div className="space-y-2">
        <Label>Katılım Zorunluluğu</Label>
        <Select value={requirement} onValueChange={setRequirement}>
          <SelectTrigger>
            <SelectValue />
          </SelectTrigger>
          <SelectContent>
            {Object.entries(attendanceRequirementLabels).map(([k, label]) => (
              <SelectItem key={k} value={k}>
                {label}
              </SelectItem>
            ))}
          </SelectContent>
        </Select>
      </div>
    </>
  );
}
