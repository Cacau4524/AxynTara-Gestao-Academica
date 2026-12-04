import { useState, type FormEvent } from "react";
import { ApiError } from "../api/client";
import type {
  Discipline,
  Professor,
  SaveDisciplineRequest,
  SaveProfessorRequest,
  SaveSchoolClassRequest,
  SchoolClass,
} from "../api/contracts";

export type CatalogPage = "professors" | "disciplines" | "classes";
export type CatalogRecord = Professor | Discipline | SchoolClass;
export type CatalogPayload = SaveProfessorRequest | SaveDisciplineRequest | SaveSchoolClassRequest;

export default function CatalogEditor({
  page,
  record,
  professors,
  disciplines,
  onSave,
  close,
}: {
  page: CatalogPage;
  record?: CatalogRecord;
  professors: Professor[];
  disciplines: Discipline[];
  onSave: (value: CatalogPayload) => Promise<void>;
  close: () => void;
}) {
  const [error, setError] = useState("");
  const [saving, setSaving] = useState(false);
  const editing = Boolean(record);

  async function submit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    setError("");
    const values = new FormData(event.currentTarget);
    const field = (name: string) => String(values.get(name) ?? "").trim();
    let payload: CatalogPayload;
    if (page === "professors") {
      payload = {
        fullName: field("fullName"),
        email: field("email"),
        cpf: field("cpf"),
        staffNumber: field("staffNumber"),
        isActive: values.get("isActive") === "on",
      };
    } else if (page === "disciplines") {
      payload = { name: field("name"), code: field("code"), description: field("description") || null };
    } else {
      payload = {
        name: field("name"),
        academicYear: Number(field("academicYear")),
        disciplineId: Number(field("disciplineId")),
        professorId: Number(field("professorId")),
        isActive: values.get("isActive") === "on",
      };
    }

    setSaving(true);
    try {
      await onSave(payload);
    } catch (cause) {
      setError(cause instanceof ApiError ? cause.message : "Não foi possível salvar este registro.");
    } finally {
      setSaving(false);
    }
  }

  return (
    <form className="student-form" onSubmit={submit}>
      {page === "professors" && (
        <>
          <label>Nome completo<input name="fullName" required minLength={2} maxLength={160} defaultValue={(record as Professor | undefined)?.fullName} data-initial-focus /></label>
          <label>E-mail institucional<input name="email" type="email" required maxLength={254} defaultValue={(record as Professor | undefined)?.email} /></label>
          <div className="form-row">
            <label>{editing ? "CPF para confirmar atualização" : "CPF"}<input name="cpf" required minLength={11} maxLength={14} inputMode="numeric" placeholder="000.000.000-00" /></label>
            <label>Registro funcional<input name="staffNumber" required minLength={2} maxLength={32} defaultValue={(record as Professor | undefined)?.staffNumber} /></label>
          </div>
          <label className="checkbox-field"><input type="checkbox" name="isActive" defaultChecked={(record as Professor | undefined)?.isActive ?? true} /> Professor ativo</label>
        </>
      )}
      {page === "disciplines" && (
        <>
          <label>Nome da disciplina<input name="name" required minLength={2} maxLength={100} defaultValue={(record as Discipline | undefined)?.name} data-initial-focus /></label>
          <label>Código<input name="code" required minLength={2} maxLength={20} defaultValue={(record as Discipline | undefined)?.code} placeholder="MAT-101" /></label>
          <label>Descrição<textarea name="description" maxLength={500} defaultValue={(record as Discipline | undefined)?.description ?? ""} rows={3} /></label>
        </>
      )}
      {page === "classes" && (
        <>
          <label>Nome da turma<input name="name" required minLength={2} maxLength={80} defaultValue={(record as SchoolClass | undefined)?.name} data-initial-focus /></label>
          <label>Ano letivo<input name="academicYear" type="number" required min={2000} max={2100} defaultValue={(record as SchoolClass | undefined)?.academicYear ?? new Date().getFullYear()} /></label>
          <label>Disciplina<select name="disciplineId" required defaultValue={(record as SchoolClass | undefined)?.disciplineId ?? ""}><option value="" disabled>Selecione uma disciplina</option>{disciplines.map((item) => <option key={item.id} value={item.id}>{item.code} · {item.name}</option>)}</select></label>
          <label>Professor<select name="professorId" required defaultValue={(record as SchoolClass | undefined)?.professorId ?? ""}><option value="" disabled>Selecione um professor</option>{professors.filter((item) => item.isActive).map((item) => <option key={item.id} value={item.id}>{item.fullName}</option>)}</select></label>
          <label className="checkbox-field"><input type="checkbox" name="isActive" defaultChecked={(record as SchoolClass | undefined)?.isActive ?? true} /> Turma ativa</label>
        </>
      )}
      {error && <p className="form-error" role="alert">{error}</p>}
      <div className="dialog-actions">
        <button type="button" className="secondary-button" onClick={close}>Cancelar</button>
        <button type="submit" className="primary-button" disabled={saving}>{saving ? "Salvando…" : editing ? "Salvar alterações" : "Criar registro"}</button>
      </div>
    </form>
  );
}
