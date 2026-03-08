import React from "react";

export default function StatusDot({ status }) {
  return (
    <div className="flex items-center gap-2">
      <span className={`w-2.5 h-2.5 rounded-full ${status.dotColor}`} />
      <span className="text-gray-700">{status.label}</span>
    </div>
  );
}
