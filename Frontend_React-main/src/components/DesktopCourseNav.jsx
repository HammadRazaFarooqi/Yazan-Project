import React from "react";
import { NavLink, useLocation, useParams } from "react-router-dom";

const tabs = [
  { label: "Översikt", to: "overview" },
  { label: "Deltagare", to: "participants" },
  { label: "Lektioner", to: "lessons" },
  { label: "Prov", to: "test" },
  { label: "Inställningar", to: "settings" },
  { label: "Skicka e-mail", to: "email" },
];

export default function DesktopCourseNav() {
  const { courseId } = useParams();
  const location = useLocation();

  return (
    <nav className="hidden sm:flex border-b-2 border-gray-200 w-fit bg-white">
      {tabs.map((tab) => {
        const path = `/admin/courses/${courseId}/${tab.to}`;
        const isActive = location.pathname === path;

        return (
          <NavLink
            key={tab.label}
            to={path}
            className={`px-4 py-3 text-sm font-medium transition shrink-0 ${
              isActive
                ? "border-b-2 border-gray-700 text-gray-800"
                : "text-gray-500 hover:text-gray-800"
            }`}
          >
            {tab.label}
          </NavLink>
        );
      })}
    </nav>
  );
}
