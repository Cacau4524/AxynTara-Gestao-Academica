import { useState, type FormEvent } from "react";
import { ArrowRight, Eye, GraduationCap, LockKeyhole, Mail } from "lucide-react";

export default function LoginPage({ onLogin }: { onLogin: (email: string, password: string) => Promise<void> }) {
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [error, setError] = useState("");
  const [submitting, setSubmitting] = useState(false);

  async function submit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    setError("");
    setSubmitting(true);
    try {
      await onLogin(email.trim(), password);
    } catch (cause) {
      setError(cause instanceof Error ? cause.message : "Não foi possível entrar. Tente novamente.");
    } finally {
      setSubmitting(false);
    }
  }

  return (
    <main className="login-page">
      <section className="login-card" aria-labelledby="login-title">
        <div className="login-brand">
          <span className="brand-mark"><img src="/axyntara-mark.png" alt="" /></span>
          <span><strong>AxynTara</strong><small>Conhecimento em evolução</small></span>
        </div>
        <div className="login-intro">
          <span className="login-icon"><GraduationCap size={22} /></span>
          <p className="page-eyebrow">Gestão acadêmica</p>
          <h1 id="login-title">Acesse seu painel</h1>
          <p>Entre com as credenciais da sua instituição.</p>
        </div>
        <form className="login-form" onSubmit={submit}>
          <label htmlFor="login-email">E-mail institucional</label>
          <div className="login-input-wrap">
            <Mail size={17} aria-hidden="true" />
            <input
              id="login-email"
              type="email"
              name="email"
              autoComplete="username"
              required
              maxLength={254}
              value={email}
              onChange={(event) => setEmail(event.target.value)}
              placeholder="nome@instituicao.edu.br"
            />
          </div>
          <label htmlFor="login-password">Senha</label>
          <div className="login-input-wrap">
            <LockKeyhole size={17} aria-hidden="true" />
            <input
              id="login-password"
              type="password"
              name="password"
              autoComplete="current-password"
              required
              minLength={8}
              maxLength={128}
              value={password}
              onChange={(event) => setPassword(event.target.value)}
              placeholder="Sua senha"
            />
          </div>
          {error && <p className="login-error" role="alert">{error}</p>}
          <button className="primary-button login-submit" type="submit" disabled={submitting}>
            {submitting ? "Validando acesso…" : "Entrar no sistema"}
            {!submitting && <ArrowRight size={17} />}
          </button>
        </form>
        <p className="login-security"><Eye size={15} /> Acesso protegido pela autenticação da instituição.</p>
      </section>
    </main>
  );
}
