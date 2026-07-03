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
import { useToast } from "@/components/ui/toast";
import { useCreateAdminUser } from "@/hooks/use-admin";
import { userStatusLabels } from "@/lib/admin-labels";
import { ApiError } from "@/lib/api/client";
import { UserStatus } from "@/types/admin";

export default function AdminNewUserPage() {
  const router = useRouter();
  const createUser = useCreateAdminUser();
  const { toast } = useToast();

  const [email, setEmail] = useState("");
  const [firstName, setFirstName] = useState("");
  const [lastName, setLastName] = useState("");
  const [password, setPassword] = useState("");
  const [status, setStatus] = useState<string>(String(UserStatus.Active));
  const [error, setError] = useState<string | null>(null);

  async function handleSubmit(e: React.FormEvent) {
    e.preventDefault();
    setError(null);
    try {
      const id = await createUser.mutateAsync({
        email,
        firstName,
        lastName,
        password,
        status: Number(status) as UserStatus,
      });
      toast({ title: "Kullanıcı oluşturuldu", tone: "success" });
      router.push(`/admin/users/${id}`);
    } catch (err) {
      setError(err instanceof ApiError ? err.message : "Oluşturma başarısız");
    }
  }

  return (
    <DetailLayout
      title="Yeni Kullanıcı"
      description="Yeni bir platform kullanıcısı oluşturun"
      breadcrumbs={[
        { label: "Yönetim", href: "/admin" },
        { label: "Kullanıcılar", href: "/admin/users" },
        { label: "Yeni Kullanıcı" },
      ]}
      maxWidth="7xl"
    >
      <FormLayout
        actions={
          <>
            <Button variant="outline" asChild>
              <Link href="/admin/users">İptal</Link>
            </Button>
            <Button type="submit" form="create-user-form" disabled={createUser.isPending}>
              {createUser.isPending ? "Kaydediliyor…" : "Oluştur"}
            </Button>
          </>
        }
      >
        <form id="create-user-form" onSubmit={(e) => void handleSubmit(e)}>
          <FormSection title="Hesap Bilgileri" description="Temel kullanıcı bilgileri ve başlangıç parolası">
            {error ? <FieldMessage tone="error">{error}</FieldMessage> : null}
            <div className="space-y-2">
              <Label htmlFor="email">E-posta</Label>
              <Input
                id="email"
                type="email"
                required
                value={email}
                onChange={(e) => setEmail(e.target.value)}
                placeholder="ornek@sirket.com"
              />
            </div>
            <div className="grid gap-4 sm:grid-cols-2">
              <div className="space-y-2">
                <Label htmlFor="firstName">Ad</Label>
                <Input
                  id="firstName"
                  required
                  value={firstName}
                  onChange={(e) => setFirstName(e.target.value)}
                />
              </div>
              <div className="space-y-2">
                <Label htmlFor="lastName">Soyad</Label>
                <Input
                  id="lastName"
                  required
                  value={lastName}
                  onChange={(e) => setLastName(e.target.value)}
                />
              </div>
            </div>
            <div className="space-y-2">
              <Label htmlFor="password">Parola</Label>
              <Input
                id="password"
                type="password"
                required
                minLength={8}
                value={password}
                onChange={(e) => setPassword(e.target.value)}
              />
            </div>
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
          </FormSection>
        </form>
      </FormLayout>
    </DetailLayout>
  );
}
