import React, { useEffect, useState } from "react";
import { Home, UserRound, Settings, CircleHelp, LogOut, HeartPulse, ShieldCheck, Bell, Info } from "lucide-react";
import { apiRequest } from "./api.js";
import "./AppNavigation.css";
import "./AppNavBadge.css";

const items = [
  { id: "babyList", label: "Начало", Icon: Home },
  { id: "profile", label: "Профил", Icon: UserRound },
  { id: "settings", label: "Настройки", Icon: Settings },
  { id: "about", label: "За проекта", Icon: CircleHelp },
  { id: "information", label: "Информация", Icon: Info },
];

export default function AppNavigation({ currentPage, email, displayName, role, token, onNavigate, onSignOut }) {
  const [pendingNotifications, setPendingNotifications] = useState(0);
  useEffect(() => {
    if (role !== "Parent" || !token) { setPendingNotifications(0); return undefined; }
    let active = true;
    const refresh = () => Promise.all([
      apiRequest("/api/parent/food-diary-requests", { token }),
      apiRequest("/api/parent/notifications", { token })
    ]).then(([requests, medicalNotes]) => {
      if (active) setPendingNotifications(
        requests.filter(item => item.status === "Pending").length +
        medicalNotes.filter(item => !item.readAt).length
      );
    }).catch(() => { if (active) setPendingNotifications(0); });
    refresh();
    const timer = window.setInterval(refresh, 30000);
    return () => { active = false; window.clearInterval(timer); };
  }, [role, token]);
  const homeId = role === "Admin" ? "adminDashboard" : role === "HealthcareProfessional" ? "medicalDashboard" : "babyList";
  const roleItems = role === "Admin"
    ? [{ id: homeId, label: "Администрация", Icon: Settings }, { id: "babyList", label: "Деца", Icon: Home }, ...items.slice(1)]
    : role === "HealthcareProfessional"
      ? [{ id: homeId, label: "Медицински портал", Icon: HeartPulse }, ...items.filter(item => ["profile", "settings", "about", "information"].includes(item.id))]
      : [...items.slice(0, 2), { id: "medicalAccess", label: "Достъп за лекар", Icon: ShieldCheck }, { id: "notifications", label: "Известия", Icon: Bell }, ...items.slice(2)];
  const activePage = ["babyList", "profile", "settings", "about", "information"].includes(currentPage)
    ? currentPage
    : currentPage === "medicalAccess" ? "medicalAccess" : homeId;
  const accountLabel = role === "Parent" ? (displayName || email) : email;
  const firstName = accountLabel?.split("@")[0] || "Профил";

  return (
    <header className="appNavShell">
      <div className="appNavBrand" aria-label="Детско здраве">
        <span className="appNavMark"><HeartPulse size={21} /></span>
        <span><strong>Детско здраве</strong><small>Грижа и проследяване</small></span>
      </div>
      <nav className="appNavLinks" aria-label="Главна навигация">
        {roleItems.map(({ id, label, Icon }) => (
          <button key={id} type="button" className={`appNavLink ${activePage === id ? "isActive" : ""}`} aria-current={activePage === id ? "page" : undefined} onClick={() => onNavigate(id)}>
            <Icon size={18} strokeWidth={1.9} /><span>{label}</span>{id === "notifications" && pendingNotifications > 0 && <b className="appNavBadge">{pendingNotifications > 9 ? "9+" : pendingNotifications}</b>}
          </button>
        ))}
      </nav>
      <div className="appNavAccount">
        <span className="appNavAvatar" aria-hidden="true">{firstName.slice(0, 1).toLocaleUpperCase("bg-BG")}</span>
        <span className="appNavEmail" title={accountLabel}>{accountLabel || firstName}</span>
        <button type="button" className="appNavSignOut" onClick={onSignOut} title="Изход" aria-label="Изход"><LogOut size={18} /><span>Изход</span></button>
      </div>
    </header>
  );
}
