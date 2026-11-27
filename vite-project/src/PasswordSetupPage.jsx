import { useState } from "react";
import { KeyRound, CheckCircle2 } from "lucide-react";
import { apiRequest } from "./api.js";
import "./AccountPages.css";

export default function PasswordSetupPage({ onDone }) {
  const [link] = useState(() => {
    const params = new URLSearchParams(window.location.search);
    return { userId: params.get("userId") || "", code: params.get("code") || "" };
  });
  const [password, setPassword] = useState("");
  const [confirmPassword, setConfirmPassword] = useState("");
  const [busy, setBusy] = useState(false);
  const [error, setError] = useState("");
  const [message, setMessage] = useState("");

  const submit = async event => {
    event.preventDefault();
    setError("");
    if (password !== confirmPassword) { setError("Паролите не съвпадат."); return; }
    setBusy(true);
    try {
      const result = await apiRequest("/api/account/set-password", {
        method: "POST", body: JSON.stringify({ ...link, password })
      });
      setMessage(result.message || "Паролата е зададена.");
      window.history.replaceState({}, "", "/");
    } catch (err) { setError(err.message); }
    finally { setBusy(false); }
  };

  return <main className="accountPage emailConfirmationPage">
    <div className="accountHeading"><span className="accountEyebrow">ДЕТСКО ЗДРАВЕ</span><h1>Задаване на парола</h1><p>Изберете парола за вход в профила си.</p></div>
    <section className="accountCard emailConfirmationCard passwordSetupCard">
      {message ? <><CheckCircle2 size={42} aria-hidden="true"/><h2>Паролата е зададена</h2><p>{message}</p><button className="accountAction" type="button" onClick={onDone}>Към вход</button></> : <>
        <KeyRound size={42} aria-hidden="true"/><h2>Създайте нова парола</h2>
        {!link.userId || !link.code ? <p className="accountError" role="alert">Връзката е невалидна или непълна. Поискайте нов имейл за потвърждение.</p> : <form className="passwordSetupForm" onSubmit={submit}>
          <label>Нова парола<input type="password" autoComplete="new-password" minLength="8" value={password} onChange={e => setPassword(e.target.value)} required /></label>
          <label>Повторете паролата<input type="password" autoComplete="new-password" minLength="8" value={confirmPassword} onChange={e => setConfirmPassword(e.target.value)} required /></label>
          <small>Поне 8 символа, с главна и малка буква, цифра и специален знак.</small>
          {error && <p className="accountError" role="alert">{error}</p>}
          <button className="accountAction" disabled={busy}>{busy ? "Запазване…" : "Задай парола"}</button>
        </form>}
      </>}
    </section>
  </main>;
}
