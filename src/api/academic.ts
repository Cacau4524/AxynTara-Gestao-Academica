import { jsonBody, request } from "./client";
import type { Enrollment, Grade, SaveEnrollmentRequest, SaveGradeRequest } from "./contracts";

export const getEnrollments = (schoolClassId?: number) => {
  const query = schoolClassId ? `?schoolClassId=${encodeURIComponent(schoolClassId)}` : "";
  return request<Enrollment[]>(`/enrollments${query}`);
};

export const createEnrollment = (value: SaveEnrollmentRequest) =>
  request<Enrollment>("/enrollments", { method: "POST", body: jsonBody(value) });

export const deleteEnrollment = (id: number) => request<void>(`/enrollments/${id}`, { method: "DELETE" });

export const getGrades = (studentId?: number) => {
  const query = studentId ? `?studentId=${encodeURIComponent(studentId)}` : "";
  return request<Grade[]>(`/grades${query}`);
};

export const createGrade = (value: SaveGradeRequest) =>
  request<Grade>("/grades", { method: "POST", body: jsonBody(value) });

export const updateGrade = (id: number, value: SaveGradeRequest) =>
  request<Grade>(`/grades/${id}`, { method: "PUT", body: jsonBody(value) });

export const deleteGrade = (id: number) => request<void>(`/grades/${id}`, { method: "DELETE" });
