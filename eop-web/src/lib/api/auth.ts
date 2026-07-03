import { apiClient } from "@/lib/api/client";
import type { AuthTokenResponse } from "@/types/meetings";

export type LoginPayload = {
  email: string;
  password: string;
  tenantSlug: string;
};

export async function login(payload: LoginPayload): Promise<AuthTokenResponse> {
  return apiClient<AuthTokenResponse>("/api/auth/login", {
    method: "POST",
    body: JSON.stringify({
      email: payload.email,
      password: payload.password,
      tenantSlug: payload.tenantSlug,
    }),
    skipAuth: true,
  });
}

export async function refreshSession(
  refreshToken: string,
  tenantId: string | null,
): Promise<AuthTokenResponse> {
  return apiClient<AuthTokenResponse>("/api/auth/refresh", {
    method: "POST",
    body: JSON.stringify({
      refreshToken,
      tenantId,
    }),
    skipAuth: true,
  });
}

export async function logout(refreshToken: string): Promise<void> {
  await apiClient<void>("/api/auth/logout", {
    method: "POST",
    body: JSON.stringify({ refreshToken }),
  });
}
