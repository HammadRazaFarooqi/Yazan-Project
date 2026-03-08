export function calculateProgress(course) {
  const { lessonsCompleted = 0, lessonsTotal = 0 } = course;

  if (lessonsTotal === 0) return 0;

  return Math.round((lessonsCompleted / lessonsTotal) * 100);
}
