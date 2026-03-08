import React, { useState } from "react";

export default function CourseSettingsPage() {
  const [courseName, setCourseName] = useState("React for Beginners");
  const [openRegistration, setOpenRegistration] = useState(true);
  const [sequentialUnlock, setSequentialUnlock] = useState(false);

  return (
    <div className="pb-16 px-4 sm:px-6">
      <div className="max-w-6xl mx-auto">
        <section className="bg-white rounded-2xl shadow border border-gray-200 overflow-hidden">

          {/* Header */}
          
            <h2 className="text-xl font-semibold text-gray-800 px-6 pt-6">
              Kursinställningar
            </h2>
          

          {/* Form */}
          <div className="p-6 space-y-5">

            {/* Kursnamn */}
            <h2 className="font-semibold text-gray-800">Kursinformation</h2>

<div className="bg-gray-100 p-4 rounded-xl border border-gray-200 shadow-sm max-w-xl">
  <label className="block text-sm font-medium text-gray-700 mb-1">
    Kursnamn
  </label>
  <input
    type="text"
    value={courseName}
    onChange={(e) => setCourseName(e.target.value)}
    className="w-full border border-gray-200 rounded-3xl px-3 py-1 text-xs text-gray-700  
               bg-white focus:border-gray-400 focus:outline-none transition"
  />
</div>

            {/* Öppen registrering */}
            <h2 className="font-semibold text-gray-800">Registrering</h2>
            <div className="flex items-center justify-between bg-gray-100 p-4 rounded-xl border border-gray-200 shadow-sm max-w-xl">
              <div>
                <h3 className="text-sm font-medium text-gray-700 mb-1">
                  Öppen registrering
                </h3>
                <p className="text-xs text-gray-500">
                  Tillåt att deltagare kan registrera sig själva.
                </p>
              </div>
              <button
                onClick={() => setOpenRegistration(!openRegistration)}
                className={`w-12 h-6 flex items-center rounded-full p-1 duration-300 ease-in-out
                  ${openRegistration ? "bg-gray-600" : "bg-gray-300"}`}
              >
                <div
                  className={`bg-white w-4 h-4 rounded-full shadow-md transform duration-300 ease-in-out
                    ${openRegistration ? "translate-x-6" : "translate-x-0"}`}
                />
              </button>
            </div>

            {/* Sekventiell upplåsning */}
            <h2 className="font-semibold text-gray-800">Standardinställningar</h2>
            <div className="flex items-center justify-between bg-gray-100 p-4 rounded-xl border border-gray-200 shadow-sm max-w-xl">
              
              <div>
                <h3 className="text-sm font-medium text-gray-700 mb-1">
                  Sekventiell upplåsning
                </h3>
                <p className="text-xs text-gray-500">
                  Lektioner blir tillgängliga stegvis när tidigare är klar.
                </p>
              </div>
              <button
                onClick={() => setSequentialUnlock(!sequentialUnlock)}
                className={`w-12 h-6 flex items-center rounded-full p-1 duration-300 ease-in-out
                  ${sequentialUnlock ? "bg-gray-600" : "bg-gray-300"}`}
              >
                <div
                  className={`bg-white w-4 h-4 rounded-full shadow-md transform duration-300 ease-in-out
                    ${sequentialUnlock ? "translate-x-6" : "translate-x-0"}`}
                />
              </button>
            </div>

            {/* Save Button */}
            <div>
              <button className="bg-gray-700 text-white px-6 py-2 rounded-xl text-sm font-semibold shadow hover:bg-gray-800 transition">
                Spara inställningar
              </button>
            </div>

          </div>
        </section>
      </div>
    </div>
  );
}