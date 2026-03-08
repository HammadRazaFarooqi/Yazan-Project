import React from "react";
import GradeIcon from "@mui/icons-material/Grade";
import FeedbackIcon from "@mui/icons-material/Feedback";
import AccessTimeIcon from "@mui/icons-material/AccessTime";
import PersonIcon from "@mui/icons-material/Person";

export default function ResultFeedback({ test }) {
  if (!test || test.status !== "done") return null;

  const isNumericResult =
    typeof test.result === "number" || !isNaN(test.result);

  const formatDate = (date) => new Date(date).toLocaleString("sv-SE");

  return (
    <div className="grid grid-cols-1 gap-6">
      {/* Result */}
      <section className="bg-white rounded-2xl shadow p-5 border-gray-200 border">
        <div className="flex items-center gap-2 mb-4">
          <GradeIcon className="text-gray-700" />
          <h2 className="text-xl font-semibold text-gray-800">Resultat</h2>
        </div>
        <div className="gap-6 text-sm text-gray-600">
          {test.gradedAt && (
            <div className="flex items-center gap-1">
              Rättad: {formatDate(test.gradedAt)}
            </div>
          )}
          {test.teacherName && (
            <div className="flex items-center gap-1">
              Lärare: {test.teacherName}
            </div>
          )}
        </div>
        <div className="flex justify-center mb-4">
          <div className="px-10 py-8 font-semibold text-7xl text-center text-gray-900 tracking-tight">
            {isNumericResult ? (
              <>
                {test.result}
                <span className="ml-1 text-3xl font-normal text-gray-500">
                  /100
                </span>
              </>
            ) : (
              test.result
            )}
          </div>
        </div>

        {/* Rättningsinfo */}
      </section>

      {/* Feedback */}
      <section className="bg-white rounded-2xl shadow p-5 border-gray-200 border">
        <div className="flex items-center gap-2 mb-3">
          <FeedbackIcon className="text-gray-700" />
          <h2 className="text-xl font-semibold text-gray-800">
            Feedback från lärare
          </h2>
        </div>
        <p className="text-gray-600 text-sm whitespace-pre-line">
          {test.teacherFeedback || "Ingen feedback tillgänglig."}
        </p>
      </section>
    </div>
  );
}
