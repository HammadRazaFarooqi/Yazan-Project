import React from "react";
import AccessTimeIcon from "@mui/icons-material/AccessTime";
import CheckCircleOutlineIcon from "@mui/icons-material/CheckCircleOutline";

export default function InfoBox({ uploadLocked, test, timeLeft, formatDate }) {
  if (!uploadLocked) {
    return (
      <div className="bg-blue-50 border border-blue-200 rounded-xl p-4 flex items-start gap-3">
        <AccessTimeIcon className="text-blue-600 mt-0.5" />
        <div className="text-sm text-blue-900">
          <div className="font-medium">
            Deadline: {formatDate(test.deadline)}
          </div>
          <div className="mt-1">
            Tid kvar: <span className="font-semibold">{timeLeft}</span>
          </div>
        </div>
      </div>
    );
  }

  return (
    <div className="bg-green-50 border border-green-200 rounded-xl p-4 flex items-start gap-3">
      <CheckCircleOutlineIcon className="text-green-600 mt-0.5" />
      <div className="text-sm text-green-900">
        <div className="font-medium">Du har redan lämnat in provet</div>
        <div className="mt-1">Datum: {formatDate(test.submittedAt)}</div>
        {test.submittedFiles?.length > 0 && (
          <div className="mt-1">Fil: {test.submittedFiles[0].name}</div>
        )}
      </div>
    </div>
  );
}
