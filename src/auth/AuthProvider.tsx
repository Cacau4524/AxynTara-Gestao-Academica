import {
  createContext,
  useCallback,
  useContext,
  useEffect,
  useMemo,
  useState,
  type ReactNode,
} from "react";
import { clearAccessToken, readAccessToken, request, saveAccessToken } from "../api/client";
import type { LoginResponse, UserRole } from "../api/contracts";

const sessionKey = "axyntara-session";

export type Session = {
  email: string;
  role: UserRole;
  expiresAtUtc: string;
};

type AuthContextValue = {
  session: Session | null;
  signIn: (email: string, password: string) => Promise<void>;
  signOut: () => void;
};

const AuthContext = createContext<AuthContextValue | null>(null);

function loadSession(): Session | null {
  const token = readAccessToken();
  if (!token) return null;
  try {
    const value: unknown = JSON.parse(sessionStorage.getItem(sessionKey) ?? "null");
    if (!value || typeof value !== "object") throw new Error("Sessão incompleta.");
    const candidate = value as Session;
    const expiresAt = Date.parse(candidate.expiresAtUtc);
    if (
      typeof candidate.email !== "string" ||
      !["Admin", "Professor"].includes(candidate.role) ||
      !Number.isFinite(expiresAt) ||
      expiresAt <= Date.now()
    ) {
      throw new Error("Sessão inválida ou expirada.");
    }
    return candidate;
  } catch {
    clearAccessToken();
    try { sessionStorage.removeItem(sessionKey); } catch { /* Storage indisponível. */ }
    return null;
  }
}

export function AuthProvider({ children }: { children: ReactNode }) {
  const [session, setSession] = useState<Session | null>(loadSession);

  const signOut = useCallback(() => {
    clearAccessToken();
    try { sessionStorage.removeItem(sessionKey); } catch { /* Storage indisponível. */ }
    setSession(null);
  }, []);

  const signIn = useCallback(async (email: string, password: string) => {
    const response = await request<LoginResponse>("/auth/login", {
      method: "POST",
      body: JSON.stringify({ email, password }),
    });
    if (!["Admin", "Professor"].includes(response.role)) {
      throw new Error("A API retornou um perfil de acesso desconhecido.");
    }
    if (!response.accessToken || !Number.isFinite(Date.parse(response.expiresAtUtc)) || Date.parse(response.expiresAtUtc) <= Date.now()) {
      throw new Error("A API retornou uma sessão inválida ou expirada.");
    }
    const next: Session = { email, role: response.role, expiresAtUtc: response.expiresAtUtc };
    saveAccessToken(response.accessToken);
    try {
      sessionStorage.setItem(sessionKey, JSON.stringify(next));
    } catch {
      clearAccessToken();
      throw new Error("O navegador não permitiu iniciar uma sessão segura.");
    }
    setSession(next);
  }, []);

  useEffect(() => {
    const onUnauthorized = () => signOut();
    window.addEventListener("axyntara:unauthorized", onUnauthorized);
    return () => window.removeEventListener("axyntara:unauthorized", onUnauthorized);
  }, [signOut]);

  useEffect(() => {
    if (!session) return;
    const delay = Math.max(0, Date.parse(session.expiresAtUtc) - Date.now());
    const timer = window.setTimeout(signOut, Math.min(delay, 2_147_000_000));
    return () => window.clearTimeout(timer);
  }, [session, signOut]);

  const value = useMemo(() => ({ session, signIn, signOut }), [session, signIn, signOut]);
  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
}

export function useAuth() {
  const value = useContext(AuthContext);
  if (!value) throw new Error("useAuth precisa ser usado dentro de AuthProvider.");
  return value;
}
