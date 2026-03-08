import { useMemo, useState } from "react";
import CourseCard from "../../components/CourseCard";

const MOCK = [
  { id: 1, name: "HTML", startDate: "2026-01-01", endDate: "2026-02-28" },
  { id: 2, name: "CSS", startDate: "2026-03-01", endDate: "2026-04-15" },
  { id: 3, name: "JavaScript 1", startDate: "2026-04-16", endDate: "2026-05-30" },
  { id: 4, name: "JavaScript 2", startDate: "2026-08-20", endDate: "2026-09-30" },
  { id: 5, name: "Backend 1", startDate: "2026-10-01", endDate: "2026-11-15" },
  { id: 6, name: "LIA", startDate: "2026-11-16", endDate: "2027-05-18" },
];

export default function MyCoursesPage() {
  const [sort, setSort] = useState("A-Z");

  // Mail modal state
  const [mailModalOpen, setMailModalOpen] = useState(false);
  const [selectedCourse, setSelectedCourse] = useState(null);

  const [subject, setSubject] = useState("");
  const [message, setMessage] = useState("");

  const [confirmation, setConfirmation] = useState("");

  const sortedCourses = useMemo(() => {
    const copy = [...MOCK];
    copy.sort((a, b) => {
      const A = (a.name || "").toLowerCase();
      const B = (b.name || "").toLowerCase();
      if (sort === "A-Z") return A.localeCompare(B, "sv");
      if (sort === "Z-A") return B.localeCompare(A, "sv");
      return 0;
    });
    return copy;
  }, [sort]);

  function openMailModal(course) {
    setSelectedCourse(course);
    setSubject("");
    setMessage("");
    setMailModalOpen(true);
  }

  function closeMailModal() {
    setMailModalOpen(false);
    setSelectedCourse(null);
  }

  async function sendMail() {
    // TODO: koppla backend här sen
    // POST /api/courses/:courseId/mail

    setMailModalOpen(false);

    setConfirmation(
      `Mail skickat till alla deltagare i "${selectedCourse?.name}".`
    );

    setTimeout(() => setConfirmation(""), 4000);
  }

  return (
    <div className="min-h-screen bg-white">
      {/* Hero */}
      <section className="px-8">
        <div className="mx-auto mt-10 max-w-5xl rounded-2xl bg-gray-50/60 py-16 text-center">
          <h1 className="text-6xl font-extrabold tracking-tight text-gray-900">
            Mina Kurser
          </h1>
        </div>
      </section>

      {/* Courses panel */}
      <main className="px-8 pb-16">
        <div className="mx-auto mt-12 max-w-5xl rounded-2xl bg-gray-50/60 p-10">
          <div className="flex items-center justify-between">
            <h2 className="text-3xl font-semibold text-gray-900">Kurser</h2>

            <div className="inline-flex items-center gap-2 rounded-lg border border-gray-200 bg-white px-3 py-2 text-sm text-gray-700 shadow-sm">
              <select
                className="bg-transparent outline-none"
                value={sort}
                onChange={(e) => setSort(e.target.value)}
                aria-label="Sortera kurser"
              >
                <option value="A-Z">A-Z</option>
                <option value="Z-A">Z-A</option>
              </select>
            </div>
          </div>

          {/* Course cards */}
          <div className="mt-8 grid grid-cols-1 gap-6 md:grid-cols-3">
            {sortedCourses.map((c) => (
              <CourseCard key={c.id} course={c} onMailAll={openMailModal} />
            ))}
          </div>
        </div>
      </main>

      {/* Confirmation */}
      {confirmation && (
        <div className="fixed bottom-6 right-6 z-50 rounded-xl border border-gray-200 bg-white px-5 py-3 text-sm shadow-lg">
          ✅ {confirmation}
        </div>
      )}

      {/* Mail modal */}
      {mailModalOpen && (
        <div
          className="fixed inset-0 z-50 flex items-center justify-center bg-black/40 px-4"
          onClick={closeMailModal}
        >
          <div
            className="w-full max-w-lg rounded-2xl bg-white p-6 shadow-xl"
            onClick={(e) => e.stopPropagation()}
          >
            <div className="flex items-start justify-between gap-4">
              <div>
                <h3 className="text-xl font-bold text-gray-900">
                  Maila alla deltagare
                </h3>
                <p className="mt-1 text-sm text-gray-500">
                  Kurs:{" "}
                  <span className="font-medium">{selectedCourse?.name}</span>
                </p>
              </div>

              <button
                onClick={closeMailModal}
                className="rounded-lg px-2 py-1 text-gray-500 hover:bg-gray-100"
              >
                ✕
              </button>
            </div>

            <div className="mt-6 space-y-4">
              <div>
                <label className="text-sm font-medium text-gray-700">
                  Ämne
                </label>
                <input
                  value={subject}
                  onChange={(e) => setSubject(e.target.value)}
                  className="mt-1 w-full rounded-lg border border-gray-200 px-3 py-2 outline-none focus:border-gray-400"
                  placeholder="Ex: Info inför nästa lektion"
                />
              </div>

              <div>
                <label className="text-sm font-medium text-gray-700">
                  Meddelande
                </label>
                <textarea
                  value={message}
                  onChange={(e) => setMessage(e.target.value)}
                  className="mt-1 h-36 w-full resize-none rounded-lg border border-gray-200 px-3 py-2 outline-none focus:border-gray-400"
                  placeholder="Skriv ditt meddelande här..."
                />
              </div>
            </div>

            <div className="mt-6 flex justify-end gap-3">
              <button
                onClick={closeMailModal}
                className="rounded-xl border border-gray-200 bg-white px-4 py-2 text-sm font-medium hover:bg-gray-50"
              >
                Avbryt
              </button>

              <button
                onClick={sendMail}
                disabled={!subject.trim() || !message.trim()}
                className="rounded-xl bg-gray-900 px-4 py-2 text-sm font-semibold text-white disabled:cursor-not-allowed disabled:opacity-40"
              >
                Skicka
              </button>
            </div>
          </div>
        </div>
      )}
    </div>
  );
}
