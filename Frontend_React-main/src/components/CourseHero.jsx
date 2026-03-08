import { hexToRgb } from "@mui/material";
import React from "react";

export default function CourseHero({ course }) {
  return (
    <hero className="pt-6 px-4 sm:px-6">
    <section className="max-w-6xl mx-auto space-y-12">
        <div className="bg-white rounded-2xl shadow p-6 border border-gray-200 text-center">
      <h1 className="text-2xl font-semibold text-gray-800">
        {course?.title || "Laddar kurs..."}
      </h1>
      <p className="text-gray-600 mt-2">{course?.description}</p>
      </div>
    </section>
    </hero>
  );
}
