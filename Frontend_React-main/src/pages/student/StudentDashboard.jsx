
import React from "react";
import { Link } from "react-router-dom";
import { calculateProgress } from "../../utils/progress";
import { Tooltip } from "@mui/material";
import HourglassBottomIcon from "@mui/icons-material/HourglassBottom";

export default function CourseOverviewPage() {
  const user = {
    firstName: "Anna",
  };

  const ongoingCourses = [
    {
      id: 1,
      title: "React för nybörjare",
      description: "Lär dig grunderna i React och komponentbaserad utveckling.",
      lessonsCompleted: 7,
      lessonsTotal: 15,
    },
    {
      id: 2,
      title: "JavaScript Fördjupning",
      description: "Asynkron kod, promises, closures och ES6+.",
      lessonsCompleted: 10,
      lessonsTotal: 10,
    },
    {
      id: 3,
      title: "HTML Grunder",
      description: "Strukturera webbsidor med semantisk HTML.",
      lessonsCompleted: 2,
      lessonsTotal: 10,
    },
    {
      id: 4,
      title: "CSS Grunder",
      description: "Layout, flexbox, grid och responsiv design.",
      lessonsCompleted: 3,
      lessonsTotal: 10,
    },
    {
      id: 5,
      title: "Git & GitHub",
      description: "Versionshantering och samarbete i team.",
      lessonsCompleted: 10,
      lessonsTotal: 10,
    },
  ];

  const completedCourses = [
    {
      id: 6,
      title: "HTML Grunder",
      description: "Strukturera webbsidor med semantisk HTML.",
      completedAt: "2023-06-01",
    },
    {
      id: 7,
      title: "CSS Grunder",
      description: "Layout, flexbox, grid och responsiv design.",
      completedAt: "2023-06-15",
    },
    {
      id: 8,
      title: "Git & GitHub",
      description: "Versionshantering och samarbete i team.",
      completedAt: "2023-07-01",
    },
  ];

  return (
    <div className="pt-24 pb-12 px-4 sm:px-6">
      <div className="max-w-6xl mx-auto space-y-12">
        {/* Welcome */}

        <section className="relative bg-white rounded-2xl shadow p-5 flex flex-col border-gray-200 border">
          <h1 className="text-2xl font-semibold text-gray-800 text-center">
            Välkommen, {user.firstName}!
          </h1>
          <p className="text-gray-600 mt-2 text-center">
            Här är dina pågående och avslutade kurser.
          </p>
        </section>

        {/* Ongoing courses */}
        <section className="">
          <h2 className="text-xl font-semibold text-gray-800 mb-4">
            Pågående kurser
          </h2>

          {ongoingCourses.length === 0 && (
            <p className="text-gray-600">
              Du har inga pågående kurser just nu.
            </p>
          )}

          <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-6">
            {ongoingCourses.map((course) => {
              const progress = calculateProgress(course);

              return (
                <div
                  key={course.id}
                  className="relative bg-white rounded-2xl shadow p-5 flex flex-col border-gray-200 border"
                >
                  {progress === 100 && (
                    <Tooltip title="Inväntar godkännande från lärare">
                      <div className="absolute top-5 right-5 bg-slate-200 text-slate-700 w-6 h-6 rounded-full shadow flex items-center justify-center">
                        <HourglassBottomIcon fontSize="small" />
                      </div>
                    </Tooltip>
                  )}
                  <h3 className="text-lg font-medium text-gray-800">
                    {course.title}
                  </h3>

                  <p className="text-gray-600 text-sm mt-1 flex-1">
                    {course.description}
                  </p>

                  <div className="mt-2">
                    <div className="text-sm text-gray-500 mb-1 flex justify-between">
                      <span>
                        {course.lessonsCompleted} / {course.lessonsTotal}{" "}
                        lektioner
                      </span>
                      <span>{progress}%</span>
                    </div>
                  </div>

                  <div>
                    <div className="w-full bg-gray-200 rounded-full h-2">
                      <div
                        className="bg-blue-600 h-2 rounded-full transition-all"
                        style={{ width: `${progress}%` }}
                      />
                    </div>
                  </div>

                  <Link
                    to={`/courses/${course.id}`}
                    className="mt-4 text-center bg-gray-500 hover:bg-gray-700 text-white px-4 py-2 rounded-xl transition"
                  >
                    Fortsätt kurs
                  </Link>
                </div>
              );
            })}
          </div>
        </section>

        {/* Completed courses */}
        <section>
          <h2 className="text-xl font-semibold text-gray-800 mb-4">
            Avslutade kurser
          </h2>

          {completedCourses.length === 0 && (
            <p className="text-gray-600">Du har inga avslutade kurser ännu.</p>
          )}

          <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-6">
            {completedCourses
              .slice() // skapa en kopia så vi inte muterar originalarrayen
              .sort((a, b) => new Date(b.completedAt) - new Date(a.completedAt)) // senaste först
              .map((course) => (
                <div
                  key={course.id}
                  className="bg-white border border-gray-200 rounded-2xl shadow p-5"
                >
                  <h3 className="text-lg font-medium text-gray-800">
                    {course.title}
                  </h3>

                  <p className="text-gray-600 text-sm mt-1">
                    Kurs godkänd {course.completedAt}
                  </p>

                  <span className="inline-block mt-4 text-sm font-medium text-blue-700 bg-blue-100 px-3 py-1 rounded-full">
                    Avklarad ✓
                  </span>
                </div>
              ))}
          </div>
        </section>
      </div>
    </div>
  );
}
