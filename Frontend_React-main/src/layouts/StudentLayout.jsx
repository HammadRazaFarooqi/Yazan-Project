import React from "react";
import StudentHeader from "../components/StudentHeader";
import { Outlet } from "react-router-dom";

export default function StudentLayout() {
  return (
    <div className="min-h-screen flex flex-col bg-gray-100">
      <StudentHeader />

      <main className="flex-1 p-6">
        <Outlet />
      </main>

      <footer className="bg-gray-800 text-white text-center p-4">
        © {new Date().getFullYear()} Student Dashboard
      </footer>
    </div>
  );
}
