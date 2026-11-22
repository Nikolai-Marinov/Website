
import "./VtoraStranicaStyle.css";
import React, { useState } from "react";

export default function VtoraStranica({ onSubmit, onBack }) {
  const [number, setNumber] = useState("1");

  const handleSubmit = (e) => {
    e.preventDefault();

    const num = Number(number);

    if (!Number.isInteger(num) || num < 1 || num > 20) {
      alert("Въведете цяло число между 1 и 20.");
      return;
    }

    if (onSubmit) {
      onSubmit(num);
    }
  };

  return (
    <div className="ParentInfo">
      <form className="form-container" onSubmit={handleSubmit}>
        <h2>Информация за родителя</h2>

        <div className="form-group">
          <label htmlFor="children">Брой деца</label>
          <input
            type="number"
            id="children"
            value={number}
            min="1"
            max="20"
            step="1"
            onChange={(e) => setNumber(e.target.value)}
            required
          />
        </div>

        <button type="submit">Продължи</button>

        {onBack && (
          <button type="button" onClick={onBack}>
            Назад
          </button>
        )}
      </form>
    </div>
  );
}
