export type RecordPage = "students" | "professors" | "disciplines" | "classes" | "enrollments" | "grades";

export type AcademicRecord = {
  id: string;
  name: string;
  detail: string;
  code: string;
  information: string;
};

export type Activity = {
  id: string;
  initials: string;
  name: string;
  detail: string;
  time: string;
  tone: "cyan" | "amber" | "blue";
};

export const normalize = (value: string) =>
  value.normalize("NFD").replace(/\p{M}/gu, "").toLocaleLowerCase("pt-BR").trim();
