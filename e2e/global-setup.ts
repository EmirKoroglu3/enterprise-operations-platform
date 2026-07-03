import { request, type FullConfig } from "@playwright/test";

import { waitForApiHealthy } from "./helpers/api";

async function globalSetup(_config: FullConfig): Promise<void> {
  const api = await request.newContext();
  try {
    await waitForApiHealthy(api);
  } finally {
    await api.dispose();
  }
}

export default globalSetup;
