import { Link } from "react-router-dom";

export default function LessonListItem({ lesson }) {
  const isPublished = lesson.status === "published";
  const statusText = isPublished ? "Published" : "Draft";

  return (
    <div className="lessonCard">
      <div className="lessonCardTitle">{lesson.title}</div>

      <div className="lessonCardFooter">
        <div className="lessonStatus">
          <span className="lessonStatusIcon" aria-hidden="true">
            {isPublished ? "👁️" : "🙈"}
          </span>
          <span className="lessonStatusText">{statusText}</span>
        </div>

        <Link
          to={`/admin/lessons/${lesson.id}/edit`}
          className="lessonEditBtn"
          aria-label={`Redigera ${lesson.title}`}
          title="Redigera"
        >
          ✏️
        </Link>
      </div>
    </div>
  );
}
