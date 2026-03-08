import React from "react";
import { useParams, Outlet, NavLink } from "react-router-dom";
import MobileBottomNav from "../components/MobileBottomNav";
import CourseHero from "../components/CourseHero";
import DesktopCourseNav from "../components/DesktopCourseNav";
import AdminHeader from "../components/AdminHeader";
import AdminFooter from "../components/AdminFooter";

export default function CourseAdminLayout() {
  const { id } = useParams();

  const course = {
    id,
    title: "Webbutveckling – Grundkurs",
    description: "HTML, CSS och JavaScript från grunden",
    participants: 42,
    averageProgress: 63,
    activeLessons: 18,
  };

  return (
    <div className="flex flex-col min-h-screen bg-gray-100 pt-24">

      {/* Header */}
      <AdminHeader />

      {/* Hero */}
      <CourseHero course={course} />

      {/* Desktop-nav */}
      <div className="p-4 mt-4 sm:p-6">
      <div className="max-w-6xl mx-auto">
      <DesktopCourseNav courseId={id}/></div></div>

      {/* Main content */}
      <main className="flex-1">
        <Outlet context={{ course }} />
      </main>

      {/* Mobil-bottom-nav */}
      <MobileBottomNav />

      {/* Footer */}
<footer className="bg-gray-800 text-white text-center pt-4 pb-20 sm:pb-4">
  <AdminFooter />
</footer>

    </div>
  );
}
