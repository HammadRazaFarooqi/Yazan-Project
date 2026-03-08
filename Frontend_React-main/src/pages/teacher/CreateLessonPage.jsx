import CreateLessonForm from "../../components/CreateLessonForm";

export default function CreateLessonPage() {
  return (
    <div
      className="
    w-full
    min-h-screen
    grid
    place-items-center
  "
    >
      <div className="max-w-2xl w-full bg-white shadow-2xl p-6 rounded">
        <h2 className="text-2xl font-semibold mb-6 mt-4 text-center">
          Lägg till ny lektion
        </h2>

        <CreateLessonForm />
      </div>
    </div>
  );
}
