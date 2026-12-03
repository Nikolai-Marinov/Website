import React, { useEffect, useState } from "react";
import { apiRequest, API_BASE_URL } from "./api.js";
import ParentRegistrationForm from "./ParentRegistrationForm.jsx";
import { Activity, Baby, ClipboardList, ShieldCheck, UserPlus, Users, Utensils } from "lucide-react";
import "./RolePages.css";
import "./RoleFlow.css";

const roleNames = { Admin: "Администратор", Parent: "Родител", HealthcareProfessional: "Медицинско лице" };

export function AdminDashboard({ token }) {
  const [overview, setOverview] = useState(null);
  const [users, setUsers] = useState([]);
  const [patients, setPatients] = useState([]);
  const [sharedAccess, setSharedAccess] = useState([]);
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [busy, setBusy] = useState(false);
  const [error, setError] = useState("");
  const [message, setMessage] = useState("");
  const [resettingParentId, setResettingParentId] = useState("");
  const [updatingParentStatusId, setUpdatingParentStatusId] = useState("");

  const load = async () => {
    const [stats, accountList, childList, accessList] = await Promise.all([
      apiRequest("/api/admin/overview", { token }),
      apiRequest("/api/admin/users", { token }),
      apiRequest("/api/admin/patients", { token }),
      apiRequest("/api/admin/healthcare-access", { token })
    ]);
    setOverview(stats); setUsers(accountList); setPatients(childList); setSharedAccess(accessList);
  };

  useEffect(() => { load().catch(err => setError(err.message)); }, [token]);

  const createProfessional = async event => {
    event.preventDefault(); setBusy(true); setError(""); setMessage("");
    try {
      const created = await apiRequest("/api/admin/healthcare-professionals", {
        method: "POST", token, body: JSON.stringify({ email: email.trim(), password })
      });
      setEmail(""); setPassword("");
      setMessage(created.message || "Профилът е създаден. Изпратихме имейл с връзка за потвърждение.");
      try { await load(); } catch (refreshError) { setError(`Профилът е създаден, но списъците не се обновиха: ${refreshError.message}`); }
    } catch (err) { setError(err.message); }
    finally { setBusy(false); }
  };

  const updateRole = async (userId, role) => {
    setError(""); setMessage("");
    try {
      await apiRequest(`/api/admin/users/${encodeURIComponent(userId)}/role`, {
        method: "PUT", token, body: JSON.stringify({ role })
      });
      setMessage("Ролята е обновена."); await load();
    } catch (err) { setError(err.message); }
  };

  const sendParentPasswordReset = async user => {
    if (!window.confirm(`Изпрати ли имейл с връзка за смяна на паролата до ${user.email}?`)) return;
    setError(""); setMessage(""); setResettingParentId(user.userId);
    try {
      const result = await apiRequest(`/api/admin/parents/${encodeURIComponent(user.userId)}/password-reset`, { method: "POST", token });
      setMessage(result.message);
    } catch (err) { setError(err.message); }
    finally { setResettingParentId(""); }
  };

  const updateParentStatus = async user => {
    const enabled = user.isEnabled === false;
    if (!enabled && !window.confirm(`Да деактивирам ли профила на родителя ${user.displayName || user.email}?`)) return;
    setError(""); setMessage(""); setUpdatingParentStatusId(user.userId);
    try {
      await apiRequest(`/api/admin/parents/${encodeURIComponent(user.userId)}/status`, {
        method: "PUT", token, body: JSON.stringify({ enabled })
      });
      setMessage(enabled ? "Родителският профил е активиран." : "Родителският профил е деактивиран.");
      await load();
    } catch (err) { setError(err.message); }
    finally { setUpdatingParentStatusId(""); }
  };

  const revokeSharedAccess = async grant => {
    if (!window.confirm(`Да отнема ли достъпа на ${grant.healthcareProfessionalEmail} до данните на ${grant.parentName}?`)) return;
    setError(""); setMessage("");
    try {
      await apiRequest(`/api/admin/healthcare-access/${grant.grantId}`, { method: "DELETE", token });
      setMessage("Споделеният достъп е отнет. Родителският профил остава активен.");
      await load();
    } catch (err) { setError(err.message); }
  };

  return <main className="rolePage">
    <header className="rolePageHeader"><span className="roleEyebrow">АДМИНИСТРИРАНЕ</span><h1>Административен панел</h1><p>Управление на потребителите, ролите и регистрираните деца.</p></header>
    {error && <p className="roleError" role="alert">{error}</p>}{message && <p className="roleSuccess">{message}</p>}
    <section className="roleStatGrid">
      {[
        [Users, "Потребители", overview?.users], [Baby, "Деца", overview?.children],
        [Activity, "Отчети за симптоми", overview?.symptomReports], [ClipboardList, "Отчети за лечения", overview?.treatmentReports]
      ].map(([Icon, label, value]) => <article className="roleStatCard" key={label}><span><Icon size={19}/></span><small>{label}</small><strong>{value ?? "—"}</strong></article>)}
    </section>
    <div className="roleColumns">
      <section className="roleCard"><div className="roleCardHeading"><UserPlus size={20}/><h2>Създай медицински профил</h2></div><p className="roleMuted">Медицинското лице ще може да влезе и да вижда данните само за деца, за които родителят е предоставил достъп.</p>
        <form className="roleForm" onSubmit={createProfessional}><label>Имейл<input type="email" value={email} onChange={e => setEmail(e.target.value)} autoComplete="off" required /></label><label>Временна парола<input type="password" value={password} onChange={e => setPassword(e.target.value)} minLength="8" autoComplete="new-password" required /><small className="roleMuted">Поне 8 символа, с главна и малка буква, цифра и специален знак (например !).</small></label><button className="rolePrimary" disabled={busy}>{busy ? "Създаване…" : "Създай медицински профил"}</button></form>
        <ParentRegistrationForm token={token} compact />
      </section>
      <section className="roleCard roleRoleInfo"><div className="roleCardHeading"><ShieldCheck size={20}/><h2>Роли в системата</h2></div><ul><li><strong>Администратор</strong><span>Управление на профили, роли и всички записи.</span></li><li><strong>Медицинско лице</strong><span>Преглед на информацията, споделена от родител.</span></li><li><strong>Родител</strong><span>Управление на децата и техните записи.</span></li></ul></section>
    </div>
    <section className="roleCard roleWide"><div className="roleCardHeading"><Users size={20}/><h2>Потребители и роли</h2></div><div className="roleTableWrap"><table className="roleTable"><thead><tr><th>Име</th><th>Имейл</th><th>Текуща роля</th><th>Промяна на роля</th><th>Смяна на парола</th><th>Профил на родителя</th></tr></thead><tbody>{users.map(user => <tr key={user.userId}><td>{user.displayName || "—"}</td><td>{user.email}</td><td>{user.roles.map(role => roleNames[role] || role).join(", ")}</td><td><select value={user.roles.includes("Admin") ? "Admin" : user.roles[0] || "Parent"} onChange={e => updateRole(user.userId, e.target.value)} aria-label={`Роля за ${user.email}`}><option value="Parent">Родител</option><option value="HealthcareProfessional">Медицинско лице</option><option value="Admin">Администратор</option></select></td><td>{user.roles.includes("Parent") && <><button type="button" className="rolePrimary" disabled={Boolean(resettingParentId) || !user.emailConfirmed} onClick={() => sendParentPasswordReset(user)}>{resettingParentId === user.userId ? "Изпращане…" : "Изпрати връзка"}</button>{!user.emailConfirmed && <small className="roleMuted">Непотвърден имейл</small>}</>}</td><td>{user.roles.includes("Parent") && <button type="button" className={user.isEnabled === false ? "rolePrimary" : "roleDanger"} disabled={Boolean(updatingParentStatusId)} onClick={() => updateParentStatus(user)}>{updatingParentStatusId === user.userId ? "Запазване…" : user.isEnabled === false ? "Активирай" : "Деактивирай"}</button>}</td></tr>)}</tbody></table></div></section>
    <section className="roleCard roleWide"><div className="roleCardHeading"><ShieldCheck size={20}/><h2>Споделен достъп до данни</h2></div><p className="roleMuted">Тук са само активните връзки между родителски и медицински профили. Отнемането на достъп не изтрива родителския профил.</p>{sharedAccess.length === 0 ? <p className="roleMuted">В момента няма споделен достъп.</p> : <div className="roleTableWrap"><table className="roleTable"><thead><tr><th>Родител</th><th>Медицинско лице</th><th>Предоставен на</th><th>Действие</th></tr></thead><tbody>{sharedAccess.map(grant => <tr key={grant.grantId}><td><strong>{grant.parentName}</strong><br/><small>{grant.parentEmail}</small></td><td>{grant.healthcareProfessionalEmail}</td><td>{new Date(grant.grantedAt).toLocaleString("bg-BG")}</td><td><button type="button" className="roleDanger" onClick={() => revokeSharedAccess(grant)}>Отнеми достъпа</button></td></tr>)}</tbody></table></div>}</section>
    <section className="roleCard roleWide"><div className="roleCardHeading"><Baby size={20}/><h2>Деца в системата</h2></div><div className="roleTableWrap"><table className="roleTable"><thead><tr><th>Дете</th><th>Родено на</th><th>Родител</th></tr></thead><tbody>{patients.map(child => <tr key={child.babyId}><td>{child.name}</td><td>{child.birthDate}</td><td><strong>{child.parentName}</strong><br/><small>{child.parentEmail}</small></td></tr>)}</tbody></table></div></section>
  </main>;
}

export function MedicalDashboard({ token, onPrescribeTreatment }) {
  const [parents, setParents] = useState([]);
  const [children, setChildren] = useState([]);
  const [selectedParent, setSelectedParent] = useState(null);
  const [selectedChild, setSelectedChild] = useState(null);
  const [patient, setPatient] = useState(null);
  const [requests, setRequests] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");
  const [foodMedia, setFoodMedia] = useState({});
  const [symptomHistoryMedia, setSymptomHistoryMedia] = useState({});
  const [treatmentHistoryMedia, setTreatmentHistoryMedia] = useState({});
  const [requestedDate, setRequestedDate] = useState(new Date().toLocaleDateString("sv-SE"));
  const [requestMessage, setRequestMessage] = useState("");
  const [requestBusy, setRequestBusy] = useState(false);
  const [success, setSuccess] = useState("");
  const [passwordResetBusy, setPasswordResetBusy] = useState(false);
  const [parentStatusBusy, setParentStatusBusy] = useState(false);
  useEffect(() => {
    let active = true;
    const refresh = () => apiRequest("/api/medical-portal/parents", { token })
      .then(data => { if (active) { setParents(data); setError(""); } })
      .catch(err => { if (active) setError(err.message); })
      .finally(() => { if (active) setLoading(false); });
    refresh();
    const timer = window.setInterval(refresh, 15000);
    window.addEventListener("focus", refresh);
    return () => { active = false; window.clearInterval(timer); window.removeEventListener("focus", refresh); };
  }, [token]);

  const chooseParent = async parent => {
    setLoading(true); setError(""); setSelectedParent(parent); setSelectedChild(null); setPatient(null);
    try { setChildren(await apiRequest(`/api/medical-portal/parents/${encodeURIComponent(parent.parentId)}/children`, { token })); }
    catch (err) { setError(err.message); }
    finally { setLoading(false); }
  };

  const chooseChild = async child => {
    setLoading(true); setError(""); setSelectedChild(child); setSuccess("");
    try {
      const [details, diaryRequests, foodDiaryEntries, symptomReports, treatmentVersionList] = await Promise.all([
        apiRequest(`/api/medical-portal/children/${child.babyId}`, { token }),
        apiRequest(`/api/medical-portal/food-diary-requests/${child.babyId}`, { token }),
        apiRequest(`/api/food-diary/${child.babyId}`, { token }),
        apiRequest(`/api/daily-symptom-reports/history/${child.babyId}`, { token }),
        apiRequest(`/api/treatment-reports/${child.babyId}`, { token })
      ]);
      const symptomVersions = await Promise.all(symptomReports.flatMap(report => report.versions).map(version => apiRequest(`/api/daily-symptom-reports/versions/${version.versionId}`, { token })));
      const treatmentVersions = await Promise.all(treatmentVersionList.map(version => apiRequest(`/api/treatment-reports/versions/${version.versionId}`, { token })));
      setPatient({ ...details, foodDiaryEntries, symptomVersions, treatmentVersions }); setRequests(diaryRequests);
    } catch (err) { setError(err.message); }
    finally { setLoading(false); }
  };

  const sendDiaryRequest = async event => {
    event.preventDefault(); setRequestBusy(true); setError(""); setSuccess("");
    try {
      await apiRequest("/api/medical-portal/food-diary-requests", {
        method: "POST", token, body: JSON.stringify({ babyId: selectedChild.babyId, requestedDate, message: requestMessage })
      });
      setRequestMessage(""); setSuccess("Заявката е изпратена като известие до родителя.");
      setRequests(await apiRequest(`/api/medical-portal/food-diary-requests/${selectedChild.babyId}`, { token }));
    } catch (err) { setError(err.message); }
    finally { setRequestBusy(false); }
  };

  const sendParentPasswordReset = async () => {
    if (!selectedParent || !window.confirm(`Изпрати ли имейл с връзка за смяна на паролата до ${selectedParent.email}?`)) return;
    setError(""); setSuccess(""); setPasswordResetBusy(true);
    try {
      const result = await apiRequest(`/api/medical-portal/parents/${encodeURIComponent(selectedParent.parentId)}/password-reset`, { method: "POST", token });
      setSuccess(result.message);
    } catch (err) { setError(err.message); }
    finally { setPasswordResetBusy(false); }
  };

  const updateSelectedParentStatus = async () => {
    if (!selectedParent) return;
    const enabled = selectedParent.isEnabled === false;
    if (!enabled && !window.confirm(`Да деактивирам ли профила на ${selectedParent.parentName}?`)) return;
    setError(""); setSuccess(""); setParentStatusBusy(true);
    try {
      const result = await apiRequest(`/api/medical-portal/parents/${encodeURIComponent(selectedParent.parentId)}/status`, {
        method: "PUT", token, body: JSON.stringify({ enabled })
      });
      setSelectedParent(current => current ? { ...current, isEnabled: result.enabled } : current);
      setParents(current => current.map(parent => parent.parentId === result.parentId ? { ...parent, isEnabled: result.enabled } : parent));
      setSuccess(enabled ? "Родителският профил е активиран." : "Родителският профил е деактивиран.");
    } catch (err) { setError(err.message); }
    finally { setParentStatusBusy(false); }
  };

  useEffect(() => {
    let active = true; const urls = {};
    const ids = (patient?.symptomVersions || []).flatMap(version => version.symptoms || []).flatMap(symptom => symptom.files || []).map(file => file.fileId);
    Promise.all(ids.map(async id => {
      const response = await fetch(`${API_BASE_URL}/api/daily-symptom-reports/file/${id}`, { headers: { Authorization: `Bearer ${token}` } });
      if (response.ok) urls[id] = URL.createObjectURL(await response.blob());
    })).then(() => { if (active) setSymptomHistoryMedia(urls); else Object.values(urls).forEach(URL.revokeObjectURL); });
    return () => { active = false; Object.values(urls).forEach(URL.revokeObjectURL); };
  }, [patient, token]);

  useEffect(() => {
    let active = true; const urls = {};
    const ids = (patient?.treatmentVersions || []).flatMap(version => version.treatments || []).flatMap(treatment => treatment.files || []).map(file => file.fileId);
    Promise.all(ids.map(async id => {
      const response = await fetch(`${API_BASE_URL}/api/treatment-reports/files/${id}`, { headers: { Authorization: `Bearer ${token}` } });
      if (response.ok) urls[id] = URL.createObjectURL(await response.blob());
    })).then(() => { if (active) setTreatmentHistoryMedia(urls); else Object.values(urls).forEach(URL.revokeObjectURL); });
    return () => { active = false; Object.values(urls).forEach(URL.revokeObjectURL); };
  }, [patient, token]);

  useEffect(() => {
    let active = true; const urls = {};
    const ids = (patient?.foodDiaryEntries || []).flatMap(entry => entry.files || []).map(file => file.fileId);
    Promise.all(ids.map(async id => {
      const response = await fetch(`${API_BASE_URL}/api/food-diary/files/${id}`, { headers: { Authorization: `Bearer ${token}` } });
      if (response.ok) urls[id] = URL.createObjectURL(await response.blob());
    })).then(() => { if (active) setFoodMedia(urls); else Object.values(urls).forEach(URL.revokeObjectURL); });
    return () => { active = false; Object.values(urls).forEach(URL.revokeObjectURL); };
  }, [patient, token]);

  const goBack = async () => {
    setError(""); setSuccess("");
    if (selectedChild) { setSelectedChild(null); setPatient(null); }
    else if (selectedParent) {
      setSelectedParent(null); setChildren([]);
      setLoading(true);
      try { setParents(await apiRequest("/api/medical-portal/parents", { token })); }
      catch (err) { setError(err.message); }
      finally { setLoading(false); }
    }
  };
  const jumpToSection = id => document.getElementById(id)?.scrollIntoView({ behavior: "smooth", block: "start" });

  return <main className="rolePage"><header className="rolePageHeader"><span className="roleEyebrow">МЕДИЦИНСКИ ПОРТАЛ</span><h1>Споделени пациентски данни</h1><p>Виждате само децата, за които родителите са предоставили достъп.</p></header>
    {error && <p className="roleError" role="alert">{error}</p>}{success && <p className="roleSuccess">{success}</p>}{loading && <div className="roleCard">Зареждане…</div>}
    {!loading && !selectedParent && parents.length === 0 && <div className="roleEmpty"><ShieldCheck size={28}/><h2>Все още няма споделени родители</h2><p>Родител трябва да предостави достъп до вашия медицински профил.</p></div>}
    {!loading && !selectedParent && parents.length > 0 && <section className="roleCard"><div className="roleCardHeading"><Users size={20}/><h2>1. Изберете родител</h2></div><p className="roleMuted">Показани са родителите, които са споделили достъп с вас.</p><div className="roleSelectGrid">{parents.map(parent => <button className="roleSelectCard" type="button" key={parent.parentId} onClick={() => chooseParent(parent)}><strong>{parent.parentName}</strong><small>{parent.childrenCount} {parent.childrenCount === 1 ? "дете" : "деца"}</small></button>)}</div></section>}
    {!loading && selectedParent && !selectedChild && <section className="roleCard"><button type="button" className="roleBackLink" onClick={goBack}>← Към родителите</button><div className="roleCardHeading"><Baby size={20}/><h2>2. Деца на {selectedParent.parentName}</h2></div><p className="roleMuted">Имейл за вход: {selectedParent.email}</p><p className="roleMuted">Статус на профила: <strong>{selectedParent.isEnabled === false ? "Деактивиран" : "Активен"}</strong></p><button type="button" className={selectedParent.isEnabled === false ? "rolePrimary" : "roleDanger"} disabled={parentStatusBusy} onClick={updateSelectedParentStatus}>{parentStatusBusy ? "Запазване…" : selectedParent.isEnabled === false ? "Активирай профила" : "Деактивирай профила"}</button><button type="button" className="rolePrimary" disabled={passwordResetBusy || !selectedParent.emailConfirmed} onClick={sendParentPasswordReset}>{passwordResetBusy ? "Изпращане…" : "Изпрати връзка за смяна на паролата"}</button>{!selectedParent.emailConfirmed && <small className="roleMuted">Родителят трябва първо да потвърди имейла си.</small>}{children.length === 0 ? <p className="roleMuted">В този профил няма добавени деца.</p> : <div className="roleSelectGrid">{children.map(child => <button className="roleSelectCard" type="button" key={child.babyId} onClick={() => chooseChild(child)}><strong>{child.name}</strong><small>Роден/а на {child.birthDate}</small></button>)}</div>}</section>}
    {!loading && patient && selectedChild && <>
      <button type="button" className="roleBackLink" onClick={goBack}>← Към децата на {selectedParent?.parentName}</button>
      <section className="roleCard medicalAnchor"><div className="roleCardHeading"><ClipboardList size={20}/><h2>Назначаване на лечение</h2></div><p className="roleMuted">Изберете лечение и попълнете указанията. След запазване родителят ще получи известие в сайта.</p><button type="button" className="rolePrimary" onClick={() => onPrescribeTreatment?.(selectedChild)}>Добави препоръка за лечение</button></section>
      <nav className="medicalSectionNav" aria-label="Навигация в данните на детето"><span>Към раздел:</span><button type="button" onClick={() => jumpToSection("medical-symptoms")}>Симптоми</button><button type="button" onClick={() => jumpToSection("medical-treatments")}>Лечения</button><button type="button" onClick={() => jumpToSection("medical-food-diary")}>Хранителен дневник</button><button type="button" onClick={() => jumpToSection("medical-diary-request")}>Поискай дневник</button></nav>
      <article className="roleCard medicalPatient"><header><div><span className="roleEyebrow">3. ДАННИ ЗА ДЕТЕТО</span><h2>{patient.name}</h2></div><div className="patientMeta"><span>Родител: <strong>{patient.parentName}</strong></span><span>Родено: {patient.birthDate}</span></div></header>
        <section id="medical-symptoms" className="medicalReport medicalAnchor"><div className="roleCardHeading"><Activity size={19}/><h3>История на отчетите за симптоми</h3></div>{patient.symptomVersions.length === 0 ? <p className="roleMuted">Няма запазени отчети за симптоми.</p> : patient.symptomVersions.map(version => <article className="medicalHistoryVersion" key={version.versionId}><header><strong>{version.reportDate} · версия {version.versionNumber}</strong><small>Запазен на {new Date(version.savedAt).toLocaleString("bg-BG")}</small></header>{version.symptoms.map((symptom, index) => <div className="medicalSymptom" key={`${symptom.symptomTypeId}-${index}`}><h4>{symptom.symptomName}</h4>{symptom.description && <p>{symptom.description}</p>}{symptom.answers.length > 0 && <dl>{symptom.answers.map(answer => <div key={answer.questionId}><dt>{answer.questionText}</dt><dd>{answer.answerValue}</dd></div>)}</dl>}{symptom.files.length > 0 && <div className="medicalFiles">{symptom.files.map(file => <a key={file.fileId} href={symptomHistoryMedia[file.fileId] || "#"} target="_blank" rel="noreferrer" onClick={event => { if (!symptomHistoryMedia[file.fileId]) event.preventDefault(); }} title={file.fileName}>{file.contentType?.startsWith("video/") ? <video src={symptomHistoryMedia[file.fileId]} controls /> : <img src={symptomHistoryMedia[file.fileId]} alt={file.fileName} />}</a>)}</div>}</div>)}</article>)}</section>
        <section id="medical-treatments" className="medicalReport medicalAnchor"><div className="roleCardHeading"><ClipboardList size={19}/><h3>История на леченията</h3></div>{patient.treatmentVersions.length === 0 ? <p className="roleMuted">Няма запазени отчети за лечения.</p> : patient.treatmentVersions.map(version => <article className="medicalHistoryVersion" key={version.versionId}><header><strong>Версия {version.versionNumber}</strong><small>Запазен на {new Date(version.savedAt).toLocaleString("bg-BG")}</small></header>{version.treatments.map(treatment => <div className="medicalTreatment" key={treatment.treatmentId}><strong>{treatment.treatmentName}</strong>{treatment.treatmentTypeName && <small>{treatment.treatmentTypeName}</small>}{treatment.answers.map(answer => <p key={answer.questionId}><b>{answer.questionText}:</b> {answer.answerValue}</p>)}{treatment.files?.length > 0 && <div className="medicalFiles">{treatment.files.map(file => <a key={file.fileId} href={treatmentHistoryMedia[file.fileId] || "#"} target="_blank" rel="noreferrer" onClick={event => { if (!treatmentHistoryMedia[file.fileId]) event.preventDefault(); }} title={file.fileName}>{file.contentType?.startsWith("video/") ? <video src={treatmentHistoryMedia[file.fileId]} controls /> : <img src={treatmentHistoryMedia[file.fileId]} alt={file.fileName} />}</a>)}</div>}</div>)}</article>)}</section>
        <section id="medical-food-diary" className="medicalReport medicalAnchor"><div className="roleCardHeading"><Utensils size={19}/><h3>Хранителен дневник</h3></div>{patient.foodDiaryEntries.length === 0 ? <p className="roleMuted">Родителят все още не е добавил хранения.</p> : patient.foodDiaryEntries.map(entry => <article className="medicalFoodEntry" key={entry.entryId}><header><div><strong>{entry.mealType}: {entry.foodName}</strong><small>{entry.entryDate} · {entry.mealTime}</small></div></header><dl><div><dt>Количество</dt><dd>{entry.portion || "Не е посочено"}</dd></div><div><dt>Изядено</dt><dd>{entry.amountEaten || "Не е посочено"}</dd></div><div><dt>Нова храна</dt><dd>{entry.isNewFood ? "Да" : "Не"}</dd></div><div><dt>Реакция</dt><dd>{entry.reaction || "Няма"}</dd></div>{entry.symptoms && <div><dt>Симптоми</dt><dd>{entry.symptoms}</dd></div>}</dl>{entry.notes && <p className="roleMuted">Бележки: {entry.notes}</p>}{entry.files?.length > 0 && <div className="medicalFiles">{entry.files.map(file => <a key={file.fileId} href={foodMedia[file.fileId] || "#"} target="_blank" rel="noreferrer" onClick={event => { if (!foodMedia[file.fileId]) event.preventDefault(); }} title={file.fileName}>{file.contentType?.startsWith("video/") ? <video src={foodMedia[file.fileId]} controls /> : <img src={foodMedia[file.fileId]} alt={file.fileName} />}</a>)}</div>}</article>)}</section>
      </article>
      <section id="medical-diary-request" className="roleCard medicalAnchor"><div className="roleCardHeading"><ClipboardList size={20}/><h2>Поискайте хранителен дневник</h2></div><p className="roleMuted">Родителят ще получи известие и ще може да попълни дневника за избраната дата.</p><form className="roleRequestForm" onSubmit={sendDiaryRequest}><label>Дата<input type="date" max={new Date().toLocaleDateString("sv-SE")} value={requestedDate} onChange={event => setRequestedDate(event.target.value)} required /></label><label>Съобщение към родителя (по избор)<input value={requestMessage} maxLength={500} onChange={event => setRequestMessage(event.target.value)} placeholder="Напр. запишете храненията за този ден" /></label><button className="rolePrimary" disabled={requestBusy}>{requestBusy ? "Изпращане…" : "Изпрати известие"}</button></form>{requests.length > 0 && <div className="roleRequestList"><h3>Заявки за дневник</h3>{requests.map(request => <div className="grantRow" key={request.requestId}><div><strong>{request.requestedDate}</strong><small>{request.message || "Хранителен дневник"}</small></div><span className={`requestStatus ${request.status === "Completed" ? "isComplete" : ""}`}>{request.status === "Completed" ? "Попълнен" : "Очаква се"}</span></div>)}</div>}</section>
    </>}
  </main>;
}

export function MedicalAccessPage({ token }) {
  const [available, setAvailable] = useState([]); const [grants, setGrants] = useState([]);
  const [email, setEmail] = useState(""); const [error, setError] = useState(""); const [message, setMessage] = useState("");
  const load = async () => { const [doctors, permissions] = await Promise.all([apiRequest("/api/medical-access/available", { token }), apiRequest("/api/medical-access", { token })]); setAvailable(doctors); setGrants(permissions); };
  useEffect(() => { load().catch(err => setError(err.message)); }, [token]);
  const grant = async event => { event.preventDefault(); setError(""); setMessage(""); try { await apiRequest("/api/medical-access", { method: "POST", token, body: JSON.stringify({ email }) }); setEmail(""); setMessage("Достъпът е предоставен."); await load(); } catch (err) { setError(err.message); } };
  const revoke = async grantId => { setError(""); try { await apiRequest(`/api/medical-access/${grantId}`, { method: "DELETE", token }); await load(); } catch (err) { setError(err.message); } };
  return <main className="rolePage"><header className="rolePageHeader"><span className="roleEyebrow">СПОДЕЛЯНЕ НА ДАННИ</span><h1>Достъп за медицинско лице</h1><p>Предоставяйте и отнемайте достъп до отчетите на децата си.</p></header>
    <section className="roleCard"><h2>Предостави достъп</h2><p className="roleMuted">Въведете имейла, с който медицинското лице влиза в сайта. Ще може да преглежда отчетите за симптоми, лечения и хранителния дневник на децата във вашия профил.</p><form className="roleInlineForm" onSubmit={grant}><input type="email" list="registered-doctors" value={email} onChange={e => setEmail(e.target.value)} placeholder="doctor@example.com" required/><datalist id="registered-doctors">{available.map(person => <option key={person.email} value={person.email}/>)}</datalist><button className="rolePrimary">Предостави достъп</button></form>{error && <p className="roleError" role="alert">{error}</p>}{message && <p className="roleSuccess">{message}</p>}</section>
    <section className="roleCard"><h2>Текущ достъп</h2>{grants.length === 0 ? <p className="roleMuted">Все още няма медицински лица с достъп.</p> : grants.map(grantItem => <div className="grantRow" key={grantItem.grantId}><div><strong>{grantItem.email}</strong><small>Предоставен на {new Date(grantItem.grantedAt).toLocaleString("bg-BG")}</small></div><button type="button" className="roleDanger" onClick={() => revoke(grantItem.grantId)}>Отнеми достъпа</button></div>)}</section>
  </main>;
}

export function ParentNotificationsPage({ token, onOpenDiary, onOpenTreatment }) {
  const [requests, setRequests] = useState([]);
  const [treatmentNotifications, setTreatmentNotifications] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");
  const load = async () => {
    const [diaryRequests, medicalNotes] = await Promise.all([
      apiRequest("/api/parent/food-diary-requests", { token }),
      apiRequest("/api/parent/notifications", { token })
    ]);
    setRequests(diaryRequests);
    setTreatmentNotifications(medicalNotes);
  };
  useEffect(() => { let active = true; load().catch(err => { if (active) setError(err.message); }).finally(() => { if (active) setLoading(false); }); return () => { active = false; }; }, [token]);
  const openTreatment = async notification => {
    setError("");
    try {
      await apiRequest(`/api/parent/notifications/${notification.notificationId}/read`, { method: "POST", token });
      await onOpenTreatment?.(notification);
    } catch (err) { setError(err.message); }
  };
  return <main className="rolePage"><header className="rolePageHeader"><span className="roleEyebrow">ИЗВЕСТИЯ</span><h1>Известия</h1><p>Тук ще виждате заявките за хранителен дневник и препоръките за лечение от медицинските лица, с които сте споделили достъп.</p></header>
    {error && <p className="roleError" role="alert">{error}</p>}{loading && <section className="roleCard">Зареждане на известията…</section>}
    {!loading && requests.length === 0 && treatmentNotifications.length === 0 && <section className="roleEmpty"><ShieldCheck size={28}/><h2>Няма известия</h2><p>Заявките за дневник и препоръките от медицинско лице ще се появят тук.</p></section>}
    {treatmentNotifications.map(notification => <article className={`roleCard parentRequestCard ${notification.readAt ? "" : "isUnread"}`} key={`treatment-${notification.notificationId}`}><div className="parentRequestHeader"><div><span className="roleEyebrow">{notification.readAt ? "ПРЕПОРЪКА ЗА ЛЕЧЕНИЕ" : "НОВА ПРЕПОРЪКА ЗА ЛЕЧЕНИЕ"}</span><h2>{notification.childName}</h2></div><span className="requestStatus">{new Date(notification.createdAt).toLocaleString("bg-BG")}</span></div><p>{notification.message}</p><p>Изпратено от медицинско лице: <strong>{notification.healthcareProfessional}</strong></p><button className="rolePrimary" type="button" onClick={() => openTreatment(notification)}>Прегледай лечението</button></article>)}
    {requests.map(request => <article className="roleCard parentRequestCard" key={`diary-${request.requestId}`}><div className="parentRequestHeader"><div><span className="roleEyebrow">{request.status === "Completed" ? "ИЗПЪЛНЕНО" : "ИЗИСКВА СЕ ДНЕВНИК"}</span><h2>{request.childName} · {request.requestedDate}</h2></div><span className={`requestStatus ${request.status === "Completed" ? "isComplete" : ""}`}>{request.status === "Completed" ? "Попълнен" : "Чака попълване"}</span></div><p>Поискано от медицинско лице: <strong>{request.healthcareProfessional}</strong></p>{request.message && <p className="requestMessage">„{request.message}“</p>}{request.status !== "Completed" && <button className="rolePrimary" type="button" onClick={() => onOpenDiary(request)}>Отвори дневника за {request.requestedDate}</button>}{request.status === "Completed" && request.completedAt && <small>Отбелязано като попълнено: {new Date(request.completedAt).toLocaleString("bg-BG")}</small>}</article>)}
  </main>;
}
