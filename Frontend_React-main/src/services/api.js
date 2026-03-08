// src/services/api.js
// Just nu kör vi mockdata. Byt senare till fetch när backend är redo.

export async function getCourses() {
  return [
    { id: 1, name: "HTML", startDate: "2026-01-01", endDate: "2026-02-28" },
    { id: 2, name: "CSS", startDate: "2026-03-01", endDate: "2026-04-15" },
    { id: 3, name: "JavaScript 1", startDate: "2026-04-16", endDate: "2026-05-30" },
    { id: 4, name: "JavaScript 2", startDate: "2026-08-20", endDate: "2026-09-30" },
    { id: 5, name: "Backend 1", startDate: "2026-10-01", endDate: "2026-11-15" },
    { id: 6, name: "LIA", startDate: "2026-11-16", endDate: "2027-05-18" },
  ];
}

/** ===== Lessons (Admin) ===== **/

// Mock: lektioner per kurs (för listan i admin-kursvyn)
export async function getCourseLessons(courseId) {
  const id = Number(courseId);

  // Exempeldata
  const data = {
    1: [
      { id: 101, courseId: 1, title: "Intro till HTML", status: "published" },
      { id: 102, courseId: 1, title: "Formulär & inputs", status: "draft" },
    ],
    2: [
      { id: 201, courseId: 2, title: "CSS grunder", status: "published" },
      { id: 202, courseId: 2, title: "Flexbox", status: "draft" },
    ],
  };

  return data[id] ?? [];
}

// Mock: hämta en specifik lektion (för EditLessonPage)
export async function getLessonById(lessonId) {
  return {
    id: Number(lessonId),
    title: "Lektionsnamn",
    status: "draft",
    contentHtml: `
      <h1>Heading1</h1>
      <h2>Heading2</h2>
      <p>Lorem ipsum dolor sit amet, consectetur adipiscing elit. Quis lobortis nisl cursus bibendum...</p>
      <p><a href="https://example.com" target="_blank" rel="noopener noreferrer">Link text</a></p>
      <p><img src="https://via.placeholder.com/600x200" alt="Exempelbild" /></p>
    `,
  };
}

// Mock: uppdatera en lektion (spara)
export async function updateLesson(lessonId, payload) {
  console.log("updateLesson:", lessonId, payload);
  return { ok: true };
}

// Mock: skapa ny lektion (för “Lägg till lektion”)
export async function createLesson(courseId, payload) {
  console.log("createLesson:", courseId, payload);
  return { id: Date.now(), courseId: Number(courseId), ...payload };
}

/** ===== Teacher approval (valfritt senare) ===== **/

export async function getStudentOngoingCourses(studentId) {
  console.log("getStudentOngoingCourses:", studentId);
  return [
    { id: 1, name: "HTML" },
    { id: 2, name: "CSS" },
  ];
}

export async function approveStudentCourse(studentId, courseId) {
  console.log("approveStudentCourse:", studentId, courseId);
  return { ok: true, completedAt: new Date().toISOString() };
}
