import { useEffect, useState } from "react";
import { RefreshCw, Search, ShieldCheck } from "lucide-react";
import { getRecentAuditEntries } from "../api/audit";
import type { AuditEntry } from "../api/contracts";

const dateFormatter = new Intl.DateTimeFormat("pt-BR", {
  dateStyle: "short",
  timeStyle: "short",
});

const resources: Record<string, string> = {
  students: "Alunos",
  professors: "Professores",
  disciplines: "Disciplinas",
  classes: "Turmas",
  enrollments: "Matrículas",
  grades: "Notas",
};

function describeResource(route: string) {
  if (route.includes("professor-accounts")) return "Contas docentes";
  const segment = route.replace(/^api\//, "").split("/")[0];
  return resources[segment] ?? segment;
}

function describeAction(action: string) {
  switch (action.toUpperCase()) {
    case "POST": return "Criação ou registro";
    case "PUT": return "Atualização";
    case "PATCH": return "Alteração";
    case "DELETE": return "Exclusão";
    default: return action;
  }
}

function formatDate(value: string) {
  const date = new Date(value);
  return Number.isNaN(date.getTime()) ? "Data indisponível" : dateFormatter.format(date);
}

export default function AuditTrailPage() {
  const [entries, setEntries] = useState<AuditEntry[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");
  const [query, setQuery] = useState("");
  const [reload, setReload] = useState(0);

  useEffect(() => {
    let current = true;
    setLoading(true);
    setError("");
    getRecentAuditEntries()
      .then((items) => { if (current) setEntries(items); })
      .catch((cause: unknown) => {
        if (current) setError(cause instanceof Error ? cause.message : "Não foi possível carregar a auditoria.");
      })
      .finally(() => { if (current) setLoading(false); });
    return () => { current = false; };
  }, [reload]);

  const normalizedQuery = query.trim().toLocaleLowerCase("pt-BR");
  const filteredEntries = entries.filter((entry) => {
    const searchable = [
      entry.actorAccountId,
      entry.actorRole,
      describeAction(entry.action),
      describeResource(entry.resource),
      entry.resource,
      entry.targetId ?? "",
    ].join(" ").toLocaleLowerCase("pt-BR");
    return searchable.includes(normalizedQuery);
  });

  return (
    <section className="surface records audit-records" aria-labelledby="audit-heading">
      <div className="records-toolbar">
        <div>
          <h2 id="audit-heading">Registro de alterações</h2>
          <p>Exibindo até 100 operações recentes; dados de formulários e senhas não são registrados.</p>
        </div>
        <label className="search-field">
          <Search size={17} />
          <input
            value={query}
            onChange={(event) => setQuery(event.target.value)}
            placeholder="Filtrar por conta, ação ou recurso"
            aria-label="Filtrar registro de auditoria"
          />
        </label>
        <button className="secondary-button export-button" type="button" onClick={() => setReload((value) => value + 1)} disabled={loading}>
          <RefreshCw size={15} /> Atualizar
        </button>
      </div>

      {loading ? (
        <p className="empty-state" role="status">Carregando o registro de alterações…</p>
      ) : error ? (
        <div className="empty-state error-state" role="alert">
          <span>{error}</span>
          <button className="secondary-button" onClick={() => setReload((value) => value + 1)}>Tentar novamente</button>
        </div>
      ) : filteredEntries.length === 0 ? (
        <p className="empty-state">{entries.length ? "Nenhuma alteração corresponde ao filtro." : "As próximas alterações serão exibidas aqui."}</p>
      ) : (
        <div className="table-scroll">
          <table>
            <thead>
              <tr>
                <th scope="col">Data e hora</th>
                <th scope="col">Responsável</th>
                <th scope="col">Operação</th>
                <th scope="col">Recurso</th>
                <th scope="col">Registro</th>
              </tr>
            </thead>
            <tbody>
              {filteredEntries.map((entry) => (
                <tr key={entry.id}>
                  <td><time dateTime={entry.occurredAtUtc}>{formatDate(entry.occurredAtUtc)}</time></td>
                  <td>
                    <div className="record-cell">
                      <span className="tone-icon" data-tone="cyan"><ShieldCheck size={16} /></span>
                      <span>
                        <strong>Conta #{entry.actorAccountId}</strong>
                        <small>{entry.actorRole === "Admin" ? "Administrador" : entry.actorRole}</small>
                      </span>
                    </div>
                  </td>
                  <td>{describeAction(entry.action)}</td>
                  <td>
                    <strong>{describeResource(entry.resource)}</strong>
                    <small className="audit-route">{entry.resource}</small>
                  </td>
                  <td>{entry.targetId === null ? "—" : `#${entry.targetId}`}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
      {!loading && !error && entries.length > 0 && (
        <p className="audit-count" role="status">{filteredEntries.length} de {entries.length} operações</p>
      )}
    </section>
  );
}
