import { useMemo, useState } from "react";
import { useParams } from "react-router-dom";

export default function CourseEmailPage() {
  const { courseId } = useParams();

  const participantsCount = useMemo(() => 42, []);

  const [subject, setSubject] = useState("");
  const [message, setMessage] = useState("");
  const [sending, setSending] = useState(false);
  const [confirmation, setConfirmation] = useState("");

  function resetForm() {
    setSubject("");
    setMessage("");
  }

  async function sendEmail() {
    try {
      setSending(true);
      setConfirmation("");

      await new Promise((r) => setTimeout(r, 500));

      setConfirmation("Massutskick skickades till alla deltagare");
      resetForm();

      setTimeout(() => setConfirmation(""), 4000);
    } finally {
      setSending(false);
    }
  }

  const disabled = sending || !subject.trim() || !message.trim();

  return (
    <div className="pb-16 px-4 sm:px-6">
      <div className="max-w-6xl mx-auto space-y-12">

        <section className="bg-white rounded-2xl shadow p-6 border border-gray-200">
          <h2 className="text-xl font-semibold text-gray-800">
            Maila alla deltagare
          </h2>

          <div className="mt-4 p-4 bg-gray-50 rounded-2xl border shadow border-gray-200">
            <p className="text-gray-800 text-sm sm:text-base">
              Mailet kommer att skickas till{" "}
              <span className="font-semibold">{participantsCount}</span>{" "}
              deltagare{" "}
              <span className="text-gray-500 text-sm">(kurs {courseId})</span>
            </p>
          </div>

          <div className="mt-6 space-y-5">
            <div>
              <label className="block text-sm font-medium text-gray-700">
                Ämne
              </label>
              <input
                value={subject}
                onChange={(e) => setSubject(e.target.value)}
                placeholder="Skriv ett ämne..."
                className="mt-2 w-full rounded-2xl border border-gray-200 bg-gray-50 px-4 py-3 text-sm outline-none focus:bg-white focus:border-gray-300"
              />
            </div>

            <div>
              <label className="block text-sm font-medium text-gray-700">
                Meddelande
              </label>
              <textarea
                value={message}
                onChange={(e) => setMessage(e.target.value)}
                placeholder="Skriv ditt meddelande här..."
                className="mt-2 h-40 w-full resize-none rounded-2xl border border-gray-200 bg-gray-50 px-4 py-3 text-sm outline-none focus:bg-white focus:border-gray-300"
              />
            </div>

            {/* 🔥 Knappar med mörk design */}
            <div className="flex flex-col sm:flex-row gap-3">

              {/* Primär CTA */}
              <button
                type="button"
                onClick={sendEmail}
                disabled={disabled}
                className="w-full rounded-2xl bg-gray-900 px-4 py-3 text-sm font-semibold text-white shadow hover:bg-gray-800 disabled:opacity-40 disabled:cursor-not-allowed"
              >
                {sending ? "Skickar..." : "Skicka email"}
              </button>

              {/* Sekundär knapp */}
              <button
                type="button"
                onClick={resetForm}
                disabled={sending}
                className="w-full sm:w-44 rounded-2xl bg-gray-900 px-4 py-3 text-sm font-semibold text-white shadow hover:bg-gray-800 disabled:opacity-40 disabled:cursor-not-allowed"
              >
                Rensa
              </button>
            </div>

            {confirmation && (
              <div className="p-4 bg-gray-50 rounded-2xl border shadow border-gray-200">
                <p className="text-gray-800 text-sm sm:text-base">
                  ✅ {confirmation}
                </p>
              </div>
            )}
          </div>
        </section>

      </div>
    </div>
  );
}
