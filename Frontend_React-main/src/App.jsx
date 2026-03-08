import { BrowserRouter, Routes, Route } from "react-router-dom";
import AdminLayout from "./layouts/AdminLayout";
import CourseAdminLayout from "./layouts/CourseAdminLayout";
import StudentLayout from "./layouts/StudentLayout";
import TestPage from "./pages/student/TestPage";

import CourseDetailsPage from "./pages/teacher/CourseDetailsPage";
import MyCoursesPage from "./pages/teacher/MyCoursesPage";
import EditLessonPage from "./pages/teacher/EditLessonPage";
import CreateCoursePage from "./pages/teacher/CreateCoursePage";
import CreateLessonPage from "./pages/teacher/CreateLessonPage";
import StudentDashboard from "./pages/student/StudentDashboard";
import StudentOverviewPage from "./pages/teacher/StudentOverviewPage";
import CourseOverviewPage from "./pages/teacher/CourseOverviewPage";
import ParticipantsPage from "./pages/teacher/ParticipantsPage";
import CourseEmailPage from "./pages/teacher/CourseEmailPage";
import CreateExamPage from "./pages/teacher/CreateExamPage";
import ExamPreviewPage from "./pages/teacher/ExamPreviewPage";
import TestParticipantsPage from "./pages/teacher/TestParticipantsPage";

import CourseSettingsPage from "./pages/teacher/CourseSettingsPage";

function App() {
  return (
    <BrowserRouter>
      <Routes>
        {/* ADMIN ROUTES */}
        <Route element={<AdminLayout />}>
          <Route
            path="/admin"
            element={
              <div className="grid place-items-center min-h-screen">
                <p className="text-xl text-gray-600">
                  Här kan du skapa kurser och lektioner.
                </p>
              </div>
            }
          />
          <Route path="/admin/course/create" element={<CreateCoursePage />} />
          <Route path="/admin/lesson/create" element={<CreateLessonPage />} />
          <Route
            path="/admin/student/:studentId"
            element={<StudentOverviewPage />}
          />
          <Route path="/courses" element={<MyCoursesPage />} />
          <Route path="/courses/:courseId" element={<CourseDetailsPage />} />
          <Route
            path="/admin/lessons/:lessonId/edit"
            element={<EditLessonPage />}
          />
        </Route>

        {/* COURSE ADMIN */}
        <Route element={<CourseAdminLayout />}>

          <Route
            path="admin/courses/:courseId/overview"
            element={<CourseOverviewPage />}
          />
          <Route
            path="admin/courses/:courseId/participants"
            element={<ParticipantsPage />}
          />
          <Route
            path="admin/courses/:courseId/lessons"
            element={<CourseDetailsPage />}
          />
          <Route
            path="admin/courses/:courseId/email"
            element={<CourseEmailPage />}
          />
          <Route
            path="admin/courses/:courseId/settings"
            element={<CourseSettingsPage />}
          />
          <Route
            path="admin/courses/:courseId/test"
            element={<TestParticipantsPage />}
          />
          <Route 
            path="admin/courses/:courseId/exam/new" 
            element={<CreateExamPage />} 
          />
          <Route 
            path="admin/courses/:courseId/exam/preview" 
            element={<ExamPreviewPage />} 
          />

        </Route>

        {/* STUDENT */}
        <Route element={<StudentLayout />}>
          <Route path="/" element={<StudentDashboard />} />
          <Route path="/test" element={<TestPage />} />
        </Route>
      </Routes>
    </BrowserRouter>
  );
}

export default App;
