
import React, { useState, useEffect } from 'react';
import './styles.css';
import { API_BASE_URL } from './api.js';

const API_BASE = `${API_BASE_URL}/api`;
const TYPES_URL = `${API_BASE}/symptom-types`;
const TODAY_URL = `${API_BASE}/daily-symptom-reports/today`;
const SAVE_URL = `${API_BASE}/daily-symptom-reports`;

const MAX_FILES = 10;
const MAX_FILE_SIZE = 20 * 1024 * 1024;

const ALLOWED_EXTENSIONS = [
  '.jpg', '.jpeg', '.png', '.webp',
  '.mp4', '.webm', '.mov'
];

export default function SymptomDetails({
  selectedIds,
  babyId,
  onFinish,
  onBack
}) {
  const [currentIndex, setCurrentIndex] = useState(0);
  const [formData, setFormData] = useState({});
  const [selectedFiles, setSelectedFiles] = useState({});
  const [symptomData, setSymptomData] = useState([]);
  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState('');
  const [loadedToday, setLoadedToday] = useState(false);

  const idArray = selectedIds || [];
  const currentSymptomId = idArray[currentIndex];

  useEffect(() => {
    const controller = new AbortController();

    const loadData = async () => {
      try {
        setLoading(true);
        setError('');

        const token = sessionStorage.getItem('accessToken');

        if (!token) {
          throw new Error('Сесията ви е изтекла. Моля, влезте отново.');
        }

        const [typesResponse, todayResponse] = await Promise.all([
          fetch(TYPES_URL, {
            signal: controller.signal
          }),
          fetch(`${TODAY_URL}/${babyId}`, {
            headers: {
              'Authorization': `Bearer ${token}`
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

        const types = await typesResponse.json();
        const today = await todayResponse.json();

        setSymptomData(types);

        if (Array.isArray(today.symptoms)) {
          const savedAnswers = {};

          today.symptoms.forEach(symptom => {
            (symptom.answers || []).forEach(answer => {
              savedAnswers[
                `${symptom.symptomTypeId}_${answer.questionId}`
              ] = answer.answerValue;
            });
          });

          // Discard legacy free-text values that no longer exist in the new choice lists.
          types.forEach(symptom => {
            (symptom.questions || []).forEach(question => {
              const key = `${symptom.symptomTypeId}_${question.questionId}`;
              const value = savedAnswers[key];
              if (value == null) return;
              const options = question.options || [];
              if (question.answerType === 'dropdown' || question.answerType === 'radio') {
                if (!options.includes(value)) delete savedAnswers[key];
              } else if (question.answerType === 'multi') {
                const selected = String(value).split(', ').filter(item => options.includes(item));
                if (selected.length) savedAnswers[key] = selected;
                else delete savedAnswers[key];
              }
            });
          });

          setFormData(savedAnswers);
          setLoadedToday(true);
        } else {
          setFormData({});
          setLoadedToday(false);
        }

        // Start with empty attachment selections.
        setSelectedFiles({});
      } catch (err) {
        if (err.name !== 'AbortError') {
          console.error('Error loading daily report:', err);
          setError(err.message || 'Неуспешно зареждане на данните.');
        }
      } finally {
        if (!controller.signal.aborted) {
          setLoading(false);
        }
      }
    };

    if (babyId) {
      loadData();
    } else {
      setError('Липсва информация за детето.');
      setLoading(false);
    }

    return () => controller.abort();
  }, [babyId]);

  const currentSymptom = symptomData.find(
    symptom => String(symptom.symptomTypeId) === String(currentSymptomId)
  );

  const currentFiles = selectedFiles[currentSymptomId] || [];

  const updateField = (questionId, value) => {
    setFormData(previousData => ({
      ...previousData,
      [`${currentSymptomId}_${questionId}`]: value
    }));
  };

  const toggleMulti = (questionId, option, options) => {
    const key = `${currentSymptomId}_${questionId}`;
    setFormData(previous => {
      const stored = previous[key];
      const selected = Array.isArray(stored)
        ? stored
        : typeof stored === 'string'
          ? stored.split(', ').filter(value => options.includes(value))
          : [];
      return {
        ...previous,
        [key]: selected.includes(option)
          ? selected.filter(value => value !== option)
          : [...selected, option]
      };
    });
  };

  const handleFileChange = event => {
    const newFiles = Array.from(event.target.files || []);

    if (!newFiles.length) return;

    const existingFiles = selectedFiles[currentSymptomId] || [];

    if (existingFiles.length + newFiles.length > MAX_FILES) {
      setError(`Можете да добавите максимум ${MAX_FILES} файла към един симптом.`);
      event.target.value = '';
      return;
    }

    for (const file of newFiles) {
      const extension = file.name.substring(
        file.name.lastIndexOf('.')
      ).toLowerCase();

      if (!ALLOWED_EXTENSIONS.includes(extension)) {
        setError(`Файлът ${file.name} не е от позволен тип.`);
        event.target.value = '';
        return;
      }

      if (file.size === 0 || file.size > MAX_FILE_SIZE) {
        setError('Всеки файл трябва да бъде до 20 MB.');
        event.target.value = '';
        return;
      }
    }

    setSelectedFiles(previousFiles => ({
      ...previousFiles,
      [currentSymptomId]: [
        ...(previousFiles[currentSymptomId] || []),
        ...newFiles
      ]
    }));

    setError('');
    event.target.value = '';
  };

  const removeFile = fileIndex => {
    setSelectedFiles(previousFiles => ({
      ...previousFiles,
      [currentSymptomId]: (
        previousFiles[currentSymptomId] || []
      ).filter((_, index) => index !== fileIndex)
    }));
  };

  const handleNext = async () => {
    if (currentIndex < idArray.length - 1) {
      setCurrentIndex(currentIndex + 1);
      setError('');
      window.scrollTo(0, 0);
      return;
    }

    if (!babyId) {
      setError('Липсва информация за детето. Моля, опитайте отново.');
      return;
    }

    const token = sessionStorage.getItem('accessToken');

    if (!token) {
      setError('Сесията ви е изтекла. Моля, влезте отново.');
      return;
    }

    // Create multipart form data for the report and its attachments.
    const requestData = new FormData();

    requestData.append('BabyId', String(babyId));

    idArray.forEach((id, symptomIndex) => {
      const symptom = symptomData.find(
        item => String(item.symptomTypeId) === String(id)
      );

      const symptomPrefix = `Symptoms[${symptomIndex}]`;

      requestData.append(
        `${symptomPrefix}.SymptomTypeId`,
        String(id)
      );

      const answers = (symptom?.questions || [])
        .map(question => {
          const value = formData[`${id}_${question.questionId}`] ?? '';
          return {
            questionId: question.questionId,
            answerValue: Array.isArray(value) ? value.join(', ') : value
          };
        })
        .filter(answer => answer.answerValue.trim() !== '');

      answers.forEach((answer, answerIndex) => {
        requestData.append(
          `${symptomPrefix}.Answers[${answerIndex}].QuestionId`,
          String(answer.questionId)
        );

        requestData.append(
          `${symptomPrefix}.Answers[${answerIndex}].AnswerValue`,
          answer.answerValue
        );
      });

      const files = selectedFiles[id] || [];

      files.forEach(file => {
        requestData.append(
          `${symptomPrefix}.Files`,
          file
        );
      });
    });

    try {
      setSaving(true);
      setError('');

      const response = await fetch(SAVE_URL, {
        method: 'POST',
        headers: {
          'Authorization': `Bearer ${token}`
        },
        body: requestData
      });

      const result = await response.json().catch(() => ({}));

      if (!response.ok) {
        const serverErrors = result.errors
          ? Object.values(result.errors).flat().join(' ')
          : '';

        throw new Error(
          result.message ||
          serverErrors ||
          result.title ||
          (typeof result === 'string' ? result : null) ||
          'Неуспешно записване на данните. Моля, опитайте отново.'
        );
      }

      alert(
        `Данните и прикачените файлове са записани успешно! Версия ${result.versionNumber}.`
      );

      onFinish();

    } catch (err) {
      console.error('Error saving daily symptom report:', err);
      setError(err.message || 'Възникна грешка при записването.');
    } finally {
      setSaving(false);
    }
  };

  if (loading) {
    return (
      <div className="container">
        Зареждане на симптомите...
      </div>
    );
  }

  if (error && !symptomData.length) {
    return (
      <div className="container">
        <p>{error}</p>
        <button
          className="nextBtn"
          onClick={() => window.location.reload()}
        >
          Опитай отново
        </button>
      </div>
    );
  }

  if (!idArray.length || !currentSymptom) {
    return (
      <div className="container">
        Няма избрани симптоми.
      </div>
    );
  }

  return (
    <div className="container">
      <div className="sticky-header">
        <span className="progressLabel">
          Симптом {currentIndex + 1} от {idArray.length}
        </span>

        <div className="progressBase">
          <div
            className="progressFill"
            style={{
              width: `${((currentIndex + 1) / idArray.length) * 100}%`
            }}
          />
        </div>
      </div>

      <div className="content">
        <h2 className="title">{currentSymptom.name}</h2>

        {loadedToday && currentIndex === 0 && (
          <p>
            Заредени са последните записани данни за днес.
          </p>
        )}

        {(currentSymptom.questions || [])
          .slice()
          .sort((a, b) => a.displayOrder - b.displayOrder)
          .map(field => (
            <div key={field.questionId} className="inputCard">
              <label className="fieldLabel">
                {field.questionText}
              </label>

              {field.answerType === 'dropdown' && (
                <div className="optionsRow">
                  {field.options.map(opt => (
                    <button
                      type="button"
                      key={opt}
                      className={`chip ${
                        formData[`${currentSymptomId}_${field.questionId}`] === opt
                          ? 'chipSelected'
                          : ''
                      }`}
                      onClick={() => updateField(field.questionId, opt)}
                    >
                      {opt}
                    </button>
                  ))}
                </div>
              )}

              {field.answerType === 'radio' && (
                <div className="radioRow">
                  {field.options.map(opt => (
                    <label
                      key={opt}
                      className="radioItem"
                    >
                      <input
                        type="radio"
                        name={`symptom-${currentSymptomId}-${field.questionId}`}
                        checked={formData[`${currentSymptomId}_${field.questionId}`] === opt}
                        onChange={() => updateField(field.questionId, opt)}
                      />
                      <span>{opt}</span>
                    </label>
                  ))}
                </div>
              )}

              {field.answerType === 'multi' && (
                <div className="optionsRow" role="group" aria-label={field.questionText}>
                  {(field.options || []).map(opt => {
                    const stored = formData[`${currentSymptomId}_${field.questionId}`];
                    const selected = Array.isArray(stored)
                      ? stored
                      : typeof stored === 'string'
                        ? stored.split(', ').filter(value => (field.options || []).includes(value))
                        : [];
                    return <button
                      type="button"
                      key={opt}
                      aria-pressed={selected.includes(opt)}
                      className={`chip ${selected.includes(opt) ? 'chipSelected' : ''}`}
                      onClick={() => toggleMulti(field.questionId, opt, field.options || [])}
                    >{opt}</button>;
                  })}
                </div>
              )}

              {field.answerType === 'text' && (
                <textarea
                  placeholder="Напишете тук..."
                  onInput={e => {
                    e.target.style.height = 'auto';
                    e.target.style.height =
                      e.target.scrollHeight + 'px';
                  }}
                  className="textInput"
                  style={
                    field.questionText.includes('Бележки')
                      ? { height: '80px' }
                      : {}
                  }
                  value={
                    formData[
                      `${currentSymptomId}_${field.questionId}`
                    ] || ''
                  }
                  onChange={e =>
                    updateField(field.questionId, e.target.value)
                  }
                />
              )}
            </div>
          ))}

        {/* Attachments for the current symptom */}
        <div className="inputCard">
          <label
            className="fieldLabel"
            htmlFor={`symptom-files-${currentSymptomId}`}
          >
            Снимки и видеа
          </label>

          <p>
            Можете да добавите до 10 снимки или видеа,
            максимум 20 MB за файл.
          </p>

          <input
            id={`symptom-files-${currentSymptomId}`}
            className="textInput"
            type="file"
            accept=".jpg,.jpeg,.png,.webp,.mp4,.webm,.mov"
            multiple
            onChange={handleFileChange}
          />

          {currentFiles.length > 0 && (
            <div style={{ marginTop: '12px' }}>
              <strong>Избрани файлове:</strong>

              {currentFiles.map((file, index) => (
                <div
                  key={`${file.name}-${index}`}
                  style={{
                    display: 'flex',
                    alignItems: 'center',
                    justifyContent: 'space-between',
                    gap: '10px',
                    marginTop: '8px',
                    overflowWrap: 'anywhere'
                  }}
                >
                  <span>
                    {file.type.startsWith('video/')
                      ? '🎥'
                      : '🖼️'}{' '}
                    {file.name}
                  </span>

                  <button
                    type="button"
                    className="backBtn"
                    onClick={() => removeFile(index)}
                  >
                    Премахни
                  </button>
                </div>
              ))}
            </div>
          )}
        </div>

        {error && (
          <p role="alert" style={{ color: '#c0392b' }}>
            {error}
          </p>
        )}

        <div className="navigationRow">
          {onBack && (
            <button
              className="backBtn"
              type="button"
              disabled={saving}
              onClick={onBack}
            >
              Към избора на симптоми
            </button>
          )}

          {currentIndex > 0 && (
            <button
              className="backBtn"
              disabled={saving}
              onClick={() => {
                setCurrentIndex(currentIndex - 1);
                setError('');
                window.scrollTo(0, 0);
              }}
            >
              Назад
            </button>
          )}

          <button
            className="nextBtn"
            onClick={handleNext}
            disabled={saving}
          >
            {saving
              ? 'Записване...'
              : currentIndex === idArray.length - 1
                ? 'Финализирай'
                : 'Напред'}
          </button>
        </div>
      </div>
    </div>
  );
}
