import { jsonBody, request } from "./client";
import type { SaveStudentRequest, Student, StudentAverage } from "./contracts";

export const getStudents = () => request<Student[]>("/students");

export const getStudent = (id: number) => request<Student>(`/students/${id}`);

export const createStudent = (student: SaveStudentRequest) =>
  request<Student>("/students", { method: "POST", body: jsonBody(student) });

export const updateStudent = (id: number, student: SaveStudentRequest) =>
  request<Student>(`/students/${id}`, { method: "PUT", body: jsonBody(student) });

export const deleteStudent = (id: number) =>
  request<void>(`/students/${id}`, { method: "DELETE" });

export const getStudentAverage = (id: number) =>
  request<StudentAverage>(`/students/${id}/average`);
