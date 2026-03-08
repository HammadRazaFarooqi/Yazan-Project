import React from "react";

export default function StatusBadge({ label, color, icon }) {
  return (
    <span
      className={`flex items-center gap-1 pr-3 pl-2 py-1 rounded-full text-xs font-medium ${color}`}
    >
      {icon}
      {label}
    </span>
  );
}
