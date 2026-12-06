import { useState, type FormEvent } from "react";
import { ApiError } from "../api/client";
import type {
  Enrollment,
  Grade,
  SaveEnrollmentRequest,
  SaveGradeRequest,
  SchoolClass,
  Student,
} from "../api/contracts";

export default function AcademicEditor({
  page,
  record,
  students,
  classes,
  enrollments,
  onSave,
  close,
}: {
  page: "enrollments" | "grades";
  record?: Enrollment | Grade;
  students: Student[];
  classes: SchoolClass[];
  enrollments: Enrollment[];
  onSave: (value: SaveEnrollmentRequest | SaveGradeRequest) => Promise<void>;
  close: () => void;
}) {
  const [error, setError] = useState("");
  const [saving, setSaving] = useState(false);
  const editingGrade = page === "grades" && Boolean(record);
  const activeStudents = students.filter((item) => item.isActive);
  const activeClasses = classes.filter((item) => item.isActive);
  const missingPrerequisites = page === "enrollments"
    ? activeStudents.length === 0 || activeClasses.length === 0
    : enrollments.length === 0;

  async function submit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    const values = new FormData(event.currentTarget);
    const field = (key: string) => String(values.get(key) ?? "").trim();
    const payload = page === "enrollments"
      ? { studentId: Number(field("studentId")), schoolClassId: Number(field("schoolClassId")) }
      : { enrollmentId: Number(field("enrollmentId")), assessmentName: field("assessmentName"), value: Number(field("value")) };

    setError("");
    setSaving(true);
    try {
      await onSave(payload);
    } catch (cause) {
      setError(cause instanceof ApiError ? cause.message : "Não foi possível salvar o registro.");
    } finally {
      setSaving(false);
    }
  }

  return (
    <form className="student-form" onSubmit={submit}>
      {page === "enrollments" && (
        <>
          <label>Aluno<select name="studentId" required defaultValue="" data-initial-focus><option value="" disabled>Selecione um aluno</option>{activeStudents.map((item) => <option key={item.id} value={item.id}>{item.enrollmentNumber} · {item.fullName}</option>)}</select></label>
          <label>Turma<select name="schoolClassId" required defaultValue=""><option value="" disabled>Selecione uma turma</option>{activeClasses.map((item) => <option key={item.id} value={item.id}>{item.name} · {item.disciplineName}</option>)}</select></label>
        </>
      )}
      {page === "grades" && (
        <>
          <label>Matrícula<select name="enrollmentId" required defaultValue={editingGrade ? (record as Grade).enrollmentId : ""} data-initial-focus><option value="" disabled>Selecione uma matrícula</option>{enrollments.map((item) => <option key={item.id} value={item.id}>{item.studentName} · {item.schoolClassName}</option>)}</select></label>
          <label>Nome da avaliação<input name="assessmentName" required minLength={2} maxLength={100} defaultValue={editingGrade ? (record as Grade).assessmentName : ""} placeholder="Prova 1" /></label>
          <label>Nota (0 a 10)<input name="value" type="number" required min={0} max={10} step="0.1" defaultValue={editingGrade ? (record as Grade).value : ""} /></label>
        </>
      )}
      {page === "enrollments" && activeStudents.length === 0 && <p className="form-hint">Nenhum aluno ativo está disponível. Cadastre ou reative um aluno antes de criar a matrícula.</p>}
      {page === "enrollments" && activeClasses.length === 0 && <p className="form-hint">Nenhuma turma ativa está disponível. Cadastre ou reative uma turma antes de criar a matrícula.</p>}
      {page === "grades" && enrollments.length === 0 && <p className="form-hint">Não há matrículas para receber notas.</p>}
      {error && <p className="form-error" role="alert">{error}</p>}
      <div className="dialog-actions">
        <button type="button" className="secondary-button" onClick={close}>Cancelar</button>
        <button type="submit" className="primary-button" disabled={saving || missingPrerequisites}>{saving ? "Salvando…" : editingGrade ? "Salvar alterações" : page === "grades" ? "Registrar nota" : "Efetivar matrícula"}</button>
      </div>
    </form>
  );
}
