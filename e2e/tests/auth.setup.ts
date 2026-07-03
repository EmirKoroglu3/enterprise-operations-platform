import { test as setup } from "@playwright/test";

import { loginViaApi } from "../helpers/api";
import { persistAuthStorageState } from "../helpers/storage-state";

setup("authenticate admin session @flow:Login / Logout", async ({ request }) => {
  const auth = await loginViaApi(request);
  persistAuthStorageState(auth);
});
