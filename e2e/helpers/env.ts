export const e2eEnv = {
  baseUrl: process.env.E2E_BASE_URL ?? "http://localhost:3000",
  apiUrl: process.env.E2E_API_URL ?? "http://localhost:5080",
  adminEmail: process.env.E2E_ADMIN_EMAIL ?? "admin@eop.local",
  adminPassword: process.env.E2E_ADMIN_PASSWORD ?? "Admin123!",
  tenantSlug: process.env.E2E_TENANT_SLUG ?? "default",
  wrongTenantSlug: process.env.E2E_WRONG_TENANT ?? "nonexistent-tenant",
};
