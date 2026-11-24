import React, { useState } from "react";
import { Baby } from "lucide-react";
import { apiRequest } from "./api.js";
import "./ParentProfile.css";

export default function ParentRegistrationForm({ token, compact = false }) {
  const [name, setName] = useState("");
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [busy, setBusy] = useState(false);
  const [error, setError] = useState("");
  const [message, setMessage] = useState("");

  const submit = async event => {
    event.preventDefault();
    setBusy(true); setError(""); setMessage("");
    try {
      const result = await apiRequest("/api/account/register-parent", {
        method: "POST", token: token || sessionStorage.getItem("accessToken"),
        body: JSON.stringify({ parentName: name.trim(), email: email.trim(), password })
      });
      setMessage(result.message || "Родителският профил е създаден успешно.");
      setName(""); setEmail(""); setPassword("");
    } catch (err) { setError(err.message); }
    finally { setBusy(false); }
  };

  return <section className={`accountCard medicalParentCreate ${compact ? "parentCreateCompact" : ""}`}>
    <div className="accountCardTitle"><Baby size={20}/><h2>Регистрирай родител</h2></div>
    <p className="accountHint">Създайте родителски профил, за да може родителят да влезе и да добави децата си.</p>
    <form className="parentNameForm" onSubmit={submit}>
      <label>Име на родителя<input value={name} onChange={event => setName(event.target.value)} maxLength="120" autoComplete="name" required placeholder="Име и фамилия" /></label>
      <label>Имейл за вход<input type="email" value={email} onChange={event => setEmail(event.target.value)} autoComplete="email" required placeholder="name@example.com" /></label>
      <label>Временна парола<input type="password" value={password} onChange={event => setPassword(event.target.value)} minLength="8" autoComplete="new-password" required /><small>Поне 8 символа, с главна и малка буква, цифра и специален знак.</small></label>
      <button className="accountAction" disabled={busy}>{busy ? "Създаване…" : "Създай родителски профил"}</button>
    </form>
    {error && <p className="accountError" role="alert">{error}</p>}
    {message && <p className="accountHint" role="status">{message}</p>}
  </section>;
}
