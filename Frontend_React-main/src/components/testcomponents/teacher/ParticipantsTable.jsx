import React from "react";
import { Tooltip } from "@mui/material";
import ErrorOutlineIcon from "@mui/icons-material/ErrorOutline";
import StatusDot from "./StatusDot";

export default function ParticipantsTable({
  participants,
  sortOption,
  deadline,
  navigate,
  testId,
  getStatus,
}) {
  const formatDate = (date) =>
    date ? new Date(date).toLocaleDateString("sv-SE") : "-";

  const isLate = (submittedAt, deadline) => {
    if (!submittedAt) return false;
    return new Date(submittedAt) > new Date(deadline);
  };

  const getSortedParticipants = (participants) => {
    const arr = [...participants];
    const getDateValue = (date) => (date ? new Date(date).getTime() : Infinity);

    return arr.sort((a, b) => {
      if (sortOption === "name-asc") return a.name.localeCompare(b.name);
      if (sortOption === "name-desc") return b.name.localeCompare(a.name);
      if (sortOption === "date-asc")
        return getDateValue(a.submittedAt) - getDateValue(b.submittedAt);
      if (sortOption === "date-desc")
        return getDateValue(b.submittedAt) - getDateValue(a.submittedAt);
      if (sortOption === "status")
        return getStatus(a.status).order - getStatus(b.status).order;
      return 0;
    });
  };

  const sortedParticipants = getSortedParticipants(participants);

  return (
    <div className="overflow-hidden">
      <div className="max-h-105 overflow-y-auto">
        <table className="min-w-full text-sm text-left">
          <thead className="bg-gray-50 sticky top-0 border-b border-gray-200">
            <tr>
              <th className="px-4 py-3 font-medium text-gray-700">Namn</th>
              <th className="px-4 py-3 font-medium text-gray-700">
                Inlämningsdatum
              </th>
              <th className="px-4 py-3 font-medium text-gray-700">Status</th>
            </tr>
          </thead>
          <tbody>
            {sortedParticipants.map((p) => {
              const status = getStatus(p.status);
              const late = isLate(p.submittedAt, deadline);

              return (
                <tr
                  key={`${testId}-${p.id}`}
                  onClick={() => navigate(`/test/preview/${testId}/${p.id}`)}
                  className="border-b border-gray-100 hover:bg-gray-50 cursor-pointer transition"
                >
                  <td className="px-4 py-3 font-medium text-gray-800">
                    {p.name}
                  </td>
                  <td className="px-4 py-3 text-gray-600">
                    <div className="flex items-center gap-2">
                      {formatDate(p.submittedAt)}
                      {late && (
                        <Tooltip title="Sen inlämning" arrow>
                          <ErrorOutlineIcon
                            sx={{ fontSize: 18 }}
                            className="text-gray-500"
                          />
                        </Tooltip>
                      )}
                    </div>
                  </td>
                  <td className="px-4 py-3">
                    <StatusDot status={status} />
                  </td>
                </tr>
              );
            })}
          </tbody>
        </table>
      </div>
    </div>
  );
}
