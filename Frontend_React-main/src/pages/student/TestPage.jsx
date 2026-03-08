import React, { useEffect, useState } from "react";
import TestHeader from "../../components/testcomponents/student/TestHeader";
import InfoBox from "../../components/testcomponents/student/InfoBox";
import ResultFeedback from "../../components/testcomponents/student/ResultFeedback";
import Instructions from "../../components/testcomponents/student/Instructions";
import Attachments from "../../components/testcomponents/student/Attachments";
import FileUpload from "../../components/testcomponents/student/FileUpload";

export default function TestPage() {
  const [test, setTest] = useState(null);
  const [files, setFiles] = useState([]);
  const [timeLeft, setTimeLeft] = useState("");
  const allowedTypes = [".pdf", ".doc", ".docx"];
  const maxSizeMB = 100;

  // ===== Load test info =====
  useEffect(() => {
    const fakeTest = {
      id: 1,
      courseName: "Matematik 1",
      title: "Slutprov Algebra",
      deadline: "2026-03-25T23:59:00",
      status: "done",
      submittedAt: "2026-03-20T14:32:00",
      gradedAt: "2026-03-22T10:15:00", // datum när läraren rättade
      teacherName: "Lena Andersson", // lärarens namn
      result: "VG",
      teacherFeedback: "Bra arbete! Du visar god förståelse för algebra.",
      submittedFiles: [{ id: 1, name: "lösning.pdf", url: "#" }],
      instructions: "Lös alla uppgifter och visa uträkningar tydligt.",
      attachments: [{ id: 1, name: "Instruktioner.pdf", url: "#" }],
    };

    setTest(fakeTest);
  }, []);

  // ===== Countdown =====
  useEffect(() => {
    if (!test || test.status !== "not_submitted") return;
    const interval = setInterval(() => {
      const now = new Date();
      const deadline = new Date(test.deadline);
      const diff = deadline - now;
      if (diff <= 0) {
        setTimeLeft("Deadline har passerat");
        return;
      }
      const days = Math.floor(diff / (1000 * 60 * 60 * 24));
      const hours = Math.floor((diff / (1000 * 60 * 60)) % 24);
      const minutes = Math.floor((diff / (1000 * 60)) % 60);
      setTimeLeft(`${days}d ${hours}h ${minutes}m`);
    }, 1000);
    return () => clearInterval(interval);
  }, [test]);

  if (!test) return null;

  const uploadLocked = test.status !== "not_submitted";

  const formatDate = (date) => new Date(date).toLocaleString("sv-SE");

  const handleSubmit = () => {
    console.log("Submitting files:", files);
    alert("Inlämning skickad (mock)");
  };

  return (
    <div className="pt-24 pb-12 px-4 sm:px-6">
      <div className="max-w-6xl mx-auto space-y-8">
        {/* Header */}
        <TestHeader
          title={test.title}
          courseName={test.courseName}
          status={test.status}
        />

        {/* Info Box */}
        <InfoBox
          uploadLocked={uploadLocked}
          test={test}
          timeLeft={timeLeft}
          formatDate={formatDate}
        />

        {/* Result & Feedback */}
        <ResultFeedback test={test} />

        {/* Instructions + Attachments */}
        <div className="grid grid-cols-1 md:grid-cols-3 gap-6">
          <Instructions instructions={test.instructions} />
          <Attachments attachments={test.attachments} />
        </div>

        {/* File Upload */}
        <FileUpload
          files={files}
          setFiles={setFiles}
          uploadLocked={uploadLocked}
          allowedTypes={allowedTypes}
          maxSizeMB={maxSizeMB}
          handleSubmit={handleSubmit}
          submittedFiles={test.submittedFiles}
        />
      </div>
    </div>
  );
}
