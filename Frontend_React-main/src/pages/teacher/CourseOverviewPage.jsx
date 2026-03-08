import React from "react";
import { NavLink, Link } from "react-router-dom";
import PeopleIcon from "@mui/icons-material/People";
import TrendingUpIcon from "@mui/icons-material/TrendingUp";
import MenuBookIcon from "@mui/icons-material/MenuBook";
import MailOutlineIcon from "@mui/icons-material/MailOutline";
import SettingsIcon from "@mui/icons-material/Settings";

export default function CourseOverviewPage() {
  const course = {
    id: 1,
    title: "Webbutveckling – Grundkurs",
    description: "HTML, CSS och JavaScript från grunden",
    participants: 42,
    averageProgress: 63,
    activeLessons: 18,
  };

  const activity = [
    {
      id: 1,
      type: "participant",
      text: "Anna Svensson anmälde sig till kursen",
      time: "för 2 timmar sedan",
    },
    {
      id: 2,
      type: "lesson-added",
      text: "Lektionen “CSS Grid & Flexbox” lades till",
      time: "igår 14:32",
    },
    {
      id: 3,
      type: "email",
      text: "Massutskick skickades till alla deltagare",
      time: "3 feb 09:10",
    },
    {
      id: 4,
      type: "lesson-removed",
      text: "Lektionen “Introduktion” togs bort",
      time: "1 feb",
    },
  ];

  return (
    <div className="pb-16 px-4 sm:px-6">
      <div className="max-w-6xl mx-auto space-y-12">

        {/* Stats */}
        <section className="bg-white rounded-2xl shadow p-6 border border-gray-200">
          <h2 className="text-xl font-semibold text-gray-800">Kursstatistik</h2>

          <div className="mt-4 grid grid-cols-3 gap-2 sm:gap-4 px-2 sm:px-6 lg:px-10">
            <div className="text-center">
              <p className="text-[11px] md:text-sm text-gray-500 p-1">
                <span className="md:hidden">Delt.</span>
                <span className="hidden md:inline">Deltagare</span>
              </p>
              <p className="text-2xl md:text-4xl font-medium text-gray-800">
                {course.participants}
              </p>
            </div>

            <div className="text-center">
              <p className="text-[11px] md:text-sm text-gray-500 p-1">
                <span className="md:hidden">Snitt %</span>
                <span className="hidden md:inline">Genomsnittlig progress</span>
              </p>
              <p className="text-2xl md:text-4xl font-medium text-gray-800">
                {course.averageProgress}%
              </p>
            </div>

            <div className="text-center">
              <p className="text-[11px] md:text-sm text-gray-500 p-1">
                <span className="md:hidden">Lektioner</span>
                <span className="hidden md:inline">Aktiva lektioner</span>
              </p>
              <p className="text-2xl md:text-4xl font-medium text-gray-800">
                {course.activeLessons}
              </p>
            </div>
          </div>
        </section>

        {/* Activity */}
        <section className="bg-white rounded-2xl shadow p-6 border border-gray-200">
          <h2 className="text-xl font-semibold text-gray-800 mb-4">
            Senaste aktivitet
          </h2>

          {activity.length === 0 && (
            <p className="text-gray-600">
              Här visas aktivitet när något händer i kursen.
            </p>
          )}

          <ul className="space-y-4">
            {activity.map((item) => (
              <li
                key={item.id}
                className="p-4 bg-gray-50 rounded-2xl border shadow border-gray-200"
              >
                <div className="flex flex-col sm:flex-row sm:items-center sm:justify-between gap-2">
                  <p className="text-gray-800 text-sm sm:text-base">
                    {item.text}
                  </p>
                  <span className="text-xs sm:text-sm text-gray-500">
                    {item.time}
                  </span>
                </div>
              </li>
            ))}
          </ul>

          <Link
            to={`/courses/${course.id}/activity`}
            className="flex justify-end mt-6 text-sm font-medium text-blue-600 hover:underline p-2"
          >
            Visa all aktivitet →
          </Link>
        </section>
      </div>
      <nav className="fixed bottom-0 left-0 right-0 z-50 bg-white border-t border-gray-200 sm:hidden">
        <div className="flex justify-around">
          <NavLink
            to=""
            end
            className={({ isActive }) =>
              `flex flex-col items-center py-2 text-xs ${
                isActive ? "text-gray-900" : "text-gray-400"
              }`
            }
          >
            <MenuBookIcon fontSize="small" />
            Översikt
          </NavLink>

          <NavLink
            to="participants"
            className="flex flex-col items-center py-2 text-xs text-gray-400"
          >
            <PeopleIcon fontSize="small" />
            Deltagare
          </NavLink>

          <NavLink
            to="lessons"
            className="flex flex-col items-center py-2 text-xs text-gray-400"
          >
            <TrendingUpIcon fontSize="small" />
            Lektioner
          </NavLink>

          <NavLink
            to="settings"
            className="flex flex-col items-center py-2 text-xs text-gray-400"
          >
            <SettingsIcon fontSize="small" />
            Inställningar
          </NavLink>

          <NavLink
            to="email"
            className="flex flex-col items-center py-2 text-xs text-gray-400"
          >
            <MailOutlineIcon fontSize="small" />
            E-post
          </NavLink>
        </div>
      </nav>
    </div>
  );
}
