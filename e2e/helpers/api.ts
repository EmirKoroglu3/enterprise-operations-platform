import type { APIRequestContext } from "@playwright/test";

import { e2eEnv } from "./env";

export type AuthTokenResponse = {
  accessToken: string;
  refreshToken: string;
  accessTokenExpiresAt: string;
  userId: string;
  tenantId: string;
  email: string;
  roles: string[];
  permissions: string[];
};

export async function waitForApiHealthy(
  request: APIRequestContext,
  timeoutMs = 120_000,
): Promise<void> {
  const started = Date.now();
  let lastError = "unknown";

  while (Date.now() - started < timeoutMs) {
    try {
      const res = await request.get(`${e2eEnv.apiUrl}/health`);
      if (res.ok()) return;
      lastError = `${res.status()} ${await res.text()}`;
    } catch (error) {
      lastError = error instanceof Error ? error.message : String(error);
    }
    await new Promise((r) => setTimeout(r, 2_000));
  }

  throw new Error(`API not healthy after ${timeoutMs}ms: ${lastError}`);
}

export async function waitForWebHealthy(
  request: APIRequestContext,
  timeoutMs = 180_000,
): Promise<void> {
  const started = Date.now();
  let lastError = "unknown";
  const url = `${e2eEnv.baseUrl.replace(/\/$/, "")}/login`;

  while (Date.now() - started < timeoutMs) {
    try {
      const res = await request.get(url, { timeout: 10_000 });
      if (res.ok()) return;
      lastError = `${res.status()}`;
    } catch (error) {
      lastError = error instanceof Error ? error.message : String(error);
    }
    await new Promise((r) => setTimeout(r, 3_000));
  }

  throw new Error(`Web not healthy after ${timeoutMs}ms: ${lastError}`);
}

export async function loginViaApi(
  request: APIRequestContext,
  overrides?: Partial<{
    email: string;
    password: string;
    tenantSlug: string;
  }>,
): Promise<AuthTokenResponse> {
  const res = await request.post(`${e2eEnv.apiUrl}/api/auth/login`, {
    data: {
      email: overrides?.email ?? e2eEnv.adminEmail,
      password: overrides?.password ?? e2eEnv.adminPassword,
      tenantSlug: overrides?.tenantSlug ?? e2eEnv.tenantSlug,
    },
  });

  if (!res.ok()) {
    throw new Error(`Login failed: ${res.status()} ${await res.text()}`);
  }

  return (await res.json()) as AuthTokenResponse;
}

export async function refreshViaApi(
  request: APIRequestContext,
  refreshToken: string,
  tenantId: string,
): Promise<AuthTokenResponse> {
  const res = await request.post(`${e2eEnv.apiUrl}/api/auth/refresh`, {
    data: { refreshToken, tenantId },
  });

  if (!res.ok()) {
    throw new Error(`Refresh failed: ${res.status()} ${await res.text()}`);
  }

  return (await res.json()) as AuthTokenResponse;
}

export async function logoutViaApi(
  request: APIRequestContext,
  refreshToken: string,
  accessToken: string,
): Promise<void> {
  const res = await request.post(`${e2eEnv.apiUrl}/api/auth/logout`, {
    data: { refreshToken },
    headers: { Authorization: `Bearer ${accessToken}` },
  });

  if (!res.ok()) {
    throw new Error(`Logout failed: ${res.status()} ${await res.text()}`);
  }
}

export function authHeaders(token: AuthTokenResponse): Record<string, string> {
  return {
    Authorization: `Bearer ${token.accessToken}`,
    "X-Tenant-Id": token.tenantId,
    "X-Tenant-Slug": e2eEnv.tenantSlug,
  };
}

export function uniqueSuffix(): string {
  return `${Date.now()}-${Math.random().toString(36).slice(2, 7)}`;
}
