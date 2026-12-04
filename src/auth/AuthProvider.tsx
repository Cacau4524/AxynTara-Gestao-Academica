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
    if (!value || typeof value !== "object") return null;
    const candidate = value as Session;
    if (
      typeof candidate.email !== "string" ||
      !["Admin", "Professor"].includes(candidate.role) ||
      Date.parse(candidate.expiresAtUtc) <= Date.now()
    ) {
      clearAccessToken();
      sessionStorage.removeItem(sessionKey);
      return null;
    }
    return candidate;
  } catch {
    clearAccessToken();
    sessionStorage.removeItem(sessionKey);
    return null;
  }
}

export function AuthProvider({ children }: { children: ReactNode }) {
  const [session, setSession] = useState<Session | null>(loadSession);

  const signOut = useCallback(() => {
    clearAccessToken();
    sessionStorage.removeItem(sessionKey);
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
    const next: Session = { email, role: response.role, expiresAtUtc: response.expiresAtUtc };
    saveAccessToken(response.accessToken);
    sessionStorage.setItem(sessionKey, JSON.stringify(next));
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
