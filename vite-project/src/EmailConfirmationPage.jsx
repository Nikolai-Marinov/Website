import { useState } from "react";
import { CheckCircle2, MailCheck } from "lucide-react";
import { apiRequest } from "./api.js";
import "./AccountPages.css";

export default function EmailConfirmationPage({ onDone }) {
  const [link] = useState(() => {
    const params = new URLSearchParams(window.location.search);
    return {
      userId: params.get("userId") || "",
      code: params.get("code") || ""
    };
  });
  const [busy, setBusy] = useState(false);
  const [error, setError] = useState("");
  const [message, setMessage] = useState("");

  const confirm = async event => {
    event.preventDefault();
    setBusy(true); setError(""); setMessage("");
    try {
      const result = await apiRequest("/api/account/confirm-email", {
        method: "POST",
        body: JSON.stringify(link)
      });
      setMessage(result.message || "Имейл адресът е потвърден.");
      window.history.replaceState({}, "", "/");
    } catch (err) {
      setError(err.message);
    } finally {
      setBusy(false);
    }
  };

  return <main className="accountPage emailConfirmationPage">
    <div className="accountHeading"><span className="accountEyebrow">ДЕТСКО ЗДРАВЕ</span><h1>Потвърждение на имейл</h1><p>Потвърдете адреса си, за да активирате профила.</p></div>
    <section className="accountCard emailConfirmationCard">
      {message ? <><CheckCircle2 size={42} aria-hidden="true"/><h2>Имейлът е потвърден</h2><p>{message}</p><button className="accountAction" type="button" onClick={onDone}>Към вход</button></> : <>
        <MailCheck size={42} aria-hidden="true"/><h2>Активирайте профила си</h2>
        <p>Натиснете бутона, за да потвърдите, че имате достъп до този имейл адрес.</p>
        {error && <p className="accountError" role="alert">{error}</p>}
        {!link.userId || !link.code ? <p className="accountError" role="alert">Връзката за потвърждение е непълна. Изпратете нов имейл от екрана за вход.</p> : <form onSubmit={confirm}><button className="accountAction" disabled={busy}>{busy ? "Потвърждаване…" : "Потвърди имейла"}</button></form>}
      </>}
    </section>
  </main>;
}
