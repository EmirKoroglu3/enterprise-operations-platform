import { create } from "zustand";
import { persist } from "zustand/middleware";

import { tokenStorage } from "@/lib/auth/token-storage";
import type { AuthTokenResponse } from "@/types/meetings";

type AuthState = {
  accessToken: string | null;
  refreshToken: string | null;
  accessTokenExpiresAt: string | null;
  userId: string | null;
  tenantId: string | null;
  tenantSlug: string;
  email: string | null;
  roles: string[];
  permissions: string[];
  isAuthenticated: boolean;
  setSession: (response: AuthTokenResponse, tenantSlug: string) => void;
  hydrateTokens: () => void;
  clearSession: () => void;
  hasPermission: (permission: string) => boolean;
  hasAnyPermission: (permissions: string[]) => boolean;
};

const initialState = {
  accessToken: null,
  refreshToken: null,
  accessTokenExpiresAt: null,
  userId: null,
  tenantId: null,
  tenantSlug: "default",
  email: null,
  roles: [],
  permissions: [],
  isAuthenticated: false,
};

export const useAuthStore = create<AuthState>()(
  persist(
    (set, get) => ({
      ...initialState,
      setSession: (response, tenantSlug) => {
        tokenStorage.set({
          accessToken: response.accessToken,
          refreshToken: response.refreshToken,
        });
        set({
          accessToken: response.accessToken,
          refreshToken: response.refreshToken,
          accessTokenExpiresAt: response.accessTokenExpiresAt,
          userId: response.userId,
          tenantId: response.tenantId,
          tenantSlug,
          email: response.email,
          roles: response.roles,
          permissions: response.permissions,
          isAuthenticated: true,
        });
      },
      hydrateTokens: () => {
        const tokens = tokenStorage.get();
        if (!tokens) {
          return;
        }
        set({
          accessToken: tokens.accessToken,
          refreshToken: tokens.refreshToken,
          isAuthenticated: true,
        });
      },
      clearSession: () => {
        tokenStorage.clear();
        set({ ...initialState, tenantSlug: "default" });
      },
      hasPermission: (permission) => get().permissions.includes(permission),
      hasAnyPermission: (permissions) =>
        permissions.some((permission) => get().permissions.includes(permission)),
    }),
    {
      name: "eop-auth",
      partialize: (state) => ({
        accessTokenExpiresAt: state.accessTokenExpiresAt,
        userId: state.userId,
        tenantId: state.tenantId,
        tenantSlug: state.tenantSlug,
        email: state.email,
        roles: state.roles,
        permissions: state.permissions,
        isAuthenticated: state.isAuthenticated,
      }),
      onRehydrateStorage: () => (state) => {
        state?.hydrateTokens();
      },
    },
  ),
);
