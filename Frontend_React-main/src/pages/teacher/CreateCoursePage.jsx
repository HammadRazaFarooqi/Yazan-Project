import CreateCourseForm from "../../components/CreateCourseForm";

export default function CreateCoursePage() {
  return (
    <div
      className="
    w-full
    place-items-center
    min-h-screen
    grid
  "
    >
      <div className="max-w-2xl w-full bg-white shadow-2xl p-6 rounded">
        <h2 className="text-2xl font-semibold mb-6 mt-4 text-center">
          Skapa ny kurs
        </h2>

        <CreateCourseForm />
      </div>
    </div>
  );
}
