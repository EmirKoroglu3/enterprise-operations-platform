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
import { useAdminTenants, useCreateAdminTenant } from "@/hooks/use-admin";
import { tenantPlanLabels } from "@/lib/admin-labels";
import { ApiError } from "@/lib/api/client";
import { TenantPlanType } from "@/types/admin";

export default function AdminNewTenantPage() {
  const router = useRouter();
  const createTenant = useCreateAdminTenant();
  const { data: tenants } = useAdminTenants(1);
  const { toast } = useToast();

  const [name, setName] = useState("");
  const [slug, setSlug] = useState("");
  const [planType, setPlanType] = useState<string>(String(TenantPlanType.Standard));
  const [parentTenantId, setParentTenantId] = useState<string>("");
  const [error, setError] = useState<string | null>(null);

  async function handleSubmit(e: React.FormEvent) {
    e.preventDefault();
    setError(null);
    try {
      const id = await createTenant.mutateAsync({
        name,
        slug,
        planType: Number(planType) as TenantPlanType,
        parentTenantId: parentTenantId || null,
      });
      toast({ title: "Kiracı oluşturuldu", tone: "success" });
      router.push(`/admin/tenants/${id}`);
    } catch (err) {
      setError(err instanceof ApiError ? err.message : "Oluşturma başarısız");
    }
  }

  return (
    <DetailLayout
      title="Yeni Kiracı"
      description="Yeni bir tenant kaydı oluşturun"
      breadcrumbs={[
        { label: "Yönetim", href: "/admin" },
        { label: "Kiracılar", href: "/admin/tenants" },
        { label: "Yeni Kiracı" },
      ]}
      maxWidth="7xl"
    >
      <FormLayout
        actions={
          <>
            <Button variant="outline" asChild>
              <Link href="/admin/tenants">İptal</Link>
            </Button>
            <Button type="submit" form="create-tenant-form" disabled={createTenant.isPending}>
              {createTenant.isPending ? "Kaydediliyor…" : "Oluştur"}
            </Button>
          </>
        }
      >
        <form id="create-tenant-form" onSubmit={(e) => void handleSubmit(e)}>
          <FormSection title="Kiracı Bilgileri">
            {error ? <FieldMessage tone="error">{error}</FieldMessage> : null}
            <div className="space-y-2">
              <Label htmlFor="name">Ad</Label>
              <Input id="name" required value={name} onChange={(e) => setName(e.target.value)} />
            </div>
            <div className="space-y-2">
              <Label htmlFor="slug">Slug</Label>
              <Input
                id="slug"
                required
                value={slug}
                onChange={(e) => setSlug(e.target.value.toLowerCase().replace(/\s+/g, "-"))}
                placeholder="ornek-sirket"
              />
            </div>
            <div className="space-y-2">
              <Label htmlFor="planType">Plan</Label>
              <Select value={planType} onValueChange={setPlanType}>
                <SelectTrigger id="planType">
                  <SelectValue />
                </SelectTrigger>
                <SelectContent>
                  {Object.entries(tenantPlanLabels).map(([value, label]) => (
                    <SelectItem key={value} value={value}>
                      {label}
                    </SelectItem>
                  ))}
                </SelectContent>
              </Select>
            </div>
            <div className="space-y-2">
              <Label htmlFor="parentTenant">Üst Kiracı (isteğe bağlı)</Label>
              <Select value={parentTenantId || "__none__"} onValueChange={(v) => setParentTenantId(v === "__none__" ? "" : v)}>
                <SelectTrigger id="parentTenant">
                  <SelectValue placeholder="Seçin" />
                </SelectTrigger>
                <SelectContent>
                  <SelectItem value="__none__">Yok</SelectItem>
                  {tenants?.items.map((t) => (
                    <SelectItem key={t.id} value={t.id}>
                      {t.name}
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
