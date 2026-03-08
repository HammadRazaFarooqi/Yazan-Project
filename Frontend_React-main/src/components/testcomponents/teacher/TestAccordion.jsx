import React from "react";
import AccordionHeader from "./AccordionHeader";
import ParticipantsTable from "./ParticipantsTable";

export default function TestAccordion({
  test,
  isOpen,
  toggleAccordion,
  sortOption,
  setSortOption,
  navigate,
  getStatus,
}) {
  return (
    <div className="bg-white rounded-2xl shadow border border-gray-200 overflow-hidden">
      <AccordionHeader
        test={test}
        isOpen={isOpen}
        toggleAccordion={toggleAccordion}
      />

      {isOpen && (
        <div className="px-6 pb-6 space-y-4">
          <div className="flex items-center justify-between">
            <h2 className="text-m font-semibold text-gray-800">
              Deltagarlista
            </h2>
            <select
              value={sortOption}
              onChange={(e) => setSortOption(e.target.value)}
              className="
                appearance-none
                bg-transparent
                text-sm font-medium text-gray-800
                pl-2 pr-6 py-1.5
                border-b border-gray-300
                focus:border-gray-500
                focus:outline-none
              "
            >
              <option value="name-asc">Namn (A–Ö)</option>
              <option value="name-desc">Namn (Ö–A)</option>
              <option value="date-asc">Datum (äldst först)</option>
              <option value="date-desc">Datum (senast först)</option>
              <option value="status">Status</option>
            </select>
          </div>

          <ParticipantsTable
            participants={test.participants}
            sortOption={sortOption}
            deadline={test.deadline}
            navigate={navigate}
            testId={test.id}
            getStatus={getStatus}
          />
        </div>
      )}
    </div>
  );
}
