import { useEffect, useState, type FormEvent } from "react";
import { KeyRound, LockKeyhole, ShieldCheck } from "lucide-react";
import { ApiError } from "../api/client";
import {
  createProfessorAccount,
  getProfessorAccounts,
  resetProfessorPassword,
  setProfessorAccountStatus,
} from "../api/professor-accounts";
import type { Professor, ProfessorAccount } from "../api/contracts";

export default function ProfessorAccessEditor({ professor }: { professor: Professor }) {
  const [account, setAccount] = useState<ProfessorAccount | null>(null);
  const [loading, setLoading] = useState(true);
  const [loadError, setLoadError] = useState("");
  const [error, setError] = useState("");
  const [message, setMessage] = useState("");
  const [saving, setSaving] = useState(false);
  const [email, setEmail] = useState(professor.email);
  const [newPassword, setNewPassword] = useState("");
  const [confirmation, setConfirmation] = useState("");
  const [reload, setReload] = useState(0);
  const effectiveAccess = Boolean(account?.isActive && professor.isActive);

  useEffect(() => {
    let current = true;
    setLoading(true);
    setLoadError("");
    getProfessorAccounts()
      .then((accounts) => {
        if (current) setAccount(accounts.find((item) => item.professorId === professor.id) ?? null);
      })
      .catch((cause: unknown) => {
        if (current) setLoadError(cause instanceof Error ? cause.message : "Não foi possível consultar os acessos.");
      })
      .finally(() => {
        if (current) setLoading(false);
      });
    return () => {
      current = false;
    };
  }, [professor.id, reload]);

  async function submit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    setError("");
    setMessage("");
    if (newPassword !== confirmation) {
      setError("As senhas informadas não coincidem.");
      return;
    }

    setSaving(true);
    try {
      if (account) {
        const updated = await resetProfessorPassword(account.id, newPassword);
        setAccount(updated);
        setMessage("Senha redefinida com sucesso.");
      } else {
        const created = await createProfessorAccount({ professorId: professor.id, email: email.trim(), password: newPassword });
        if (!created.professorId) throw new Error("A API não vinculou a conta ao professor.");
        setAccount({
          id: created.id,
          professorId: created.professorId,
          professorName: professor.fullName,
          email: created.email,
          isActive: true,
        });
        setMessage("Acesso criado com sucesso.");
      }
      setNewPassword("");
      setConfirmation("");
    } catch (cause) {
      setError(cause instanceof ApiError ? cause.message : cause instanceof Error ? cause.message : "Não foi possível salvar o acesso.");
    } finally {
      setSaving(false);
    }
  }

  async function toggleStatus() {
    if (!account) return;
    setError("");
    setMessage("");
    setSaving(true);
    try {
      const updated = await setProfessorAccountStatus(account.id, !account.isActive);
      setAccount(updated);
      setMessage(updated.isActive ? "Acesso reativado." : "Acesso bloqueado. As sessões ativas foram encerradas.");
    } catch (cause) {
      setError(cause instanceof ApiError ? cause.message : cause instanceof Error ? cause.message : "Não foi possível alterar o acesso.");
    } finally {
      setSaving(false);
    }
  }

  if (loading) return <p className="dialog-note" role="status">Consultando o acesso do professor…</p>;
  if (loadError) {
    return (
      <div>
        <p className="form-error" role="alert">{loadError}</p>
        <div className="dialog-actions">
          <button type="button" className="secondary-button" onClick={() => setReload((value) => value + 1)}>Tentar novamente</button>
        </div>
      </div>
    );
  }

  return (
    <div className="student-form">
      {account ? (
        <div className="dialog-note">
          {effectiveAccess ? <ShieldCheck size={18} /> : <LockKeyhole size={18} />}
          <div className="min-w-0 flex-1">
            <strong>{effectiveAccess ? "Acesso ativo" : !professor.isActive ? "Cadastro do professor inativo" : "Acesso bloqueado"}</strong>
            <p>{account.email}</p>
          </div>
        </div>
      ) : !professor.isActive ? (
        <p className="form-hint">Ative o cadastro do professor antes de criar um acesso.</p>
      ) : null}

      {account?.isActive && !professor.isActive && (
        <p className="form-hint">O cadastro do professor está inativo; a API já recusa novas solicitações com essa conta.</p>
      )}
      {error && <p className="form-error" role="alert">{error}</p>}
      {message && <p className="form-hint" role="status">{message}</p>}

      {(account || professor.isActive) && (
        <form className="student-form" onSubmit={submit}>
          {!account && (
            <label>
              E-mail de acesso
              <input
                type="email"
                name="email"
                autoComplete="username"
                required
                maxLength={254}
                value={email}
                onChange={(event) => setEmail(event.target.value)}
                data-initial-focus
              />
            </label>
          )}
          <label>
            {account ? "Nova senha" : "Senha inicial"}
            <input
              type="password"
              name="newPassword"
              autoComplete="new-password"
              required
              minLength={12}
              maxLength={128}
              value={newPassword}
              onChange={(event) => setNewPassword(event.target.value)}
              data-initial-focus={Boolean(account) || undefined}
            />
          </label>
          <label>
            Confirmar senha
            <input
              type="password"
              name="confirmation"
              autoComplete="new-password"
              required
              minLength={12}
              maxLength={128}
              value={confirmation}
              onChange={(event) => setConfirmation(event.target.value)}
            />
          </label>
          <p className="form-hint">Use uma senha temporária com pelo menos 12 caracteres e entregue-a ao professor por um canal seguro.</p>
          <div className="dialog-actions">
            <button type="submit" className="primary-button" disabled={saving}>
              <KeyRound size={16} />
              {saving ? "Salvando…" : account ? "Redefinir senha" : "Criar acesso"}
            </button>
          </div>
        </form>
      )}

      {account && (
        <div className="dialog-actions">
          <button type="button" className="secondary-button" onClick={toggleStatus} disabled={saving || (!account.isActive && !professor.isActive)}>
            {saving ? "Salvando…" : account.isActive ? "Bloquear acesso" : "Reativar acesso"}
          </button>
        </div>
      )}
    </div>
  );
}
