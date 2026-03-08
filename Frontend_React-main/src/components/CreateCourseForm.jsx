import { useState, useEffect } from "react";
import SaveIcon from "@mui/icons-material/Save";

export default function CreateCourseForm() {
  const [courseName, setCourseName] = useState("");
  const [startDate, setStartDate] = useState("");
  const [endDate, setEndDate] = useState("");
  const [error, setError] = useState("");
  const [success, setSuccess] = useState("");

  // Live-validering
  useEffect(() => {
    if (!startDate || !endDate) return;

    const today = new Date();
    const start = new Date(startDate);
    const end = new Date(endDate);

    if (start < today.setHours(0, 0, 0, 0)) {
      setError("Startdatum måste vara idag eller senare.");
    } else if (end < start) {
      setError("Slutdatum kan inte ligga före startdatum.");
    } else {
      setError(""); // inga fel
    }
  }, [startDate, endDate]);

  const handleSubmit = (e) => {
    e.preventDefault();
    setSuccess("");

    // Kontrollera obligatoriska fält
    if (!courseName || !startDate || !endDate) {
      setError("Alla fält är obligatoriska.");
      return;
    }

    if (error) {
      return; // stoppa submit om live-validering har fel
    }

    const newCourse = { courseName, startDate, endDate };
    console.log("Skapar kurs:", newCourse);

    // Reset
    setCourseName("");
    setStartDate("");
    setEndDate("");
    setSuccess("Kurs skapad!");
  };

  return (
    <form onSubmit={handleSubmit} className="max-w-md mx-auto p-4">
      <div className="mb-4">
        <label htmlFor="courseName" className="block mb-2 font-medium">
          Kursnamn
        </label>
        <input
          type="text"
          id="courseName"
          value={courseName}
          onChange={(e) => setCourseName(e.target.value)}
          className="w-full p-2 border border-gray-300 rounded"
          required
        />
      </div>

      <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
        <div className="mb-4">
          <label htmlFor="startDate" className="block mb-2 font-medium">
            Startdatum
          </label>
          <input
            type="date"
            id="startDate"
            value={startDate}
            onChange={(e) => setStartDate(e.target.value)}
            className="w-full p-2 border border-gray-300 rounded"
            required
          />
        </div>

        <div className="mb-4">
          <label htmlFor="endDate" className="block mb-2 font-medium">
            Slutdatum
          </label>
          <input
            type="date"
            id="endDate"
            value={endDate}
            onChange={(e) => setEndDate(e.target.value)}
            className="w-full p-2 border border-gray-300 rounded"
            required
          />
        </div>
      </div>

      {/* Fel och success visas här, precis ovanför submit */}
      {error && <p className="text-red-600 mb-4 font-medium">{error}</p>}
      {success && <p className="text-green-600 mb-4 font-medium">{success}</p>}

      <button
        type="submit"
        className="
          bg-gray-500 hover:bg-gray-700 text-white py-2 px-6 rounded
          w-full md:w-auto mx-auto mt-7 mb-7
          flex items-center justify-center gap-2
        "
      >
        <SaveIcon />
        Spara kurs
      </button>
    </form>
  );
}
