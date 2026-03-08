import { useEffect, useMemo, useState } from "react";
import { useNavigate, useParams } from "react-router-dom";
import { Editor } from "@tinymce/tinymce-react";

import { getLessonById, updateLesson } from "../../services/api";

function uid() {
  return `${Date.now()}_${Math.random().toString(16).slice(2)}`;
}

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

function ensureOneCorrect(options) {
  const anyCorrect = options.some((o) => o.isCorrect);
  if (anyCorrect) {
    const firstIdx = options.findIndex((o) => o.isCorrect);
    return options.map((o, i) => ({ ...o, isCorrect: i === firstIdx }));
  }
  return options;
}

export default function EditLessonPage() {
  const { lessonId } = useParams();
  const navigate = useNavigate();

  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState("");

  const [title, setTitle] = useState("");
  const [contentHtml, setContentHtml] = useState("");
  const [status, setStatus] = useState("draft"); // draft | published

  // Publicering
  const [publishDate, setPublishDate] = useState(""); // YYYY-MM-DD
  const [publishTime, setPublishTime] = useState(""); // HH:mm

  // Förutsättningar
  const [requirePrevCompleted, setRequirePrevCompleted] = useState(false);

  // Quiz
  const [quizEnabled, setQuizEnabled] = useState(false);
  const [quizQuestions, setQuizQuestions] = useState([]);

  useEffect(() => {
    (async () => {
      try {
        setLoading(true);
        setError("");

        const lesson = await getLessonById(lessonId);

        setTitle(lesson.title ?? "");
        setContentHtml(lesson.contentHtml ?? lesson.content ?? "");
        setStatus(lesson.status ?? "draft");

        // publishAt -> split into date + time
        const publishAt = lesson.publishAt ?? lesson.publishedAt ?? null;
        if (publishAt) {
          const d = new Date(publishAt);
          if (!Number.isNaN(d.getTime())) {
            const yyyy = d.getFullYear();
            const mm = String(d.getMonth() + 1).padStart(2, "0");
            const dd = String(d.getDate()).padStart(2, "0");
            const hh = String(d.getHours()).padStart(2, "0");
            const mi = String(d.getMinutes()).padStart(2, "0");
            setPublishDate(`${yyyy}-${mm}-${dd}`);
            setPublishTime(`${hh}:${mi}`);
          }
        } else {
          setPublishDate("");
          setPublishTime("");
        }

        setRequirePrevCompleted(Boolean(lesson.requirePrevCompleted));

        // Quiz load
        const quiz = lesson.quiz ?? null;
        if (quiz && typeof quiz === "object") {
          setQuizEnabled(Boolean(quiz.enabled));
          setQuizQuestions(Array.isArray(quiz.questions) ? quiz.questions : []);
        } else {
          setQuizEnabled(false);
          setQuizQuestions([]);
        }
      } catch (e) {
        setError("Kunde inte hämta lektionen.");
      } finally {
        setLoading(false);
      }
    })();
  }, [lessonId]);

  const publishAtIso = useMemo(() => {
    // Leave empty => publish directly
    if (!publishDate || !publishTime) return null;
    return `${publishDate}T${publishTime}:00`;
  }, [publishDate, publishTime]);

  async function save(nextStatus) {
    try {
      setSaving(true);
      setError("");

      await updateLesson(lessonId, {
        title,
        contentHtml,
        status: nextStatus,

        // Publicering + Förutsättningar
        publishAt: publishAtIso,
        requirePrevCompleted,

        // Quiz
        quiz: {
          enabled: quizEnabled,
          questions: quizEnabled ? quizQuestions : [],
        },
      });

      setStatus(nextStatus);
    } catch (e) {
      setError("Kunde inte spara ändringarna.");
    } finally {
      setSaving(false);
    }
  }

  // ----- Quiz helpers -----
  function addQuestion() {
    setQuizQuestions((prev) => [
      ...prev,
      {
        id: uid(),
        text: "",
        type: "single", // single | multi
        options: [
          { id: uid(), text: "", isCorrect: false },
          { id: uid(), text: "", isCorrect: false },
        ],
      },
    ]);
  }

  function removeQuestion(questionId) {
    setQuizQuestions((prev) => prev.filter((q) => q.id !== questionId));
  }

  function updateQuestionText(questionId, text) {
    setQuizQuestions((prev) =>
      prev.map((q) => (q.id === questionId ? { ...q, text } : q))
    );
  }

  function setQuestionType(questionId, type) {
    setQuizQuestions((prev) =>
      prev.map((q) => {
        if (q.id !== questionId) return q;
        const nextOptions = type === "single" ? ensureOneCorrect(q.options) : q.options;
        return { ...q, type, options: nextOptions };
      })
    );
  }

  function addOption(questionId) {
    setQuizQuestions((prev) =>
      prev.map((q) =>
        q.id === questionId
          ? { ...q, options: [...q.options, { id: uid(), text: "", isCorrect: false }] }
          : q
      )
    );
  }

  function removeOption(questionId, optionId) {
    setQuizQuestions((prev) =>
      prev.map((q) => {
        if (q.id !== questionId) return q;
        return { ...q, options: q.options.filter((o) => o.id !== optionId) };
      })
    );
  }

  function updateOptionText(questionId, optionId, text) {
    setQuizQuestions((prev) =>
      prev.map((q) => {
        if (q.id !== questionId) return q;
        return {
          ...q,
          options: q.options.map((o) => (o.id === optionId ? { ...o, text } : o)),
        };
      })
    );
  }

  function toggleOptionCorrect(questionId, optionId) {
    setQuizQuestions((prev) =>
      prev.map((q) => {
        if (q.id !== questionId) return q;

        if (q.type === "single") {
          return {
            ...q,
            options: q.options.map((o) => ({ ...o, isCorrect: o.id === optionId })),
          };
        }

        return {
          ...q,
          options: q.options.map((o) =>
            o.id === optionId ? { ...o, isCorrect: !o.isCorrect } : o
          ),
        };
      })
    );
  }

  const statusLabel = useMemo(
    () => (status === "published" ? "Publicerad" : "Utkast"),
    [status]
  );

  if (loading) {
    return (
      <div className="min-h-screen bg-white px-8 py-10">
        <div className="mx-auto max-w-5xl rounded-2xl bg-gray-50/60 p-10">
          <p className="text-gray-600">Laddar lektion...</p>
        </div>
      </div>
    );
  }

  return (
    <div className="min-h-screen bg-white">
      {/* Hero */}
      <section className="px-8">
        <div className="mx-auto mt-10 max-w-5xl rounded-2xl bg-gray-50/60 py-16 text-center">
          <input
            value={title}
            onChange={(e) => setTitle(e.target.value)}
            placeholder="Lektionsnamn"
            className="w-[min(900px,92%)] bg-transparent text-center text-6xl font-extrabold tracking-tight text-gray-900 outline-none placeholder:text-gray-300"
          />
        </div>
      </section>

      <main className="px-8 pb-16">
        <div className="mx-auto mt-12 max-w-5xl rounded-2xl bg-gray-50/60 p-10">
          <div className="flex items-center justify-between">
            <h2 className="text-3xl font-semibold text-gray-900">Lektionsinnehåll</h2>

            <div className="inline-flex items-center rounded-full border border-gray-200 bg-white px-4 py-2 text-sm text-gray-600 shadow-sm">
              Status:{" "}
              <span className="ml-2 font-medium text-gray-900">{statusLabel}</span>
            </div>
          </div>

          {error && (
            <div className="mt-6 rounded-xl border border-red-200 bg-red-50 px-4 py-3 text-sm text-red-700">
              {error}
            </div>
          )}

          {/* Editor */}
          <div className="mt-8 overflow-hidden rounded-xl border border-gray-200 bg-white shadow-sm">
            <Editor
              apiKey="vxaxnlwuh3iharyooy86dv4tmmx5da9zy1qfumebxdgr975o"
              value={contentHtml}
              onEditorChange={(newValue) => setContentHtml(newValue)}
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

          {/* Publicering */}
          <div className="mt-10 rounded-2xl border border-gray-200 bg-white p-6 shadow-sm">
            <h3 className="text-xl font-semibold text-gray-900">Publicering</h3>

            <div className="mt-5 grid grid-cols-1 gap-5 md:grid-cols-2">
              <div>
                <label className="flex items-center gap-2 text-sm font-medium text-gray-700">
                  <span aria-hidden="true"></span> Publiceras (datum)
                </label>
                <input
                  type="date"
                  value={publishDate}
                  onChange={(e) => setPublishDate(e.target.value)}
                  className="mt-2 w-full rounded-lg border border-gray-200 bg-gray-50 px-4 py-3 text-sm outline-none focus:border-gray-400"
                />
              </div>

              <div>
                <label className="flex items-center gap-2 text-sm font-medium text-gray-700">
                  <span aria-hidden="true"></span> Tid
                </label>
                <input
                  type="time"
                  value={publishTime}
                  onChange={(e) => setPublishTime(e.target.value)}
                  className="mt-2 w-full rounded-lg border border-gray-200 bg-gray-50 px-4 py-3 text-sm outline-none focus:border-gray-400"
                />
              </div>
            </div>

            <p className="mt-4 text-sm text-gray-500">
              Lämna tomt för att publicera direkt. Om ett datum anges blir lektionen
              låst tills datumet passerats.
              {publishAtIso ? (
                <span className="ml-2 text-gray-700">
                  (Valt: <span className="font-medium">{formatDateTimeSv(publishAtIso)}</span>)
                </span>
              ) : null}
            </p>
          </div>

                    {/* Förutsättningar */}
          <div className="mt-6 rounded-2xl border border-gray-200 bg-white shadow-sm">
            {/* Header (rubrik + toggle) */}
            <div className="flex items-start justify-between gap-6 p-6">
              <div>
                <h3 className="text-2xl font-semibold text-gray-900">Förutsättningar</h3>
              </div>

              {/* Toggle */}
              <button
                type="button"
                onClick={() => setRequirePrevCompleted((v) => !v)}
                className={`relative inline-flex h-7 w-12 items-center rounded-full transition ${
                  requirePrevCompleted ? "bg-gray-900" : "bg-gray-300"
                }`}
                aria-pressed={requirePrevCompleted}
                aria-label="Kräv föregående lektion"
              >
                <span
                  className={`inline-block h-5 w-5 transform rounded-full bg-white transition ${
                    requirePrevCompleted ? "translate-x-6" : "translate-x-1"
                  }`}
                />
              </button>
            </div>

            {/* Content */}
            <div className="px-6 pb-6">
              <div className="rounded-xl border border-gray-100 bg-gray-50 px-5 py-4">
                <div className="flex items-start gap-4">
                  <div className="mt-0.5 text-gray-500" aria-hidden="true">
                    🔒
                  </div>
                  <div>
                    <div className="text-sm font-semibold text-gray-900">
                      Kräv att föregående lektion är klar
                    </div>
                    <div className="mt-1 text-sm text-gray-600">
                      Studenten måste slutföra föregående lektion innan denna kan öppnas
                    </div>
                  </div>
                </div>
              </div>
            </div>
          </div>



          {/* Quiz */}
          <div className="mt-6 rounded-2xl border border-gray-200 bg-white shadow-sm">
            <div className="flex items-start justify-between gap-6 p-6">
              <div>
                <h3 className="text-2xl font-semibold text-gray-900">
                  Kunskapskontroll (Quiz)
                </h3>
                <p className="mt-2 text-sm text-gray-600">
                  Lägg till frågor som studenten måste svara rätt på för att markera
                  lektionen som klar.
                </p>
              </div>

              <button
                type="button"
                onClick={() => setQuizEnabled((v) => !v)}
                className={`relative inline-flex h-7 w-12 items-center rounded-full transition ${
                  quizEnabled ? "bg-gray-900" : "bg-gray-300"
                }`}
                aria-pressed={quizEnabled}
                aria-label="Aktivera quiz"
              >
                <span
                  className={`inline-block h-5 w-5 transform rounded-full bg-white transition ${
                    quizEnabled ? "translate-x-6" : "translate-x-1"
                  }`}
                />
              </button>
            </div>

            {quizEnabled && (
              <div className="px-6 pb-6">
                <div className="space-y-6">
                  {quizQuestions.map((q, idx) => (
                    <div
                      key={q.id}
                      className="rounded-2xl border border-gray-200 bg-white p-6"
                    >
                      <div className="flex items-start justify-between">
                        <div>
                          <div className="text-sm font-semibold text-gray-900">Fråga</div>
                          <div className="text-3xl font-bold text-gray-900">{idx + 1}</div>
                        </div>

                        <button
                          type="button"
                          onClick={() => removeQuestion(q.id)}
                          className="rounded-lg p-2 text-red-600 hover:bg-red-50"
                          aria-label="Ta bort fråga"
                          title="Ta bort fråga"
                        >
                          ❌
                        </button>
                      </div>

                      <div className="mt-6">
                        <label className="text-sm font-medium text-gray-700">Frågetext</label>
                        <input
                          value={q.text}
                          onChange={(e) => updateQuestionText(q.id, e.target.value)}
                          className="mt-2 w-full rounded-lg border border-gray-200 bg-gray-50 px-4 py-3 text-sm outline-none focus:border-gray-400"
                          placeholder="Skriv din fråga här..."
                        />
                      </div>

                      <div className="mt-6">
                        <div className="text-sm font-medium text-gray-700">Typ av fråga</div>
                        <div className="mt-3 space-y-3">
                          <label className="flex items-center gap-3 text-sm text-gray-800">
                            <input
                              type="radio"
                              name={`type_${q.id}`}
                              checked={q.type === "single"}
                              onChange={() => setQuestionType(q.id, "single")}
                            />
                            Envalsfråga (ett rätt svar)
                          </label>

                          <label className="flex items-center gap-3 text-sm text-gray-800">
                            <input
                              type="radio"
                              name={`type_${q.id}`}
                              checked={q.type === "multi"}
                              onChange={() => setQuestionType(q.id, "multi")}
                            />
                            Flervalsfråga (flera rätta svar)
                          </label>
                        </div>
                      </div>

                      <div className="mt-8">
                        <div className="flex items-center justify-between gap-4">
                          <div className="text-sm font-medium text-gray-700">Svarsalternativ</div>

                          <button
                            type="button"
                            onClick={() => addOption(q.id)}
                            className="inline-flex items-center gap-2 rounded-lg border border-gray-200 bg-white px-3 py-2 text-sm font-medium text-gray-900 shadow-sm hover:bg-gray-50"
                          >
                            <span className="text-lg leading-none">+</span>
                            Lägg till alternativ
                          </button>
                        </div>

                        <div className="mt-4 space-y-3">
                          {q.options.map((opt, optIdx) => (
                            <div key={opt.id} className="flex items-center gap-3">
                              <input
                                type="checkbox"
                                checked={Boolean(opt.isCorrect)}
                                onChange={() => toggleOptionCorrect(q.id, opt.id)}
                                aria-label="Markera som korrekt"
                              />

                              <input
                                value={opt.text}
                                onChange={(e) => updateOptionText(q.id, opt.id, e.target.value)}
                                className="w-full rounded-lg border border-gray-200 bg-gray-50 px-4 py-3 text-sm outline-none focus:border-gray-400"
                                placeholder={`Alternativ ${optIdx + 1}`}
                              />

                              <button
                                type="button"
                                onClick={() => removeOption(q.id, opt.id)}
                                className="rounded-lg px-2 py-2 text-gray-400 hover:bg-gray-100 hover:text-gray-600"
                                title="Ta bort alternativ"
                                aria-label="Ta bort alternativ"
                              >
                                ✕
                              </button>
                            </div>
                          ))}
                        </div>

                        <p className="mt-3 text-xs text-gray-500">
                          Välj vilket alternativ som är det rätta svaret
                        </p>
                      </div>
                    </div>
                  ))}

                  <button
                    type="button"
                    onClick={addQuestion}
                    className="flex w-full items-center justify-center gap-2 rounded-xl border border-gray-200 bg-white px-4 py-3 text-sm font-semibold text-gray-900 hover:bg-gray-50"
                  >
                    <span className="text-lg leading-none">+</span>
                    Lägg till fråga
                  </button>
                </div>
              </div>
            )}
          </div>

          {/* Actions */}
          <div className="mt-8 flex flex-wrap items-center justify-end gap-3">
            <button
              type="button"
              disabled={saving}
              onClick={() => save("draft")}
              className="inline-flex items-center justify-center rounded-lg border border-gray-300 bg-white px-4 py-2 text-sm font-medium text-gray-900 shadow-sm hover:bg-gray-50 disabled:opacity-60"
            >
              {saving ? "Sparar..." : "Spara som utkast"}
            </button>

            <button
              type="button"
              disabled={saving}
              onClick={() => save("published")}
              className="inline-flex items-center justify-center rounded-lg border border-gray-300 bg-white px-4 py-2 text-sm font-medium text-gray-900 shadow-sm hover:bg-gray-50 disabled:opacity-60"
            >
              {saving ? "Publicerar..." : "Publicera"}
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
