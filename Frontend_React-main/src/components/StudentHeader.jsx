import React, { useState } from "react";
import NotificationsIcon from "@mui/icons-material/Notifications";
import MailIcon from "@mui/icons-material/Mail";
import Avatar from "@mui/material/Avatar";
import IconButton from "@mui/material/IconButton";
import ArrowForwardIcon from "@mui/icons-material/ArrowForward";
import ArrowRightIcon from "@mui/icons-material/ArrowRight";

export default function StudentHeader() {
  const [openMobile, setOpenMobile] = useState(false);
  const [menuOpen, setMenuOpen] = useState(null); // desktop dropdown

  // used for mobile dropdowns
  const [mobileMenu, setMobileMenu] = useState(null);

  return (
    <header
      className="bg-white shadow-sm fixed top-0 w-full z-50"
      onMouseLeave={() => setMenuOpen(null)}
    >
      <div className="max-w-screen-2xl mx-auto px-4 sm:px-6 flex items-center h-16 justify-between">
        {/* LOGO */}
        <a href="/">
          <img
            src="/intellectus-text.png"
            alt="Intellectus logo"
            className="h-8 w-auto md:h-10"
          />
        </a>

        {/* NAV CENTER DESKTOP */}
        <nav className="hidden md:flex gap-8 text-gray-700 font-medium absolute left-1/2 transform -translate-x-1/2">
          <a
            href="/"
            className="hover:underline underline-offset-8 decoration-2"
          >
            Dashboard
          </a>

          <button
            className="hover:underline underline-offset-8 decoration-2 cursor-pointer"
            onMouseEnter={() => setMenuOpen("courses")}
          >
            Kurser
          </button>

          <button
            className="hover:underline underline-offset-8 decoration-2 cursor-pointer"
            onMouseEnter={() => setMenuOpen("settings")}
          >
            Inställningar
          </button>
        </nav>

        {/* RIGHT ACTIONS DESKTOP */}
        <div className="hidden md:flex items-center gap-2">
          <IconButton>
            <MailIcon />
          </IconButton>
          <IconButton>
            <NotificationsIcon />
          </IconButton>
          <Avatar sx={{ width: 35, height: 35 }}>A</Avatar>
        </div>

        {/* BURGER ICON MOBILE */}
        <button
          className="md:hidden relative w-8 h-8 flex flex-col justify-center items-center"
          onClick={() => setOpenMobile(!openMobile)}
        >
          <span
            className={`absolute w-6 h-0.5 bg-gray-700 rounded-full transition-transform duration-300 ${
              openMobile ? "rotate-45" : "top-2"
            }`}
          />
          <span
            className={`absolute w-6 h-0.5 bg-gray-700 rounded-full transition-opacity duration-300 ${
              openMobile ? "opacity-0" : "top-3.5"
            }`}
          />
          <span
            className={`absolute w-6 h-0.5 bg-gray-700 rounded-full transition-transform duration-300 ${
              openMobile ? "-rotate-45" : "top-5"
            }`}
          />
        </button>
      </div>

      {/* FULL WIDTH DROPDOWN DESKTOP */}
      {menuOpen === "courses" && (
        <div className="fixed left-0 top-16 w-full bg-white shadow-xl py-6">
          <div className="max-w-screen-2xl mx-auto px-8 grid grid-cols-3 gap-8">
            <div>
              <h4 className="font-semibold mb-2">
                <a
                  href="/courses"
                  className="group inline-flex items-center hover:underline underline-offset-2 decoration-2"
                >
                  Mina kurser
                  <ArrowForwardIcon
                    className="ml-1 transform translate-x-0 opacity-70 transition-all duration-500 ease-in-out group-hover:translate-x-2 group-hover:opacity-100"
                    fontSize="small"
                  />
                </a>
              </h4>

              <ul className="flex flex-col gap-2">
                <li>
                  <a href="/courses/1" className="hover:underline">
                    Kurs 1
                  </a>
                </li>
                <li>
                  <a href="/courses/2" className="hover:underline">
                    Kurs 2
                  </a>
                </li>
                <li>
                  <a href="/courses/3" className="hover:underline">
                    Kurs 3
                  </a>
                </li>
              </ul>
            </div>

            <div>
              <h4 className="font-semibold mb-2">
                <a
                  href="/admin/course/create"
                  className="group inline-flex items-center hover:underline underline-offset-2 decoration-2"
                >
                  Skapa ny kurs
                  <ArrowForwardIcon
                    className="ml-1 transform translate-x-0 opacity-70 transition-all duration-500 ease-in-out group-hover:translate-x-2 group-hover:opacity-100"
                    fontSize="small"
                  />
                </a>
              </h4>
              <ul className="flex flex-col gap-2">
                <li>
                  <a href="/admin/lesson/create" className="hover:underline">
                    Lägg till ny lektion
                  </a>
                </li>
              </ul>
            </div>

            <div>
              <h4 className="font-semibold mb-2">Snabbval</h4>
              <p className="text-sm text-gray-500">
                Placeholder för mer funktionalitet
              </p>
            </div>
          </div>
        </div>
      )}

      {menuOpen === "settings" && (
        <div className="fixed left-0 top-16 w-full bg-white shadow-xl py-6">
          <div className="max-w-screen-2xl mx-auto px-8 grid grid-cols-3 gap-8">
            <h4 className="font-semibold mb-2">
              <a
                href="/settings/user"
                className="group inline-flex items-center hover:underline underline-offset-2 decoration-2"
              >
                Användarinställningar
                <ArrowForwardIcon
                  className="ml-1 transform translate-x-0 opacity-70 transition-all duration-500 ease-in-out group-hover:translate-x-2 group-hover:opacity-100"
                  fontSize="small"
                />
              </a>
            </h4>
            <h4 className="font-semibold mb-2">
              <a
                href="/setting/system"
                className="group inline-flex items-center hover:underline underline-offset-2 decoration-2"
              >
                Systeminställningar
                <ArrowForwardIcon
                  className="ml-1 transform translate-x-0 opacity-70 transition-all duration-500 ease-in-out group-hover:translate-x-2 group-hover:opacity-100"
                  fontSize="small"
                />
              </a>
            </h4>
          </div>
        </div>
      )}

      {/* MOBILE NAV WITH ANIMATION */}
      <nav
        className={`md:hidden overflow-hidden transition-all duration-300 bg-white flex flex-col gap-3 ${
          openMobile ? "max-h-96 opacity-100 p-4" : "max-h-0 opacity-0 p-0"
        }`}
      >
        <a href="/" className="font-medium hover:underline">
          Dashboard
        </a>

        {/* Kurser */}
        <button
          className="text-left font-medium hover:underline flex items-center justify-between w-full"
          onClick={() =>
            setMobileMenu(mobileMenu === "courses" ? null : "courses")
          }
        >
          Kurser
          <ArrowRightIcon
            className={`transition-transform duration-300 ease-in-out ${
              mobileMenu === "courses" ? "rotate-90" : "rotate-0"
            }`}
          />
        </button>

        {mobileMenu === "courses" && (
          <div className="ml-4 flex flex-col gap-2 text-sm">
            <a href="/courses">Mina kurser</a>
            <a href="/admin/course/create">Skapa ny kurs</a>
          </div>
        )}

        {/* Inställningar */}
        <button
          className="text-left font-medium hover:underline flex items-center justify-between w-full"
          onClick={() =>
            setMobileMenu(mobileMenu === "settings" ? null : "settings")
          }
        >
          Inställningar
          <ArrowRightIcon
            className={`transition-transform duration-300 ease-in-out ${
              mobileMenu === "settings" ? "rotate-90" : "rotate-0"
            }`}
          />
        </button>

        {mobileMenu === "settings" && (
          <div className="ml-4 flex flex-col gap-2 text-sm">
            <a href="/settings/user">Användarinställningar</a>
            <a href="/settings/system">Systeminställningar</a>
          </div>
        )}

        <div className="flex items-center justify-end mt-3">
          <IconButton>
            <MailIcon />
          </IconButton>
          <IconButton>
            <NotificationsIcon />
          </IconButton>
          <Avatar sx={{ width: 35, height: 35 }}>A</Avatar>
        </div>
      </nav>
    </header>
  );
}
