
import React, { useEffect, useState } from 'react';
import '../styles.css';
import { API_BASE_URL } from '../api.js';

const API_URL = `${API_BASE_URL}/api/treatments/setup`;

export default function TreatmentSelectionPage({ onStart, onBack, child, medicalMode = false }) {
  const [treatments, setTreatments] = useState([]);
  const [selected, setSelected] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  useEffect(() => {
    const controller = new AbortController();

    async function loadTreatments() {
      try {
        setLoading(true);
        setError('');

        const token = sessionStorage.getItem('accessToken');

        if (!token) {
          throw new Error('Сесията ви е изтекла. Моля, влезте отново.');
        }

        const response = await fetch(API_URL, {
          headers: {
            Authorization: `Bearer ${token}`
          },
          signal: controller.signal
        });

        if (!response.ok) {
          throw new Error('Неуспешно зареждане на леченията.');
        }

        const data = await response.json();

        setTreatments(
          data
            .filter(item => item.treatmentId != null)
            .sort((a, b) => a.treatmentTypeId - b.treatmentTypeId)
        );
      } catch (err) {
        if (err.name !== 'AbortError') {
          console.error(err);
          setError(
            err.message ||
            'Неуспешно зареждане на леченията. Моля, опитайте отново.'
          );
        }
      } finally {
        if (!controller.signal.aborted) {
          setLoading(false);
        }
      }
    }

    loadTreatments();

    return () => controller.abort();
  }, []);

  const toggleTreatment = (item) => {
    const id = String(item.treatmentTypeId);

    setSelected(previous =>
      previous.includes(id)
        ? previous.filter(value => value !== id)
        : [...previous, id]
    );
  };

  if (loading) {
    return <div className="container">Зареждане на леченията...</div>;
  }

  if (error) {
    return (
      <div className="container">
        <p>{error}</p>
        <button
          className="main-button"
          onClick={() => window.location.reload()}
        >
          Опитай отново
        </button>
      </div>
    );
  }

  return (
    <div className="container">
      <h1 className="header">
        {medicalMode && child?.name
          ? `Препоръка за лечение за ${child.name}`
          : child?.name
          ? `Лечение за ${child.name}`
          : 'Какво лечение получава бебето?'}
      </h1>

      <p className="subHeader">
        {medicalMode ? 'Изберете леченията, които препоръчвате, и попълнете указанията за родителя:' : 'Изберете всичко, което прилагате:'}
      </p>

      <div className="grid">
        {treatments.map(item => {
          const id = String(item.treatmentTypeId);
          const isSelected = selected.includes(id);

          return (
            <button
              type="button"
              key={item.treatmentTypeId}
              className={`item ${isSelected ? 'selectedItem' : ''}`}
              onClick={() => toggleTreatment(item)}
            >
              <span className={`itemText ${isSelected ? 'selectedText' : ''}`}>
                {item.name}
              </span>
            </button>
          );
        })}
      </div>

      <button
        className="main-button"
        type="button"
        onClick={() => onStart(selected)}
        disabled={selected.length === 0}
      >
          {medicalMode ? 'Продължи към указанията' : `Продължи (${selected.length})`}
      </button>
      {onBack && (
        <button
          className="backBtn selectionBackBtn"
          type="button"
          onClick={onBack}
        >
          Назад към децата
        </button>
      )}
    </div>
  );
}
