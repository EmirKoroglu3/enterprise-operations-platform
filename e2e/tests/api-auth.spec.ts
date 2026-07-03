import { expect, test } from "@playwright/test";

import {
  loginViaApi,
  logoutViaApi,
  refreshViaApi,
} from "../helpers/api";
import { e2eEnv } from "../helpers/env";

test.describe("Auth API", () => {
  test("refresh token rotation @flow:Refresh Token @flow:Success Flows", async ({ request }) => {
    const session = await loginViaApi(request);
    const refreshed = await refreshViaApi(request, session.refreshToken, session.tenantId);

    expect(refreshed.accessToken).toBeTruthy();
    expect(refreshed.refreshToken).toBeTruthy();
    expect(refreshed.refreshToken).not.toBe(session.refreshToken);
    expect(refreshed.email).toBe(e2eEnv.adminEmail);
  });

  test("logout revokes refresh token @flow:Refresh Token @flow:Login / Logout", async ({
    request,
  }) => {
    const session = await loginViaApi(request);
    await logoutViaApi(request, session.refreshToken, session.accessToken);

    const refreshRes = await request.post(`${e2eEnv.apiUrl}/api/auth/refresh`, {
      data: { refreshToken: session.refreshToken, tenantId: session.tenantId },
    });
    expect(refreshRes.status()).toBeGreaterThanOrEqual(400);
  });

  test("unauthorized API without token @flow:Unauthorized Access", async ({ request }) => {
    const res = await request.get(`${e2eEnv.apiUrl}/api/meetings?pageNumber=1&pageSize=10`);
    expect(res.status()).toBe(401);
  });
});
