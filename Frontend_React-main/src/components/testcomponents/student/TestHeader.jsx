import React from "react";
import StatusBadge from "./StatusBadge";
import AccessTimeIcon from "@mui/icons-material/AccessTime";
import CheckCircleOutlineIcon from "@mui/icons-material/CheckCircleOutline";
import PendingActionsIcon from "@mui/icons-material/PendingActions";
import WorkspacePremiumIcon from "@mui/icons-material/WorkspacePremium";

export default function TestHeader({ title, courseName, status }) {
  const statusConfig = (() => {
    switch (status) {
      case "not_submitted":
        return {
          label: "Ej inlämnad",
          color: "bg-gray-200 text-gray-700",
          icon: <AccessTimeIcon fontSize="small" />,
        };
      case "submitted":
        return {
          label: "Inlämnad",
          color: "bg-blue-100 text-blue-700",
          icon: <CheckCircleOutlineIcon fontSize="small" />,
        };
      case "correcting":
        return {
          label: "Under rättning",
          color: "bg-yellow-100 text-yellow-700",
          icon: <PendingActionsIcon fontSize="small" />,
        };
      case "done":
        return {
          label: "Klar",
          color: "bg-green-100 text-green-700",
          icon: <WorkspacePremiumIcon fontSize="small" />,
        };
      default:
        return { label: "", color: "bg-gray-100 text-gray-600", icon: null };
    }
  })();

  return (
    <section className="bg-white rounded-2xl shadow p-5 border-gray-200 border">
      <div className="flex items-center justify-center gap-3 flex-wrap">
        <h1 className="text-2xl font-semibold text-gray-800">{title}</h1>
        <StatusBadge {...statusConfig} />
      </div>
      <p className="text-gray-600 mt-2 text-center">{courseName}</p>
    </section>
  );
}
