
import React, { useEffect, useState } from "react";
import "./ThirdPage/ThirdPageStyle.css";
import { apiRequest } from "./api.js";

const genderLabels = { Female: "Момиче", Male: "Момче", Other: "Друг" };

export default function BabiesPage({
  token,
  onSelectBaby,
  onSelectTreatment,
  onViewTreatments,
  onAddBaby,
  onViewHistory,
  onOpenFoodDiary
}) {
  const [babies, setBabies] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");

  useEffect(() => {
    let cancelled = false;

    const loadBabies = async () => {
      try {
        setLoading(true);
        setError("");

        const accessToken = token || sessionStorage.getItem("accessToken");

        if (!accessToken) {
          throw new Error("Сесията ви е изтекла. Моля, влезте отново.");
        }

        const data = await apiRequest("/api/babies", {
          method: "GET",
          token: accessToken,
        });

        if (!cancelled) {
          setBabies(data);
        }
      } catch (err) {
        if (!cancelled) {
          setError(err.message || "Децата не могат да бъдат заредени.");
        }
      } finally {
        if (!cancelled) {
          setLoading(false);
        }
      }
    };

    loadBabies();

    return () => {
      cancelled = true;
    };
  }, [token]);

  return (
    <div className="page">
      <h2 className="Title">Моите деца</h2>

      {loading && <p>Зареждане на децата...</p>}

      {error && <p role="alert">{error}</p>}

      {!loading && !error && babies.length === 0 && (
        <p>Все още няма добавени деца.</p>
      )}

      {!loading && !error && babies.map((baby) => (
        <div className="Label" key={baby.babyId}>
          <h3>{baby.name}</h3>

          <p>Дата на раждане: {baby.birthDate}</p>

          {baby.gender && <p>Пол: {genderLabels[baby.gender] || baby.gender}</p>}

          <nav className="child-nav" aria-label={`Навигация за ${baby.name}`}>
          <button
            className="Button"
            type="button"
            onClick={() => onSelectBaby(baby)}
          >
            Направи отчет
          </button>

          <button
            className="Button"
            type="button"
            onClick={() => onSelectTreatment?.(baby)}
          >
            Избери лечение
          </button>

          <button
            className="Button"
            type="button"
            onClick={() => onViewTreatments?.(baby)}
          >
            Виж леченията
          </button>

          <button
            className="Button"
            type="button"
            onClick={() => onViewHistory?.(baby)}
          >
            История на отчетите
          </button>

          <button className="Button" type="button" onClick={() => onOpenFoodDiary?.(baby)}>
            Хранителен дневник
          </button>
          </nav>
        </div>
      ))}

      <button
        className="Button"
        type="button"
        onClick={onAddBaby}
      >
        Добави дете
      </button>
    </div>
  );
}
