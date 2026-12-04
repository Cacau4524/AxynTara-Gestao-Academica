import { useId, useState } from "react";
import {
  ArrowDownRight,
  ArrowRight,
  ArrowUpRight,
  CalendarDays,
  ChartNoAxesCombined,
  ChartPie,
  CircleCheck,
  GraduationCap,
  Layers3,
  MapPin,
  UsersRound,
  type LucideIcon,
} from "lucide-react";
import {
  currentTerm,
  formatNumber,
  schedule,
  terms,
  type Activity,
  type CampusEvent,
  type Term,
} from "./academic-data";

const sparklines = [
  "M1 25 9 22 17 24 25 15 33 18 41 11 49 13 57 5 65 7 73 2",
  "M1 25 9 21 17 23 25 18 33 19 41 11 49 14 57 8 65 9 73 4",
  "M1 27 9 22 17 23 25 17 33 18 41 11 49 13 57 7 65 8 73 2",
  "M1 25 9 26 17 20 25 21 33 16 41 17 49 10 57 11 65 5 73 3",
];

function Metric({
  icon: Icon,
  tone,
  label,
  value,
  change,
  comparison,
  index,
}: {
  icon: LucideIcon;
  tone: string;
  label: string;
  value: string;
  change: string;
  comparison: string;
  index: number;
}) {
  const gradient = useId();
  return (
    <article className="surface metric-card" data-tone={tone}>
      <div className="metric-label">
        <span className="tone-icon">
          <Icon size={17} strokeWidth={1.8} />
        </span>
        <h2>{label}</h2>
      </div>
      <strong className="metric-value">{value}</strong>
      <div className="metric-comparison">
        <span>
          <ArrowUpRight size={12} /> {change}
        </span>
        <span>vs. {comparison}</span>
      </div>
      <svg className="sparkline" viewBox="0 0 74 34" width="74" height="34" aria-hidden="true">
        <defs>
          <linearGradient id={gradient} x1="0" x2="0" y1="0" y2="1">
            <stop stopColor="currentColor" stopOpacity=".22" />
            <stop offset="1" stopColor="currentColor" stopOpacity="0" />
          </linearGradient>
        </defs>
        <path fill={`url(#${gradient})`} d={`${sparklines[index]} L73 34 H1 Z`} />
        <path
          d={sparklines[index]}
          fill="none"
          stroke="currentColor"
          strokeWidth="1.35"
          strokeLinecap="round"
          strokeLinejoin="round"
        />
      </svg>
    </article>
  );
}

function EnrollmentChart({ term }: { term: Term }) {
  const data = terms[term];
  const total = data.enrollments.reduce((sum, value) => sum + value, 0);
  const previousTotal = data.previous.reduce((sum, value) => sum + value, 0);
  const change = ((total - previousTotal) / previousTotal) * 100;
  const Trend = change >= 0 ? ArrowUpRight : ArrowDownRight;
  const max = 300;

  return (
    <article className="surface chart-panel">
      <div className="panel-head">
        <div>
          <h2>Evolução de matrículas</h2>
          <p>Novos ingressos por mês</p>
        </div>
        <span className="tone-icon panel-icon" data-tone="cyan">
          <ChartNoAxesCombined size={18} />
        </span>
      </div>
      <div className="chart-summary">
        <div className="flex flex-wrap items-center gap-2.5">
          <strong>{formatNumber(total)}</strong>
          <span className="change-badge" title={`Variação em relação a ${data.comparison}`}>
            <Trend size={13} /> {formatNumber(Math.round(change * 10) / 10)}%
          </span>
        </div>
        <div className="chart-key" aria-label="Legenda de matrículas">
          <span>
            <i /> {term}
          </span>
          <span>
            <i /> {data.comparison}
          </span>
        </div>
      </div>
      <div className="bar-chart" aria-label={`Matrículas em ${term} e ${data.comparison}`}>
        <div className="bar-axis" aria-hidden="true">
          {[300, 225, 150, 75, 0].map((value) => (
            <span key={value}>{value}</span>
          ))}
        </div>
        <div className="bar-plot">
          <div className="bar-grid" aria-hidden="true">
            <i />
            <i />
            <i />
            <i />
            <i />
          </div>
          <div className="bar-columns">
            {data.months.map((month, index) => (
              <div
                key={month}
                className="bar-group"
                tabIndex={0}
                role="img"
                aria-label={`${month}: ${data.enrollments[index]} matrículas em ${term}, ${data.previous[index]} em ${data.comparison}`}
              >
                <div className="bar-pair" aria-hidden="true">
                  <div
                    className="bar current"
                    style={{ height: `${(data.enrollments[index] / max) * 100}%` }}
                  />
                  <div
                    className="bar previous"
                    style={{ height: `${(data.previous[index] / max) * 100}%` }}
                  />
                </div>
                <span className="bar-tooltip" aria-hidden="true">
                  <strong>{month}</strong>
                  <span>
                    {term}: <b>{data.enrollments[index]}</b>
                  </span>
                  <span>
                    {data.comparison}: <b>{data.previous[index]}</b>
                  </span>
                </span>
                <span className="bar-month" aria-hidden="true">
                  {month}
                </span>
              </div>
            ))}
          </div>
        </div>
      </div>
    </article>
  );
}

const outcomeLabels = ["Aprovados", "Em recuperação", "Reprovados"];
const outcomeCenters = ["Aprovação", "Recuperação", "Reprovação"];
const outcomeColors = ["#50d9df", "#f6b27d", "#6f87a3"];

function PerformanceChart({ term }: { term: Term }) {
  const [chosen, setChosen] = useState(0);
  const outcomes = terms[term].outcomes;
  const gap = 1.1;

  return (
    <article className="surface chart-panel performance-panel">
      <div className="panel-head">
        <div>
          <h2>Desempenho acadêmico</h2>
          <p>Distribuição por resultado</p>
        </div>
        <span className="tone-icon panel-icon" data-tone="amber">
          <ChartPie size={18} />
        </span>
      </div>
      <div className="donut">
        <svg viewBox="0 0 176 176" aria-hidden="true">
          <circle cx="88" cy="88" r="85" className="donut-guide" />
          <circle cx="88" cy="88" r="71" className="donut-track" />
          <g transform="rotate(-90 88 88)">
            {outcomes.map((value, index) => (
              <circle
                key={outcomeLabels[index]}
                cx="88"
                cy="88"
                r="71"
                pathLength="100"
                fill="none"
                stroke={outcomeColors[index]}
                strokeWidth={index === chosen ? 13 : 11}
                strokeDasharray={`${value - gap} ${100 - value + gap}`}
                strokeDashoffset={-outcomes.slice(0, index).reduce((sum, item) => sum + item, 0)}
              />
            ))}
          </g>
        </svg>
        <div className="donut-center" aria-live="polite">
          <strong>{formatNumber(outcomes[chosen])}%</strong>
          <span>{outcomeCenters[chosen]}</span>
        </div>
      </div>
      <div className="outcome-list" aria-label="Resultados acadêmicos">
        {outcomes.map((value, index) => (
          <button
            key={outcomeLabels[index]}
            aria-pressed={chosen === index}
            onClick={() => setChosen(index)}
          >
            <i style={{ backgroundColor: outcomeColors[index] }} />
            <span>{outcomeLabels[index]}</span>
            <strong>{formatNumber(value)}%</strong>
          </button>
        ))}
      </div>
    </article>
  );
}

export function ActivityList({ items }: { items: Activity[] }) {
  return (
    <ul className="activity-list">
      {items.map((item) => (
        <li key={item.id}>
          <span className="activity-avatar" data-tone={item.tone} aria-hidden="true">
            {item.initials}
          </span>
          <div className="min-w-0 flex-1">
            <strong>{item.name}</strong>
            <p>{item.detail}</p>
          </div>
          <time>{item.time}</time>
        </li>
      ))}
    </ul>
  );
}

export function ScheduleList({ onEvent }: { onEvent: (event: CampusEvent) => void }) {
  return (
    <ul className="schedule-list">
      {schedule.map((event) => (
        <li key={event.time}>
          <button onClick={() => onEvent(event)} data-tone={event.tone}>
            <time>{event.time}</time>
            <span className="schedule-marker" aria-hidden="true" />
            <span className="min-w-0 flex-1">
              <strong>{event.title}</strong>
              <span className="schedule-room">
                <MapPin size={12} /> {event.room}
              </span>
            </span>
            <span className="type-badge">{event.type}</span>
          </button>
        </li>
      ))}
    </ul>
  );
}

export default function Dashboard({
  term,
  studentCount,
  activity,
  onActivities,
  onCalendar,
  onEvent,
}: {
  term: Term;
  studentCount: number;
  activity: Activity[];
  onActivities: () => void;
  onCalendar: () => void;
  onEvent: (event: CampusEvent) => void;
}) {
  const data = terms[term];

  return (
    <div className="dashboard">
      <section className="metrics" aria-label="Indicadores acadêmicos">
        <Metric
          icon={UsersRound}
          tone="cyan"
          label="Alunos ativos"
          value={formatNumber(data.students + (term === currentTerm ? studentCount : 0))}
          change={data.changes[0]}
          comparison={data.comparison}
          index={0}
        />
        <Metric
          icon={GraduationCap}
          tone="blue"
          label="Professores ativos"
          value={formatNumber(data.professors)}
          change={data.changes[1]}
          comparison={data.comparison}
          index={1}
        />
        <Metric
          icon={Layers3}
          tone="amber"
          label="Turmas em andamento"
          value={formatNumber(data.classes)}
          change={data.changes[2]}
          comparison={data.comparison}
          index={2}
        />
        <Metric
          icon={CircleCheck}
          tone="green"
          label="Taxa de aprovação"
          value={`${formatNumber(data.outcomes[0])}%`}
          change={data.changes[3]}
          comparison={data.comparison}
          index={3}
        />
      </section>
      <section className="dashboard-grid" aria-label="Análises acadêmicas">
        <EnrollmentChart term={term} />
        <PerformanceChart term={term} />
      </section>
      <section className="dashboard-grid" aria-label="Rotina do campus">
        <article className="surface list-panel">
          <div className="panel-head">
            <div>
              <h2>Atividades recentes</h2>
              <p>Últimas movimentações do campus</p>
            </div>
            <button className="text-button" onClick={onActivities}>
              Ver tudo <ArrowRight size={14} />
            </button>
          </div>
          <ActivityList items={activity.slice(0, 3)} />
        </article>
        <article className="surface list-panel">
          <div className="panel-head">
            <div>
              <h2>Agenda acadêmica</h2>
              <p>
                <CalendarDays size={13} /> Programação de hoje
              </p>
            </div>
            <button className="text-button" onClick={onCalendar}>
              Ver agenda <ArrowRight size={14} />
            </button>
          </div>
          <ScheduleList onEvent={onEvent} />
        </article>
      </section>
    </div>
  );
}
