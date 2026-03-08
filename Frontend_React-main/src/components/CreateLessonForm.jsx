import { useState, useEffect } from "react";
import SaveIcon from "@mui/icons-material/Save";

export default function CreateLessonForm() {
  const [lessonName, setLessonName] = useState("");
  const [description, setDescription] = useState("");
  const [date, setDate] = useState("");
  const [startTime, setStartTime] = useState("");
  const [endTime, setEndTime] = useState("");
  const [error, setError] = useState("");
  const [success, setSuccess] = useState("");

  // Live-validering för datum och tider
  useEffect(() => {
    if (!date || !startTime || !endTime) return;

    const today = new Date();
    const selectedDate = new Date(date);
    const start = new Date(`1970-01-01T${startTime}`);
    const end = new Date(`1970-01-01T${endTime}`);

    if (selectedDate < today.setHours(0, 0, 0, 0)) {
      setError("Datumet måste vara idag eller senare.");
    } else if (end < start) {
      setError("Sluttid kan inte ligga före starttid.");
    } else {
      setError(""); // inga fel
    }
  }, [date, startTime, endTime]);

  const handleSubmit = (e) => {
    e.preventDefault();
    setSuccess("");

    // Kontrollera obligatoriska fält
    if (!lessonName || !description || !date || !startTime || !endTime) {
      setError("Alla fält är obligatoriska.");
      return;
    }

    if (error) {
      return; // stoppa submit om live-validering har fel
    }

    const newLesson = { lessonName, description, date, startTime, endTime };
    console.log("Skapar lektion:", newLesson);

    // Reset
    setLessonName("");
    setDescription("");
    setDate("");
    setStartTime("");
    setEndTime("");
    setSuccess("Lektion skapad!");
  };

  return (
    <form onSubmit={handleSubmit} className="max-w-md mx-auto p-4">
      <div className="mb-4">
        <label htmlFor="lessonName" className="block mb-2 font-medium">
          Lektionsnamn
        </label>
        <input
          type="text"
          id="lessonName"
          value={lessonName}
          onChange={(e) => setLessonName(e.target.value)}
          className="w-full p-2 border border-gray-300 rounded"
          required
        />
      </div>

      <div className="mb-4">
        <label htmlFor="description" className="block mb-2 font-medium">
          Beskrivning
        </label>
        <textarea
          id="description"
          value={description}
          onChange={(e) => setDescription(e.target.value)}
          className="w-full p-2 border border-gray-300 rounded"
          required
        ></textarea>
      </div>

      <div className="mb-4">
        <label htmlFor="date" className="block mb-2 font-medium">
          Datum
        </label>
        <input
          type="date"
          id="date"
          value={date}
          onChange={(e) => setDate(e.target.value)}
          className="w-full p-2 border border-gray-300 rounded"
          required
        />
      </div>

      <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
        <div className="mb-4">
          <label htmlFor="startTime" className="block mb-2 font-medium">
            Starttid
          </label>
          <input
            type="time"
            id="startTime"
            value={startTime}
            onChange={(e) => setStartTime(e.target.value)}
            className="w-full p-2 border border-gray-300 rounded"
            required
          />
        </div>
        <div className="mb-4">
          <label htmlFor="endTime" className="block mb-2 font-medium">
            Sluttid
          </label>
          <input
            type="time"
            id="endTime"
            value={endTime}
            onChange={(e) => setEndTime(e.target.value)}
            className="w-full p-2 border border-gray-300 rounded"
            required
          />
        </div>
      </div>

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
        Spara lektion
      </button>
    </form>
  );
}
