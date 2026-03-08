import LessonListItem from "./LessonListItem";

export default function LessonList({ lessons = [] }) {
  return (
    <div className="lessonGrid">
      {lessons.map((lesson) => (
        <LessonListItem key={lesson.id} lesson={lesson} />
      ))}
    </div>
  );
}
