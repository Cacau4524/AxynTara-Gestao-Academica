const tokenKey = "axyntara-session-token";
export const unauthorizedEvent = "axyntara:unauthorized";

export type ApiProblem = {
  title?: string;
  detail?: string;
  errors?: Record<string, string[]>;
};

export class ApiError extends Error {
  constructor(
    message: string,
    readonly status: number,
    readonly problem?: ApiProblem,
  ) {
    super(message);
    this.name = "ApiError";
  }
}

export function saveAccessToken(token: string) {
  try {
    sessionStorage.setItem(tokenKey, token);
  } catch {
    throw new Error("O navegador não permitiu iniciar uma sessão segura.");
  }
}

export function readAccessToken() {
  try {
    return sessionStorage.getItem(tokenKey);
  } catch {
    return null;
  }
}

export function clearAccessToken() {
  try {
    sessionStorage.removeItem(tokenKey);
  } catch {
    // A sessão em memória também deixa de ser usada após o logout.
  }
}

export async function request<T>(path: string, init: RequestInit = {}): Promise<T> {
  const headers = new Headers(init.headers);
  headers.set("Accept", "application/json");
  if (init.body && !headers.has("Content-Type")) headers.set("Content-Type", "application/json");
  const token = readAccessToken();
  if (token) headers.set("Authorization", `Bearer ${token}`);

  let response: Response;
  try {
    response = await fetch(`/api${path}`, { ...init, headers });
  } catch {
    throw new ApiError("Não foi possível conectar à API. Verifique se o servidor está ativo.", 0);
  }

  if (response.status === 204) return undefined as T;
  const contentType = response.headers.get("content-type") ?? "";
  const payload: unknown = contentType.includes("json") ? await response.json().catch(() => null) : null;

  if (!response.ok) {
    const problem = payload && typeof payload === "object" ? (payload as ApiProblem) : undefined;
    const validationMessage = Object.values(problem?.errors ?? {}).flat().join(" ");
    const message = problem?.detail || validationMessage || problem?.title || `A API respondeu com HTTP ${response.status}.`;
    if (response.status === 401 && token && !path.startsWith("/auth/login")) {
      clearAccessToken();
      window.dispatchEvent(new Event(unauthorizedEvent));
    }
    throw new ApiError(message, response.status, problem);
  }

  return payload as T;
}

export function jsonBody(value: unknown): string {
  return JSON.stringify(value);
}
