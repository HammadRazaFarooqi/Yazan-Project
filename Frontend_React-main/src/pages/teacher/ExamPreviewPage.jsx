import { useMemo, useState } from "react";
import { useParams } from "react-router-dom";

// -------- Mockdata (byt till API senare) --------
const mockExam = {
  id: "exam-1",
  title: "Provnamn",
  gradingMode: "grade", // "grade" | "points"
  deadline: "2026-02-13",
};

const mockSubmissions = [
  {
    id: "s1",
    studentName: "Anna Andersson",
    fileName: "Redovisning.pdf",
    submittedAt: "2026-02-10",
    status: "new", // new | under_review | graded
    fileUrl: "/mock/Redovisning.pdf", // lägg pdf i /public/mock/Filnamn.pdf om du vill testa preview
    feedback: "",
    grade: "",
    points: "",
  },
  {
    id: "s2",
    studentName: "Anna Andersson",
    fileName: "Filnamn.pdf",
    submittedAt: "2026-02-10",
    status: "graded",
    fileUrl: "/mock/Filnamn.pdf",
    feedback: "Bra jobbat!",
    grade: "G",
    points: "",
  },
  {
    id: "s3",
    studentName: "Anna Andersson",
    fileName: "Filnamn.pdf",
    submittedAt: "2026-02-10",
    status: "under_review",
    fileUrl: "/mock/Filnamn.pdf",
    feedback: "",
    grade: "",
    points: "",
  },
  {
    id: "s4",
    studentName: "Anna Andersson",
    fileName: "Filnamn.pdf",
    submittedAt: "2026-02-10",
    status: "new",
    fileUrl: "/mock/Filnamn.pdf",
    feedback: "",
    grade: "",
    points: "",
  },
];

// -------- Helpers --------
function statusPill(status) {
  if (status === "graded")
    return { label: "Betygsatt", cls: "bg-green-100 text-green-700" };
  if (status === "under_review")
    return { label: "Under rättning", cls: "bg-yellow-100 text-yellow-700" };
  return { label: "Ny", cls: "bg-blue-100 text-blue-700" };
}

function isPdf(fileName, fileUrl) {
  const s = (fileName || fileUrl || "").toLowerCase();
  return s.endsWith(".pdf");
}

export default function ExamPreviewPage() {
  const { courseId } = useParams();

  const [exam, setExam] = useState(mockExam);
  const [submissions, setSubmissions] = useState(mockSubmissions);

  const [selectedId, setSelectedId] = useState(mockSubmissions[0]?.id || null);

  const selected = useMemo(
    () => submissions.find((s) => s.id === selectedId) || null,
    [submissions, selectedId]
  );

  // local form state (för snygg UX)
  const [feedback, setFeedback] = useState(selected?.feedback || "");
  const [grade, setGrade] = useState(selected?.grade || "");
  const [points, setPoints] = useState(selected?.points || "");

  const [saving, setSaving] = useState(false);
  const [confirmation, setConfirmation] = useState("");
  const [error, setError] = useState("");

  // håll form state i sync när man byter submission
  useMemo(() => {
    setFeedback(selected?.feedback || "");
    setGrade(selected?.grade || "");
    setPoints(selected?.points || "");
    setError("");
  }, [selectedId]); // eslint-disable-line react-hooks/exhaustive-deps

  const pill = selected ? statusPill(selected.status) : null;

  const previewSupported = selected ? isPdf(selected.fileName, selected.fileUrl) : false;

  const canPublish = useMemo(() => {
    if (!selected) return false;
    if (exam.gradingMode === "grade") return Boolean(grade);
    if (exam.gradingMode === "points") {
      const n = Number(points);
      return Number.isFinite(n) && n >= 0 && n <= 100;
    }
    return false;
  }, [selected, exam.gradingMode, grade, points]);

  function selectSubmission(id) {
    setSelectedId(id);
  }

  function setGradingMode(mode) {
    // endast en aktiv, som i dina toggles
    setExam((prev) => ({ ...prev, gradingMode: mode }));
    // rensa andra fältet så det aldrig blir dubbelt
    if (mode === "grade") setPoints("");
    if (mode === "points") setGrade("");
  }

  async function saveAndPublish() {
    if (!selected) return;

    try {
      setSaving(true);
      setError("");

      // TODO: koppla API senare
      // PATCH /api/courses/:courseId/exams/:examId/submissions/:submissionId
      // payload: { feedback, grade OR points, status: "graded", published: true }

      setSubmissions((prev) =>
        prev.map((s) => {
          if (s.id !== selected.id) return s;
          return {
            ...s,
            feedback,
            grade: exam.gradingMode === "grade" ? grade : "",
            points: exam.gradingMode === "points" ? points : "",
            status: "graded",
          };
        })
      );

      setConfirmation("✅ Sparat och publicerat. Studenten kan nu se resultatet.");
      setTimeout(() => setConfirmation(""), 4000);
    } catch (e) {
      setError("Kunde inte spara bedömningen.");
    } finally {
      setSaving(false);
    }
  }

  function markUnderReview() {
    if (!selected) return;
    setSubmissions((prev) =>
      prev.map((s) => (s.id === selected.id ? { ...s, status: "under_review" } : s))
    );
  }

  return (
    <div className="pb-16 px-4 sm:px-6">
      <div className="mx-auto max-w-6xl">
        {/* Layout: vänster panel + höger preview */}
        <div className="mt-6 grid grid-cols-1 gap-6 lg:grid-cols-[320px_1fr]">
          {/* LEFT PANEL */}
          <aside className="bg-white rounded-2xl shadow border border-gray-200 overflow-hidden">
            <div className="p-5">
              <div className="flex items-start justify-between gap-3">
                <div className="min-w-0">
                  <p className="text-sm font-semibold text-gray-900 truncate">
                    {selected?.studentName || "Elev"}
                  </p>
                  <p className="text-xs font-semibold text-gray-900 mt-1 truncate">
                    {selected?.fileName || "Ingen fil"}
                  </p>
                  <p className="text-xs text-gray-500 mt-1">
                    {exam.title} – Inlämnad {selected?.submittedAt || "—"}
                  </p>
                </div>

                {pill && (
                  <span
                    className={`shrink-0 px-2.5 py-1 text-xs font-semibold rounded-full ${pill.cls}`}
                  >
                    {pill.label}
                  </span>
                )}
              </div>

              {/* Feedback */}
              <div className="mt-5">
                <label className="text-sm font-medium text-gray-700">Feedback</label>
                <textarea
                  value={feedback}
                  onChange={(e) => setFeedback(e.target.value)}
                  className="mt-2 h-28 w-full resize-none rounded-xl border border-gray-200 bg-white px-3 py-2 text-sm outline-none focus:border-gray-400"
                  placeholder="Skriv feedback till studenten..."
                />
              </div>

              {/* Bedömning mode (endast en) */}
              <div className="mt-5">
                <div className="flex items-center justify-between">
                  <p className="text-sm font-medium text-gray-700">Bedömning</p>

                  <div className="inline-flex rounded-lg border border-gray-200 bg-gray-50 p-1">
                    <button
                      type="button"
                      onClick={() => setGradingMode("grade")}
                      className={`px-3 py-1 text-xs font-semibold rounded-md transition ${
                        exam.gradingMode === "grade"
                          ? "bg-white shadow text-gray-900"
                          : "text-gray-500 hover:text-gray-700"
                      }`}
                    >
                      Betyg
                    </button>
                    <button
                      type="button"
                      onClick={() => setGradingMode("points")}
                      className={`px-3 py-1 text-xs font-semibold rounded-md transition ${
                        exam.gradingMode === "points"
                          ? "bg-white shadow text-gray-900"
                          : "text-gray-500 hover:text-gray-700"
                      }`}
                    >
                      Poäng
                    </button>
                  </div>
                </div>

                {/* Grade / Points input */}
                {exam.gradingMode === "grade" ? (
                  <div className="mt-3">
                    <label className="text-xs font-medium text-gray-600">
                      Betyg (IG, G, VG)
                    </label>
                    <select
                      value={grade}
                      onChange={(e) => setGrade(e.target.value)}
                      className="mt-2 w-full rounded-xl border border-gray-200 bg-white px-3 py-2 text-sm outline-none focus:border-gray-400"
                    >
                      <option value="">Välj betyg…</option>
                      <option value="IG">IG</option>
                      <option value="G">G</option>
                      <option value="VG">VG</option>
                    </select>
                  </div>
                ) : (
                  <div className="mt-3">
                    <label className="text-xs font-medium text-gray-600">Poäng (0–100)</label>
                    <input
                      type="number"
                      min="0"
                      max="100"
                      value={points}
                      onChange={(e) => setPoints(e.target.value)}
                      className="mt-2 w-full rounded-xl border border-gray-200 bg-white px-3 py-2 text-sm outline-none focus:border-gray-400"
                      placeholder="Ex: 85"
                    />
                  </div>
                )}
              </div>

              {/* Errors / Confirmation */}
              {error && (
                <div className="mt-4 rounded-xl border border-red-200 bg-red-50 px-3 py-2 text-xs text-red-700">
                  {error}
                </div>
              )}
              {confirmation && (
                <div className="mt-4 rounded-xl border border-green-200 bg-green-50 px-3 py-2 text-xs text-green-800">
                  {confirmation}
                </div>
              )}

              {/* Actions */}
              <div className="mt-5 flex items-center justify-between gap-3">
                <button
                  type="button"
                  onClick={markUnderReview}
                  className="inline-flex items-center justify-center rounded-xl border border-gray-200 bg-white px-3 py-2 text-sm font-semibold text-gray-900 shadow-sm hover:bg-gray-50"
                  title="Markera som under rättning"
                >
                  Spara
                </button>

                <button
                  type="button"
                  disabled={!canPublish || saving}
                  onClick={saveAndPublish}
                  className="inline-flex flex-1 items-center justify-center rounded-xl bg-gray-900 px-4 py-2 text-sm font-semibold text-white shadow-sm hover:bg-gray-800 disabled:cursor-not-allowed disabled:opacity-40"
                >
                  {saving ? "Sparar..." : "Spara & publicera"}
                </button>
              </div>
            </div>

            {/* Inlämningar list */}
            <div className="border-t border-gray-200 bg-white">
              <div className="px-5 py-4">
                <div className="flex items-center justify-between">
                  <div>
                    <p className="text-sm font-semibold text-gray-900">Inlämningar</p>
                    <p className="text-xs text-gray-500">Deadline {exam.deadline}</p>
                  </div>
                </div>
              </div>

              <div className="px-3 pb-4">
                <ul className="space-y-3">
                  {submissions.map((s) => {
                    const sp = statusPill(s.status);
                    const active = s.id === selectedId;

                    return (
                      <li key={s.id}>
                        <button
                          type="button"
                          onClick={() => selectSubmission(s.id)}
                          className={`w-full rounded-2xl border px-4 py-3 text-left shadow-sm transition ${
                            active
                              ? "border-gray-300 bg-white"
                              : "border-gray-200 bg-gray-50 hover:bg-gray-100"
                          }`}
                        >
                          <div className="flex items-start justify-between gap-3">
                            <div className="min-w-0">
                              <p className="text-sm font-semibold text-gray-900 truncate">
                                {s.studentName}
                              </p>
                              <p className="text-xs font-semibold text-gray-800 truncate mt-0.5">
                                {s.fileName}
                              </p>
                              <p className="text-xs text-gray-500 mt-2 flex items-center gap-2">
                                <span aria-hidden="true">🕒</span>
                                {s.submittedAt}
                              </p>
                            </div>

                            <span
                              className={`shrink-0 px-2.5 py-1 text-xs font-semibold rounded-full ${sp.cls}`}
                            >
                              {sp.label}
                            </span>
                          </div>
                        </button>
                      </li>
                    );
                  })}
                </ul>
              </div>
            </div>
          </aside>

          {/* RIGHT PREVIEW */}
          <section className="bg-white rounded-2xl shadow border border-gray-200 overflow-hidden">
            {/* “viewer chrome” */}
            <div className="h-12 border-b border-gray-200 bg-gray-50 flex items-center justify-between px-4">
              <div className="min-w-0">
                <p className="truncate text-sm font-semibold text-gray-900">
                  {selected?.fileName || "Förhandsvisning"}
                </p>
              </div>

              {selected?.fileUrl ? (
                <a
                  href={selected.fileUrl}
                  download
                  className="inline-flex items-center justify-center rounded-lg border border-gray-200 bg-white px-3 py-1.5 text-xs font-semibold text-gray-900 shadow-sm hover:bg-gray-50"
                >
                  Ladda ner
                </a>
              ) : null}
            </div>

            <div className="h-[680px] bg-gray-100">
              {!selected?.fileUrl ? (
                <div className="h-full grid place-items-center p-8">
                  <div className="max-w-md text-center">
                    <p className="text-sm font-semibold text-gray-900">
                      Ingen fil att förhandsvisa
                    </p>
                    <p className="mt-2 text-sm text-gray-600">
                      Välj en inlämning i listan till vänster.
                    </p>
                  </div>
                </div>
              ) : previewSupported ? (
                // PDF preview
                <iframe
                  title="PDF Preview"
                  src={selected.fileUrl}
                  className="h-full w-full"
                />
              ) : (
                // Fallback: preview ej stödd
                <div className="h-full grid place-items-center p-8">
                  <div className="max-w-md text-center">
                    <p className="text-sm font-semibold text-gray-900">
                      Förhandsvisning stöds inte för den här filtypen
                    </p>
                    <p className="mt-2 text-sm text-gray-600">
                      Ladda ner filen för att öppna den.
                    </p>
                    <a
                      href={selected.fileUrl}
                      download
                      className="mt-5 inline-flex items-center justify-center rounded-xl bg-gray-900 px-4 py-2 text-sm font-semibold text-white shadow-sm hover:bg-gray-800"
                    >
                      Ladda ner
                    </a>
                  </div>
                </div>
              )}
            </div>
          </section>
        </div>

        {/* liten footer info */}
        <p className="mt-4 text-xs text-gray-500">
          Resultatet blir synligt för studenten när du klickar “Spara & publicera”.
        </p>
      </div>
    </div>
  );
}