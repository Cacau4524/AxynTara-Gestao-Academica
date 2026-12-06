import { useEffect, useId, useRef, useState, type FormEvent, type ReactNode } from "react";
import {
  Activity as ActivityIcon,
  ArrowRight,
  ArrowUpRight,
  Bell,
  BookOpen,
  Building2,
  Check,
  ShieldCheck,
  ChevronDown,
  ChevronLeft,
  ChevronRight,
  CircleHelp,
  ClipboardList,
  Download,
  GraduationCap,
  LayoutDashboard,
  KeyRound,
  Layers3,
  LockKeyhole,
  Menu,
  NotebookPen,
  Pencil,
  Plus,
  Search,
  Settings2,
  UserRound,
  UsersRound,
  X,
  Trash2,
  type LucideIcon,
} from "lucide-react";
import Dashboard, { ActivityList } from "./Dashboard";
import LoginPage from "./auth/LoginPage";
import { useAuth } from "./auth/AuthProvider";
import { ApiError } from "./api/client";
import { createStudent, deleteStudent, getStudents, updateStudent } from "./api/students";
import {
  createClass,
  createDiscipline,
  createProfessor,
  deleteClass,
  deleteDiscipline,
  deleteProfessor,
  getClasses,
  getDisciplines,
  getProfessors,
  updateClass,
  updateDiscipline,
  updateProfessor,
} from "./api/catalog";
import type { Discipline, Professor, SaveDisciplineRequest, SaveProfessorRequest, SaveSchoolClassRequest, SaveStudentRequest, SchoolClass, Student } from "./api/contracts";
import { createEnrollment, createGrade, deleteEnrollment, deleteGrade, getEnrollments, getGrades, updateGrade } from "./api/academic";
import type { Enrollment, Grade, SaveEnrollmentRequest, SaveGradeRequest } from "./api/contracts";
import { getDashboardSummary } from "./api/dashboard";
import { checkApiHealth } from "./api/health";
import type { DashboardSummary } from "./api/contracts";
import StudentDetails from "./students/StudentDetails";
import CatalogEditor, { type CatalogPage, type CatalogPayload, type CatalogRecord } from "./catalog/CatalogEditor";
import AcademicEditor from "./academic/AcademicEditor";
import ProfessorAccessEditor from "./auth/ProfessorAccessEditor";
import AuditTrailPage from "./audit/AuditTrailPage";
import {
  normalize,
  type AcademicRecord,
  type Activity,
  type RecordPage,
} from "./academic-data";

type Page = "overview" | RecordPage | "activities" | "audit";

const pages: Record<Page, { title: string; description: string; icon: LucideIcon }> = {
  overview: {
    title: "Visão geral",
    description: "Acompanhe matrículas, desempenho e a rotina do seu campus.",
    icon: LayoutDashboard,
  },
  students: {
    title: "Alunos",
    description: "Consulte os registros e cadastre novos alunos.",
    icon: UsersRound,
  },
  professors: {
    title: "Professores",
    description: "Consulte o corpo docente e suas disciplinas.",
    icon: GraduationCap,
  },
  disciplines: {
    title: "Disciplinas",
    description: "Consulte os componentes da grade acadêmica.",
    icon: BookOpen,
  },
  classes: {
    title: "Turmas",
    description: "Consulte os horários e os responsáveis por cada turma.",
    icon: Layers3,
  },
  enrollments: {
    title: "Matrículas",
    description: "Gerencie os vínculos entre alunos e turmas.",
    icon: ClipboardList,
  },
  grades: {
    title: "Notas",
    description: "Consulte e atualize o desempenho acadêmico.",
    icon: NotebookPen,
  },
  activities: {
    title: "Atividades",
    description: "Acompanhe as últimas movimentações acadêmicas.",
    icon: ActivityIcon,
  },
  audit: {
    title: "Auditoria",
    description: "Consulte quem realizou alterações e em quais recursos.",
    icon: ShieldCheck,
  },
};

const mainPages = [
  "overview",
  "students",
  "professors",
  "disciplines",
  "classes",
  "enrollments",
  "grades",
  "audit",
] as const;
const recordPages = ["students", "professors", "disciplines", "classes", "enrollments", "grades"] as const;
const recordLabels: Record<RecordPage, { first: string; code: string; info: string }> = {
  students: { first: "Aluno", code: "Matrícula", info: "Situação" },
  professors: { first: "Professor", code: "Registro", info: "Situação" },
  disciplines: { first: "Disciplina", code: "Código", info: "Tipo" },
  classes: { first: "Turma", code: "Código", info: "Disciplina · ano" },
  enrollments: { first: "Aluno", code: "Matrícula", info: "Disciplina" },
  grades: { first: "Aluno", code: "Avaliação", info: "Nota" },
};

type Dialog =
  | { kind: "student"; student?: Student }
  | { kind: "editor"; page: CatalogPage; record?: CatalogRecord }
  | { kind: "academic"; page: "enrollments" | "grades"; record?: Enrollment | Grade }
  | { kind: "professor-access"; professor: Professor }
  | { kind: "search" | "notifications" | "settings" | "help" | "profile" }
  | { kind: "record"; page: RecordPage; record: AcademicRecord };

function toStudentRecord(student: Student): AcademicRecord {
  return {
    id: String(student.id),
    name: student.fullName,
    detail: student.email ?? "E-mail oculto para este perfil",
    code: student.enrollmentNumber,
    information: student.isActive ? "Ativo" : "Inativo",
  };
}

function initials(name: string) {
  return name
    .trim()
    .split(/\s+/)
    .slice(0, 2)
    .map((part) => part[0])
    .join("")
    .toUpperCase();
}

function relativeTime(value: string) {
  const date = Date.parse(value);
  if (!Number.isFinite(date)) return "Data indisponível";
  const minutes = Math.round((date - Date.now()) / 60_000);
  const formatter = new Intl.RelativeTimeFormat("pt-BR", { numeric: "auto" });
  if (Math.abs(minutes) < 60) return formatter.format(minutes, "minute");
  const hours = Math.round(minutes / 60);
  if (Math.abs(hours) < 24) return formatter.format(hours, "hour");
  return formatter.format(Math.round(hours / 24), "day");
}

function Modal({
  title,
  description,
  icon: Icon,
  close,
  children,
}: {
  title: string;
  description?: string;
  icon: LucideIcon;
  close: () => void;
  children: ReactNode;
}) {
  const ref = useRef<HTMLDialogElement>(null);
  const titleId = useId();

  useEffect(() => {
    const element = ref.current;
    element?.showModal();
    element?.querySelector<HTMLElement>("[data-initial-focus]")?.focus();
    return () => element?.close();
  }, []);

  return (
    <dialog
      ref={ref}
      className="app-dialog"
      aria-labelledby={titleId}
      onCancel={(event) => {
        event.preventDefault();
        close();
      }}
      onClick={(event) => {
        if (event.target === event.currentTarget) close();
      }}
    >
      <div className="dialog-content">
        <div className="dialog-head">
          <span className="tone-icon" data-tone="cyan">
            <Icon size={20} />
          </span>
          <div className="min-w-0 flex-1">
            <h2 id={titleId}>{title}</h2>
            {description && <p>{description}</p>}
          </div>
          <button className="icon-button" onClick={close} aria-label="Fechar janela">
            <X size={20} />
          </button>
        </div>
        {children}
      </div>
    </dialog>
  );
}

function StudentForm({
  close,
  students,
  onSave,
  student,
}: {
  close: () => void;
  students: AcademicRecord[];
  onSave: (student: SaveStudentRequest) => Promise<void>;
  student?: Student;
}) {
  const [error, setError] = useState("");
  const [saving, setSaving] = useState(false);

  async function submit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    setError("");
    const values = new FormData(event.currentTarget);
    const field = (key: string) => String(values.get(key) ?? "").trim();
    const name = field("name");
    const code = field("code");
    if (name.length < 2 || code.length < 2) {
      setError("Informe um nome e uma matrícula válidos.");
      return;
    }
    if (students.some((item) => item.id !== String(student?.id) && normalize(item.code) === normalize(code))) {
      setError("Já existe um aluno com essa matrícula.");
      return;
    }
    setSaving(true);
    try {
      await onSave({
        fullName: name,
        email: field("email"),
        cpf: field("cpf"),
        enrollmentNumber: code,
        isActive: values.get("isActive") === "on",
      });
    } catch (cause) {
      setError(cause instanceof ApiError ? cause.message : "Não foi possível cadastrar o aluno.");
    } finally {
      setSaving(false);
    }
  }

  return (
    <form className="student-form" onSubmit={submit}>
      <label>
        Nome completo
        <input
          name="name"
          defaultValue={student?.fullName ?? ""}
          required
          minLength={2}
          maxLength={160}
          placeholder="Ex.: Ana Beatriz Lima"
          data-initial-focus
        />
      </label>
      <div className="form-row">
        <label>
          E-mail
          <input name="email" type="email" required maxLength={254} defaultValue={student?.email ?? ""} placeholder="ana@example.com" />
        </label>
        <label>
          {student ? "CPF para confirmar atualização" : "CPF"}
          <input name="cpf" required minLength={11} maxLength={14} inputMode="numeric" placeholder="000.000.000-00" />
        </label>
      </div>
      <div className="form-row">
        <label>
          Matrícula
          <input name="code" required minLength={2} maxLength={32} defaultValue={student?.enrollmentNumber ?? ""} placeholder="2026-0150" />
        </label>
        <p className="form-hint">A matrícula em turma é gerenciada na seção de matrículas.</p>
      </div>
      <label className="checkbox-field">
        <input type="checkbox" name="isActive" defaultChecked={student?.isActive ?? true} />
        Aluno ativo
      </label>
      {error && (
        <p className="form-error" role="alert">
          {error}
        </p>
      )}
      <div className="dialog-actions">
        <button type="button" className="secondary-button" onClick={close}>
          Cancelar
        </button>
        <button type="submit" className="primary-button" disabled={saving}>
          {student ? <Pencil size={16} /> : <Plus size={17} />}
          {saving ? "Salvando…" : student ? "Salvar alterações" : "Cadastrar aluno"}
        </button>
      </div>
    </form>
  );
}

function RecordTable({
  page,
  items,
  onRecord,
  onEdit,
  onDelete,
  onManageAccess,
  loading = false,
  error = "",
  onRetry,
}: {
  page: RecordPage;
  items: AcademicRecord[];
  onRecord: (record: AcademicRecord) => void;
  onEdit?: (record: AcademicRecord) => void;
  onDelete?: (record: AcademicRecord) => void;
  onManageAccess?: (record: AcademicRecord) => void;
  loading?: boolean;
  error?: string;
  onRetry?: () => void;
}) {
  const [query, setQuery] = useState("");
  const [statusFilter, setStatusFilter] = useState("all");
  const [currentPage, setCurrentPage] = useState(0);
  const [sort, setSort] = useState<{ column: "name" | "code" | "information"; direction: "asc" | "desc" }>({
    column: "name",
    direction: "asc",
  });
  const pageSize = 8;
  const labels = recordLabels[page];
  const matches = items.filter((item) => {
    const matchesQuery = normalize(`${item.name} ${item.detail} ${item.code} ${item.information}`).includes(normalize(query));
    const matchesStatus = statusFilter === "all" || item.information === (statusFilter === "active" ? "Ativo" : "Inativo");
    return matchesQuery && matchesStatus;
  }).sort((left, right) => {
    const result = left[sort.column].localeCompare(right[sort.column], "pt-BR", { numeric: true, sensitivity: "base" });
    return sort.direction === "asc" ? result : -result;
  });
  const Icon = pages[page].icon;
  const pageCount = Math.ceil(matches.length / pageSize);
  const visibleItems = matches.slice(currentPage * pageSize, (currentPage + 1) * pageSize);

  useEffect(() => setCurrentPage(0), [query, statusFilter, page, sort]);

  function toggleSort(column: "name" | "code" | "information") {
    setSort((current) => ({
      column,
      direction: current.column === column && current.direction === "asc" ? "desc" : "asc",
    }));
  }

  function exportCsv() {
    const rows = [
      [labels.first, "Detalhes", labels.code, labels.info],
      ...matches.map((item) => [item.name, item.detail, item.code, item.information]),
    ];
    const csv = "\uFEFF" + rows.map((row) => row.map((cell) => {
      const normalized = String(cell).replace(/[\r\n]+/g, " ");
      const safe = /^[\t ]*[=+\-@]/.test(normalized) ? `'${normalized}` : normalized;
      return `"${safe.replace(/"/g, '""')}"`;
    }).join(";")).join("\r\n");
    const url = URL.createObjectURL(new Blob([csv], { type: "text/csv;charset=utf-8" }));
    const link = document.createElement("a");
    link.href = url;
    link.download = `axyntara-${page}-${new Date().toISOString().slice(0, 10)}.csv`;
    document.body.append(link);
    link.click();
    link.remove();
    window.setTimeout(() => URL.revokeObjectURL(url), 1000);
  }

  return (
    <section className="surface records">
      <div className="records-toolbar">
        <div>
          <h2>Registros acadêmicos</h2>
          <p>{matches.length} {matches.length === 1 ? "registro" : "registros"}</p>
        </div>
        <label className="search-field">
          <Search size={17} />
          <input
            value={query}
            onChange={(event) => setQuery(event.target.value)}
            placeholder="Filtrar registros..."
            aria-label="Filtrar registros"
          />
        </label>
        {(page === "students" || page === "professors") && (
          <label className="status-filter">
            <span className="sr-only">Filtrar por situação</span>
            <select value={statusFilter} onChange={(event) => setStatusFilter(event.target.value)}>
              <option value="all">Todas as situações</option>
              <option value="active">Ativos</option>
              <option value="inactive">Inativos</option>
            </select>
          </label>
        )}
        <button className="secondary-button export-button" type="button" onClick={exportCsv} disabled={!matches.length}>
          <Download size={15} /> Exportar CSV
        </button>
      </div>
      {matches.length ? (
        <div className="table-scroll">
          <table>
            <thead>
              <tr>
                <th scope="col" aria-sort={sort.column === "name" ? (sort.direction === "asc" ? "ascending" : "descending") : "none"}>
                  <button className="table-sort" type="button" onClick={() => toggleSort("name")}>{labels.first}</button>
                </th>
                <th scope="col" aria-sort={sort.column === "code" ? (sort.direction === "asc" ? "ascending" : "descending") : "none"}>
                  <button className="table-sort" type="button" onClick={() => toggleSort("code")}>{labels.code}</button>
                </th>
                <th scope="col" aria-sort={sort.column === "information" ? (sort.direction === "asc" ? "ascending" : "descending") : "none"}>
                  <button className="table-sort" type="button" onClick={() => toggleSort("information")}>{labels.info}</button>
                </th>
                <th scope="col">
                  <span className="sr-only">Detalhes</span>
                </th>
              </tr>
            </thead>
            <tbody>
              {visibleItems.map((item) => (
                <tr key={item.id}>
                  <td>
                    <div className="record-cell">
                      <span className="tone-icon" data-tone="cyan">
                        <Icon size={16} />
                      </span>
                      <span>
                        <strong>{item.name}</strong>
                        <small>{item.detail}</small>
                      </span>
                    </div>
                  </td>
                  <td>
                      <span className="record-code">{item.code}</span>
                  </td>
                  <td>{item.information}</td>
                  <td>
                    <div className="record-actions">
                      <button className="icon-button" onClick={() => onRecord(item)} aria-label={`Ver detalhes de ${item.name}`}>
                        <ArrowUpRight size={17} />
                      </button>
                      {onEdit && <button className="icon-button" onClick={() => onEdit(item)} aria-label={`Editar ${item.name}`}><Pencil size={16} /></button>}
                      {onManageAccess && <button className="icon-button" onClick={() => onManageAccess(item)} aria-label={`Gerenciar acesso de ${item.name}`}><KeyRound size={16} /></button>}
                      {onDelete && <button className="icon-button danger-button" onClick={() => onDelete(item)} aria-label={`Excluir ${item.name}`}><Trash2 size={16} /></button>}
                    </div>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      ) : items.length === 0 && loading ? (
        <p className="empty-state" role="status">Carregando dados da API…</p>
      ) : error ? (
        <div className="empty-state error-state" role="alert">
          <span>{error}</span>
          {onRetry && <button className="secondary-button" onClick={onRetry}>Tentar novamente</button>}
        </div>
      ) : (
        <p className="empty-state">
          <Search size={21} /> Nenhum registro encontrado.
        </p>
      )}
      {pageCount > 1 && (
        <div className="table-pagination" aria-label="Paginação de registros">
          <span>{currentPage * pageSize + 1}–{Math.min((currentPage + 1) * pageSize, matches.length)} de {matches.length}</span>
          <div>
            <button className="icon-button" disabled={currentPage === 0} onClick={() => setCurrentPage((value) => value - 1)} aria-label="Página anterior"><ChevronLeft size={17} /></button>
            <span>Página {currentPage + 1} de {pageCount}</span>
            <button className="icon-button" disabled={currentPage >= pageCount - 1} onClick={() => setCurrentPage((value) => value + 1)} aria-label="Próxima página"><ChevronRight size={17} /></button>
          </div>
        </div>
      )}
    </section>
  );
}

type SearchResult = {
  id: string;
  title: string;
  detail: string;
  icon: LucideIcon;
  select: () => void;
};

function GlobalSearch({ results }: { results: SearchResult[] }) {
  const [query, setQuery] = useState("");
  const q = normalize(query);
  const matches = q
    ? results
        .filter((result) => normalize(`${result.title} ${result.detail}`).includes(q))
        .slice(0, 9)
    : results.slice(0, mainPages.length);

  return (
    <div className="global-search">
      <label className="search-field">
        <Search size={18} />
        <input
          value={query}
          onChange={(event) => setQuery(event.target.value)}
          placeholder="Ex.: Cálculo II, Alunos, ADS-04"
          aria-label="Buscar no AxynTara"
          data-initial-focus
        />
      </label>
      <p className="nav-caption">{q ? "Resultados" : "Acesso rápido"}</p>
      {matches.length ? (
        <ul>
          {matches.map(({ id, title, detail, icon: Icon, select }) => (
            <li key={id}>
              <button onClick={select}>
                <span className="tone-icon" data-tone="cyan">
                  <Icon size={16} />
                </span>
                <span className="min-w-0 flex-1">
                  <strong>{title}</strong>
                  <small>{detail}</small>
                </span>
                <ArrowRight size={16} />
              </button>
            </li>
          ))}
        </ul>
      ) : (
        <p className="empty-state">Nenhum resultado para “{query}”.</p>
      )}
    </div>
  );
}

export default function App() {
  const { session, signIn, signOut } = useAuth();
  const [page, setPage] = useState<Page>("overview");
  const [menuOpen, setMenuOpen] = useState(false);
  const [dialog, setDialog] = useState<Dialog | null>(null);
  const [unread, setUnread] = useState(true);
  const [apiStudents, setApiStudents] = useState<Student[]>([]);
  const [studentsLoading, setStudentsLoading] = useState(false);
  const [studentsError, setStudentsError] = useState("");
  const [apiProfessors, setApiProfessors] = useState<Professor[]>([]);
  const [professorsLoading, setProfessorsLoading] = useState(false);
  const [professorsError, setProfessorsError] = useState("");
  const [apiDisciplines, setApiDisciplines] = useState<Discipline[]>([]);
  const [disciplinesLoading, setDisciplinesLoading] = useState(false);
  const [disciplinesError, setDisciplinesError] = useState("");
  const [apiClasses, setApiClasses] = useState<SchoolClass[]>([]);
  const [classesLoading, setClassesLoading] = useState(false);
  const [classesError, setClassesError] = useState("");
  const [apiEnrollments, setApiEnrollments] = useState<Enrollment[]>([]);
  const [enrollmentsLoading, setEnrollmentsLoading] = useState(false);
  const [enrollmentsError, setEnrollmentsError] = useState("");
  const [apiGrades, setApiGrades] = useState<Grade[]>([]);
  const [gradesLoading, setGradesLoading] = useState(false);
  const [gradesError, setGradesError] = useState("");
  const [dashboardSummary, setDashboardSummary] = useState<DashboardSummary | null>(null);
  const [dashboardError, setDashboardError] = useState("");
  const [apiHealth, setApiHealth] = useState<"checking" | "online" | "offline">("checking");
  const [reloadVersion, setReloadVersion] = useState(0);
  const sessionIdentity = useRef<string | null>(null);
  const [notice, setNotice] = useState("");

  const allRecords = {
    students: apiStudents.map(toStudentRecord),
    professors: apiProfessors.map((item) => ({
      id: String(item.id),
      name: item.fullName,
      detail: item.email,
      code: item.staffNumber,
      information: item.isActive ? "Ativo" : "Inativo",
    })),
    disciplines: apiDisciplines.map((item) => ({
      id: String(item.id),
      name: item.name,
      detail: item.description ?? "Sem descrição cadastrada",
      code: item.code,
      information: "Componente curricular",
    })),
    classes: apiClasses.map((item) => ({
      id: String(item.id),
      name: item.name,
      detail: item.professorName,
      code: `TUR-${item.id}`,
      information: `${item.disciplineName} · ${item.academicYear}`,
    })),
    enrollments: apiEnrollments.map((item) => ({
      id: String(item.id),
      name: item.studentName,
      detail: item.schoolClassName,
      code: `MAT-${item.id}`,
      information: item.disciplineName,
    })),
    grades: apiGrades.map((item) => ({
      id: String(item.id),
      name: item.studentName,
      detail: item.schoolClassName,
      code: item.assessmentName,
      information: `${item.value.toLocaleString("pt-BR", { maximumFractionDigits: 2 })}/10`,
    })),
  };
  const latest: Activity[] = [
    ...apiStudents.map((item) => ({
      id: `student-${item.id}`, at: item.createdAtUtc, initials: initials(item.fullName), name: item.fullName,
      detail: `Cadastro de aluno · ${item.enrollmentNumber}`, tone: "cyan" as const,
    })),
    ...apiEnrollments.map((item) => ({
      id: `enrollment-${item.id}`, at: item.enrolledAtUtc, initials: initials(item.studentName), name: item.studentName,
      detail: `Matrícula em ${item.disciplineName}`, tone: "amber" as const,
    })),
    ...apiGrades.map((item) => ({
      id: `grade-${item.id}`, at: item.recordedAtUtc, initials: initials(item.studentName), name: item.studentName,
      detail: `Nota ${item.value.toLocaleString("pt-BR")} em ${item.disciplineName}`, tone: "blue" as const,
    })),
  ].sort((a, b) => Date.parse(b.at) - Date.parse(a.at)).slice(0, 12).map(({ at, ...item }) => ({ ...item, time: relativeTime(at) }));

  useEffect(() => {
    let current = true;
    let timer = 0;
    const poll = async () => {
      try {
        const healthy = await checkApiHealth();
        if (current) setApiHealth(healthy ? "online" : "offline");
      } catch {
        if (current) setApiHealth("offline");
      }
      if (current) timer = window.setTimeout(poll, 30_000);
    };
    void poll();
    return () => {
      current = false;
      window.clearTimeout(timer);
    };
  }, []);

  useEffect(() => {
    const identity = session ? `${session.email}:${session.role}` : null;
    if (sessionIdentity.current === identity) return;
    sessionIdentity.current = identity;
    setApiStudents([]);
    setApiProfessors([]);
    setApiDisciplines([]);
    setApiClasses([]);
    setApiEnrollments([]);
    setApiGrades([]);
    setStudentsError("");
    setProfessorsError("");
    setDisciplinesError("");
    setClassesError("");
    setEnrollmentsError("");
    setGradesError("");
    setDashboardSummary(null);
    setDashboardError("");
  }, [session?.email, session?.role]);

  useEffect(() => {
    if (!session) return;
    let current = true;
    setStudentsLoading(true);
    setStudentsError("");
    getStudents()
      .then((items) => {
        if (current) setApiStudents(items);
      })
      .catch((cause: unknown) => {
        if (current) setStudentsError(cause instanceof Error ? cause.message : "Falha ao carregar alunos.");
      })
      .finally(() => {
        if (current) setStudentsLoading(false);
      });
    return () => {
      current = false;
    };
  }, [session, reloadVersion]);

  useEffect(() => {
    if (!session || (page !== "overview" && page !== "professors" && page !== "classes") || session.role !== "Admin") return;
    let current = true;
    setProfessorsLoading(true);
    setProfessorsError("");
    getProfessors()
      .then((items) => {
        if (current) setApiProfessors(items);
      })
      .catch((cause: unknown) => {
        if (current) setProfessorsError(cause instanceof Error ? cause.message : "Falha ao carregar professores.");
      })
      .finally(() => {
        if (current) setProfessorsLoading(false);
      });
    return () => {
      current = false;
    };
  }, [session, page, reloadVersion]);

  useEffect(() => {
    if (!session || (page !== "overview" && page !== "classes" && !(page === "enrollments" && session.role === "Admin"))) return;
    let current = true;
    setClassesLoading(true);
    setClassesError("");
    getClasses()
      .then((items) => {
        if (current) setApiClasses(items);
      })
      .catch((cause: unknown) => {
        if (current) setClassesError(cause instanceof Error ? cause.message : "Falha ao carregar turmas.");
      })
      .finally(() => {
        if (current) setClassesLoading(false);
      });
    return () => {
      current = false;
    };
  }, [session, page, reloadVersion]);

  useEffect(() => {
    if (!session || (page !== "overview" && page !== "enrollments" && page !== "grades")) return;
    let current = true;
    setEnrollmentsLoading(true);
    setEnrollmentsError("");
    getEnrollments()
      .then((items) => { if (current) setApiEnrollments(items); })
      .catch((cause: unknown) => { if (current) setEnrollmentsError(cause instanceof Error ? cause.message : "Falha ao carregar matrículas."); })
      .finally(() => { if (current) setEnrollmentsLoading(false); });
    return () => { current = false; };
  }, [session, page, reloadVersion]);

  useEffect(() => {
    if (!session || (page !== "overview" && page !== "grades")) return;
    let current = true;
    setGradesLoading(true);
    setGradesError("");
    getGrades()
      .then((items) => { if (current) setApiGrades(items); })
      .catch((cause: unknown) => { if (current) setGradesError(cause instanceof Error ? cause.message : "Falha ao carregar notas."); })
      .finally(() => { if (current) setGradesLoading(false); });
    return () => { current = false; };
  }, [session, page, reloadVersion]);

  useEffect(() => {
    if (!session || page !== "overview") return;
    let current = true;
    setDashboardError("");
    getDashboardSummary()
      .then((summary) => { if (current) setDashboardSummary(summary); })
      .catch((cause: unknown) => { if (current) setDashboardError(cause instanceof Error ? cause.message : "Falha ao carregar os indicadores."); });
    return () => { current = false; };
  }, [session, page, reloadVersion]);

  useEffect(() => {
    if (!session || (page !== "disciplines" && !(page === "classes" && session.role === "Admin"))) return;
    let current = true;
    setDisciplinesLoading(true);
    setDisciplinesError("");
    getDisciplines()
      .then((items) => {
        if (current) setApiDisciplines(items);
      })
      .catch((cause: unknown) => {
        if (current) setDisciplinesError(cause instanceof Error ? cause.message : "Falha ao carregar disciplinas.");
      })
      .finally(() => {
        if (current) setDisciplinesLoading(false);
      });
    return () => {
      current = false;
    };
  }, [session, page, reloadVersion]);

  function navigate(next: Page) {
    setPage(next);
    setDialog(null);
    setMenuOpen(false);
    window.scrollTo(0, 0);
  }

  async function saveStudent(student: SaveStudentRequest, id?: number) {
    const saved = id ? await updateStudent(id, student) : await createStudent(student);
    setApiStudents((current) => id ? current.map((item) => item.id === id ? saved : item) : [saved, ...current]);
    setDialog(null);
    setUnread(true);
    setNotice(id ? "Aluno atualizado com sucesso." : "Aluno cadastrado com sucesso.");
  }

  async function saveCatalog(page: CatalogPage, payload: CatalogPayload, id?: number) {
    if (page === "professors") {
      const value = payload as SaveProfessorRequest;
      const saved = id ? await updateProfessor(id, value) : await createProfessor(value);
      setApiProfessors((current) => id ? current.map((item) => item.id === id ? saved : item) : [saved, ...current]);
    } else if (page === "disciplines") {
      const value = payload as SaveDisciplineRequest;
      const saved = id ? await updateDiscipline(id, value) : await createDiscipline(value);
      setApiDisciplines((current) => id ? current.map((item) => item.id === id ? saved : item) : [saved, ...current]);
    } else {
      const value = payload as SaveSchoolClassRequest;
      const saved = id ? await updateClass(id, value) : await createClass(value);
      setApiClasses((current) => id ? current.map((item) => item.id === id ? saved : item) : [saved, ...current]);
    }
    setDialog(null);
    setUnread(true);
    setNotice(id ? "Registro atualizado com sucesso." : "Registro criado com sucesso.");
  }

  async function saveAcademic(page: "enrollments" | "grades", payload: SaveEnrollmentRequest | SaveGradeRequest, id?: number) {
    if (page === "enrollments") {
      const created = await createEnrollment(payload as SaveEnrollmentRequest);
      setApiEnrollments((current) => [created, ...current]);
    } else {
      const value = payload as SaveGradeRequest;
      const saved = id ? await updateGrade(id, value) : await createGrade(value);
      setApiGrades((current) => id ? current.map((item) => item.id === id ? saved : item) : [saved, ...current]);
    }
    setDialog(null);
    setUnread(true);
    setNotice(id ? "Nota atualizada com sucesso." : page === "grades" ? "Nota registrada com sucesso." : "Matrícula criada com sucesso.");
  }

  async function removeStudent(record: AcademicRecord) {
    const id = Number(record.id);
    if (!Number.isSafeInteger(id) || id <= 0) return;
    if (!window.confirm(`Excluir o cadastro de ${record.name}? A API impedirá a exclusão se houver vínculos acadêmicos.`)) return;
    try {
      await deleteStudent(id);
      setApiStudents((current) => current.filter((student) => student.id !== id));
      setNotice("Aluno excluído com sucesso.");
    } catch (cause) {
      setNotice(cause instanceof Error ? cause.message : "Não foi possível excluir o aluno.");
    }
  }

  async function removeCatalogRecord(page: CatalogPage, record: AcademicRecord) {
    const id = Number(record.id);
    if (!Number.isSafeInteger(id) || id <= 0) return;
    if (!window.confirm(`Excluir ${record.name}? A API impedirá a operação se houver vínculos acadêmicos.`)) return;
    try {
      if (page === "professors") {
        await deleteProfessor(id);
        setApiProfessors((current) => current.filter((item) => item.id !== id));
      } else if (page === "disciplines") {
        await deleteDiscipline(id);
        setApiDisciplines((current) => current.filter((item) => item.id !== id));
      } else {
        await deleteClass(id);
        setApiClasses((current) => current.filter((item) => item.id !== id));
      }
      setNotice("Registro excluído com sucesso.");
    } catch (cause) {
      setNotice(cause instanceof Error ? cause.message : "Não foi possível excluir este registro.");
    }
  }

  async function removeAcademicRecord(page: "enrollments" | "grades", record: AcademicRecord) {
    const id = Number(record.id);
    if (!Number.isSafeInteger(id) || id <= 0) return;
    if (!window.confirm(`Excluir ${page === "grades" ? "a nota" : "a matrícula"} de ${record.name}?`)) return;
    try {
      if (page === "enrollments") {
        await deleteEnrollment(id);
        setApiEnrollments((current) => current.filter((item) => item.id !== id));
      } else {
        await deleteGrade(id);
        setApiGrades((current) => current.filter((item) => item.id !== id));
      }
      setNotice(page === "grades" ? "Nota excluída com sucesso." : "Matrícula excluída com sucesso.");
    } catch (cause) {
      setNotice(cause instanceof Error ? cause.message : "Não foi possível excluir este registro.");
    }
  }

  function editAcademicRecord(page: RecordPage, record: AcademicRecord) {
    if (page === "students") {
      const item = apiStudents.find((candidate) => String(candidate.id) === record.id);
      if (item) setDialog({ kind: "student", student: item });
    } else if (page === "grades") {
      const item = apiGrades.find((candidate) => String(candidate.id) === record.id);
      if (item) setDialog({ kind: "academic", page: "grades", record: item });
    } else if (page === "professors" || page === "disciplines" || page === "classes") {
      const item = page === "professors" ? apiProfessors.find((candidate) => String(candidate.id) === record.id) : page === "disciplines" ? apiDisciplines.find((candidate) => String(candidate.id) === record.id) : apiClasses.find((candidate) => String(candidate.id) === record.id);
      if (item) setDialog({ kind: "editor", page, record: item });
    }
  }

  function deleteAcademicRecord(page: RecordPage, record: AcademicRecord) {
    if (page === "students") return removeStudent(record);
    if (page === "enrollments" || page === "grades") return removeAcademicRecord(page, record);
    return removeCatalogRecord(page, record);
  }

  useEffect(() => {
    function onKey(event: KeyboardEvent) {
      if (event.key.toLowerCase() === "k" && (event.ctrlKey || event.metaKey)) {
        event.preventDefault();
        setMenuOpen(false);
        setDialog((current) => current ?? { kind: "search" });
      }
      if (event.key === "Escape") setMenuOpen(false);
    }
    window.addEventListener("keydown", onKey);
    return () => window.removeEventListener("keydown", onKey);
  }, []);

  useEffect(() => {
    if (!notice) return;
    const timer = window.setTimeout(() => setNotice(""), 4200);
    return () => window.clearTimeout(timer);
  }, [notice]);

  useEffect(() => {
    if (page === "audit" && session?.role !== "Admin") setPage("overview");
  }, [page, session?.role]);

  const close = () => setDialog(null);
  const pageInfo = pages[page];
  const availablePages = mainPages.filter((item) =>
    (item !== "professors" || session?.role === "Admin")
    && (item !== "audit" || session?.role === "Admin"));
  const tablePage: RecordPage | null = recordPages.includes(page as RecordPage) ? page as RecordPage : null;
  const canCreateCurrent = session?.role === "Admin"
    ? page === "overview" || recordPages.includes(page as RecordPage)
    : session?.role === "Professor" && page === "grades";
  const canEditCurrent = Boolean(tablePage && (session?.role === "Admin" && tablePage !== "enrollments" || session?.role === "Professor" && tablePage === "grades"));
  const canDeleteCurrent = Boolean(tablePage && (
    session?.role === "Admin" ||
    session?.role === "Professor" && tablePage === "grades"
  ));

  function renderDialog() {
    if (!dialog) return null;
    switch (dialog.kind) {
      case "student":
        return (
          <Modal
            key={`student-${dialog.student?.id ?? "new"}`}
            title={dialog.student ? "Editar aluno" : "Novo aluno"}
            description={dialog.student ? "Atualize os dados do cadastro acadêmico." : "O cadastro será validado e salvo no banco acadêmico."}
            icon={UsersRound}
            close={close}
          >
            <StudentForm close={close} students={allRecords.students} student={dialog.student} onSave={(value) => saveStudent(value, dialog.student?.id)} />
          </Modal>
        );
      case "editor":
        return (
          <Modal
            key={`${dialog.page}-${dialog.record?.id ?? "new"}`}
            title={`${dialog.record ? "Editar" : "Novo cadastro"} · ${pages[dialog.page].title}`}
            description="As regras de acesso e validações são aplicadas pela API."
            icon={pages[dialog.page].icon}
            close={close}
          >
            <CatalogEditor
              page={dialog.page}
              record={dialog.record}
              professors={apiProfessors}
              disciplines={apiDisciplines}
              close={close}
              onSave={(value) => saveCatalog(dialog.page, value, dialog.record?.id)}
            />
          </Modal>
        );
      case "academic":
        return (
          <Modal
            key={`${dialog.page}-${dialog.record?.id ?? "new"}`}
            title={`${dialog.record ? "Editar" : "Novo registro"} · ${pages[dialog.page].title}`}
            description="Os vínculos e os limites de nota são validados pela API."
            icon={pages[dialog.page].icon}
            close={close}
          >
            <AcademicEditor
              page={dialog.page}
              record={dialog.record}
              students={apiStudents}
              classes={apiClasses}
              enrollments={apiEnrollments}
              close={close}
              onSave={(value) => saveAcademic(dialog.page, value, dialog.record?.id)}
            />
          </Modal>
        );
      case "professor-access":
        return (
          <Modal
            key={`professor-access-${dialog.professor.id}`}
            title="Acesso do professor"
            description={dialog.professor.fullName}
            icon={KeyRound}
            close={close}
          >
            <ProfessorAccessEditor professor={dialog.professor} />
          </Modal>
        );
      case "search": {
        const results: SearchResult[] = [
          ...availablePages.map((id) => ({
            id,
            title: pages[id].title,
            detail: "Seção do painel",
            icon: pages[id].icon,
            select: () => navigate(id),
          })),
          ...recordPages.flatMap((module) =>
            allRecords[module].map((record) => ({
              id: record.id,
              title: record.name,
              detail: `${record.code} · ${record.information}`,
              icon: pages[module].icon,
              select: () => setDialog({ kind: "record", page: module, record }),
            })),
          ),
        ];
        return (
          <Modal
            key="search"
            title="Buscar no AxynTara"
            description="Encontre um registro acadêmico ou seção."
            icon={Search}
            close={close}
          >
            <GlobalSearch results={results} />
          </Modal>
        );
      }
      case "notifications":
        return (
          <Modal
            key="notifications"
            title="Notificações"
            description="Últimas atualizações do campus."
            icon={Bell}
            close={close}
          >
            <ActivityList items={latest.slice(0, 5)} />
            <div className="dialog-actions">
              <button className="secondary-button" onClick={() => navigate("activities")}>
                Ver todas as atividades <ArrowRight size={15} />
              </button>
            </div>
          </Modal>
        );
      case "profile":
        return (
          <Modal
            key="profile"
            title={session?.email ?? "Perfil"}
            description={`Sessão autenticada · ${session?.role === "Admin" ? "Administrador" : "Professor"}`}
            icon={UserRound}
            close={close}
          >
            <div className="dialog-note">
              <Building2 size={18} />
              <div>
                <strong>AxynTara Gestão Acadêmica</strong>
                <p>Acesso ativo com as permissões do seu perfil.</p>
              </div>
            </div>
            <div className="dialog-actions">
              <button className="secondary-button" onClick={signOut}>Sair da conta</button>
            </div>
          </Modal>
        );
      case "settings":
        return (
          <Modal
            key="settings"
            title="Configurações"
            description="Preferências deste painel."
            icon={Settings2}
            close={close}
          >
            <div className="dialog-note">
              <LockKeyhole size={18} />
              <div className="min-w-0 flex-1">
                <strong>Escopo de acesso</strong>
                <p>O perfil da sessão controla os dados retornados pela API.</p>
              </div>
            </div>
            <div className="dialog-actions">
              <button className="secondary-button" onClick={() => navigate("overview")}>
                Ir para a Visão geral <ArrowRight size={15} />
              </button>
            </div>
          </Modal>
        );
      case "help":
        return (
          <Modal
            key="help"
            title="Central de ajuda"
            description="Encontre o que você precisa no painel."
            icon={CircleHelp}
            close={close}
          >
            <div className="dialog-note">
              <Search size={18} />
              <div>
                <strong>Busca rápida</strong>
                <p>Use Ctrl + K ou ⌘ + K para abrir a busca de qualquer seção.</p>
              </div>
            </div>
            <div className="dialog-note">
              <UsersRound size={18} />
              <div><strong>Permissões por perfil</strong><p>Professores consultam somente as turmas e avaliações autorizadas.</p></div>
            </div>
          </Modal>
        );
      case "record": {
        const { record, page: module } = dialog;
        return (
          <Modal
            key="record"
            title={record.name}
            description={record.detail}
            icon={pages[module].icon}
            close={close}
          >
            <dl className="detail-list">
              <div>
                <dt>{recordLabels[module].code}</dt>
                <dd>{record.code}</dd>
              </div>
              <div>
                <dt>{recordLabels[module].info}</dt>
                <dd>{record.information}</dd>
              </div>
            </dl>
            {module === "students" && Number.isSafeInteger(Number(record.id)) && Number(record.id) > 0 && (
              <StudentDetails id={Number(record.id)} />
            )}
          </Modal>
        );
      }
    }
  }

  if (!session) return <LoginPage onLogin={signIn} />;

  return (
    <div className="app-shell">
      <a className="skip-link" href="#conteudo">
        Pular para o conteúdo
      </a>
      {menuOpen && (
        <button
          className="menu-overlay"
          aria-label="Fechar menu"
          onClick={() => setMenuOpen(false)}
        />
      )}
      <aside className={`sidebar ${menuOpen ? "is-open" : ""}`} id="menu-principal">
        <div className="sidebar-head">
          <button
            className="brand"
            onClick={() => navigate("overview")}
            aria-label="AxynTara, visão geral"
          >
            <span className="brand-mark">
              <img src="/axyntara-mark.png" alt="" />
            </span>
            <span>
              <strong>AxynTara</strong>
              <small>Conhecimento em evolução</small>
            </span>
          </button>
          <button
            className="icon-button close-menu"
            onClick={() => setMenuOpen(false)}
            aria-label="Fechar menu"
          >
            <X size={20} />
          </button>
        </div>

        <div className="campus-card">
          <span className="campus-icon">
            <Building2 size={17} strokeWidth={1.7} />
          </span>
          <div>
            <strong>AxynTara</strong>
            <span>Painel institucional</span>
          </div>
        </div>

        <nav aria-label="Navegação principal">
          <p className="nav-caption">Espaço de trabalho</p>
          {availablePages.map((item) => {
            const { icon: Icon, title } = pages[item];
            return (
              <button
                key={item}
                className="nav-item"
                aria-current={page === item ? "page" : undefined}
                onClick={() => navigate(item)}
              >
                <Icon size={18} strokeWidth={1.75} />
                <span>{title}</span>
                {page === item && <ChevronRight className="nav-arrow" size={14} />}
              </button>
            );
          })}
        </nav>

        <nav className="sidebar-system" aria-label="Sistema">
          <p className="nav-caption">Sistema</p>
          <button className="nav-item" onClick={() => setDialog({ kind: "settings" })}>
            <Settings2 size={18} strokeWidth={1.75} />
            <span>Configurações</span>
          </button>
          <button className="nav-item" onClick={() => setDialog({ kind: "help" })}>
            <CircleHelp size={18} strokeWidth={1.75} />
            <span>Central de ajuda</span>
          </button>
        </nav>

        <div className="sidebar-footer">
          <div className="demo-panel api-status" data-state={apiHealth} role="status" aria-live="polite">
            <span className="demo-dot" />
            <div>
              <strong>{apiHealth === "online" ? "API conectada" : apiHealth === "offline" ? "API indisponível" : "Verificando API…"}</strong>
              <small>{apiHealth === "online" ? "Banco acadêmico acessível" : apiHealth === "offline" ? "Confira o servidor e a conexão MySQL" : "Checando conexão com o banco"}</small>
            </div>
          </div>
        </div>
      </aside>

      <div className="main-shell">
        <header className="topbar">
          <button
            className="icon-button menu-button"
            onClick={() => setMenuOpen(true)}
            aria-label="Abrir menu"
            aria-expanded={menuOpen}
            aria-controls="menu-principal"
          >
            <Menu size={21} />
          </button>
          <div className="breadcrumbs">
            <span>Gestão acadêmica</span>
            <ChevronRight size={14} />
            <strong>{pageInfo.title}</strong>
          </div>
          <div className="topbar-actions">
            <button
              className="search-trigger"
              onClick={() => setDialog({ kind: "search" })}
              aria-label="Abrir busca"
              aria-keyshortcuts="Control+K Meta+K"
            >
              <Search size={17} />
              <span>Buscar no painel...</span>
              <kbd>{/Mac|iPhone|iPad/.test(navigator.platform) ? "⌘ K" : "Ctrl K"}</kbd>
            </button>
            <button
              className="icon-button notification-button"
              onClick={() => {
                setUnread(false);
                setDialog({ kind: "notifications" });
              }}
              aria-label={unread ? "Notificações com novas atividades" : "Notificações"}
            >
              <Bell size={19} strokeWidth={1.75} />
              {unread && <i />}
            </button>
            <span className="topbar-divider" />
            <button
              className="profile-button"
              onClick={() => setDialog({ kind: "profile" })}
              aria-label={`Perfil de ${session.email}`}
            >
              <span className="profile-avatar">{initials(session.email.split("@")[0])}</span>
              <span className="profile-copy">
                <strong>{session.email}</strong>
                <small>{session.role === "Admin" ? "Administrador" : "Professor"}</small>
              </span>
              <ChevronDown className="profile-chevron" size={14} />
            </button>
          </div>
        </header>

        <main className="content" id="conteudo" tabIndex={-1}>
          <div className="page-heading">
            <div>
              <p className="page-eyebrow">Painel acadêmico</p>
              <h1>{pageInfo.title}</h1>
              <p className="page-description">{pageInfo.description}</p>
            </div>
            {canCreateCurrent && (
              <div className="page-actions">
                <button className="primary-button" onClick={() => {
                  if (page === "overview" || page === "students") setDialog({ kind: "student" });
                  else if (page === "enrollments" || page === "grades") setDialog({ kind: "academic", page });
                  else setDialog({ kind: "editor", page: page as CatalogPage });
                }}>
                  <Plus size={17} strokeWidth={2.3} /> {page === "overview" ? "Novo aluno" : page === "students" ? "Novo aluno" : page === "professors" ? "Novo professor" : page === "disciplines" ? "Nova disciplina" : page === "classes" ? "Nova turma" : page === "enrollments" ? "Nova matrícula" : "Nova nota"}
                </button>
              </div>
            )}
          </div>

          {page === "overview" && (
            <>
              {dashboardError && <div className="dashboard-error" role="alert"><span>{dashboardError}</span><button className="secondary-button" onClick={() => setReloadVersion((version) => version + 1)}>Tentar novamente</button></div>}
              <Dashboard
                summary={dashboardSummary}
                enrollments={apiEnrollments}
                grades={apiGrades}
                activity={latest}
                onActivities={() => navigate("activities")}
                onGrades={() => navigate("grades")}
              />
            </>
          )}
          {tablePage && (
            <RecordTable
              key={tablePage}
              page={tablePage}
              items={allRecords[tablePage]}
              onRecord={(record) => setDialog({ kind: "record", page: tablePage, record })}
              onEdit={tablePage === "students" && session.role === "Admin" ? (record) => {
                editAcademicRecord(tablePage, record);
              } : canEditCurrent ? (record) => editAcademicRecord(tablePage, record) : undefined}
              onDelete={canDeleteCurrent ? (record) => deleteAcademicRecord(tablePage, record) : undefined}
              onManageAccess={tablePage === "professors" && session.role === "Admin" ? (record) => {
                const professor = apiProfessors.find((item) => String(item.id) === record.id);
                if (professor) setDialog({ kind: "professor-access", professor });
              } : undefined}
              loading={tablePage === "students" ? studentsLoading : tablePage === "professors" ? professorsLoading : tablePage === "disciplines" ? disciplinesLoading : tablePage === "classes" ? classesLoading : tablePage === "enrollments" ? enrollmentsLoading : tablePage === "grades" && gradesLoading}
              error={tablePage === "students" ? studentsError : tablePage === "professors" ? professorsError : tablePage === "disciplines" ? disciplinesError : tablePage === "classes" ? classesError : tablePage === "enrollments" ? enrollmentsError : tablePage === "grades" ? gradesError : ""}
              onRetry={() => setReloadVersion((version) => version + 1)}
            />
          )}
          {page === "activities" && (
            <section className="surface list-panel subpage-panel">
              <div className="panel-head">
                <div>
                  <h2>Histórico recente</h2>
                  <p>Cadastros e atualizações acadêmicas</p>
                </div>
                <span className="tone-icon" data-tone="cyan">
                  <ActivityIcon size={18} />
                </span>
              </div>
              <ActivityList items={latest} />
            </section>
          )}
          {page === "audit" && session.role === "Admin" && <AuditTrailPage key={`${session.email}:${session.role}`} />}
        </main>
      </div>

      {renderDialog()}
      {notice && (
        <div className="toast" role="status">
          <span className="tone-icon" data-tone="cyan">
            <Check size={17} />
          </span>
          {notice}
          <button
            className="icon-button"
            onClick={() => setNotice("")}
            aria-label="Dispensar mensagem"
          >
            <X size={17} />
          </button>
        </div>
      )}
    </div>
  );
}
