"use client";

import Link from "next/link";
import { useRouter } from "next/navigation";
import { useState } from "react";

import { DetailLayout } from "@/components/layout/detail-layout";
import { FormLayout, FormSection } from "@/components/layout/form-layout";
import { Button } from "@/components/ui/button";
import { FieldMessage } from "@/components/ui/field-message";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/components/ui/select";
import { Textarea } from "@/components/ui/textarea";
import { useToast } from "@/components/ui/toast";
import { useCreateAdminRole } from "@/hooks/use-admin";
import { roleScopeLabels } from "@/lib/admin-labels";
import { ApiError } from "@/lib/api/client";
import { RoleScope } from "@/types/admin";

export default function AdminNewRolePage() {
  const router = useRouter();
  const createRole = useCreateAdminRole();
  const { toast } = useToast();

  const [name, setName] = useState("");
  const [description, setDescription] = useState("");
  const [scope, setScope] = useState<string>(String(RoleScope.TenantWide));
  const [error, setError] = useState<string | null>(null);

  async function handleSubmit(e: React.FormEvent) {
    e.preventDefault();
    setError(null);
    try {
      const id = await createRole.mutateAsync({
        name,
        description: description || null,
        scope: Number(scope) as RoleScope,
      });
      toast({ title: "Rol oluşturuldu", tone: "success" });
      router.push(`/admin/roles/${id}`);
    } catch (err) {
      setError(err instanceof ApiError ? err.message : "Oluşturma başarısız");
    }
  }

  return (
    <DetailLayout
      title="Yeni Rol"
      description="Yeni bir rol tanımı oluşturun, izinleri detay sayfasından atayın"
      breadcrumbs={[
        { label: "Yönetim", href: "/admin" },
        { label: "Roller", href: "/admin/roles" },
        { label: "Yeni Rol" },
      ]}
      maxWidth="7xl"
    >
      <FormLayout
        actions={
          <>
            <Button variant="outline" asChild>
              <Link href="/admin/roles">İptal</Link>
            </Button>
            <Button type="submit" form="create-role-form" disabled={createRole.isPending}>
              {createRole.isPending ? "Kaydediliyor…" : "Oluştur"}
            </Button>
          </>
        }
      >
        <form id="create-role-form" onSubmit={(e) => void handleSubmit(e)}>
          <FormSection title="Rol Bilgileri">
            {error ? <FieldMessage tone="error">{error}</FieldMessage> : null}
            <div className="space-y-2">
              <Label htmlFor="name">Rol Adı</Label>
              <Input id="name" required value={name} onChange={(e) => setName(e.target.value)} />
            </div>
            <div className="space-y-2">
              <Label htmlFor="description">Açıklama</Label>
              <Textarea
                id="description"
                value={description}
                onChange={(e) => setDescription(e.target.value)}
                rows={3}
              />
            </div>
            <div className="space-y-2">
              <Label htmlFor="scope">Kapsam</Label>
              <Select value={scope} onValueChange={setScope}>
                <SelectTrigger id="scope">
                  <SelectValue />
                </SelectTrigger>
                <SelectContent>
                  {Object.entries(roleScopeLabels).map(([value, label]) => (
                    <SelectItem key={value} value={value}>
                      {label}
                    </SelectItem>
                  ))}
                </SelectContent>
              </Select>
            </div>
          </FormSection>
        </form>
      </FormLayout>
    </DetailLayout>
  );
}
