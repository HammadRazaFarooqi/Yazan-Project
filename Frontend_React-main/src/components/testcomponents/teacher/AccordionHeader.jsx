import React from "react";
import { Tooltip } from "@mui/material";
import PersonIcon from "@mui/icons-material/Person";
import LockOutlineIcon from "@mui/icons-material/LockOutline";
import CalendarTodayIcon from "@mui/icons-material/CalendarToday";
import ExpandMoreIcon from "@mui/icons-material/ExpandMore";

export default function AccordionHeader({ test, isOpen, toggleAccordion }) {
  return (
    <button
      onClick={() => toggleAccordion(test.id)}
      className="w-full flex justify-between items-center p-5 hover:bg-gray-50 transition"
    >
      <div className="flex items-center gap-4">
        <span className="font-medium text-gray-800">{test.name}</span>
        <span className="text-sm text-gray-500 flex items-center">
          <PersonIcon sx={{ fontSize: 16 }} />
          {test.participants.length}
        </span>
      </div>
      <div className="flex items-center gap-1 text-sm text-gray-500">
        {test.locked && (
          <Tooltip
            title="Tillåter ej sen inlämning. Elever kan inte lämna in efter deadline."
            arrow
          >
            <LockOutlineIcon sx={{ fontSize: 18 }} className="text-gray-500" />
          </Tooltip>
        )}
        <CalendarTodayIcon sx={{ fontSize: 16 }} />
        <span>{test.deadline}</span>
        <ExpandMoreIcon
          className={`transition-transform ${isOpen ? "rotate-180" : ""}`}
        />
      </div>
    </button>
  );
}
