export const terms = {
  "2026.1": {
    label: "1º semestre de 2026",
    comparison: "2025.1",
    months: ["Jan", "Fev", "Mar", "Abr", "Mai", "Jun"],
    enrollments: [146, 191, 169, 235, 212, 264],
    previous: [113, 147, 135, 182, 171, 204],
    students: 2847,
    professors: 184,
    classes: 62,
    changes: ["+8,4%", "+3,2%", "+6 turmas", "+2,1 p.p."],
    outcomes: [91.6, 5.4, 3],
  },
  "2025.2": {
    label: "2º semestre de 2025",
    comparison: "2024.2",
    months: ["Jul", "Ago", "Set", "Out", "Nov", "Dez"],
    enrollments: [126, 209, 185, 221, 190, 233],
    previous: [98, 163, 142, 196, 171, 187],
    students: 2706,
    professors: 178,
    classes: 58,
    changes: ["+6,2%", "+2,8%", "+4 turmas", "+1,4 p.p."],
    outcomes: [89.5, 6.9, 3.6],
  },
};

export type Term = keyof typeof terms;
export const currentTerm: Term = "2026.1";

export type RecordPage = "students" | "professors" | "disciplines" | "classes" | "enrollments" | "grades";

export type AcademicRecord = {
  id: string;
  name: string;
  detail: string;
  code: string;
  information: string;
};

export const records: Record<RecordPage, AcademicRecord[]> = {
  students: [
    {
      id: "s1",
      name: "Lucas Cardoso",
      detail: "lucas.cardoso@example.com",
      code: "2026-0142",
      information: "Engenharia de Software",
    },
    {
      id: "s2",
      name: "Mariana Silva",
      detail: "mariana.silva@example.com",
      code: "2025-0083",
      information: "Engenharia de Software",
    },
    {
      id: "s3",
      name: "Rafael Dias",
      detail: "rafael.dias@example.com",
      code: "2025-0108",
      information: "Análise e Desenvolvimento de Sistemas",
    },
    {
      id: "s4",
      name: "Beatriz Almeida",
      detail: "beatriz.almeida@example.com",
      code: "2026-0119",
      information: "Design Digital",
    },
    {
      id: "s5",
      name: "Isabela Santos",
      detail: "isabela.santos@example.com",
      code: "2026-0092",
      information: "Administração",
    },
  ],
  professors: [
    {
      id: "p1",
      name: "Helena Martins",
      detail: "helena.martins@example.com",
      code: "DOC-018",
      information: "Algoritmos e Estruturas",
    },
    {
      id: "p2",
      name: "Caio Nogueira",
      detail: "caio.nogueira@example.com",
      code: "DOC-034",
      information: "Cálculo II",
    },
    {
      id: "p3",
      name: "Camila Ribeiro",
      detail: "camila.ribeiro@example.com",
      code: "DOC-042",
      information: "Engenharia de Software",
    },
    {
      id: "p4",
      name: "Daniel Melo",
      detail: "daniel.melo@example.com",
      code: "DOC-057",
      information: "Design de Interfaces",
    },
  ],
  disciplines: [
    {
      id: "d1",
      name: "Algoritmos e Estruturas",
      detail: "Tecnologia",
      code: "COM-102",
      information: "80 horas",
    },
    {
      id: "d2",
      name: "Cálculo II",
      detail: "Ciências exatas",
      code: "MAT-204",
      information: "60 horas",
    },
    {
      id: "d3",
      name: "Engenharia de Software",
      detail: "Tecnologia",
      code: "COM-305",
      information: "80 horas",
    },
    {
      id: "d4",
      name: "Design de Interfaces",
      detail: "Design",
      code: "DSN-202",
      information: "60 horas",
    },
  ],
  classes: [
    {
      id: "c1",
      name: "Engenharia de Software · 01",
      detail: "Camila Ribeiro",
      code: "ES-01",
      information: "Manhã",
    },
    {
      id: "c2",
      name: "Análise e Desenvolvimento de Sistemas · 04",
      detail: "Helena Martins",
      code: "ADS-04",
      information: "Tarde",
    },
    {
      id: "c3",
      name: "Design Digital · 02",
      detail: "Daniel Melo",
      code: "DD-02",
      information: "Noite",
    },
    {
      id: "c4",
      name: "Cálculo II · 03",
      detail: "Caio Nogueira",
      code: "MAT-03",
      information: "Manhã",
    },
  ],
  enrollments: [],
  grades: [],
};

export type Activity = {
  id: string;
  initials: string;
  name: string;
  detail: string;
  time: string;
  tone: "cyan" | "amber" | "blue";
};

export const activities: Activity[] = [
  {
    id: "a1",
    initials: "LC",
    name: "Lucas Cardoso",
    detail: "Nova matrícula em Engenharia de Software",
    time: "Há 8 min",
    tone: "cyan",
  },
  {
    id: "a2",
    initials: "MS",
    name: "Mariana Silva",
    detail: "Nota atualizada em Cálculo II",
    time: "Há 22 min",
    tone: "blue",
  },
  {
    id: "a3",
    initials: "RD",
    name: "Rafael Dias",
    detail: "Adicionado à turma ADS-04",
    time: "Há 41 min",
    tone: "amber",
  },
  {
    id: "a4",
    initials: "BA",
    name: "Beatriz Almeida",
    detail: "Cadastro confirmado em Design Digital",
    time: "Há 1 h",
    tone: "cyan",
  },
];

export const schedule = [
  {
    time: "08:00",
    title: "Algoritmos e Estruturas",
    room: "Laboratório 04",
    type: "Aula",
    tone: "cyan",
  },
  { time: "10:20", title: "Reunião pedagógica", room: "Sala 12", type: "Reunião", tone: "amber" },
  {
    time: "14:00",
    title: "Engenharia de Software",
    room: "Auditório B",
    type: "Aula",
    tone: "blue",
  },
] as const;

export type CampusEvent = (typeof schedule)[number];

const numberFormat = new Intl.NumberFormat("pt-BR");
export const formatNumber = (value: number) => numberFormat.format(value);
export const normalize = (value: string) =>
  value.normalize("NFD").replace(/\p{M}/gu, "").toLocaleLowerCase("pt-BR").trim();
