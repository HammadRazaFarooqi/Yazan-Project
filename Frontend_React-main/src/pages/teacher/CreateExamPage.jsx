import { useMemo, useState } from "react";
import { useNavigate, useParams } from "react-router-dom";
import { Editor } from "@tinymce/tinymce-react";

function formatDateTimeSv(iso) {
  if (!iso) return "";
  const d = new Date(iso);
  if (Number.isNaN(d.getTime())) return "";
  return d.toLocaleString("sv-SE", {
    year: "numeric",
    month: "2-digit",
    day: "2-digit",
    hour: "2-digit",
    minute: "2-digit",
  });
}

export default function CreateExamPage() {
  const { courseId } = useParams();
  const navigate = useNavigate();

  const [saving, setSaving] = useState(false);
  const [error, setError] = useState("");

  const [title, setTitle] = useState("");
  const [instructionsHtml, setInstructionsHtml] = useState("");

  // Deadline
  const [deadlineDate, setDeadlineDate] = useState(""); // YYYY-MM-DD
  const [deadlineTime, setDeadlineTime] = useState(""); // HH:mm

  // Förutsättningar
  const [noLate, setNoLate] = useState(false);

  // Bedömning (endast en får vara aktiv)
  const [gradingType, setGradingType] = useState(""); // "" | "points" | "grade"

  // Filer
  const [files, setFiles] = useState([]);

  // Confirmation
  const [confirmation, setConfirmation] = useState("");

  const deadlineAtIso = useMemo(() => {
    if (!deadlineDate || !deadlineTime) return null;
    return `${deadlineDate}T${deadlineTime}:00`;
  }, [deadlineDate, deadlineTime]);

  function handleFileChange(e) {
    const selected = Array.from(e.target.files || []);
    setFiles(selected);
  }

  function toggleGrading(type) {
    setGradingType((prev) => (prev === type ? "" : type));
  }

  function resetForm() {
    setTitle("");
    setInstructionsHtml("");
    setDeadlineDate("");
    setDeadlineTime("");
    setNoLate(false);
    setGradingType("");
    setFiles([]);
    setError("");
  }

  async function saveExam() {
    try {
      setSaving(true);
      setError("");

      // TODO: koppla API senare
      // POST /api/courses/:courseId/exams
      // payload: { title, instructionsHtml, deadlineAt: deadlineAtIso, noLate, gradingType, files... }

      setConfirmation(`Provet "${title || "Nytt prov"}" har sparats.`);
      setTimeout(() => setConfirmation(""), 4000);
    } catch (e) {
      setError("Kunde inte spara provet.");
    } finally {
      setSaving(false);
    }
  }

  return (
    <div className="min-h-screen bg-white">
      {/* Hero */}
      <section className="px-8">
        <div className="mx-auto mt-10 max-w-5xl rounded-2xl bg-gray-50/60 py-16 text-center">
          <input
            value={title}
            onChange={(e) => setTitle(e.target.value)}
            placeholder="Provnamn"
            className="w-[min(900px,92%)] bg-transparent text-center text-6xl font-extrabold tracking-tight text-gray-900 outline-none placeholder:text-gray-300"
          />
        </div>
      </section>

      <main className="px-8 pb-16">
        <div className="mx-auto mt-12 max-w-5xl rounded-2xl bg-gray-50/60 p-10">
          <div className="flex items-center justify-between">
            <h2 className="text-3xl font-semibold text-gray-900">Provinnehåll</h2>

            <div className="inline-flex items-center rounded-full border border-gray-200 bg-white px-4 py-2 text-sm text-gray-600 shadow-sm">
              Kurs: <span className="ml-2 font-medium text-gray-900">#{courseId}</span>
            </div>
          </div>

          {error && (
            <div className="mt-6 rounded-xl border border-red-200 bg-red-50 px-4 py-3 text-sm text-red-700">
              {error}
            </div>
          )}

          {/* Confirmation */}
          {confirmation && (
            <div className="mt-6 rounded-xl border border-green-200 bg-green-50 px-4 py-3 text-sm text-green-800">
              ✅ {confirmation}
            </div>
          )}

          {/* Editor */}
          <div className="mt-8 overflow-hidden rounded-xl border border-gray-200 bg-white shadow-sm">
            <Editor
              apiKey="no-api-key"
              value={instructionsHtml}
              onEditorChange={(val) => setInstructionsHtml(val)}
              init={{
                height: 360,
                menubar: false,
                plugins: ["lists", "link", "image", "code", "autolink"],
                toolbar:
                  "undo redo | blocks | bold italic underline | bullist numlist | link image | code",
                branding: false,
                link_target_list: [{ title: "Ny flik", value: "_blank" }],
              }}
            />
          </div>

              {/* Bilagor */}
<div className="mt-6 rounded-2xl border border-gray-200 bg-white p-6 shadow-sm">
  <h3 className="text-xl font-semibold text-gray-900">Bilagor</h3>
  <p className="mt-2 text-sm text-gray-600">
    Ladda upp filer (.pdf, .doc, .docx) som studenten behöver.
  </p>

  {/* OBS: Ingen annan file-input får finnas i filen, annars kommer native-texten tillbaka */}
  <div className="mt-5 flex items-center justify-between gap-4 rounded-xl border border-gray-200 bg-gray-50 px-4 py-4">
    <div className="min-w-0">
      <p className="text-sm font-medium text-gray-900">
        {files.length === 0 ? "Inga filer valda" : `${files.length} fil(er) valda`}
      </p>
      <p className="mt-1 text-xs text-gray-500">
        Tillåtna format: PDF, DOC, DOCX
      </p>
    </div>

    <label className="shrink-0">
      <input
        type="file"
        accept=".pdf,.doc,.docx"
        multiple
        onChange={handleFileChange}
        className="sr-only"
      />
      <span className="inline-flex cursor-pointer items-center justify-center rounded-lg bg-gray-900 px-4 py-2 text-sm font-semibold text-white shadow-sm hover:bg-gray-800">
        Välj filer
      </span>
    </label>
  </div>

  {/* Lista valda filer */}
  {files.length > 0 && (
    <div className="mt-4 space-y-2">
      {files.map((f, i) => (
        <div
          key={`${f.name}_${i}`}
          className="flex items-center justify-between gap-3 rounded-xl border border-gray-200 bg-white px-4 py-3"
        >
          <div className="min-w-0">
            <p className="truncate text-sm font-medium text-gray-900">{f.name}</p>
          </div>

          <button
            type="button"
            onClick={() => setFiles((prev) => prev.filter((_, idx) => idx !== i))}
            className="rounded-lg px-2 py-1 text-sm font-semibold text-gray-700 hover:bg-gray-100"
          >
            Ta bort
          </button>
        </div>
      ))}
    </div>
  )}
</div>



          {/* Deadline */}
          <div className="mt-6 rounded-2xl border border-gray-200 bg-white p-6 shadow-sm">
            <h3 className="text-xl font-semibold text-gray-900">Deadline</h3>

            <div className="mt-5 grid grid-cols-1 gap-5 md:grid-cols-2">
              <div>
                <label className="flex items-center gap-2 text-sm font-medium text-gray-700">
                  Sista inlämningsdatum
                </label>
                <input
                  type="date"
                  value={deadlineDate}
                  onChange={(e) => setDeadlineDate(e.target.value)}
                  className="mt-2 w-full rounded-lg border border-gray-200 bg-gray-50 px-4 py-3 text-sm outline-none focus:border-gray-400"
                />
              </div>

              <div>
                <label className="flex items-center gap-2 text-sm font-medium text-gray-700">
                  Tid
                </label>
                <input
                  type="time"
                  value={deadlineTime}
                  onChange={(e) => setDeadlineTime(e.target.value)}
                  className="mt-2 w-full rounded-lg border border-gray-200 bg-gray-50 px-4 py-3 text-sm outline-none focus:border-gray-400"
                />
              </div>
            </div>

            <p className="mt-4 text-sm text-gray-500">
              Lämna tomt för ingen deadline.
              {deadlineAtIso ? (
                <span className="ml-2 text-gray-700">
                  (Valt: <span className="font-medium">{formatDateTimeSv(deadlineAtIso)}</span>)
                </span>
              ) : null}
            </p>
          </div>

          {/* Förutsättningar */}
          <div className="mt-6 rounded-2xl border border-gray-200 bg-white shadow-sm">
            <div className="flex items-start justify-between gap-6 p-6">
              <div>
                <h3 className="text-2xl font-semibold text-gray-900">Förutsättningar</h3>
              </div>

              <button
                type="button"
                onClick={() => setNoLate((v) => !v)}
                className={`relative inline-flex h-7 w-12 items-center rounded-full transition ${
                  noLate ? "bg-gray-900" : "bg-gray-300"
                }`}
                aria-pressed={noLate}
                aria-label="Inga sena inlämningar"
              >
                <span
                  className={`inline-block h-5 w-5 transform rounded-full bg-white transition ${
                    noLate ? "translate-x-6" : "translate-x-1"
                  }`}
                />
              </button>
            </div>

            <div className="px-6 pb-6">
              <div className="rounded-xl border border-gray-100 bg-gray-50 px-5 py-4">
                <div className="flex items-start gap-4">
                  <div className="mt-0.5 text-gray-500" aria-hidden="true">
                    🔒
                  </div>
                  <div>
                    <div className="text-sm font-semibold text-gray-900">
                      Inga sena inlämningar
                    </div>
                    <div className="mt-1 text-sm text-gray-600">
                      Om markerad låses provet efter deadline så att elever inte kan lämna in sent.
                    </div>
                  </div>
                </div>
              </div>
            </div>
          </div>

          {/* Bedömning */}
          <div className="mt-6 rounded-2xl border border-gray-200 bg-white shadow-sm">
            <div className="p-6">
              <h3 className="text-2xl font-semibold text-gray-900">Bedömning</h3>
              <p className="mt-2 text-sm text-gray-600">
                Välj exakt en bedömningstyp (poäng eller betyg).
              </p>

              <div className="mt-6 space-y-4">
                <div className="flex items-center justify-between rounded-xl border border-gray-100 bg-gray-50 px-5 py-4">
                  <div className="flex items-start gap-4">
                    <div className="mt-0.5 text-gray-500" aria-hidden="true">
                      ⭐
                    </div>
                    <div>
                      <div className="text-sm font-semibold text-gray-900">Betyg</div>
                      <div className="mt-1 text-sm text-gray-600">
                        Provet bedöms på en betygsskala IG, G, VG
                      </div>
                    </div>
                  </div>

                  <button
                    type="button"
                    onClick={() => toggleGrading("grade")}
                    className={`relative inline-flex h-7 w-12 items-center rounded-full transition ${
                      gradingType === "grade" ? "bg-gray-900" : "bg-gray-300"
                    }`}
                    aria-pressed={gradingType === "grade"}
                    aria-label="Betyg"
                  >
                    <span
                      className={`inline-block h-5 w-5 transform rounded-full bg-white transition ${
                        gradingType === "grade" ? "translate-x-6" : "translate-x-1"
                      }`}
                    />
                  </button>
                </div>

                <div className="flex items-center justify-between rounded-xl border border-gray-100 bg-gray-50 px-5 py-4">
                  <div className="flex items-start gap-4">
                    <div className="mt-0.5 text-gray-500" aria-hidden="true">
                      🧮
                    </div>
                    <div>
                      <div className="text-sm font-semibold text-gray-900">Poäng</div>
                      <div className="mt-1 text-sm text-gray-600">
                        Provet bedöms på en poängskala 0–100
                      </div>
                    </div>
                  </div>

                  <button
                    type="button"
                    onClick={() => toggleGrading("points")}
                    className={`relative inline-flex h-7 w-12 items-center rounded-full transition ${
                      gradingType === "points" ? "bg-gray-900" : "bg-gray-300"
                    }`}
                    aria-pressed={gradingType === "points"}
                    aria-label="Poäng"
                  >
                    <span
                      className={`inline-block h-5 w-5 transform rounded-full bg-white transition ${
                        gradingType === "points" ? "translate-x-6" : "translate-x-1"
                      }`}
                    />
                  </button>
                </div>

                <p className="mt-2 text-xs text-gray-500">
                  OBS: Endast en av dessa kan vara aktiv samtidigt.
                </p>
              </div>
            </div>
          </div>

          {/* Actions (matchar EditLesson) */}
          <div className="mt-8 flex flex-wrap items-center justify-end gap-3">
            <button
              type="button"
              disabled={saving}
              onClick={resetForm}
              className="inline-flex items-center justify-center rounded-lg border border-gray-300 bg-white px-4 py-2 text-sm font-medium text-gray-900 shadow-sm hover:bg-gray-50 disabled:opacity-60"
            >
              Rensa
            </button>

            <button
              type="button"
              disabled={saving}
              onClick={saveExam}
              className="inline-flex items-center justify-center rounded-lg border border-gray-300 bg-white px-4 py-2 text-sm font-medium text-gray-900 shadow-sm hover:bg-gray-50 disabled:opacity-60"
            >
              {saving ? "Sparar..." : "Spara prov"}
            </button>

            <button
              type="button"
              onClick={() => navigate(-1)}
              className="inline-flex items-center justify-center rounded-lg border border-gray-300 bg-white px-4 py-2 text-sm font-medium text-gray-900 shadow-sm hover:bg-gray-50"
            >
              Avbryt
            </button>
          </div>
        </div>
      </main>
    </div>
  );
}
