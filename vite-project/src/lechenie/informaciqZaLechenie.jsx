
import React, { useEffect, useState } from 'react';
import '../styles.css';
import { API_BASE_URL } from '../api.js';

const API_BASE = `${API_BASE_URL}/api`;
const MAX_FILE_SIZE = 20 * 1024 * 1024;
const MAX_FILES = 10;

const ALLOWED_EXTENSIONS = [
  'jpg', 'jpeg', 'png', 'webp', 'gif', 'mp4', 'webm', 'mov'
];

const isMediaQuestion = (question) =>
  question.answerType === 'file' ||
  /сним|фот|виде|клип|photo|video|image/i.test(question.questionText || '');

export default function TreatmentDetails({ selectedIds, onFinish, onBack, child, medicalMode = false }) {
  const [currentIndex, setCurrentIndex] = useState(0);
  const [treatments, setTreatments] = useState([]);
  const [formData, setFormData] = useState({});
  const [selectedFiles, setSelectedFiles] = useState({});
  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState('');

  const idArray = (selectedIds || []).map(String);
  const currentTypeId = idArray[currentIndex];

  const current = treatments.find(
    (item) => String(item.treatmentTypeId) === currentTypeId
  );

  useEffect(() => {
    const controller = new AbortController();

    async function loadTreatments() {
      try {
        const token = sessionStorage.getItem('accessToken');

        if (!token) {
          throw new Error('Сесията ви е изтекла. Моля, влезте отново.');
        }

        const response = await fetch(`${API_BASE}/treatments/setup`, {
          headers: { Authorization: `Bearer ${token}` },
          signal: controller.signal,
        });

        const result = await response.json().catch(() => ({}));

        if (!response.ok) {
          throw new Error(
            result.message || 'Неуспешно зареждане на въпросите за лечението.'
          );
        }

        setTreatments(result);
      } catch (err) {
        if (err.name !== 'AbortError') {
          setError(
            err.message || 'Неуспешно зареждане на въпросите за лечението.'
          );
        }
      } finally {
        if (!controller.signal.aborted) setLoading(false);
      }
    }

    loadTreatments();
    return () => controller.abort();
  }, []);

  const updateField = (questionId, value) => {
    setFormData((previous) => ({
      ...previous,
      [`${currentTypeId}_${questionId}`]: value,
    }));
  };

  const toggleMulti = (questionId, option) => {
    const key = `${currentTypeId}_${questionId}`;

    setFormData((previous) => {
      const values = previous[key] || [];

      return {
        ...previous,
        [key]: values.includes(option)
          ? values.filter((value) => value !== option)
          : [...values, option],
      };
    });
  };

  const handleFilesChange = (event) => {
    const newFiles = Array.from(event.target.files || []);
    const existingFiles = selectedFiles[currentTypeId] || [];

    const totalSelected = Object.values(selectedFiles)
      .reduce((total, files) => total + files.length, 0);

    const availableSlots = MAX_FILES - totalSelected;

    const validFiles = [];
    let validationMessage = '';

    for (const file of newFiles) {
      const extension = file.name.split('.').pop().toLowerCase();

      if (!ALLOWED_EXTENSIONS.includes(extension)) {
        validationMessage = `Файлът ${file.name} е с неподдържан формат.`;
        continue;
      }

      if (file.size <= 0 || file.size > MAX_FILE_SIZE) {
        validationMessage = `Файлът ${file.name} трябва да е до 20 MB.`;
        continue;
      }

      if (totalSelected - existingFiles.length + validFiles.length >= MAX_FILES) {
        validationMessage = 'Можете да прикачите общо до 10 файла към един отчет.';
        break;
      }

      validFiles.push(file);
    }

    if (availableSlots <= 0 && newFiles.length > 0) {
      validationMessage = 'Достигнахте максимума от 10 файла за този отчет.';
    }

    setSelectedFiles((previous) => ({
      ...previous,
      [currentTypeId]: [...(previous[currentTypeId] || []), ...validFiles],
    }));

    setError(validationMessage);
    event.target.value = '';
  };

  const removeFile = (fileIndex) => {
    setSelectedFiles((previous) => ({
      ...previous,
      [currentTypeId]: (previous[currentTypeId] || [])
        .filter((_, index) => index !== fileIndex),
    }));
  };

  const handleNext = async () => {
    if (currentIndex < idArray.length - 1) {
      setCurrentIndex((index) => index + 1);
      setError('');
      window.scrollTo(0, 0);
      return;
    }

   const missingRequired = idArray.some((typeId) => {
  const treatment = treatments.find(
    (item) => String(item.treatmentTypeId) === typeId
  );

  return (treatment?.questions || []).some((question) => {
    if (isMediaQuestion(question)) {
      return question.isRequired && !(selectedFiles[typeId] || []).length;
    }
    if (!question.isRequired) return false;

    const value = formData[`${typeId}_${question.questionId}`];

    return !(Array.isArray(value) ? value.length : String(value || '').trim());
  });
});

    if (missingRequired) {
      setError('Моля, попълнете всички задължителни полета.');
      return;
    }

    const token = sessionStorage.getItem('accessToken');

    if (!token) {
      setError('Сесията ви е изтекла. Моля, влезте отново.');
      return;
    }

    if (!child?.babyId || !Number.isInteger(Number(child.babyId))) {
      setError('Не е избрано дете. Моля, върнете се и изберете дете.');
      return;
    }

    const totalFiles = Object.values(selectedFiles)
      .reduce((total, files) => total + files.length, 0);

    if (totalFiles > MAX_FILES) {
      setError('Можете да прикачите общо до 10 файла към един отчет.');
      return;
    }

    const form = new FormData();

    form.append('BabyId', String(Number(child.babyId)));

    idArray.forEach((typeId, treatmentIndex) => {
      const treatment = treatments.find(
        (item) => String(item.treatmentTypeId) === typeId
      );

      form.append(
        `Treatments[${treatmentIndex}].TreatmentId`,
        String(treatment.treatmentId)
      );

      let answerIndex = 0;

      (treatment.questions || []).forEach((question) => {
        if (isMediaQuestion(question)) return;
        const value = formData[`${typeId}_${question.questionId}`];

        const answerValue = Array.isArray(value)
          ? value.join(', ')
          : value || '';

        if (String(answerValue).trim() !== '') {
          form.append(
            `Treatments[${treatmentIndex}].Answers[${answerIndex}].QuestionId`,
            String(question.questionId)
          );

          form.append(
            `Treatments[${treatmentIndex}].Answers[${answerIndex}].AnswerValue`,
            String(answerValue)
          );

          answerIndex++;
        }
      });

      (selectedFiles[typeId] || []).forEach((file) => {
        form.append(
          `Treatments[${treatmentIndex}].Files`,
          file,
          file.name
        );
      });
    });

    try {
      setSaving(true);
      setError('');

      const response = await fetch(`${API_BASE}/treatment-reports`, {
        method: 'POST',
        headers: {
          Authorization: `Bearer ${token}`,
        },
        body: form,
      });

      const result = await response.json().catch(() => ({}));

      if (!response.ok) {
        throw new Error(
          result.message || 'Информацията за лечението не можа да бъде запазена.'
        );
      }

      alert(result.message || 'Информацията за лечението е запазена.');
      onFinish?.();
    } catch (err) {
      setError(
        err.message || 'Информацията за лечението не можа да бъде запазена.'
      );
    } finally {
      setSaving(false);
    }
  };

  if (loading) {
    return <div className="container">Зареждане на въпросите за лечението...</div>;
  }

  if (error && treatments.length === 0) {
    return <div className="container"><p role="alert">{error}</p></div>;
  }

  if (!current) {
    return <div className="container">Няма избрано лечение.</div>;
  }

  const currentFiles = selectedFiles[currentTypeId] || [];

  return (
    <div className="container">
      <div className="sticky-header">
        <span className="progressLabel">
          Лечение {currentIndex + 1} от {idArray.length}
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
        <h2 className="title">{medicalMode ? `Препоръка: ${current.name} за ${child?.name}` : `${current.name} за ${child?.name}`}</h2>

        {(current.questions || []).filter((question) => !isMediaQuestion(question)).map((question) => {
          const key = `${currentTypeId}_${question.questionId}`;
          const value = formData[key] || '';
          const options = question.options || [];

          return (
            <div key={question.questionId} className="inputCard">
              <label className="fieldLabel">
                {question.questionText}{question.isRequired ? ' *' : ''}
              </label>

              {question.answerType === 'dropdown' && (
                <select
                  className="textInput"
                  value={value}
                  onChange={(event) =>
                    updateField(question.questionId, event.target.value)
                  }
                >
                  <option value="">Изберете отговор</option>
                  {options.map((option) => (
                    <option key={option} value={option}>{option}</option>
                  ))}
                </select>
              )}

              {question.answerType === 'radio' && (
                <div className="radioRow">
                  {options.map((option) => (
                    <label className="radioItem" key={option}>
                      <input
                        type="radio"
                        name={`question-${question.questionId}`}
                        checked={value === option}
                        onChange={() => updateField(question.questionId, option)}
                      />
                      <span>{option}</span>
                    </label>
                  ))}
                </div>
              )}

              {question.answerType === 'multi' && (
                <div className="optionsRow">
                  {options.map((option) => (
                    <button
                      type="button"
                      key={option}
                      className={`chip ${
                        (value || []).includes(option) ? 'chipSelected' : ''
                      }`}
                      onClick={() => toggleMulti(question.questionId, option)}
                    >
                      {option}
                    </button>
                  ))}
                </div>
              )}

              {question.answerType === 'text' && (
                <textarea
                  className="textInput"
                  placeholder="Напишете тук..."
                  value={value}
                  onChange={(event) =>
                    updateField(question.questionId, event.target.value)
                  }
                />
              )}
            </div>
          );
        })}

        <div className="inputCard">
          <label className="fieldLabel">
            Снимки и видеа
          </label>

          <p>
            Можете да прикачите до 10 файла общо, всеки до 20 MB.
          </p>

          <input
            type="file"
            multiple
            accept=".jpg,.jpeg,.png,.webp,.gif,.mp4,.webm,.mov,image/jpeg,image/png,image/webp,image/gif,video/mp4,video/webm,video/quicktime"
            onChange={handleFilesChange}
            disabled={saving}
          />

          {currentFiles.length > 0 && (
            <div style={{ marginTop: '12px' }}>
              {currentFiles.map((file, index) => (
                <div
                  key={`${file.name}-${index}`}
                  style={{
                    display: 'flex',
                    justifyContent: 'space-between',
                    alignItems: 'center',
                    gap: '10px',
                    marginBottom: '8px'
                  }}
                >
                  <span>{file.name}</span>

                  <button
                    type="button"
                    className="backBtn"
                    disabled={saving}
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
          <p role="alert" style={{ color: '#c0392b' }}>{error}</p>
        )}

        <div className="navigationRow">
          {onBack && (
            <button
              className="backBtn"
              type="button"
              disabled={saving}
              onClick={onBack}
            >
              Към избора на лечение
            </button>
          )}

          {currentIndex > 0 && (
            <button
              className="backBtn"
              type="button"
              disabled={saving}
              onClick={() => {
                setCurrentIndex((index) => index - 1);
                setError('');
              }}
            >
              Назад
            </button>
          )}

          <button
            className="nextBtn"
            type="button"
            disabled={saving}
            onClick={handleNext}
          >
            {saving
              ? 'Запазване...'
              : currentIndex === idArray.length - 1
                ? 'Финализирай'
                : 'Напред'}
          </button>
        </div>
      </div>
    </div>
  );
}
