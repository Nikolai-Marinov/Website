
import React, { useEffect, useState } from 'react';
import './styles.css';
import { API_BASE_URL } from './api.js';

const API_URL = `${API_BASE_URL}/api/symptom-types`;
const TODAY_URL = `${API_BASE_URL}/api/daily-symptom-reports/today`;

export default function SelectionPage({ onStart, onBack, babyId, child }) {
  const [symptoms, setSymptoms] = useState([]);
  const [selected, setSelected] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  useEffect(() => {
    const controller = new AbortController();

    async function loadSymptoms() {
      try {
        setLoading(true);
        setError('');

        const token = sessionStorage.getItem('accessToken');

        if (!token) {
          throw new Error('Сесията ви е изтекла. Моля, влезте отново.');
        }

        if (!babyId) {
          throw new Error('Липсва информация за детето.');
        }

        const [typesResponse, todayResponse] = await Promise.all([
          fetch(API_URL, {
            signal: controller.signal
          }),
          fetch(`${TODAY_URL}/${babyId}`, {
            headers: {
              Authorization: `Bearer ${token}`
            },
            signal: controller.signal
          })
        ]);

        if (!typesResponse.ok) {
          throw new Error('Неуспешно зареждане на симптомите.');
        }

        if (!todayResponse.ok) {
          throw new Error('Неуспешно зареждане на днешния отчет.');
        }

        const data = await typesResponse.json();
        const today = await todayResponse.json();

        const activeSymptoms = data
          .filter(item => item.isActive !== false)
          .sort((a, b) => {
            if (a.isMandatory !== b.isMandatory) {
              return a.isMandatory ? -1 : 1;
            }

            return a.displayOrder - b.displayOrder;
          });

        setSymptoms(activeSymptoms);

        // Always include mandatory symptoms.
        const mandatoryIds = activeSymptoms
          .filter(item => item.isMandatory)
          .map(item => String(item.symptomTypeId));

        // Restore symptoms saved in today's latest report.
        const savedIds = Array.isArray(today.symptoms)
          ? today.symptoms.map(item => String(item.symptomTypeId))
          : [];

        // Include only active symptoms, without duplicates.
        const activeIds = new Set(
          activeSymptoms.map(item => String(item.symptomTypeId))
        );

        const restoredSelection = [
          ...new Set([...mandatoryIds, ...savedIds])
        ].filter(id => activeIds.has(id));

        setSelected(restoredSelection);

      } catch (err) {
        if (err.name !== 'AbortError') {
          console.error(err);
          setError(
            err.message ||
            'Неуспешно зареждане на симптомите. Моля, опитайте отново.'
          );
        }
      } finally {
        if (!controller.signal.aborted) {
          setLoading(false);
        }
      }
    }

    loadSymptoms();

    return () => controller.abort();
  }, [babyId]);

  const toggleSymptom = (item) => {
    if (item.isMandatory) return;

    const id = String(item.symptomTypeId);

    setSelected(previous =>
      previous.includes(id)
        ? previous.filter(value => value !== id)
        : [...previous, id]
    );
  };

  if (loading) {
    return <div className="container">Зареждане на симптомите...</div>;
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
        {child?.name ? `Симптоми за ${child.name}` : 'Изберете симптоми'}
      </h1>

      <p className="subHeader">
        {symptoms
          .filter(item => item.isMandatory)
          .map(item => item.name)
          .join(' и ')}
        {' са задължителни. Добавете и други симптоми:'}
      </p>

      <div className="grid">
        {symptoms.map(item => {
          const id = String(item.symptomTypeId);
          const isSelected = selected.includes(id);

          return (
            <button
              type="button"
              key={item.symptomTypeId}
              className="item"
              style={{
                backgroundColor: item.isMandatory
                  ? '#2980b9'
                  : isSelected
                    ? '#3498db'
                    : 'white',
                color: isSelected ? 'white' : '#2C3E50'
              }}
              onClick={() => toggleSymptom(item)}
            >
              <span>{item.name}</span>
            </button>
          );
        })}
      </div>

      <button
        className="main-button"
        type="button"
        disabled={selected.length === 0}
        onClick={() => onStart(selected)}
      >
        Започни отчет ({selected.length})
      </button>
      {onBack && (
        <button className="backBtn selectionBackBtn" type="button" onClick={onBack}>
          Назад към децата
        </button>
      )}
    </div>
  );
}
