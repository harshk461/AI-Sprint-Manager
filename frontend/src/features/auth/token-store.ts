const ACCESS_TOKEN = "ai_sprint_access_token";
const REFRESH_TOKEN = "ai_sprint_refresh_token";
const AUTH_USER = "ai_sprint_auth_user";

export function getAccessToken() {
  return localStorage.getItem(ACCESS_TOKEN);
}

export function getRefreshToken() {
  return localStorage.getItem(REFRESH_TOKEN);
}

export function getStoredUser<T>() {
  const raw = localStorage.getItem(AUTH_USER);
  return raw ? (JSON.parse(raw) as T) : null;
}

export function setAuthTokens(accessToken: string, refreshToken: string) {
  localStorage.setItem(ACCESS_TOKEN, accessToken);
  localStorage.setItem(REFRESH_TOKEN, refreshToken);
}

export function setStoredUser(user: unknown) {
  localStorage.setItem(AUTH_USER, JSON.stringify(user));
}

export function clearAuth() {
  localStorage.removeItem(ACCESS_TOKEN);
  localStorage.removeItem(REFRESH_TOKEN);
  localStorage.removeItem(AUTH_USER);
}
