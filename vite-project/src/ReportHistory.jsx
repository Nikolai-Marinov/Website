
import React, { useEffect, useState } from "react";
import "./ReportVersionPage.css";
import { API_BASE_URL } from './api.js';
const API_URL = `${API_BASE_URL}/api/daily-symptom-reports`;


function escapeHtml(value) {
  return String(value ?? "")
    .replace(/&/g, "&amp;")
    .replace(/</g, "&lt;")
    .replace(/>/g, "&gt;")
    .replace(/"/g, "&quot;")
    .replace(/'/g, "&#039;");
}

function _displayVersionInNewTab(version, newTab) {

  const symptomsHtml = (version.symptoms || []).map((symptom) => `
    <section class="symptom">
      <h2>${escapeHtml(symptom.symptomName)}</h2>

      ${symptom.description ? `
        <p class="description">${escapeHtml(symptom.description)}</p>
      ` : ""}

      ${(symptom.answers || []).map((answer) => `
        <div class="answer">
          <div class="question">${escapeHtml(answer.questionText)}</div>
          <div class="value">${escapeHtml(answer.answerValue)}</div>
        </div>
      `).join("")}
    </section>
  `).join("");

  newTab.document.write(`
    <!DOCTYPE html>
    <html lang="bg">
      <head>
        <meta charset="UTF-8">
        <meta name="viewport" content="width=device-width, initial-scale=1.0">
        <title>Запазен отчет за симптомите</title>

        <style>
          * {
            box-sizing: border-box;
          }

          body {
            margin: 0;
            padding: 35px 20px;
            font-family: Arial, sans-serif;
            background: #f8edf4;
            color: #3b2635;
          }

          .container {
            max-width: 850px;
            margin: auto;
          }

          .header {
            background: #4b173b;
            color: white;
            padding: 30px;
            border-radius: 16px;
            margin-bottom: 25px;
          }

          h1 {
            margin-top: 0;
          }

          .metadata {
            line-height: 1.9;
            color: #f8dce9;
          }

          .symptom {
            background: white;
            padding: 25px;
            margin-bottom: 20px;
            border-radius: 14px;
            box-shadow: 0 3px 12px #00000010;
          }

          .symptom h2 {
            color: #9b3972;
            margin-top: 0;
            padding-bottom: 12px;
            border-bottom: 2px solid #f5d6e7;
          }

          .description {
            color: #76566a;
            font-style: italic;
          }

          .answer {
            padding: 14px;
            margin-top: 12px;
            background: #fff4f9;
            border-radius: 9px;
          }

          .question {
            font-weight: bold;
            margin-bottom: 7px;
          }

          .value {
            color: #8e376b;
          }

          .empty {
            background: white;
            padding: 25px;
            border-radius: 14px;
          }

          @media print {
            body {
              background: white;
            }

            .symptom {
              box-shadow: none;
              border: 1px solid #ddd;
              break-inside: avoid;
            }
          }
        </style>
      </head>

      <body>
        <main class="container">
          <header class="header">
            <h1>Запазен отчет за симптомите</h1>

            <div class="metadata">
              <div><strong>Дата на отчета:</strong> ${escapeHtml(version.reportDate)}</div>
              <div><strong>Версия:</strong> ${escapeHtml(version.versionNumber)}</div>
              <div><strong>Запазен на:</strong> ${escapeHtml(new Date(version.savedAt).toLocaleString('bg-BG'))}</div>
            </div>
          </header>

          ${symptomsHtml || '<div class="empty">В този отчет няма записани симптоми.</div>'}
        </main>
      </body>
    </html>
  `);

  newTab.document.close();
}

export default function ReportHistory({ babyId, child, token, onBack }) {
  const [reports, setReports] = useState([]);
  const [selectedVersion, setSelectedVersion] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");

  const accessToken = token || sessionStorage.getItem("accessToken");

  useEffect(() => {
    const controller = new AbortController();

    async function loadHistory() {
      try {
        setLoading(true);
        setError("");

        if (!accessToken) {
          throw new Error("Сесията ви е изтекла. Моля, влезте отново.");
        }

        const response = await fetch(`${API_URL}/history/${babyId}`, {
          headers: {
            Authorization: `Bearer ${accessToken}`
          },
          signal: controller.signal
        });

        if (!response.ok) {
          throw new Error("Историята на отчетите не може да бъде заредена.");
        }

        const data = await response.json();
        console.log("VERSION DETAILS RECEIVED:", data);

        if (!controller.signal.aborted) {
          setReports(data);
        }
      } catch (err) {
        if (err.name !== "AbortError") {
          setError(err.message || "Историята на отчетите не може да бъде заредена.");
        }
      } finally {
        if (!controller.signal.aborted) {
          setLoading(false);
        }
      }
    }

    loadHistory();

    return () => controller.abort();
  }, [babyId, accessToken]);

  

const openVersion = (versionId) => {
  const newTab = window.open(
    `/report-view?versionId=${versionId}`,
    "_blank"
  );

  if (!newTab) {
    alert("Разрешете изскачащите прозорци за този сайт.");
  }
};



  const formatDate = (date) => {
    return new Date(`${date}T12:00:00`).toLocaleDateString("bg-BG");
  };

  const formatDateTime = (date) => {
    return new Date(date).toLocaleString("bg-BG");
  };

  return (
    <div className="page">
      <h2 className="Title">История на отчетите</h2>

      <h3>{child?.name}</h3>

      <button className="Button" type="button" onClick={onBack}>
        Назад към децата
      </button>

      {loading && <p>Зареждане на историята на отчетите...</p>}

      {error && <p role="alert">{error}</p>}

      {!loading && !error && reports.length === 0 && (
        <p>Все още няма запазени отчети.</p>
      )}

      {!loading && reports.map((report) => (
        <div className="Label" key={report.reportId}>
          <h3>{formatDate(report.reportDate)}</h3>

          {report.versions.map((version) => (
            <div key={version.versionId}>
              <p>Версия {version.versionNumber}</p>
              <p>Запазен на: {formatDateTime(version.savedAt)}</p>

              <button
                className="Button"
                type="button"
                onClick={() => openVersion(version.versionId)}
              >
                Отвори версията
              </button>
            </div>
          ))}
        </div>
      ))}

      {selectedVersion && (
        <div className="Label">
          <h2>Подробности за отчета</h2>

          <p>
            Дата: {formatDate(selectedVersion.reportDate)}
          </p>

          <p>
            Версия: {selectedVersion.versionNumber}
          </p>

          <p>
            Запазен на: {formatDateTime(selectedVersion.savedAt)}
          </p>

          <p>
            {selectedVersion.isLatestVersion
              ? "Това е последната версия."
              : "Това е по-стара версия, достъпна само за преглед."}
          </p>

          {selectedVersion.symptoms?.map((symptom, index) => (
            <div key={`${symptom.symptomTypeId}-${index}`}>
              <h3>{symptom.symptomName}</h3>

              {symptom.description && (
                <p>{symptom.description}</p>
              )}

              {symptom.answers?.map((answer) => (
                <div key={answer.questionId}>
                  <p>
                    <strong>{answer.questionText}</strong>
                  </p>
                  <p>{answer.answerValue}</p>
                </div>
              ))}
            </div>
          ))}

          <p>Запазените отговори не могат да се редактират тук.</p>

          <button
            className="Button"
            type="button"
            onClick={() => setSelectedVersion(null)}
          >
            Затвори версията
          </button>
        </div>
      )}
    </div>
  );
}
