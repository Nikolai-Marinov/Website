import React, { useEffect, useState } from 'react';
import '../ReportVersionPage.css';
import { API_BASE_URL } from '../api.js';

const API_BASE = `${API_BASE_URL}/api`;

export default function TreatmentVersionPage({ child, versionId }) {
  const [version, setVersion] = useState(null);
  const [mediaUrls, setMediaUrls] = useState({});
  const [loading, setLoading] = useState(true);
  const [filesLoading, setFilesLoading] = useState(false);
  const [error, setError] = useState('');

  useEffect(() => {
    const controller = new AbortController();
    const objectUrls = [];

    async function loadVersion() {
      try {
        const token = sessionStorage.getItem('accessToken');
        if (!token) throw new Error('Сесията ви е изтекла. Моля, влезте отново.');

        const headers = { Authorization: `Bearer ${token}` };
        const response = await fetch(`${API_BASE}/treatment-reports/versions/${versionId}`, {
          headers,
          signal: controller.signal,
        });
        const result = await response.json().catch(() => ({}));
        if (!response.ok) {
          throw new Error(result.message || 'Версията на лечението не може да бъде заредена.');
        }
        if (controller.signal.aborted) return;
        setVersion(result);

        const files = (result.treatments || []).flatMap((treatment) => treatment.files || []);
        if (files.length > 0) setFilesLoading(true);

        const entries = await Promise.all(files.map(async (file) => {
          try {
            const fileResponse = await fetch(`${API_BASE}/treatment-reports/files/${file.fileId}`, {
              headers,
              signal: controller.signal,
            });
            if (!fileResponse.ok) return [file.fileId, null];

            const objectUrl = URL.createObjectURL(await fileResponse.blob());
            if (controller.signal.aborted) {
              URL.revokeObjectURL(objectUrl);
              return [file.fileId, null];
            }

            objectUrls.push(objectUrl);
            return [file.fileId, objectUrl];
          } catch (err) {
            if (err.name !== 'AbortError') return [file.fileId, null];
            return [file.fileId, null];
          }
        }));

        if (!controller.signal.aborted) {
          setMediaUrls(Object.fromEntries(entries.filter(([, url]) => url)));
        }
      } catch (err) {
        if (err.name !== 'AbortError') {
          setError(err.message || 'Версията на лечението не може да бъде заредена.');
        }
      } finally {
        if (!controller.signal.aborted) {
          setLoading(false);
          setFilesLoading(false);
        }
      }
    }

    loadVersion();
    return () => {
      controller.abort();
      objectUrls.forEach((url) => URL.revokeObjectURL(url));
    };
  }, [versionId]);

  if (loading) return <div className="report-page">Зареждане на отчета...</div>;
  if (error) return <div className="report-page">{error}</div>;
  if (!version) return null;

  const childName = child?.name || version.babyName || 'детето';
  const formatDateTime = (date) => new Date(date).toLocaleString('bg-BG');

  return (
    <div className="report-page">
      <header className="report-header">
        <h1>Запазен отчет за лечението</h1>
        <p><strong>Дете:</strong> {childName}</p>
        <p><strong>Версия:</strong> {version.versionNumber}</p>
        <p><strong>Запазен на:</strong> {formatDateTime(version.savedAt)}</p>
      </header>

      {version.treatments?.map((treatment) => (
        <section className="report-symptom" key={treatment.treatmentId}>
          <h2>{treatment.treatmentTypeName || treatment.treatmentName}</h2>

          {treatment.answers?.map((answer) => (
            <div className="report-answer" key={answer.questionId}>
              <p className="report-question">{answer.questionText}</p>
              <p className="report-value">{answer.answerValue}</p>
            </div>
          ))}

          {treatment.files?.length > 0 && (
            <div className="report-files">
              <h3>Прикачени снимки и видеа</h3>
              <div style={{ display: 'flex', flexWrap: 'wrap', gap: '15px' }}>
                {treatment.files.map((file) => (
                  <div key={file.fileId} style={{ maxWidth: '320px', marginBottom: '10px' }}>
                    {mediaUrls[file.fileId] ? (
                      file.contentType?.startsWith('image/') ? (
                        <a href={mediaUrls[file.fileId]} target="_blank" rel="noopener noreferrer">
                          <img
                            src={mediaUrls[file.fileId]}
                            alt={file.fileName}
                            style={{ display: 'block', maxWidth: '100%', maxHeight: '300px', objectFit: 'contain', borderRadius: '8px' }}
                          />
                        </a>
                      ) : file.contentType?.startsWith('video/') ? (
                        <>
                          <video
                            src={mediaUrls[file.fileId]}
                            controls
                            style={{ display: 'block', width: '100%', maxHeight: '300px', borderRadius: '8px' }}
                          />
                          <a href={mediaUrls[file.fileId]} target="_blank" rel="noopener noreferrer">
                            Отвори видеото в нов раздел
                          </a>
                        </>
                      ) : (
                        <a href={mediaUrls[file.fileId]} target="_blank" rel="noopener noreferrer">
                          Отвори файла
                        </a>
                      )
                    ) : (
                      <p>Файлът „{file.fileName}“ не може да бъде зареден.</p>
                    )}
                    <p style={{ fontSize: '13px', marginTop: '5px' }}>{file.fileName}</p>
                  </div>
                ))}
              </div>
            </div>
          )}
        </section>
      ))}

      {filesLoading && <p>Зареждане на прикачените файлове...</p>}
      <p className="read-only-note">Това е запазен отчет, достъпен само за преглед.</p>
    </div>
  );
}
