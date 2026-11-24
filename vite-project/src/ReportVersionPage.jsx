
import React, { useEffect, useState } from "react";
import { API_BASE_URL } from './api.js';

const API_URL = `${API_BASE_URL}/api/daily-symptom-reports`;

export default function ReportVersionPage() {
  const [version, setVersion] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");
  const [fileUrls, setFileUrls] = useState({});
  const [filesLoading, setFilesLoading] = useState(false);

  useEffect(() => {
    let cancelled = false;
    const createdObjectUrls = [];

    async function loadVersion() {
      try {
        const versionId = new URLSearchParams(window.location.search)
          .get("versionId");

        const token = sessionStorage.getItem("accessToken");

        if (!versionId) {
          throw new Error("Липсва идентификатор на версията на отчета.");
        }

        if (!token) {
          throw new Error("Сесията ви е изтекла. Моля, влезте отново.");
        }

        const response = await fetch(
          `${API_URL}/versions/${versionId}`,
          {
            headers: {
              Authorization: `Bearer ${token}`
            }
          }
        );

        if (!response.ok) {
          throw new Error("Отчетът не може да бъде зареден.");
        }

        const data = await response.json();
        const loadedVersion = data.result ?? data;

        if (cancelled) return;

        setVersion(loadedVersion);

        const files = (loadedVersion.symptoms ?? [])
          .flatMap((symptom) => symptom.files ?? []);

        if (files.length > 0) {
          setFilesLoading(true);

          const entries = await Promise.all(
            files.map(async (file) => {
              try {
                const fileResponse = await fetch(
                  `${API_URL}/file/${file.fileId}`,
                  {
                    headers: {
                      Authorization: `Bearer ${token}`
                    }
                  }
                );

                if (!fileResponse.ok) {
                  return [file.fileId, null];
                }

                const blob = await fileResponse.blob();
                const objectUrl = URL.createObjectURL(blob);

                if (cancelled) {
                  URL.revokeObjectURL(objectUrl);
                  return [file.fileId, null];
                }

                createdObjectUrls.push(objectUrl);

                return [file.fileId, objectUrl];
              } catch {
                return [file.fileId, null];
              }
            })
          );

          if (!cancelled) {
            setFileUrls(
              Object.fromEntries(
                entries.filter(([, url]) => url !== null)
              )
            );
          }
        }
      } catch (err) {
        if (!cancelled) {
          setError(err.message || "Отчетът не може да бъде зареден.");
        }
      } finally {
        if (!cancelled) {
          setLoading(false);
          setFilesLoading(false);
        }
      }
    }

    loadVersion();

    return () => {
      cancelled = true;

      createdObjectUrls.forEach((url) => {
        URL.revokeObjectURL(url);
      });
    };
  }, []);

  const formatDate = (date) =>
    new Date(`${date}T12:00:00`).toLocaleDateString("bg-BG");

  const formatDateTime = (date) =>
    new Date(date).toLocaleString("bg-BG");

  if (loading) {
    return <div className="report-page">Зареждане на отчета...</div>;
  }

  if (error) {
    return <div className="report-page">{error}</div>;
  }

  if (!version) return null;

  return (
    <div className="report-page">
      <header className="report-header">
        <h1>Запазен отчет за симптомите</h1>
        <p><strong>Дата на отчета:</strong> {formatDate(version.reportDate)}</p>
        <p><strong>Версия:</strong> {version.versionNumber}</p>
        <p><strong>Запазен на:</strong> {formatDateTime(version.savedAt)}</p>
      </header>

      {version.symptoms?.map((symptom, index) => (
        <section
          className="report-symptom"
          key={`${symptom.symptomTypeId}-${index}`}
        >
          <h2>{symptom.symptomName}</h2>

          {symptom.description && (
            <p className="report-description">{symptom.description}</p>
          )}

          {symptom.answers?.map((answer) => (
            <div className="report-answer" key={answer.questionId}>
              <p className="report-question">{answer.questionText}</p>
              <p className="report-value">{answer.answerValue}</p>
            </div>
          ))}

          {symptom.files?.length > 0 && (
            <div className="report-files">
              <h3>Прикачени снимки и видеа</h3>

              <div
                style={{
                  display: "flex",
                  flexWrap: "wrap",
                  gap: "15px"
                }}
              >
                {symptom.files.map((file) => (
                  <div
                    key={file.fileId}
                    style={{
                      maxWidth: "320px",
                      marginBottom: "10px"
                    }}
                  >
                    {fileUrls[file.fileId] ? (
                      file.contentType?.startsWith("image/") ? (
                        <a
                          href={fileUrls[file.fileId]}
                          target="_blank"
                          rel="noopener noreferrer"
                          aria-label={`Отвори ${file.fileName} в нов раздел`}
                        >
                          <img
                            src={fileUrls[file.fileId]}
                            alt={file.fileName}
                            style={{
                              display: "block",
                              maxWidth: "100%",
                              maxHeight: "300px",
                              objectFit: "contain",
                              borderRadius: "8px"
                            }}
                          />
                        </a>
                      ) : file.contentType?.startsWith("video/") ? (
                        <>
                          <video
                            src={fileUrls[file.fileId]}
                            controls
                            style={{
                              display: "block",
                              width: "100%",
                              maxHeight: "300px",
                              borderRadius: "8px"
                            }}
                          />
                          <a href={fileUrls[file.fileId]} target="_blank" rel="noopener noreferrer">
                            Отвори видеото в нов раздел
                          </a>
                        </>
                      ) : (
                        <a
                          href={fileUrls[file.fileId]}
                          download={file.fileName}
                        >
                          Отвори файла
                        </a>
                      )
                    ) : (
                      <p>Файлът не може да бъде зареден.</p>
                    )}

                    <p style={{ fontSize: "13px", marginTop: "5px" }}>
                      {file.fileName}
                    </p>
                  </div>
                ))}
              </div>
            </div>
          )}
        </section>
      ))}

      {filesLoading && (
        <p>Зареждане на прикачените файлове...</p>
      )}

      <p className="read-only-note">
        Това е запазен отчет, достъпен само за преглед.
      </p>
    </div>
  );
}
