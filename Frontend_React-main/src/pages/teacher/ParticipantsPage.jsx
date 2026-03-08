import React, { useState, useMemo } from "react";

export default function ParticipantsPage() {
  const totalLessons = 20;

  const participants = [
    { id: 1, name: "Anna Svensson", email: "anna@example.com", progress: 75 },
    { id: 2, name: "Erik Johansson", email: "erik@example.com", progress: 0 },
    {
      id: 3,
      name: "Maria Karlsson",
      email: "maria@example.com",
      progress: 100,
    },
    { id: 4, name: "Johan Lind", email: "johan@example.com", progress: 40 },
    {
      id: 5,
      name: "Lars Svensson",
      email: "lars.andersson.kassler@example.com",
      progress: 0,
    },
    { id: 6, name: "Sara Svensson", email: "sara@example.com", progress: 100 },
    { id: 7, name: "Erik Svensson", email: "erik@example.com", progress: 100 },
    { id: 8, name: "Erik Svensson", email: "erik@example.com", progress: 100 },
    { id: 9, name: "Erik Svensson", email: "erik@example.com", progress: 100 },
    { id: 10, name: "Erik Svensson", email: "erik@example.com", progress: 100 },
    { id: 11, name: "Erik Svensson", email: "erik@example.com", progress: 100 },
    { id: 12, name: "Erik Svensson", email: "erik@example.com", progress: 100 },
    { id: 13, name: "Erik Svensson", email: "erik@example.com", progress: 100 },
    { id: 14, name: "Erik Svensson", email: "erik@example.com", progress: 100 },
    { id: 15, name: "Erik Svensson", email: "erik@example.com", progress: 100 },
    { id: 16, name: "Erik Svensson", email: "erik@example.com", progress: 100 },
  ];

  const [sortOption, setSortOption] = useState("name-asc");

  const sortedParticipants = useMemo(() => {
    const sorted = [...participants];

    switch (sortOption) {
      case "name-asc":
        return sorted.sort((a, b) => a.name.localeCompare(b.name));
      case "name-desc":
        return sorted.sort((a, b) => b.name.localeCompare(a.name));
      case "progress-asc":
        return sorted.sort((a, b) => a.progress - b.progress);
      case "progress-desc":
        return sorted.sort((a, b) => b.progress - a.progress);
      default:
        return sorted;
    }
  }, [participants, sortOption]);

  const getStatus = (progress) => {
    if (progress === 0)
      return { label: "Ej påbörjad", dotColor: "bg-gray-400" };

    if (progress === 100)
      return { label: "Klar (Väntar)", dotColor: "bg-green-500" };

    return { label: "Pågående", dotColor: "bg-yellow-400" };
  };

  return (
    <div className="pb-16 px-4 sm:px-6">
      <div className="max-w-6xl mx-auto">
        <section className="bg-white rounded-2xl shadow border border-gray-200 overflow-hidden">
          {/* Header */}
          <div className="p-6 flex flex-row items-center justify-between gap-4">
            <h2 className="text-xl font-semibold text-gray-800">
              Deltagarlista
            </h2>

            <div className="relative">
              <div className="relative">
                <select
                  value={sortOption}
                  onChange={(e) => setSortOption(e.target.value)}
                  className="
                    appearance-none
                    bg-transparent
                    text-sm font-medium text-gray-800
                    pl-2 pr-6 py-1.5
                    transition
                    border-b border-gray-300 focus:border-gray-500 focus:outline-none
                    "
                >
                  <option value="name-asc">Namn (A–Ö)</option>
                  <option value="name-desc">Namn (Ö–A)</option>
                  <option value="progress-asc">Progress (lägst först)</option>
                  <option value="progress-desc">Progress (högst först)</option>
                </select>

                <svg
                  className="pointer-events-none absolute right-3 top-1/2 -translate-y-1/2 w-4 h-4 text-gray-400"
                  fill="none"
                  stroke="currentColor"
                  strokeWidth="2"
                  viewBox="0 0 24 24"
                >
                  <path
                    strokeLinecap="round"
                    strokeLinejoin="round"
                    d="M19 9l-7 7-7-7"
                  />
                </svg>
              </div>
            </div>
          </div>

          {/* Table wrapper */}
          <div className="mx-6 mt-2 my-8 overflow-hidden">
            <div className="max-h-130 overflow-y-auto">
              <table className="min-w-full text-xs sm:text-sm text-left">
                {/* Table head */}
                <thead className="bg-gray-50 sticky top-0 z-10 border-b border-gray-200">
                  <tr>
                    <th className="px-3 sm:px-6 py-3 font-medium text-gray-800">
                      Namn
                    </th>
                    <th className="px-3 sm:px-6 py-3 font-medium text-gray-800">
                      Email
                    </th>
                    <th className="px-3 sm:px-6 py-3 font-medium text-gray-800">
                      Progress
                    </th>
                    <th className="px-3 sm:px-6 py-3 font-medium text-gray-800">
                      Status
                    </th>
                  </tr>
                </thead>

                {/* Table body */}
                <tbody>
                  {sortedParticipants.map((p) => {
                    const lessonsCompleted = Math.round(
                      (p.progress / 100) * totalLessons,
                    );
                    const status = getStatus(p.progress);

                    return (
                      <tr
                        key={p.id}
                        className="border-b border-gray-100 hover:bg-gray-50 transition-colors"
                      >
                        <td className="px-3 sm:px-6 py-3 sm:py-4 font-medium text-gray-800">
                          {p.name}
                        </td>

                        <td className="px-3 sm:px-6 py-3 sm:py-4 text-gray-600 break-all">
                          {p.email}
                        </td>

                        <td className="px-3 sm:px-6 py-3 sm:py-4 text-gray-600 whitespace-nowrap text-center sm:text-left">
                          <span className="sm:hidden">{p.progress}%</span>
                          <span className="hidden sm:inline">
                            {lessonsCompleted}/{totalLessons} lektioner (
                            {p.progress}%)
                          </span>
                        </td>

                        <td className="px-3 sm:px-6 py-3 sm:py-4">
                          <div className="flex items-center justify-center sm:justify-start gap-2">
                            <span
                              className={`w-2 h-2 sm:w-2.5 sm:h-2.5 rounded-full ${status.dotColor}`}
                            />

                            <span className="hidden sm:inline text-sm text-gray-700">
                              {status.label}
                            </span>
                          </div>
                        </td>
                      </tr>
                    );
                  })}
                </tbody>
              </table>
            </div>
          </div>
        </section>
      </div>
    </div>
  );
}
