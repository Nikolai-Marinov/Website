import React, { useEffect, useState } from "react";
import { Info, Send } from "lucide-react";
import { apiRequest } from "./api.js";
import "./RolePages.css";
import "./InformationPage.css";

export default function InformationPage({ token, role }) {
  const canPost = role === "Admin" || role === "HealthcareProfessional";
  const [messages, setMessages] = useState([]);
  const [title, setTitle] = useState("");
  const [message, setMessage] = useState("");
  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState("");
  const [success, setSuccess] = useState("");

  useEffect(() => {
    let active = true;
    const refresh = () => apiRequest("/api/information-messages", { token })
      .then(items => {
        if (active) {
          setMessages(current => items.length < current.length ? current : items);
          setError("");
        }
      })
      .catch(err => { if (active) setError(err.message); })
      .finally(() => { if (active) setLoading(false); });
    const refreshWhenVisible = () => { if (!document.hidden) refresh(); };

    refresh();
    const timer = window.setInterval(refresh, 15000);
    window.addEventListener("focus", refresh);
    document.addEventListener("visibilitychange", refreshWhenVisible);
    return () => {
      active = false;
      window.clearInterval(timer);
      window.removeEventListener("focus", refresh);
      document.removeEventListener("visibilitychange", refreshWhenVisible);
    };
  }, [token]);

  const publish = async event => {
    event.preventDefault();
    setError(""); setSuccess(""); setSaving(true);
    try {
      const created = await apiRequest("/api/information-messages", {
        method: "POST",
        token,
        body: JSON.stringify({ title, message })
      });
      setMessages(items => [created, ...items]);
      setTitle(""); setMessage("");
      setSuccess("Съобщението е публикувано за родителите.");
    } catch (err) { setError(err.message); }
    finally { setSaving(false); }
  };

  return <main className="rolePage informationPage">
    <header className="rolePageHeader"><span className="roleEyebrow">ИНФОРМАЦИЯ</span><h1>Информационен блок</h1><p>Съобщения от администратора и медицинския екип за родителите.</p></header>
    {canPost && <section className="roleCard"><div className="roleCardHeading"><Send size={20}/><h2>Ново съобщение</h2></div><p className="roleMuted">Публикуваното съобщение ще се вижда от всички родителски профили.</p><form className="roleForm informationForm" onSubmit={publish}><label>Заглавие (по желание)<input value={title} onChange={event => setTitle(event.target.value)} maxLength={160} /></label><label>Съобщение<textarea value={message} onChange={event => setMessage(event.target.value)} maxLength={5000} rows={5} required /></label><div className="informationFormFooter"><small>{message.length}/5000</small><button className="rolePrimary" disabled={saving || !message.trim()}>{saving ? "Публикуване…" : "Публикувай"}</button></div></form></section>}
    {!canPost && <section className="roleCard informationReadOnly"><Info size={20}/><p>Тази страница съдържа съобщения от администратора и медицинския екип. Списъкът се обновява автоматично на всеки 15 секунди.</p></section>}
    {error && <p className="roleError" role="alert">{error}</p>}{success && <p className="roleSuccess" role="status">{success}</p>}
    {loading && <section className="roleCard">Зареждане на съобщенията…</section>}
    {!loading && messages.length === 0 && <section className="roleEmpty"><Info size={28}/><h2>Все още няма съобщения</h2><p>Публикуваната информация ще се появи тук.</p></section>}
    {messages.map(item => <article className="roleCard informationMessage" key={item.messageId}><div className="informationMessageMeta"><span>{item.authorRole} · {item.authorName}</span><time dateTime={item.createdAt}>{new Date(item.createdAt).toLocaleString("bg-BG")}</time></div>{item.title && <h2>{item.title}</h2>}<p className="informationMessageBody">{item.message}</p></article>)}
  </main>;
}
