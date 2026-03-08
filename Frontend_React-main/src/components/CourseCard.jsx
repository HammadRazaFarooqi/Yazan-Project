import { Link } from "react-router-dom";
import { useEffect, useRef, useState } from "react";

function formatDate(dateStr) {
  if (!dateStr) return "";
  const d = new Date(dateStr);
  if (Number.isNaN(d.getTime())) return dateStr;
  return d.toLocaleDateString("sv-SE");
}

export default function CourseCard({ course, onMailAll }) {
  const { id, name, startDate, endDate } = course;

  const [menuOpen, setMenuOpen] = useState(false);
  const menuRef = useRef(null);

  // Stäng menyn om man klickar utanför
  useEffect(() => {
    function handleClickOutside(e) {
      if (!menuRef.current) return;

      if (!menuRef.current.contains(e.target)) {
        setMenuOpen(false);
      }
    }

    document.addEventListener("mousedown", handleClickOutside);
    return () => document.removeEventListener("mousedown", handleClickOutside);
  }, []);

  return (
    <div className="courseCard">
      {/* Klickbara delen */}
      <Link to={`/courses/${id}`} className="courseCardLink">
        <div className="courseCardTitle">{name}</div>

        <div className="courseCardDates">
          <span className="calendarIcon" aria-hidden="true">
            📅
          </span>
          <div className="dateLines">
            <div>{formatDate(startDate)}</div>
            <div>{formatDate(endDate)}</div>
          </div>
        </div>
      </Link>

      {/* 3-prick meny */}
      <div className="courseCardMenuWrap" ref={menuRef}>
        <button
          type="button"
          className="courseCardMenuBtn"
          onClick={(e) => {
            e.preventDefault();
            e.stopPropagation();
            setMenuOpen((prev) => !prev);
          }}
        >
          ⋯
        </button>

        {menuOpen && (
          <div className="courseCardMenu">
            <button
              type="button"
              className="courseCardMenuItem"
              onClick={(e) => {
                e.preventDefault();
                e.stopPropagation();
                setMenuOpen(false);
                onMailAll?.(course);
              }}
            >
              📩 Maila alla deltagare
            </button>
          </div>
        )}
      </div>
    </div>
  );
}
