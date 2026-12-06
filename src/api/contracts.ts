export type UserRole = "Admin" | "Professor";

export type LoginResponse = {
  accessToken: string;
  expiresAtUtc: string;
  role: UserRole;
};

export type AccountResponse = {
  id: number;
  email: string;
  role: UserRole;
  professorId: number | null;
};

export type ProfessorAccount = {
  id: number;
  professorId: number;
  professorName: string;
  email: string;
  isActive: boolean;
};

export type AuditEntry = {
  id: number;
  actorAccountId: number;
  actorRole: UserRole;
  action: string;
  resource: string;
  targetId: number | null;
  traceId: string;
  occurredAtUtc: string;
};

export type Student = {
  id: number;
  fullName: string;
  email: string | null;
  enrollmentNumber: string;
  isActive: boolean;
  createdAtUtc: string;
};

export type SaveStudentRequest = {
  fullName: string;
  email: string;
  cpf: string;
  enrollmentNumber: string;
  isActive: boolean;
};

export type Professor = {
  id: number;
  fullName: string;
  email: string;
  staffNumber: string;
  isActive: boolean;
  createdAtUtc: string;
};

export type Discipline = {
  id: number;
  name: string;
  code: string;
  description: string | null;
};

export type SchoolClass = {
  id: number;
  name: string;
  academicYear: number;
  disciplineId: number;
  disciplineName: string;
  professorId: number;
  professorName: string;
  isActive: boolean;
};

export type Enrollment = {
  id: number;
  studentId: number;
  studentName: string;
  schoolClassId: number;
  schoolClassName: string;
  academicYear: number;
  disciplineName: string;
  enrolledAtUtc: string;
};

export type Grade = {
  id: number;
  enrollmentId: number;
  studentId: number;
  studentName: string;
  schoolClassId: number;
  schoolClassName: string;
  disciplineName: string;
  professorId: number | null;
  assessmentName: string;
  value: number;
  recordedAtUtc: string;
};

export type StudentAverage = {
  studentId: number;
  studentName: string;
  assessmentCount: number;
  averageScore: number | null;
  passingScore: number;
  result: string;
};

export type DashboardSummary = {
  activeStudents: number;
  activeProfessors: number | null;
  activeClasses: number;
  enrollments: number;
  assessments: number;
  averageGrade: number | null;
};

export type SaveProfessorRequest = {
  fullName: string;
  email: string;
  cpf: string;
  staffNumber: string;
  isActive: boolean;
};

export type SaveDisciplineRequest = {
  name: string;
  code: string;
  description?: string | null;
};

export type SaveSchoolClassRequest = {
  name: string;
  academicYear: number;
  disciplineId: number;
  professorId: number;
  isActive: boolean;
};

export type SaveEnrollmentRequest = {
  studentId: number;
  schoolClassId: number;
};

export type SaveGradeRequest = {
  enrollmentId: number;
  assessmentName: string;
  value: number;
};
