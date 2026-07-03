const TOKEN_STORAGE_KEY = "eop.session.tokens";

export type SessionTokens = {
  accessToken: string;
  refreshToken: string;
};

function canUseSessionStorage(): boolean {
  return typeof window !== "undefined" && typeof sessionStorage !== "undefined";
}

export const tokenStorage = {
  get(): SessionTokens | null {
    if (!canUseSessionStorage()) return null;
    const raw = sessionStorage.getItem(TOKEN_STORAGE_KEY);
    if (!raw) return null;
    try {
      return JSON.parse(raw) as SessionTokens;
    } catch {
      return null;
    }
  },

  set(tokens: SessionTokens): void {
    if (!canUseSessionStorage()) return;
    sessionStorage.setItem(TOKEN_STORAGE_KEY, JSON.stringify(tokens));
  },

  clear(): void {
    if (!canUseSessionStorage()) return;
    sessionStorage.removeItem(TOKEN_STORAGE_KEY);
  },
};
