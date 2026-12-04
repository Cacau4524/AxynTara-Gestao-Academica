import { useId, useState } from "react";
import {
  ArrowRight,
  ChartNoAxesCombined,
  ChartPie,
  CircleCheck,
  GraduationCap,
  Layers3,
  NotebookPen,
  UsersRound,
  type LucideIcon,
} from "lucide-react";
import type { DashboardSummary, Enrollment, Grade } from "./api/contracts";
import type { Activity as AcademicActivity } from "./academic-data";

function Metric({
  icon: Icon,
  tone,
  label,
  value,
  description,
}: {
  icon: LucideIcon;
  tone: string;
  label: string;
  value: string;
  description: string;
}) {
  return (
    <article className="surface metric-card" data-tone={tone}>
      <div className="metric-label">
        <span className="tone-icon"><Icon size={17} strokeWidth={1.8} /></span>
        <h2>{label}</h2>
      </div>
      <strong className="metric-value">{value}</strong>
      <p className="metric-description">{description}</p>
    </article>
  );
}

function EnrollmentChart({ enrollments }: { enrollments: Enrollment[] }) {
  const grouped = new Map<string, number>();
  for (const enrollment of enrollments) {
    grouped.set(enrollment.disciplineName, (grouped.get(enrollment.disciplineName) ?? 0) + 1);
  }
  const data = [...grouped.entries()].sort((a, b) => b[1] - a[1]).slice(0, 6);
  const maximum = Math.max(1, ...data.map(([, count]) => count));

  return (
    <article className="surface chart-panel">
      <div className="panel-head">
        <div><h2>Matrículas por disciplina</h2><p>Registros retornados pela API</p></div>
        <span className="tone-icon panel-icon" data-tone="cyan"><ChartNoAxesCombined size={18} /></span>
      </div>
      <div className="chart-summary"><strong>{enrollments.length.toLocaleString("pt-BR")}</strong><span className="chart-caption">matrículas no escopo atual</span></div>
      {data.length ? (
        <div className="bar-chart" aria-label="Matrículas por disciplina">
          <div className="bar-axis" aria-hidden="true">{[maximum, Math.ceil(maximum / 2), 0].map((value, index) => <span key={index}>{value}</span>)}</div>
          <div className="bar-plot">
            <div className="bar-grid" aria-hidden="true"><i /><i /><i /></div>
            <div className="bar-columns">
              {data.map(([name, count]) => (
                <div key={name} className="bar-group" tabIndex={0} role="img" aria-label={`${name}: ${count} matrículas`}>
                  <div className="bar-pair" aria-hidden="true"><div className="bar current" style={{ height: `${(count / maximum) * 100}%` }} /></div>
                  <span className="bar-tooltip"><strong>{name}</strong><span>{count} matrículas</span></span>
                  <span className="bar-month" title={name}>{name.length > 9 ? `${name.slice(0, 8)}…` : name}</span>
                </div>
              ))}
            </div>
          </div>
        </div>
      ) : <p className="empty-state chart-empty">Nenhuma matrícula disponível para este perfil.</p>}
    </article>
  );
}

const scoreBands = [
  { label: "0–3,9", test: (score: number) => score < 4, color: "#6f87a3" },
  { label: "4–5,9", test: (score: number) => score >= 4 && score < 6, color: "#f6b27d" },
  { label: "6–7,9", test: (score: number) => score >= 6 && score < 8, color: "#55d8f2" },
  { label: "8–10", test: (score: number) => score >= 8, color: "#ad70f5" },
];

function PerformanceChart({ grades, average }: { grades: Grade[]; average: number | null }) {
  const [chosen, setChosen] = useState(0);
  const gradient = useId();
  const counts = scoreBands.map((band) => grades.filter((grade) => band.test(grade.value)).length);
  const total = counts.reduce((sum, value) => sum + value, 0);
  const percentages = counts.map((value) => total ? (value / total) * 100 : 0);

  return (
    <article className="surface chart-panel performance-panel">
      <div className="panel-head">
        <div><h2>Notas registradas</h2><p>Distribuição por faixa de nota</p></div>
        <span className="tone-icon panel-icon" data-tone="violet"><ChartPie size={18} /></span>
      </div>
      {total ? (
        <>
          <div className="donut">
            <svg viewBox="0 0 176 176" aria-hidden="true">
              <defs><linearGradient id={gradient}><stop stopColor="#55d8f2" /><stop offset="1" stopColor="#ad70f5" /></linearGradient></defs>
              <circle cx="88" cy="88" r="71" className="donut-track" />
              <g transform="rotate(-90 88 88)">
                {percentages.map((value, index) => (
                  value > 0 && <circle key={scoreBands[index].label} cx="88" cy="88" r="71" pathLength="100" fill="none" stroke={scoreBands[index].color} strokeWidth={index === chosen ? 13 : 10} strokeDasharray={`${Math.max(0, value - 0.8)} ${100 - Math.max(0, value - 0.8)}`} strokeDashoffset={-percentages.slice(0, index).reduce((sum, item) => sum + item, 0)} />
                ))}
              </g>
            </svg>
            <div className="donut-center" aria-live="polite"><strong>{average === null ? "—" : average.toLocaleString("pt-BR", { maximumFractionDigits: 2 })}</strong><span>{average === null ? "Sem média" : "Média geral"}</span></div>
          </div>
          <div className="outcome-list" aria-label="Faixas das notas registradas">
            {scoreBands.map((band, index) => (
              <button key={band.label} aria-pressed={chosen === index} onClick={() => setChosen(index)}>
                <i style={{ backgroundColor: band.color }} /><span>{band.label}</span><strong>{counts[index]}</strong>
              </button>
            ))}
          </div>
        </>
      ) : <p className="empty-state chart-empty">Nenhuma nota registrada para este perfil.</p>}
    </article>
  );
}

export function ActivityList({ items }: { items: AcademicActivity[] }) {
  return items.length ? (
    <ul className="activity-list">
      {items.map((item) => (
        <li key={item.id}>
          <span className="activity-avatar" data-tone={item.tone} aria-hidden="true">{item.initials}</span>
          <div className="min-w-0 flex-1"><strong>{item.name}</strong><p>{item.detail}</p></div>
          <time>{item.time}</time>
        </li>
      ))}
    </ul>
  ) : <p className="empty-state">Nenhuma atividade recente disponível.</p>;
}

function RecentGrades({ grades, onGrades }: { grades: Grade[]; onGrades: () => void }) {
  const recent = [...grades].sort((a, b) => Date.parse(b.recordedAtUtc) - Date.parse(a.recordedAtUtc)).slice(0, 4);
  return (
    <article className="surface list-panel">
      <div className="panel-head">
        <div><h2>Avaliações recentes</h2><p>Notas registradas pela API</p></div>
        <button className="text-button" onClick={onGrades}>Ver notas <ArrowRight size={14} /></button>
      </div>
      {recent.length ? <ul className="recent-grade-list">{recent.map((grade) => <li key={grade.id}><span className="tone-icon" data-tone="cyan"><NotebookPen size={15} /></span><span className="min-w-0 flex-1"><strong>{grade.studentName}</strong><small>{grade.assessmentName} · {grade.disciplineName}</small></span><b>{grade.value.toLocaleString("pt-BR", { maximumFractionDigits: 2 })}</b></li>)}</ul> : <p className="empty-state">Nenhuma avaliação disponível.</p>}
    </article>
  );
}

export default function Dashboard({
  summary,
  enrollments,
  grades,
  activity,
  onActivities,
  onGrades,
}: {
  summary: DashboardSummary | null;
  enrollments: Enrollment[];
  grades: Grade[];
  activity: AcademicActivity[];
  onActivities: () => void;
  onGrades: () => void;
}) {
  const metrics: { icon: LucideIcon; tone: string; label: string; value: string; description: string }[] = [
    { icon: UsersRound, tone: "cyan", label: "Alunos ativos", value: summary ? summary.activeStudents.toLocaleString("pt-BR") : "—", description: "Registros no escopo do seu perfil" },
    { icon: GraduationCap, tone: "blue", label: "Professores ativos", value: summary?.activeProfessors == null ? "Restrito" : summary.activeProfessors.toLocaleString("pt-BR"), description: summary?.activeProfessors == null ? "Indicador disponível para administradores" : "Docentes ativos cadastrados" },
    { icon: Layers3, tone: "amber", label: "Turmas ativas", value: summary ? summary.activeClasses.toLocaleString("pt-BR") : "—", description: "Turmas visíveis neste perfil" },
    { icon: CircleCheck, tone: "green", label: "Média das avaliações", value: summary?.averageGrade == null ? "Sem notas" : `${summary.averageGrade.toLocaleString("pt-BR", { maximumFractionDigits: 2 })}/10`, description: `${summary?.assessments ?? 0} avaliações registradas` },
  ];

  return (
    <div className="dashboard">
      <section className="metrics" aria-label="Indicadores acadêmicos">
        {metrics.map((metric) => <Metric key={metric.label} {...metric} />)}
      </section>
      <section className="dashboard-grid" aria-label="Análises acadêmicas">
        <EnrollmentChart enrollments={enrollments} />
        <PerformanceChart grades={grades} average={summary?.averageGrade ?? null} />
      </section>
      <section className="dashboard-grid" aria-label="Movimentações acadêmicas">
        <article className="surface list-panel">
          <div className="panel-head"><div><h2>Atividades recentes</h2><p>Movimentações calculadas a partir dos registros da API</p></div><button className="text-button" onClick={onActivities}>Ver tudo <ArrowRight size={14} /></button></div>
          <ActivityList items={activity.slice(0, 4)} />
        </article>
        <RecentGrades grades={grades} onGrades={onGrades} />
      </section>
    </div>
  );
}
