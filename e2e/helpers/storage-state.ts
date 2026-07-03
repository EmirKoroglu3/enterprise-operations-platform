import { mkdirSync, writeFileSync } from "fs";
import { dirname, join } from "path";

import type { AuthTokenResponse } from "./api";
import { e2eEnv } from "./env";

export function buildAuthStorageState(
  auth: AuthTokenResponse,
  tenantSlug: string = e2eEnv.tenantSlug,
  baseUrl: string = e2eEnv.baseUrl,
) {
  const origin = new URL(baseUrl).origin;

  return {
    cookies: [],
    origins: [
      {
        origin,
        localStorage: [
          {
            name: "eop-auth",
            value: JSON.stringify({
              state: {
                accessTokenExpiresAt: auth.accessTokenExpiresAt,
                userId: auth.userId,
                tenantId: auth.tenantId,
                tenantSlug,
                email: auth.email,
                roles: auth.roles,
                permissions: auth.permissions,
                isAuthenticated: true,
              },
              version: 0,
            }),
          },
        ],
        sessionStorage: [
          {
            name: "eop.session.tokens",
            value: JSON.stringify({
              accessToken: auth.accessToken,
              refreshToken: auth.refreshToken,
            }),
          },
        ],
      },
    ],
  };
}

export function persistAuthStorageState(
  auth: AuthTokenResponse,
  filePath = join("playwright", ".auth", "admin.json"),
): void {
  mkdirSync(dirname(filePath), { recursive: true });
  writeFileSync(filePath, JSON.stringify(buildAuthStorageState(auth), null, 2));
  writeFileSync(
    join(dirname(filePath), "session.json"),
    JSON.stringify({ ...auth, tenantSlug: e2eEnv.tenantSlug }, null, 2),
  );
}
