import { useMemo, useState } from "react";
import { Link, useParams } from "react-router-dom";

// --- TEMP: Mockdata (byt till API senare) ---
const mockLessons = [
  { id: "a", title: "React för nybörjare", status: "published", publishAt: null },
  { id: "b", title: "Grundläggande koncept", status: "published", publishAt: "2026-01-20T09:00:00" },
  { id: "c", title: "Fördjupning 1", status: "draft", publishAt: "2026-01-30T09:00:00" },
  { id: "d", title: "Fördjupning 2", status: "published", publishAt: "2026-02-05T09:00:00" },
  { id: "e", title: "Fördjupning 3", status: "draft", publishAt: "2026-02-10T09:00:00" },
];

// --- Helpers ---
function formatPublishDateTime(iso) {
  if (!iso) return null;
  const dt = new Date(iso);
  if (Number.isNaN(dt.getTime())) return null;

  const date = new Intl.DateTimeFormat("sv-SE", {
    year: "2-digit",
    month: "2-digit",
    day: "2-digit",
  }).format(dt);

  const time = new Intl.DateTimeFormat("sv-SE", {
    hour: "2-digit",
    minute: "2-digit",
  }).format(dt);

  return { date, time };
}

function isLocked(publishAtISO) {
  if (!publishAtISO) return false;
  const dt = new Date(publishAtISO);
  if (Number.isNaN(dt.getTime())) return false;
  return dt.getTime() > Date.now();
}

// --- Icons (SVG) ---
function EyeIcon(props) {
  return (
    <svg viewBox="0 0 24 24" fill="none" aria-hidden="true" {...props}>
      <path
        d="M2.5 12s3.5-7 9.5-7 9.5 7 9.5 7-3.5 7-9.5 7-9.5-7-9.5-7Z"
        stroke="currentColor"
        strokeWidth="1.7"
        strokeLinecap="round"
        strokeLinejoin="round"
      />
      <path
        d="M12 15a3 3 0 1 0 0-6 3 3 0 0 0 0 6Z"
        stroke="currentColor"
        strokeWidth="1.7"
        strokeLinecap="round"
        strokeLinejoin="round"
      />
    </svg>
  );
}

function EyeOffIcon(props) {
  return (
    <svg viewBox="0 0 24 24" fill="none" aria-hidden="true" {...props}>
      <path d="M3 3l18 18" stroke="currentColor" strokeWidth="1.7" strokeLinecap="round" />
      <path
        d="M10.6 10.6A3 3 0 0 0 13.4 13.4"
        stroke="currentColor"
        strokeWidth="1.7"
        strokeLinecap="round"
      />
      <path
        d="M9.9 5.2A10.6 10.6 0 0 1 12 5c6 0 9.5 7 9.5 7a18.9 18.9 0 0 1-3 3.8"
        stroke="currentColor"
        strokeWidth="1.7"
        strokeLinecap="round"
        strokeLinejoin="round"
      />
      <path
        d="M6.6 6.6A18.7 18.7 0 0 0 2.5 12s3.5 7 9.5 7c1.3 0 2.6-.3 3.7-.7"
        stroke="currentColor"
        strokeWidth="1.7"
        strokeLinecap="round"
        strokeLinejoin="round"
      />
    </svg>
  );
}

function EditIcon(props) {
  return (
    <svg viewBox="0 0 24 24" fill="none" aria-hidden="true" {...props}>
      <path d="M12 20h9" stroke="currentColor" strokeWidth="1.7" strokeLinecap="round" />
      <path
        d="M16.5 3.5a2.1 2.1 0 0 1 3 3L8 18l-4 1 1-4 11.5-11.5Z"
        stroke="currentColor"
        strokeWidth="1.7"
        strokeLinecap="round"
        strokeLinejoin="round"
      />
    </svg>
  );
}

function LockIcon(props) {
  return (
    <svg viewBox="0 0 24 24" fill="none" aria-hidden="true" {...props}>
      <path
        d="M7 11V8a5 5 0 0 1 10 0v3"
        stroke="currentColor"
        strokeWidth="1.7"
        strokeLinecap="round"
      />
      <path
        d="M6 11h12v9H6v-9Z"
        stroke="currentColor"
        strokeWidth="1.7"
        strokeLinejoin="round"
      />
    </svg>
  );
}

function CalendarIcon(props) {
  return (
    <svg viewBox="0 0 24 24" fill="none" aria-hidden="true" {...props}>
      <path
        d="M7 2v2M17 2v2M3.5 9h17M5 5h14a2 2 0 0 1 2 2v14a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2V7a2 2 0 0 1 2-2Z"
        stroke="currentColor"
        strokeWidth="1.7"
        strokeLinecap="round"
      />
    </svg>
  );
}

export default function CourseDetailsPage() {
  const { courseId } = useParams();
  const lessons = mockLessons;

  // ✅ samma som ParticipantsPage (A–Ö / Ö–A)
  const [sortOption, setSortOption] = useState("name-asc"); // name-asc | name-desc

  const sortedLessons = useMemo(() => {
    const copy = [...lessons];

    switch (sortOption) {
      case "name-asc":
        return copy.sort((a, b) =>
          (a.title || "").localeCompare(b.title || "", "sv")
        );
      case "name-desc":
        return copy.sort((a, b) =>
          (b.title || "").localeCompare(a.title || "", "sv")
        );
      default:
        return copy;
    }
  }, [lessons, sortOption]);

  return (
    <div className="pb-16 px-4 sm:px-6">
      <div className="max-w-6xl mx-auto space-y-12">
        <section className="bg-white rounded-2xl shadow p-6 border border-gray-200">
          {/* Header + Dropdown (samma stil som ParticipantsPage) */}
          <div className="flex flex-col sm:flex-row sm:items-center sm:justify-between gap-4">
            <h2 className="text-xl font-semibold text-gray-800">Lektioner</h2>

            <div className="flex items-center gap-3">
              <span className="text-sm text-gray-500">Sortera efter:</span>

              <select
                value={sortOption}
                onChange={(e) => setSortOption(e.target.value)}
                className="text-sm border border-gray-300 rounded-lg px-2 py-1 bg-white focus:outline-none focus:ring-2 focus:ring-gray-400"
              >
                <option value="name-asc">Namn (A–Ö)</option>
                <option value="name-desc">Namn (Ö–A)</option>
              </select>
            </div>
          </div>

          {/* Lista i “Overview”-stil */}
          <ul className="mt-6 space-y-4">
            {sortedLessons.map((lesson, index) => {
              const published = lesson.status === "published";
              const locked = isLocked(lesson.publishAt);
              const publishDT = formatPublishDateTime(lesson.publishAt);

              return (
                <li
                  key={lesson.id}
                  className={`p-4 rounded-2xl border shadow border-gray-200 ${
                    locked ? "bg-gray-100 opacity-80" : "bg-gray-50"
                  }`}
                >
                  <div className="flex items-center justify-between gap-4">
                    <p className="text-gray-800 text-sm sm:text-base font-medium">
                      Lektion {index + 1}.{" "}
                      <span className="font-semibold">{lesson.title}</span>
                    </p>

                    <div className="flex items-center gap-3 text-gray-500">
                      {published ? (
                        <EyeIcon className="h-5 w-5" />
                      ) : (
                        <EyeOffIcon className="h-5 w-5" />
                      )}

                      {publishDT?.date && (
                        <div className="hidden sm:flex items-center gap-2 text-sm">
                          <CalendarIcon className="h-5 w-5" />
                          <div className="leading-4">
                            <div>{publishDT.date}</div>
                            <div>{publishDT.time}</div>
                          </div>
                        </div>
                      )}

                      {/* quiz badge placeholder */}
                      <button
                        type="button"
                        className="inline-flex h-9 w-9 items-center justify-center rounded-xl border border-gray-200 bg-white text-gray-600 shadow-sm hover:bg-gray-50"
                        title="Quiz"
                        aria-label="Quiz"
                      >
                        ?
                      </button>

                      {locked && <LockIcon className="h-5 w-5" />}

                      <Link
                        to={`/admin/lessons/${lesson.id}/edit`}
                        className="inline-flex h-10 w-10 items-center justify-center rounded-xl border border-gray-200 bg-white text-gray-700 shadow-sm hover:bg-gray-50"
                        aria-label={`Redigera ${lesson.title}`}
                        title="Redigera"
                      >
                        <EditIcon className="h-5 w-5" />
                      </Link>
                    </div>
                  </div>
                </li>
              );
            })}
          </ul>

          <div className="flex justify-end mt-6">
            <Link
              to={`/admin/courses/${courseId}/lessons/new`}
              className="inline-flex items-center justify-center rounded-lg border border-gray-200 bg-white px-4 py-2 text-sm font-medium text-gray-700 shadow-sm hover:bg-gray-50"
            >
              + Ny Lektion
            </Link>
          </div>
        </section>
      </div>
    </div>
  );
}
