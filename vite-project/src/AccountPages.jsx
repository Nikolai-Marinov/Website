import React, { useEffect, useState } from "react";
import { Mail, Baby, ShieldCheck, Sparkles, Check } from "lucide-react";
import { apiRequest } from "./api.js";
import ParentRegistrationForm from "./ParentRegistrationForm.jsx";
import "./AccountPages.css";
import "./ParentProfile.css";

export function ProfilePage({ email, displayName, role = "Parent", token, onGoHome, onDisplayNameChange }) {
  const [children, setChildren] = useState([]);
  const [loadError, setLoadError] = useState("");
  const [name, setName] = useState(displayName || "");
  const [savingName, setSavingName] = useState(false);
  const [profileMessage, setProfileMessage] = useState("");
  useEffect(() => { if (displayName) setName(displayName); }, [displayName]);
  useEffect(() => {
    if (role === "HealthcareProfessional") { setChildren([]); setLoadError(""); return undefined; }
    let active = true;
    apiRequest("/api/babies", { token: token || sessionStorage.getItem("accessToken") })
      .then(data => { if (active) setChildren(data); })
      .catch(err => { if (active) setLoadError(err.message); });
    return () => { active = false; };
  }, [token, role]);

  return <main className="accountPage">
    <div className="accountHeading"><span className="accountEyebrow">ВАШИЯТ ПРОФИЛ</span><h1>{role === "HealthcareProfessional" ? "Медицински профил" : role === "Admin" ? "Административен профил" : "Родителски профил"}</h1><p>Преглед и управление на данните за профила.</p></div>
    <section className="accountCard profileIdentity"><div className="profileAvatar">{(displayName?.[0] || email?.[0] || "Р").toLocaleUpperCase("bg-BG")}</div><div><span className="accountEyebrow">{role === "HealthcareProfessional" ? "МЕДИЦИНСКО ЛИЦЕ" : role === "Admin" ? "АДМИНИСТРАТОР" : "РОДИТЕЛ"}</span><h2>{displayName || (role === "HealthcareProfessional" ? "Медицинско лице" : role === "Admin" ? "Администратор" : "Родител")}</h2><p>{email}</p></div></section>
    <div className="accountGrid">
      <section className="accountCard"><div className="accountCardTitle"><Mail size={20}/><h2>Данни за вход</h2></div><p className="accountMuted">Имейл адрес</p><p className="accountValue">{email || "Няма запазен имейл в тази сесия"}</p><p className="accountHint">Имейлът се използва за вход в профила.</p><form className="parentNameForm" onSubmit={async event => { event.preventDefault(); setSavingName(true); setLoadError(""); setProfileMessage(""); try { await apiRequest("/api/account/profile", { method: "PUT", token: token || sessionStorage.getItem("accessToken"), body: JSON.stringify({ displayName: name }) }); onDisplayNameChange?.(name.trim()); setProfileMessage("Името е запазено."); } catch (err) { setLoadError(err.message); } finally { setSavingName(false); } }}><label>Име, което се показва на сайта<input value={name} onChange={event => setName(event.target.value)} maxLength="120" required placeholder="Име и фамилия" /></label><button className="accountAction" disabled={savingName}>{savingName ? "Запазване…" : "Запази името"}</button></form>{loadError && <p className="accountError">{loadError}</p>}{profileMessage && <p className="accountHint">{profileMessage}</p>}</section>
      <section className="accountCard"><div className="accountCardTitle"><ShieldCheck size={20}/><h2>Поверителност</h2></div><p>Записите за децата са достъпни само през вашия профил.</p><p className="accountHint">За промяна на паролата използвайте функциите за управление на профила, когато са налични.</p></section>
    </div>
    {role !== "HealthcareProfessional" && <section className="accountCard accountChildren"><div className="accountCardTitle"><Baby size={20}/><h2>Деца в профила</h2><span className="accountCount">{children.length}</span></div>{loadError && <p className="accountError">{loadError}</p>}{children.length ? <ul>{children.map(child => <li key={child.babyId}><span className="miniChildAvatar">{child.name?.[0] || "Д"}</span><span><strong>{child.name}</strong><small>Роден/а на {child.birthDate}</small></span></li>)}</ul> : !loadError && <p className="accountMuted">Зареждане на списъка с деца…</p>}<button className="accountAction" type="button" onClick={onGoHome}>Към началната страница</button></section>}
    {role === "HealthcareProfessional" && <ParentRegistrationForm token={token} />}
  </main>;
}

export function SettingsPage({ settings, onChange }) {
  const update = (key, value) => onChange(current => ({ ...current, [key]: value }));
  return <main className="accountPage">
    <div className="accountHeading"><span className="accountEyebrow">ПЕРСОНАЛИЗИРАНЕ</span><h1>Настройки</h1><p>Изберете как да изглежда и да се усеща сайтът за вас.</p></div>
    <section className="accountCard settingsGroup"><div className="accountCardTitle"><Sparkles size={20}/><h2>Изглед и достъпност</h2></div>
      <label className="settingRow"><span><strong>Компактно оформление</strong><small>Намалява разстоянията между картите и секциите.</small></span><input type="checkbox" checked={settings.compact} onChange={e => update("compact", e.target.checked)} /></label>
      <label className="settingRow"><span><strong>Намалени анимации</strong><small>Ограничава анимациите и плавните преходи.</small></span><input type="checkbox" checked={settings.reduceMotion} onChange={e => update("reduceMotion", e.target.checked)} /></label>
      <p className="settingsSaved"><Check size={16}/> Настройките се запазват автоматично на това устройство.</p>
    </section>
    <section className="accountCard settingsNote"><h2>За здравните записи</h2><p>Настройките за изглед не променят медицинската информация или записите за децата.</p></section>
  </main>;
}

export function AboutPage() {
  return <main className="accountPage">
    <div className="accountHeading"><span className="accountEyebrow">ЗА САЙТА</span><h1>Детско здраве</h1><p>Едно място за подредено проследяване на здравната информация за децата.</p></div>
    <section className="accountCard aboutHero"><span className="aboutHeart">♥</span><h2>По-добра информираност при грижата за детето</h2><p>Родителите могат да записват наблюдавани симптоми, хранения и приложени лечения, както и да прикачват снимки или видеа. Така информацията е подредена и може да бъде споделена с медицински специалист.</p></section>
    <div className="accountGrid"><section className="accountCard"><span className="aboutStep">01</span><h2>Записвайте наблюдения</h2><p>Създавайте отчети за симптоми и водете дневник на храненията по дни.</p></section><section className="accountCard"><span className="aboutStep">02</span><h2>Проследявайте във времето</h2><p>Преглеждайте историята на отчетите и леченията, включително прикачените файлове.</p></section><section className="accountCard"><span className="aboutStep">03</span><h2>Споделяйте с медицинско лице</h2><p>Използвайте записаната информация като помощно описание при разговор с лекар.</p></section></div>
    <p className="aboutDisclaimer">Сайтът служи за записване и организиране на информация. Той не замества преглед, диагноза или препоръка от медицински специалист.</p>
  </main>;
}
