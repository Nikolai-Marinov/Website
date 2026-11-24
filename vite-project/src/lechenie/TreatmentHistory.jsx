import React, { useEffect, useState } from 'react';
import '../styles.css';
import { API_BASE_URL } from '../api.js';

const API_BASE = `${API_BASE_URL}/api`;

export default function TreatmentHistory({ child, onBack, onOpenVersion }) {
  const [versions, setVersions] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  useEffect(() => {
    const controller = new AbortController();

    async function loadHistory() {
      try {
        setLoading(true);
        setError('');
        const token = sessionStorage.getItem('accessToken');
        if (!token) throw new Error('Сесията ви е изтекла. Моля, влезте отново.');

        const response = await fetch(`${API_BASE}/treatment-reports/${child.babyId}`, {
          headers: { Authorization: `Bearer ${token}` },
          signal: controller.signal,
        });
        const result = await response.json().catch(() => ({}));
        if (!response.ok) {
          throw new Error(result.message || 'Историята на леченията не може да бъде заредена.');
        }
        if (!controller.signal.aborted) setVersions(result);
      } catch (err) {
        if (err.name !== 'AbortError') {
          setError(err.message || 'Историята на леченията не може да бъде заредена.');
        }
      } finally {
        if (!controller.signal.aborted) setLoading(false);
      }
    }

    loadHistory();
    return () => controller.abort();
  }, [child.babyId]);

  return (
    <div className="container">
      <h1 className="header">История на леченията за {child.name}</h1>

      {loading && <p className="subHeader">Зареждане на историята...</p>}
      {error && <p role="alert">{error}</p>}
      {!loading && !error && versions.length === 0 && (
        <p className="subHeader">Все още няма запазени данни за леченията.</p>
      )}

      {!loading && !error && versions.map((version, index) => (
        <section className="inputCard" key={version.versionId}>
          <h2>Версия {versions.length - index}</h2>
          <p>Запазена на: {new Date(version.savedAt).toLocaleString('bg-BG')}</p>
          <p>Брой лечения: {version.treatmentCount}</p>
          <button
            className="main-button"
            type="button"
            onClick={() => onOpenVersion(version.versionId)}
          >
            Отвори версията
          </button>
        </section>
      ))}

      <button className="backBtn" type="button" onClick={onBack}>
        Назад към децата
      </button>
    </div>
  );
}
