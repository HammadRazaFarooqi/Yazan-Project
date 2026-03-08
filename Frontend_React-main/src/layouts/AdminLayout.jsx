import React from "react";
import { Outlet } from "react-router-dom";
import AdminHeader from "../components/AdminHeader";
import AdminFooter from "../components/AdminFooter";

export default function AdminLayout() {
  return (
    <div className="min-h-screen flex flex-col bg-gray-100">
      <AdminHeader />

      <main className="flex-1 p-6">
        <Outlet />
      </main>

      <footer className="bg-gray-800 text-white text-center p-4">
        <AdminFooter />
      </footer>
    </div>
  );
}
