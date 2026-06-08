import { toast } from "sonner";
import { clearAuth, getAccessToken, getRefreshToken, setAuthTokens } from "@/features/auth/token-store";
import type { ApiEnvelope, AuthResponse } from "./types";

const API_BASE_URL = import.meta.env.VITE_API_BASE_URL ?? "http://localhost:5001";

type RequestConfig = RequestInit & {
  skipAuth?: boolean;
  skipRefresh?: boolean;
};

let refreshPromise: Promise<boolean> | null = null;

async function refreshAccessToken(): Promise<boolean> {
  if (refreshPromise) return refreshPromise;

  refreshPromise = (async () => {
    const refreshToken = getRefreshToken();
    if (!refreshToken) return false;

    try {
      const response = await fetch(`${API_BASE_URL}/api/v1/auth/refresh`, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ refreshToken }),
      });
      const payload = (await response.json()) as ApiEnvelope<AuthResponse>;
      if (!response.ok || !payload.success || !payload.data) {
        clearAuth();
        return false;
      }
      setAuthTokens(payload.data.accessToken, payload.data.refreshToken);
      return true;
    } catch {
      clearAuth();
      return false;
    } finally {
      refreshPromise = null;
    }
  })();

  return refreshPromise;
}

export async function apiRequest<T>(path: string, config: RequestConfig = {}): Promise<T> {
  const headers = new Headers(config.headers);
  headers.set("Content-Type", "application/json");

  const token = getAccessToken();
  if (token && !config.skipAuth) {
    headers.set("Authorization", `Bearer ${token}`);
  }

  const response = await fetch(`${API_BASE_URL}${path}`, { ...config, headers });
  if (response.status === 401 && !config.skipRefresh && !config.skipAuth) {
    const refreshed = await refreshAccessToken();
    if (refreshed) {
      return apiRequest<T>(path, { ...config, skipRefresh: true });
    }
  }

  const payload = (await response.json()) as ApiEnvelope<T>;
  if (!response.ok || !payload.success) {
    const message = payload.message ?? "Request failed";
    if (payload.errors?.length) payload.errors.forEach((e) => toast.error(e));
    else toast.error(message);
    throw new Error(message);
  }

  if (payload.data === undefined) throw new Error("Missing response data");
  return payload.data;
}
