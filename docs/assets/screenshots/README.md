# Screenshot assets

Add PNG screenshots here for the root README (see `e2e/tests/screenshots.readme.spec.ts` to regenerate):

```bash
# Requires Docker stack (postgres, redis, api) and Next.js on :3000
cd e2e
npx playwright test screenshots.readme.spec.ts --project=chromium
```

Suggested filenames:

- `dashboard-executive.png`
- `meetings-list.png`
- `workflow-designer.png`
- `admin-users.png`
