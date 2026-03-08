import React from "react";

export default function Instructions({ instructions }) {
  return (
    <section className="bg-white rounded-2xl shadow p-5 border-gray-200 border md:col-span-2">
      <h2 className="text-xl font-semibold text-gray-800">Instruktioner</h2>
      <p className="text-gray-600 mt-2 text-sm whitespace-pre-line">
        {instructions}
      </p>
    </section>
  );
}
