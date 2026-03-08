import { useState } from "react";
import ExpandMoreIcon from "@mui/icons-material/ExpandMore";
import ExpandLessIcon from "@mui/icons-material/ExpandLess";
import MenuBookIcon from "@mui/icons-material/MenuBook";
import CheckCircleIcon from "@mui/icons-material/CheckCircle";
import TaskAltIcon from "@mui/icons-material/TaskAlt";
import CheckBoxOutlineBlankIcon from "@mui/icons-material/CheckBoxOutlineBlank";
import LockOutlineIcon from "@mui/icons-material/LockOutline";
import EmailIcon from "@mui/icons-material/Email";
import { Tooltip } from "@mui/material";
import { calculateProgress } from "../../utils/progress";

import {
  Dialog,
  DialogTitle,
  DialogContent,
  DialogActions,
  Button,
  Checkbox,
} from "@mui/material";

export default function StudentOverviewPage() {
  const student = {
    firstName: "John",
    lastName: "Doe",
    studentId: "ELEV-1023",
    personalNumber: "20010101-1234",
    email: "john.doe@example.com",
    phone: "070-123 45 67",
  };

  const [expandedCourseId, setExpandedCourseId] = useState(null);
  const [courseToApprove, setCourseToApprove] = useState(null);

  const [ongoingCourses, setOngoingCourses] = useState([
    {
      id: 1,
      name: "Kursnamn 1",
      lessonsCompleted: 3,
      lessonsTotal: 10,
    },
    {
      id: 2,
      name: "Kursnamn 2",
      lessonsCompleted: 10,
      lessonsTotal: 10,
    },
    {
      id: 3,
      name: "Kursnamn 3",
      lessonsCompleted: 0,
      lessonsTotal: 10,
    },
    {
      id: 4,
      name: "Kursnamn 4",
      lessonsCompleted: 0,
      lessonsTotal: 10,
    },
    {
      id: 5,
      name: "Kursnamn 5",
      lessonsCompleted: 0,
      lessonsTotal: 10,
    },
    {
      id: 6,
      name: "Kursnamn 6",
      lessonsCompleted: 10,
      lessonsTotal: 10,
    },
  ]);

  const [completedCourses, setCompletedCourses] = useState([]);

  const toggleAccordion = (courseId) => {
    setExpandedCourseId(expandedCourseId === courseId ? null : courseId);
  };

  const openApproveDialog = (course) => {
    setCourseToApprove(course);
  };

  const handleConfirmApprove = () => {
    const today = new Date().toISOString().split("T")[0];

    setOngoingCourses((prev) =>
      prev.filter((c) => c.id !== courseToApprove.id),
    );

    setCompletedCourses((prev) => [
      ...prev,
      { ...courseToApprove, completedAt: today },
    ]);

    setCourseToApprove(null);
    setExpandedCourseId(null);
  };

  return (
    <div className="max-w-6xl mx-auto p-6 grid grid-cols-1 lg:grid-cols-3 gap-6 pt-24 pb-12 px-4 sm:px-6">
      {/* STUDENTINFO */}
      <div className="lg:col-span-1">
        <h1 className="text-xl font-semibold text-gray-800 mb-6">
          Elevöversikt – {student.firstName} {student.lastName}
        </h1>

        <div className="mb-6 space-y-2">
          <p>Förnamn: {student.firstName}</p>
          <p>Efternamn: {student.lastName}</p>
          <p>Personnummer: {student.personalNumber.slice(0, -4) + "XXXX"}</p>
          <p>Elev-id: {student.studentId}</p>
          <p>Email: {student.email}</p>
          <p>Telefon: {student.phone}</p>
        </div>

        <Button
          className="mt-6"
          variant="contained"
          startIcon={<EmailIcon />}
          onClick={() =>
            window.open(
              `https://mail.google.com/mail/?view=cm&fs=1&to=${student.email}`,
              "_blank",
            )
          }
        >
          Skicka email
        </Button>
      </div>

      {/* KURSER */}
      <div className="lg:col-span-2">
        {/* PÅGÅENDE */}
        <section className="mb-10">
          <h2 className="text-xl font-semibold text-gray-800 mb-4">
            Pågående kurser
          </h2>

          <div className="space-y-3">
            {ongoingCourses.map((course) => {
              const isOpen = expandedCourseId === course.id;
              const progress = calculateProgress(course);
              const isCourseComplete = progress === 100;

              return (
                <div key={course.id} className="bg-white rounded shadow">
                  {/* Accordion header */}
                  <button
                    onClick={() => toggleAccordion(course.id)}
                    className="w-full flex justify-between items-center p-4 font-medium"
                  >
                    <span>{course.name}</span>
                    <div className="flex items-end">
                      <span className="text-sm text-gray-500">
                        {progress} %
                      </span>

                      {isOpen ? <ExpandLessIcon /> : <ExpandMoreIcon />}
                    </div>
                  </button>

                  {/* Accordion content */}
                  {isOpen && (
                    <div className="p-4 pb-10">
                      <div className="grid grid-cols-2 gap-4">
                        {/* Lektioner */}
                        <div className="flex flex-col items-center justify-center min-h-24 text-gray-700">
                          <MenuBookIcon fontSize="large" />
                          <span className="text-sm text-center mt-1">
                            {course.lessonsCompleted} av {course.lessonsTotal}
                            <br />
                            lektioner
                          </span>
                        </div>

                        {/* Godkänn / Lås */}
                        <div className="flex flex-col items-center justify-center min-h-24 text-gray-700">
                          {isCourseComplete ? (
                            <Checkbox
                              disableRipple
                              icon={
                                <CheckBoxOutlineBlankIcon fontSize="large" />
                              }
                              checkedIcon={
                                <TaskAltIcon fontSize="large" color="success" />
                              }
                              checked={false}
                              onChange={() => openApproveDialog(course)}
                              sx={{ padding: 0 }}
                            />
                          ) : (
                            <Tooltip
                              title="Eleven behöver slutföra alla lektioner innan kursen kan godkännas"
                              arrow
                            >
                              <span>
                                <LockOutlineIcon
                                  fontSize="large"
                                  className="cursor-not-allowed pointer-events-none"
                                />
                              </span>
                            </Tooltip>
                          )}

                          <span className="text-sm text-center mt-1">
                            Godkänn elev
                            <br />i kursen
                          </span>
                        </div>
                      </div>
                    </div>
                  )}
                </div>
              );
            })}
          </div>
        </section>

        {/* AVSLUTADE */}
        <section>
          <h2 className="text-xl font-semibold text-gray-800 mb-4">
            Avslutade kurser
          </h2>

          {completedCourses.length === 0 && (
            <p className="text-sm text-gray-500">Inga avslutade kurser ännu</p>
          )}

          <div className="space-y-2">
            {completedCourses.map((course) => (
              <div
                key={course.id}
                className="bg-white rounded shadow p-3 flex justify-between text-sm"
              >
                <span className="flex items-center gap-1">
                  <CheckCircleIcon fontSize="small" className="text-blue-600" />
                  {course.name}
                </span>
                <span className="text-gray-500">
                  Avslutad {course.completedAt}
                </span>
              </div>
            ))}
          </div>
        </section>
      </div>

      {/* DIALOG */}
      <Dialog
        open={Boolean(courseToApprove)}
        onClose={() => setCourseToApprove(null)}
      >
        <DialogTitle>Godkänn elev</DialogTitle>
        <DialogContent>
          Är du säker på att du vill godkänna {student.firstName}{" "}
          {student.lastName} i kursen <strong>{courseToApprove?.name}</strong>?
        </DialogContent>
        <DialogActions>
          <Button onClick={() => setCourseToApprove(null)}>Avbryt</Button>
          <Button
            variant="contained"
            color="success"
            onClick={handleConfirmApprove}
          >
            Ja, godkänn
          </Button>
        </DialogActions>
      </Dialog>
    </div>
  );
}
