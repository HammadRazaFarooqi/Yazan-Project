import React, { useRef } from "react";
import CloudUploadIcon from "@mui/icons-material/CloudUpload";
import InsertDriveFileIcon from "@mui/icons-material/InsertDriveFile";
import DeleteOutlineIcon from "@mui/icons-material/DeleteOutline";
import FileDownloadIcon from "@mui/icons-material/FileDownload";

export default function FileUpload({
  files,
  setFiles,
  uploadLocked,
  allowedTypes,
  maxSizeMB,
  handleSubmit,
  submittedFiles,
}) {
  const fileInputRef = useRef(null);

  const validateFile = (file) => {
    const extension = "." + file.name.split(".").pop().toLowerCase();
    if (!allowedTypes.includes(extension)) {
      alert(`Filtypen ${extension} är inte tillåten`);
      return false;
    }
    if (file.size > maxSizeMB * 1024 * 1024) {
      alert(`Filen är större än ${maxSizeMB} MB`);
      return false;
    }
    return true;
  };

  const handleFiles = (fileList) => {
    const newFiles = [];
    for (let file of fileList) if (validateFile(file)) newFiles.push(file);
    setFiles((prev) => [...prev, ...newFiles]);
  };

  const removeFile = (index) =>
    setFiles((prev) => prev.filter((_, i) => i !== index));

  const openFileDialog = () => {
    if (!uploadLocked) fileInputRef.current.click();
  };
  const handleDragOver = (e) => {
    e.preventDefault();
    if (!uploadLocked) setDragActive(true);
  };
  const handleDragLeave = () => setDragActive(false);
  const handleDrop = (e) => {
    e.preventDefault();
    setDragActive(false);
    if (!uploadLocked) handleFiles(e.dataTransfer.files);
  };
  const [dragActive, setDragActive] = React.useState(false);

  return (
    <section className="bg-white rounded-2xl shadow p-5 border-gray-200 border">
      <h2 className="text-xl font-semibold text-gray-800">
        Lämna in din lösning
      </h2>
      <p className="text-gray-600 text-sm mt-2">
        Tillåtna filtyper: {allowedTypes.join(", ")}. Max filstorlek:{" "}
        {maxSizeMB} MB.
      </p>

      {/* Dropzone */}
      <div
        className={`border-2 border-dashed rounded-2xl p-8 mt-4 text-center transition ${
          uploadLocked
            ? "border-gray-200 bg-gray-50 cursor-not-allowed"
            : dragActive
              ? "border-blue-500 bg-blue-50 cursor-pointer"
              : "border-gray-300 cursor-pointer"
        }`}
        onClick={openFileDialog}
        onDragOver={handleDragOver}
        onDragLeave={handleDragLeave}
        onDrop={handleDrop}
      >
        <CloudUploadIcon className="text-gray-500" sx={{ fontSize: 40 }} />
        <p className="mt-2 text-gray-600">
          Dra filer hit eller klicka för att välja
        </p>
        <input
          ref={fileInputRef}
          type="file"
          multiple
          disabled={uploadLocked}
          accept={allowedTypes.join(",")}
          className="hidden"
          onChange={(e) => handleFiles(e.target.files)}
        />
      </div>

      {!uploadLocked && files.length > 0 && (
        <div className="mt-4 space-y-2">
          {files.map((file, index) => (
            <div
              key={index}
              className="flex items-center justify-between border border-gray-200 rounded-lg p-3"
            >
              <div className="flex items-center gap-2 text-sm text-gray-700">
                <InsertDriveFileIcon fontSize="small" />
                {file.name}
              </div>
              <button
                onClick={() => removeFile(index)}
                className="text-gray-500 hover:text-gray-700"
              >
                <DeleteOutlineIcon fontSize="small" />
              </button>
            </div>
          ))}
        </div>
      )}

      {uploadLocked && submittedFiles?.length > 0 && (
        <div className="mt-4 space-y-2">
          {submittedFiles.map((file) => (
            <a
              key={file.id}
              href={file.url}
              className="flex items-center justify-between border border-gray-200 rounded-lg p-3 hover:bg-gray-50"
            >
              <div className="flex items-center gap-2 text-sm text-gray-700">
                <InsertDriveFileIcon fontSize="small" />
                {file.name}
              </div>
              <FileDownloadIcon fontSize="small" className="text-gray-500" />
            </a>
          ))}
        </div>
      )}

      <button
        onClick={handleSubmit}
        disabled={files.length === 0 || uploadLocked}
        className="mt-6 bg-gray-600 hover:bg-gray-800 disabled:bg-gray-400 text-white font-semibold py-2 px-6 rounded-lg transition"
      >
        Lämna in
      </button>
    </section>
  );
}
