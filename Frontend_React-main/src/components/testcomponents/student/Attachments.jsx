import React from "react";
import FileDownloadIcon from "@mui/icons-material/FileDownload";

export default function Attachments({ attachments }) {
  return (
    <section className="bg-white rounded-2xl shadow p-5 border-gray-200 border">
      <h2 className="text-xl font-semibold text-gray-800">Bilagor</h2>
      <div className="mt-3 space-y-2">
        {attachments.map((file) => (
          <a
            key={file.id}
            href={file.url}
            className="flex items-center gap-2 text-gray-600 hover:underline text-sm"
          >
            <FileDownloadIcon fontSize="small" />
            {file.name}
          </a>
        ))}
      </div>
    </section>
  );
}
