import React from "react";
import { NavLink } from "react-router-dom";
import PeopleIcon from "@mui/icons-material/People";
import TrendingUpIcon from "@mui/icons-material/TrendingUp";
import MenuBookIcon from "@mui/icons-material/MenuBook";
import MailOutlineIcon from "@mui/icons-material/MailOutline";
import SettingsIcon from "@mui/icons-material/Settings";

export default function MobileBottomNav() {
  const navItems = [
    { label: "Översikt", to: "admin/courses/:courseId/overview", icon: <MenuBookIcon fontSize="small" /> },
    { label: "Deltagare", to: "admin/courses/:courseId/participants", icon: <PeopleIcon fontSize="small" /> },
    { label: "Lektioner", to: "admin/courses/:courseId/lessons", icon: <TrendingUpIcon fontSize="small" /> },
    { label: "Inställningar", to: "admin/courses/:courseId/settings", icon: <SettingsIcon fontSize="small" /> },
    { label: "E-post", to: "admin/courses/:courseId/email", icon: <MailOutlineIcon fontSize="small" /> },
  ];

  return (
    <nav className="fixed bottom-0 left-0 right-0 z-50 bg-white border-t border-gray-200 sm:hidden">
      <div className="flex justify-around">
        {navItems.map((item) => (
          <NavLink
            key={item.label}
            end
            to={item.to}
            className={({ isActive }) =>
              `flex flex-col items-center py-2 text-xs ${
                isActive ? "text-gray-900" : "text-gray-400"
              }`
            }
          >
            {item.icon}
            <span className="mt-1">{item.label}</span>
          </NavLink>
        ))}
      </div>
    </nav>
  );
}
