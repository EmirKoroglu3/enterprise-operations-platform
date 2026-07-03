"use client";

import { useRouter } from "next/navigation";
import { useEffect, useState } from "react";

import { FormActions } from "@/components/layout/form-actions";
import { FormLayout, FormSection } from "@/components/layout/form-layout";
import { Button } from "@/components/ui/button";
import { DashboardWidget } from "@/components/ui/dashboard-widget";
import { FieldMessage } from "@/components/ui/field-message";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { login } from "@/lib/api/auth";
import { ApiError } from "@/lib/api/client";
import { APP_NAME } from "@/lib/constants";
import { useAuthStore } from "@/stores/auth-store";

export default function LoginPage() {
  const router = useRouter();
  const setSession = useAuthStore((s) => s.setSession);
  const isAuthenticated = useAuthStore((s) => s.isAuthenticated);

  const [email, setEmail] = useState(
    process.env.NODE_ENV === "development" ? "admin@eop.local" : "",
  );
  const [password, setPassword] = useState(
    process.env.NODE_ENV === "development" ? "Admin123!" : "",
  );
  const [tenantSlug, setTenantSlug] = useState("default");
  const [error, setError] = useState<string | null>(null);
  const [loading, setLoading] = useState(false);

  useEffect(() => {
    if (isAuthenticated) {
      router.replace("/dashboard");
    }
  }, [isAuthenticated, router]);

  if (isAuthenticated) {
    return null;
  }

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setError(null);
    setLoading(true);

    try {
      const response = await login({ email, password, tenantSlug });
      setSession(response, tenantSlug);
      router.push("/dashboard");
    } catch (err) {
      setError(
        err instanceof ApiError ? err.message : "Giriş başarısız oldu.",
      );
    } finally {
      setLoading(false);
    }
  };

  return (
    <main className="app-canvas flex min-h-screen items-center justify-center p-4">
      <DashboardWidget
        title={APP_NAME}
        description="Enterprise Operations Platform"
        className="w-full max-w-md border-border/60 glass-panel"
      >
        <form onSubmit={handleSubmit}>
          <FormLayout
            actions={
              <FormActions>
                <Button type="submit" className="w-full sm:w-auto" disabled={loading}>
                  {loading ? "Giriş yapılıyor..." : "Giriş Yap"}
                </Button>
              </FormActions>
            }
          >
            <FormSection title="Oturum Aç">
              <div className="space-y-2">
                <Label htmlFor="email">E-posta</Label>
                <Input
                  id="email"
                  type="email"
                  value={email}
                  onChange={(e) => setEmail(e.target.value)}
                  required
                />
              </div>
              <div className="space-y-2">
                <Label htmlFor="password">Şifre</Label>
                <Input
                  id="password"
                  type="password"
                  value={password}
                  onChange={(e) => setPassword(e.target.value)}
                  required
                />
              </div>
              <div className="space-y-2">
                <Label htmlFor="tenantSlug">Tenant</Label>
                <Input
                  id="tenantSlug"
                  value={tenantSlug}
                  onChange={(e) => setTenantSlug(e.target.value)}
                  required
                />
              </div>
              {error && <FieldMessage tone="error">{error}</FieldMessage>}
            </FormSection>
          </FormLayout>
        </form>
      </DashboardWidget>
    </main>
  );
}
