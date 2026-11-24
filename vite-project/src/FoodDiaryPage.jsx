import React, { useEffect, useState } from "react";
import { apiRequest, API_BASE_URL } from "./api.js";
import "./FoodDiaryPage.css";

const API_URL = API_BASE_URL;
const meals = ["Закуска", "Междинна закуска", "Обяд", "Следобедна закуска", "Вечеря", "Напитка / друго"];
const signs = ["Обрив", "Сърбеж", "Подуване", "Повръщане", "Диария", "Запек", "Болки в корема", "Кашлица / затруднено дишане", "Друго"];
const today = new Date().toLocaleDateString("sv-SE");
const shiftDate = (value, days) => {
  const date = new Date(`${value}T12:00:00`);
  date.setDate(date.getDate() + days);
  return date.toLocaleDateString("sv-SE");
};

export default function FoodDiaryPage({ child, token, onBack, initialDate, canFulfillRequests = false }) {
  const accessToken = token || sessionStorage.getItem("accessToken");
  const [entries, setEntries] = useState([]);
  const [selectedDate, setSelectedDate] = useState(initialDate || today);
  const [diaryRequests, setDiaryRequests] = useState([]);
  const [requestMessage, setRequestMessage] = useState("");
  const [completingRequest, setCompletingRequest] = useState(null);
  const [files, setFiles] = useState([]);
  const [selectedSigns, setSelectedSigns] = useState([]);
  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState("");
  const [message, setMessage] = useState("");
  const [previews, setPreviews] = useState({});
  const dayEntries = entries.filter(entry => entry.entryDate === selectedDate);
  const pendingDayRequests = diaryRequests.filter(request => request.babyId === child.babyId && request.requestedDate === selectedDate && request.status === "Pending");

  const loadEntries = async () => {
    const data = await apiRequest(`/api/food-diary/${child.babyId}`, { token: accessToken });
    setEntries(data);
  };

  useEffect(() => {
    let active = true;
    apiRequest(`/api/food-diary/${child.babyId}`, { token: accessToken })
      .then(data => { if (active) setEntries(data); })
      .catch(err => { if (active) setError(err.message); })
      .finally(() => { if (active) setLoading(false); });
    return () => { active = false; };
  }, [child.babyId, accessToken]);

  useEffect(() => {
    let active = true;
    if (!canFulfillRequests) return undefined;
    apiRequest("/api/parent/food-diary-requests", { token: accessToken })
      .then(data => { if (active) setDiaryRequests(data); })
      .catch(() => {});
    return () => { active = false; };
  }, [child.babyId, accessToken, canFulfillRequests]);

  useEffect(() => {
    let active = true;
    const urls = {};
    const fileIds = entries.flatMap(entry => entry.files || []).map(file => file.fileId);
    Promise.all(fileIds.map(async id => {
      const response = await fetch(`${API_URL}/api/food-diary/files/${id}`, { headers: { Authorization: `Bearer ${accessToken}` } });
      if (!response.ok) return;
      urls[id] = URL.createObjectURL(await response.blob());
    })).then(() => { if (active) setPreviews(urls); else Object.values(urls).forEach(URL.revokeObjectURL); });
    return () => { active = false; Object.values(urls).forEach(URL.revokeObjectURL); };
  }, [entries, accessToken]);

  const submit = async (event) => {
    event.preventDefault(); setSaving(true); setError(""); setMessage("");
    const formElement = event.currentTarget;
    const form = new FormData(formElement);
    form.set("BabyId", String(child.babyId));
    form.set("IsNewFood", form.get("IsNewFood") === "true" ? "true" : "false");
    form.set("Symptoms", selectedSigns.join(", "));
    files.forEach(file => form.append("Files", file));
    try {
      await apiRequest("/api/food-diary", { method: "POST", token: accessToken, body: form });
      formElement.reset(); setFiles([]); setSelectedSigns([]);
      await loadEntries(); setMessage("Записът е запазен успешно.");
    } catch (err) { setError(err.message); }
    finally { setSaving(false); }
  };

  const markRequestCompleted = async requestId => {
    setCompletingRequest(requestId); setError(""); setMessage(""); setRequestMessage("");
    try {
      const result = await apiRequest(`/api/parent/food-diary-requests/${requestId}/complete`, { method: "POST", token: accessToken });
      setRequestMessage(result?.message || "Дневникът е отбелязан като попълнен.");
      setDiaryRequests(await apiRequest("/api/parent/food-diary-requests", { token: accessToken }));
    } catch (err) { setError(err.message); }
    finally { setCompletingRequest(null); }
  };

  return <main className="foodDiaryPage">
    <button className="foodBack" type="button" onClick={onBack}>← Назад към децата</button>
    <h1>Хранителен дневник</h1>
    <p className="foodIntro">Записвайте храненията, количествата и възможните реакции на {child.name}.</p>

    {pendingDayRequests.length > 0 && <section className="foodDiaryRequestNotice"><strong>Медицинско лице поиска дневника за {selectedDate}.</strong>{pendingDayRequests.map(request => <div key={request.requestId}><p>{request.healthcareProfessional}{request.message ? ` · ${request.message}` : ""}</p>{dayEntries.length === 0 ? <small>Добавете поне едно хранене за тази дата, след което отбележете дневника като попълнен.</small> : <button type="button" disabled={completingRequest === request.requestId} onClick={() => markRequestCompleted(request.requestId)}>{completingRequest === request.requestId ? "Запазване…" : "Отбележи дневника като попълнен"}</button>}</div>)}</section>}
    {requestMessage && <p className="foodSuccess">{requestMessage}</p>}

    <form className="foodCard foodForm" onSubmit={submit}>
      <h2>Добави хранене за избрания ден</h2>
      <div className="foodGrid">
        <label>Дата<input name="EntryDate" type="date" max={today} value={selectedDate} onChange={e => setSelectedDate(e.target.value)} required /></label>
        <label>Час<input name="MealTime" type="time" defaultValue={new Date().toTimeString().slice(0, 5)} required /></label>
        <label>Вид хранене<select name="MealType" required defaultValue=""><option value="" disabled>Изберете</option>{meals.map(meal => <option key={meal}>{meal}</option>)}</select></label>
        <label>Храна / напитка<input name="FoodName" maxLength="300" placeholder="Напр. овесена каша с банан" required /></label>
        <label>Количество / порция<input name="Portion" maxLength="120" placeholder="Напр. 150 ml или ½ купичка" /></label>
        <label>Изядено количество<select name="AmountEaten" defaultValue=""><option value="">Не е посочено</option>{["Всичко", "Повечето", "Около половината", "Малко", "Само опита", "Отказа"].map(x => <option key={x}>{x}</option>)}</select></label>
        <label>Нова храна ли е за детето?<select name="IsNewFood" defaultValue="false"><option value="false">Не</option><option value="true">Да</option></select></label>
        <label>Реакция след хранене<select name="Reaction" defaultValue="Няма"><option>Няма</option><option>Лека</option><option>Умерена</option><option>Силна</option><option>Неизвестна</option></select></label>
      </div>
      <fieldset className="foodSigns"><legend>Наблюдавани симптоми</legend>{signs.map(sign => <label key={sign}><input type="checkbox" checked={selectedSigns.includes(sign)} onChange={e => setSelectedSigns(curr => e.target.checked ? [...curr, sign] : curr.filter(x => x !== sign))} />{sign}</label>)}</fieldset>
      <label className="foodWide">Допълнителни бележки<textarea name="Notes" rows="3" placeholder="Марка, съставки, начин на приготвяне или други наблюдения" /></label>
      <label className="foodWide">Снимки или видеа<input type="file" accept="image/*,video/mp4,video/webm,video/quicktime" multiple onChange={e => { const chosen = Array.from(e.target.files || []); setFiles(current => [...current, ...chosen.filter(file => !current.some(existing => existing.name === file.name && existing.size === file.size && existing.lastModified === file.lastModified))].slice(0, 10)); e.target.value = ""; }} /><small>До 10 файла общо за храненето, максимум 20 MB за файл.</small></label>
      {files.length > 0 && <ul className="foodSelectedFiles">{files.map((file, i) => <li key={`${file.name}-${i}`}>{file.name}<button type="button" onClick={() => setFiles(curr => curr.filter((_, index) => index !== i))} aria-label={`Премахни ${file.name}`}>×</button></li>)}</ul>}
      {error && <p className="foodError" role="alert">{error}</p>}{message && <p className="foodSuccess">{message}</p>}
      <button className="foodSubmit" disabled={saving}>{saving ? "Запазване…" : "Запази храненето"}</button>
    </form>

    <section className="foodHistory"><h2>Дневник за деня</h2>
      <div className="foodDayPicker"><button type="button" onClick={() => setSelectedDate(date => shiftDate(date, -1))}>← Предишен ден</button><label>Избери дата<input type="date" max={today} value={selectedDate} onChange={e => setSelectedDate(e.target.value)} /></label><button type="button" disabled={selectedDate >= today} onClick={() => setSelectedDate(date => shiftDate(date, 1))}>Следващ ден →</button></div>
      {!loading && <p className="foodDaySummary">{dayEntries.length === 0 ? "Няма записани хранения за този ден." : `Записани хранения за деня: ${dayEntries.length}`}</p>}{loading && <p>Зареждане…</p>}
      {dayEntries.map(entry => <article className="foodCard foodEntry" key={entry.entryId}>
        <header><div><span>{entry.mealType}</span><h3>{entry.foodName}</h3></div><time>{entry.entryDate} · {entry.mealTime}</time></header>
        <dl>{entry.portion && <div><dt>Порция</dt><dd>{entry.portion}</dd></div>}{entry.amountEaten && <div><dt>Изядено</dt><dd>{entry.amountEaten}</dd></div>}<div><dt>Нова храна</dt><dd>{entry.isNewFood ? "Да" : "Не"}</dd></div>{entry.reaction && <div><dt>Реакция</dt><dd>{entry.reaction}</dd></div>}{entry.symptoms && <div><dt>Симптоми</dt><dd>{entry.symptoms}</dd></div>}</dl>
        {entry.notes && <p className="foodNotes">{entry.notes}</p>}
        {entry.files?.length > 0 && <div className="foodMedia">{entry.files.map(file => <a key={file.fileId} href={previews[file.fileId] || "#"} target="_blank" rel="noreferrer" onClick={e => { if (!previews[file.fileId]) e.preventDefault(); }} title={file.fileName}>{file.contentType?.startsWith("video/") ? <video src={previews[file.fileId]} controls /> : <img src={previews[file.fileId]} alt={file.fileName} />}</a>)}</div>}
      </article>)}
    </section>
  </main>;
}
