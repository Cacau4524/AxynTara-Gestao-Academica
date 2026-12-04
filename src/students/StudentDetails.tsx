import { useEffect, useState } from "react";
import { CircleCheck, CircleHelp, LoaderCircle } from "lucide-react";
import type { StudentAverage } from "../api/contracts";
import { getStudentAverage } from "../api/students";

export default function StudentDetails({ id }: { id: number }) {
  const [average, setAverage] = useState<StudentAverage | null>(null);
  const [error, setError] = useState("");
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    let current = true;
    getStudentAverage(id)
      .then((result) => {
        if (current) setAverage(result);
      })
      .catch((cause: unknown) => {
        if (current) setError(cause instanceof Error ? cause.message : "Não foi possível consultar a média.");
      })
      .finally(() => {
        if (current) setLoading(false);
      });
    return () => {
      current = false;
    };
  }, [id]);

  if (loading) return <p className="dialog-note" role="status"><LoaderCircle size={18} className="spin" /> Consultando desempenho…</p>;
  if (error) return <p className="form-error" role="alert">{error}</p>;
  if (!average) return null;

  return (
    <div className="student-average" aria-live="polite">
      {average.averageScore === null ? <CircleHelp size={18} /> : <CircleCheck size={18} />}
      <div>
        <strong>{average.averageScore === null ? "Sem notas registradas" : `Média ${average.averageScore.toLocaleString("pt-BR", { minimumFractionDigits: 1, maximumFractionDigits: 2 })}`}</strong>
        <p>{average.result} · {average.assessmentCount} {average.assessmentCount === 1 ? "avaliação" : "avaliações"}</p>
      </div>
    </div>
  );
}
