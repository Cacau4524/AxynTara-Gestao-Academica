import { jsonBody, request } from "./client";
import type {
  Discipline,
  Professor,
  SaveDisciplineRequest,
  SaveProfessorRequest,
  SaveSchoolClassRequest,
  SchoolClass,
} from "./contracts";

export const getProfessors = () => request<Professor[]>("/professors");
export const createProfessor = (value: SaveProfessorRequest) =>
  request<Professor>("/professors", { method: "POST", body: jsonBody(value) });
export const updateProfessor = (id: number, value: SaveProfessorRequest) =>
  request<Professor>(`/professors/${id}`, { method: "PUT", body: jsonBody(value) });
export const deleteProfessor = (id: number) => request<void>(`/professors/${id}`, { method: "DELETE" });

export const getDisciplines = () => request<Discipline[]>("/disciplines");
export const createDiscipline = (value: SaveDisciplineRequest) =>
  request<Discipline>("/disciplines", { method: "POST", body: jsonBody(value) });
export const updateDiscipline = (id: number, value: SaveDisciplineRequest) =>
  request<Discipline>(`/disciplines/${id}`, { method: "PUT", body: jsonBody(value) });
export const deleteDiscipline = (id: number) => request<void>(`/disciplines/${id}`, { method: "DELETE" });

export const getClasses = () => request<SchoolClass[]>("/classes");
export const createClass = (value: SaveSchoolClassRequest) =>
  request<SchoolClass>("/classes", { method: "POST", body: jsonBody(value) });
export const updateClass = (id: number, value: SaveSchoolClassRequest) =>
  request<SchoolClass>(`/classes/${id}`, { method: "PUT", body: jsonBody(value) });
export const deleteClass = (id: number) => request<void>(`/classes/${id}`, { method: "DELETE" });
