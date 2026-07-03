import { tokenStorage } from "@/lib/auth/token-storage";
import { API_BASE_URL } from "@/lib/constants";
import { useAuthStore } from "@/stores/auth-store";

export type ApiErrorBody = {
  title?: string;
  detail?: string;
  status?: number;
  message?: string;
  Message?: string;
  code?: string;
  Code?: string;
  errors?: Record<string, string[]>;
  correlationId?: string;
};

export class ApiError extends Error {
  constructor(
    message: string,
    public readonly status: number,
    public readonly body?: ApiErrorBody,
  ) {
    super(message);
    this.name = "ApiError";
  }
}

export type ApiClientOptions = RequestInit & {
  correlationId?: string;
  skipAuth?: boolean;
  _retried?: boolean;
  timeoutMs?: number;
  responseType?: "json" | "blob" | "void";
};

const DEFAULT_TIMEOUT_MS = Number(process.env.NEXT_PUBLIC_API_TIMEOUT_MS ?? 30_000);

let refreshInFlight: Promise<boolean> | null = null;

type AuthTokenResponse = {
  accessToken: string;
  refreshToken: string;
  accessTokenExpiresAt: string;
  userId: string;
  tenantId: string;
  email: string;
  roles: string[];
  permissions: string[];
};

export function getAuthHeaders(): Record<string, string> {
  const state = useAuthStore.getState();
  const headers: Record<string, string> = {};

  const accessToken = state.accessToken ?? tokenStorage.get()?.accessToken;
  if (accessToken) {
    headers.Authorization = `Bearer ${accessToken}`;
  }
  if (state.tenantId) {
    headers["X-Tenant-Id"] = state.tenantId;
  }
  if (state.tenantSlug) {
    headers["X-Tenant-Slug"] = state.tenantSlug;
  }

  return headers;
}

function parseErrorMessage(body: ApiErrorBody | undefined, status: number): string {
  return (
    body?.detail ??
    body?.title ??
    body?.message ??
    body?.Message ??
    `Request failed with status ${status}`
  );
}

function createCorrelationId(): string {
  if (typeof crypto !== "undefined" && "randomUUID" in crypto) {
    return crypto.randomUUID();
  }
  return `${Date.now()}-${Math.random().toString(16).slice(2)}`;
}

async function refreshSession(): Promise<boolean> {
  const state = useAuthStore.getState();
  const refreshToken = state.refreshToken ?? tokenStorage.get()?.refreshToken;
  if (!refreshToken) {
    return false;
  }

  try {
    const response = await fetch(`${API_BASE_URL}/api/auth/refresh`, {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify({
        refreshToken,
        tenantId: state.tenantId,
      }),
    });

    if (!response.ok) {
      return false;
    }

    const data = (await response.json()) as AuthTokenResponse;
    useAuthStore.getState().setSession(data, state.tenantSlug);
    return true;
  } catch {
    return false;
  }
}

async function tryRefreshSession(): Promise<boolean> {
  if (!refreshInFlight) {
    refreshInFlight = refreshSession().finally(() => {
      refreshInFlight = null;
    });
  }

  return refreshInFlight;
}

export function isSessionExpired(): boolean {
  const { accessTokenExpiresAt, isAuthenticated } = useAuthStore.getState();
  if (!isAuthenticated || !accessTokenExpiresAt) {
    return false;
  }

  return Date.parse(accessTokenExpiresAt) <= Date.now();
}

export async function logoutSession(): Promise<void> {
  const { refreshToken, clearSession } = useAuthStore.getState();
  const token = refreshToken ?? tokenStorage.get()?.refreshToken;

  if (token) {
    try {
      await apiClient<void>("/api/auth/logout", {
        method: "POST",
        body: JSON.stringify({ refreshToken: token }),
      });
    } catch {
      // Best-effort server-side revoke.
    }
  }

  clearSession();
}

export async function apiClient<T>(
  path: string,
  options: ApiClientOptions = {},
): Promise<T> {
  const {
    correlationId = createCorrelationId(),
    headers,
    skipAuth,
    _retried,
    timeoutMs = DEFAULT_TIMEOUT_MS,
    responseType = "json",
    ...rest
  } = options;

  const controller = new AbortController();
  const timeout = setTimeout(() => controller.abort(), timeoutMs);
  const isFormData = typeof FormData !== "undefined" && rest.body instanceof FormData;

  try {
    const response = await fetch(`${API_BASE_URL}${path}`, {
      ...rest,
      signal: controller.signal,
      headers: {
        ...(isFormData || !rest.body ? {} : { "Content-Type": "application/json" }),
        ...(skipAuth ? {} : getAuthHeaders()),
        "X-Correlation-Id": correlationId,
        ...headers,
      },
    });

    if (response.status === 401 && !skipAuth && !_retried && !path.startsWith("/api/auth/")) {
      const refreshed = await tryRefreshSession();
      if (refreshed) {
        return apiClient<T>(path, { ...options, _retried: true });
      }

      useAuthStore.getState().clearSession();
      if (typeof window !== "undefined") {
        window.location.href = "/login";
      }
      throw new ApiError("Session expired.", 401);
    }

    if (!response.ok) {
      let body: ApiErrorBody | undefined;

      try {
        body = (await response.json()) as ApiErrorBody;
      } catch {
        body = undefined;
      }

      throw new ApiError(parseErrorMessage(body, response.status), response.status, body);
    }

    if (response.status === 204 || responseType === "void") {
      return undefined as T;
    }

    if (responseType === "blob") {
      return (await response.blob()) as T;
    }

    return (await response.json()) as T;
  } catch (error) {
    if (error instanceof DOMException && error.name === "AbortError") {
      throw new ApiError(`Request timed out after ${timeoutMs}ms`, 408);
    }
    throw error;
  } finally {
    clearTimeout(timeout);
  }
}

export async function apiClientBlob(path: string, options: ApiClientOptions = {}): Promise<Blob> {
  return apiClient<Blob>(path, { ...options, responseType: "blob" });
}
