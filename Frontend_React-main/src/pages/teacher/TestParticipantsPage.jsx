import React, { useState } from "react";
import { Link, useNavigate, useParams } from "react-router-dom";
import TestAccordion from "../../components/testcomponents/teacher/TestAccordion";

export default function TestParticipantsPage() {
  const navigate = useNavigate();
  const { courseId } = useParams(); // ✅ behövs för länken
  const safeCourseId = courseId ?? "1"; // ✅ fallback om route saknar param

  const [expandedTestId, setExpandedTestId] = useState(null);
  const [sortOption, setSortOption] = useState("name-asc");

  const toggleAccordion = (id) =>
    setExpandedTestId(expandedTestId === id ? null : id);

  const getStatus = (status) => {
    switch (status) {
      case "not_submitted":
        return { label: "Ej inlämnad", dotColor: "bg-gray-400", order: 0 };
      case "submitted":
        return { label: "Inlämnad", dotColor: "bg-blue-400", order: 1 };
      case "graded":
        return { label: "Betygsatt", dotColor: "bg-green-500", order: 2 };
      case "correcting":
        return { label: "Under rättning", dotColor: "bg-yellow-400", order: 3 };
      default:
        return { label: "", dotColor: "bg-gray-300", order: 0 };
    }
  };

  // Fake data
  const tests = [
    {
      id: 1,
      name: "Slutprov Matematik",
      deadline: "2026-03-10",
      locked: true,
      participants: [
        { id: 1, name: "Anna Svensson", submittedAt: null, status: "not_submitted" },
        { id: 2, name: "Erik Johansson", submittedAt: "2026-03-12", status: "submitted" },
        { id: 3, name: "Maria Karlsson", submittedAt: "2026-03-01", status: "graded" },
        { id: 4, name: "Johan Lind", submittedAt: "2026-03-01", status: "correcting" },
      ],
    },
    {
      id: 2,
      name: "Slutprov Fysik",
      deadline: "2026-03-10",
      locked: false,
      participants: [
        { id: 1, name: "Anna Svensson", submittedAt: null, status: "not_submitted" },
        { id: 2, name: "Erik Johansson", submittedAt: "2026-03-12", status: "submitted" },
        { id: 3, name: "Maria Karlsson", submittedAt: "2026-03-01", status: "graded" },
      ],
    },
  ];

  return (
    <div className="pb-16 px-4 sm:px-6">
      <div className="max-w-6xl mx-auto space-y-4">
        <h2 className="text-xl font-semibold text-gray-800">Prov</h2>

        {tests.map((test) => (
          <TestAccordion
            key={test.id}
            test={test}
            isOpen={expandedTestId === test.id}
            toggleAccordion={toggleAccordion}
            sortOption={sortOption}
            setSortOption={setSortOption}
            navigate={navigate}
            getStatus={getStatus}
          />
        ))}

        <div className="flex justify-end mt-6">
          <Link
            to={`/admin/courses/${safeCourseId}/exam/new`}
            className="inline-flex items-center justify-center rounded-lg border border-gray-200 bg-white px-4 py-2 text-sm font-medium text-gray-700 shadow-sm hover:bg-gray-50"
          >
            + Nytt Prov
          </Link>
        </div>
      </div>
    </div>
  );
}