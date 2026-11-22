
import React, { useEffect, useState } from "react";
import "../ThirdPage/ThirdPageStyle.css";
import { apiRequest } from "../api.js";

const today = () => {
  const date = new Date();
  const localDate = new Date(date.getTime() - date.getTimezoneOffset() * 60000);
  return localDate.toISOString().slice(0, 10);
};

const createEmptyChild = () => ({
  name: "",
  birthDate: "",
  gender: "",
});

export default function ThirdPage({
  numChildren = 1,
  token,
  onSaved,
  onBack,
}) {
  const [children, setChildren] = useState(() =>
    Array.from({ length: numChildren }, createEmptyChild)
  );
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState("");

  useEffect(() => {
    setChildren((current) =>
      Array.from({ length: numChildren }, (_, index) =>
        current[index] ?? createEmptyChild()
      )
    );
  }, [numChildren]);

  const handleChange = (index, field, value) => {
    setChildren((current) =>
      current.map((child, i) =>
        i === index ? { ...child, [field]: value } : child
      )
    );
  };

  const handleSubmit = async (event) => {
    event.preventDefault();
    setError("");

    const accessToken = token || sessionStorage.getItem("accessToken");

    if (!accessToken) {
      setError("Сесията ви е изтекла. Моля, влезте отново.");
      return;
    }

    const invalidChild = children.some(
      (child) =>
        !child.name.trim() ||
        !child.birthDate ||
        child.birthDate > today() ||
        !child.gender
    );

    if (invalidChild) {
      setError("Въведете за всяко дете име, дата на раждане (днес или по-рано) и пол.");
      return;
    }

    setSaving(true);

    
try {
  const savedChildren = [];

  for (const child of children) {
    const savedChild = await apiRequest("/api/babies", {
      method: "POST",
      token: accessToken,
      body: JSON.stringify({
        name: child.name.trim(),
        birthDate: child.birthDate,
        gender: child.gender,
      }),
    });

    savedChildren.push(savedChild);
  }

  if (onSaved) {
    onSaved(savedChildren);
  }
} catch (err) {
  setError(
    err.message || "Децата не могат да бъдат запазени. Опитайте отново."
  );
} finally {
  setSaving(false);
}
  }

  return (
    <div className="page">
      <h2 className="Title">Информация за децата</h2>

      <form onSubmit={handleSubmit}>
        {children.map((child, index) => (
          <div key={index} className="Label">
            <h3>Дете {index + 1}</h3>

            <label>
              Име
              <input
                type="text"
                value={child.name}
                onChange={(e) =>
                  handleChange(index, "name", e.target.value)
                }
                placeholder="Въведете името на детето"
                required
              />
            </label>

            <label>
              Дата на раждане
              <input
                type="date"
                max={today()}
                value={child.birthDate}
                onChange={(e) =>
                  handleChange(index, "birthDate", e.target.value)
                }
                required
              />
            </label>

            <label>
              Пол
              <select
                value={child.gender}
                onChange={(e) =>
                  handleChange(index, "gender", e.target.value)
                }
                required
              >
                <option value="">Изберете пол</option>
                <option value="Female">Момиче</option>
                <option value="Male">Момче</option>
                <option value="Other">Друг</option>
              </select>
            </label>
          </div>
        ))}

        {error && <p role="alert">{error}</p>}

        <button
          className="Button"
          type="submit"
          disabled={saving}
        >
          {saving ? "Запазване..." : "Запази децата"}
        </button>

        {onBack && (
          <button
            className="Button"
            type="button"
            onClick={onBack}
            disabled={saving}
          >
            Назад
          </button>
        )}
      </form>
    </div>
  );
}
