"use client";

import { useRouter } from "next/navigation";
import { useEffect, useSyncExternalStore } from "react";

import { PageSkeleton } from "@/components/ui/page-skeleton";
import { isSessionExpired, logoutSession } from "@/lib/api/client";
import { useAuthStore } from "@/stores/auth-store";

type AuthGuardProps = {
  children: React.ReactNode;
};

function subscribeToAuthHydration(onStoreChange: () => void) {
  const persist = useAuthStore.persist;
  if (!persist) {
    return () => undefined;
  }
  return persist.onFinishHydration(onStoreChange);
}

function getAuthHydratedSnapshot() {
  return useAuthStore.persist?.hasHydrated() ?? false;
}

function getAuthHydratedServerSnapshot() {
  return false;
}

export function AuthGuard({ children }: AuthGuardProps) {
  const router = useRouter();
  const isAuthenticated = useAuthStore((s) => s.isAuthenticated);
  const hydrated = useSyncExternalStore(
    subscribeToAuthHydration,
    getAuthHydratedSnapshot,
    getAuthHydratedServerSnapshot,
  );

  useEffect(() => {
    if (!hydrated) return;

    if (isSessionExpired()) {
      void logoutSession().finally(() => {
        router.replace("/login");
      });
      return;
    }

    if (!isAuthenticated) {
      router.replace("/login");
    }
  }, [hydrated, isAuthenticated, router]);

  if (!hydrated) {
    return <PageSkeleton />;
  }

  if (!isAuthenticated) {
    return null;
  }

  return <>{children}</>;
}
