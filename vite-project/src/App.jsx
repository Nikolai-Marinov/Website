
import "./Fon.css";
import React, { useEffect, useState } from "react";
import ReportVersionPage from "./ReportVersionPage.jsx";
import ThirdPage from "./ThirdPage/ThirdPage.jsx";
import Stranica from "./login.jsx";
import SelectionPage from "./izbiraneNaSimptomi.jsx";
import SymptomDetails from "./Details.jsx";
import BabiesPage from "./BabiesPage.jsx";
import ReportHistory from "./ReportHistory.jsx";
import TreatmentSelectionPage from "./lechenie/lechenie.jsx";
import TreatmentDetails from "./lechenie/informaciqZaLechenie.jsx";
import TreatmentHistory from "./lechenie/TreatmentHistory.jsx";
import TreatmentVersionPage from "./lechenie/TreatmentVersionPage.jsx";
import FoodDiaryPage from "./FoodDiaryPage.jsx";
import InformationPage from "./InformationPage.jsx";
import AppNavigation from "./AppNavigation.jsx";
import { ProfilePage, SettingsPage, AboutPage } from "./AccountPages.jsx";
import EmailConfirmationPage from "./EmailConfirmationPage.jsx";
import PasswordSetupPage from "./PasswordSetupPage.jsx";
import { AdminDashboard, MedicalDashboard, MedicalAccessPage, ParentNotificationsPage } from "./RolePages.jsx";
import { apiRequest } from "./api.js";

export default function App() {
  const [currentPage, setCurrentPage] = useState(
    new URLSearchParams(window.location.search).get("passwordSetup") === "1"
      ? "passwordSetup"
      : new URLSearchParams(window.location.search).get("emailConfirmation") === "1"
      ? "emailConfirmation"
      : window.location.pathname === "/report-view"
      ? "reportView"
      : window.location.pathname === "/treatment-report-view"
        ? "treatmentVersion"
        : sessionStorage.getItem("accessToken") ? "babyList" : "login"
);
  const [selectedIds, setSelectedIds] = useState([]);
  const [medicalTreatmentFlow, setMedicalTreatmentFlow] = useState(false);
  const [parent, setParent] = useState(() => {
    const accessToken = sessionStorage.getItem("accessToken");
    return accessToken ? { accessToken, email: sessionStorage.getItem("parentEmail") || "" } : null;
  });
  const [accountReady, setAccountReady] = useState(() => !sessionStorage.getItem("accessToken"));
  const [siteSettings, setSiteSettings] = useState(() => {
    try {
      return { compact: false, reduceMotion: false, ...JSON.parse(localStorage.getItem("siteSettings") || "{}") };
    } catch { return { compact: false, reduceMotion: false }; }
  });
  const [numberOfChildren, setNumberOfChildren] = useState(1);

  const [savedChildren, setSavedChildren] = useState([]);
  const [currentChildIndex, setCurrentChildIndex] = useState(0);
  const [historyChild, setHistoryChild] = useState(null);
  const [treatmentChild, setTreatmentChild] = useState(null);
  const [foodDiaryChild, setFoodDiaryChild] = useState(null);
  const [foodDiaryDate, setFoodDiaryDate] = useState(null);
  const [treatmentVersionId] = useState(() => {
    const id = new URLSearchParams(window.location.search).get("versionId");
    return id ? Number(id) : null;
  });

  useEffect(() => {
    localStorage.setItem("siteSettings", JSON.stringify(siteSettings));
    document.documentElement.dataset.compact = String(siteSettings.compact);
    document.documentElement.dataset.reduceMotion = String(siteSettings.reduceMotion);
  }, [siteSettings]);

  useEffect(() => {
    const accessToken = parent?.accessToken;
    if (!accessToken) { setAccountReady(true); return undefined; }
    let active = true;
    setAccountReady(false);
    apiRequest("/api/account/me", { token: accessToken }).then(account => {
      if (!active) return;
      setParent(current => current?.accessToken === accessToken ? { ...current, ...account } : current);
      setAccountReady(true);
      setCurrentPage(current => {
        if (current !== "babyList") return current;
        if (account.roles.includes("Admin")) return "adminDashboard";
        if (account.roles.includes("HealthcareProfessional")) return "medicalDashboard";
        return "babyList";
      });
    }).catch(error => {
      console.error("Unable to load account role:", error);
      if (!active) return;
      sessionStorage.removeItem("accessToken");
      sessionStorage.removeItem("parentEmail");
      setParent(null);
      setCurrentPage("login");
      setAccountReady(true);
    });
    return () => { active = false; };
  }, [parent?.accessToken]);

  const signOut = () => {
    sessionStorage.removeItem("accessToken");
    sessionStorage.removeItem("parentEmail");
    setParent(null);
    setCurrentPage("login");
  };

  const authenticated = Boolean(parent?.accessToken || sessionStorage.getItem("accessToken"));

  return (
    <div className="App">
      {authenticated && accountReady && !["reportView", "treatmentVersion"].includes(currentPage) && (
        <AppNavigation
          currentPage={currentPage}
          email={parent?.email || ""}
          displayName={parent?.displayName || ""}
          role={parent?.roles?.includes("Admin") ? "Admin" : parent?.roles?.includes("HealthcareProfessional") ? "HealthcareProfessional" : "Parent"}
          token={parent?.accessToken}
          onNavigate={setCurrentPage}
          onSignOut={signOut}
        />
      )}
      {currentPage === "reportView" && (
  <ReportVersionPage />
)}

      {currentPage === "emailConfirmation" && (
        <EmailConfirmationPage onDone={() => setCurrentPage("login")} />
      )}

      {currentPage === "passwordSetup" && (
        <PasswordSetupPage onDone={() => setCurrentPage("login")} />
      )}
    
      {currentPage === "login" && (
  <Stranica
    onSignInClick={(parentData) => {
      setParent(parentData);
      setCurrentPage("babyList");
    }}
  />
)}

      {accountReady && currentPage === "babyList" && (
        <BabiesPage
          token={parent?.accessToken}
          onSelectBaby={(baby) => {
            setSavedChildren([baby]);
            setCurrentChildIndex(0);
            setSelectedIds([]);
            setCurrentPage("selection");
          }}
          onSelectTreatment={(child) => {
            setSavedChildren([child]);
            setCurrentChildIndex(0);
            setSelectedIds([]);
            setCurrentPage("treatmentSelection");
          }}
          onViewTreatments={(child) => {
            setTreatmentChild(child);
            setCurrentPage("treatmentHistory");
          }}
          onViewHistory={(baby) => {
            setHistoryChild(baby);
            setCurrentPage("history");
          }}
          onOpenFoodDiary={(baby) => {
            setFoodDiaryChild(baby);
            setFoodDiaryDate(null);
            setCurrentPage("foodDiary");
          }}
          onAddBaby={() => {
            setNumberOfChildren(1);
            setCurrentPage("childRegistration");
          }}
        />
      )}

      {accountReady && currentPage === "profile" && authenticated && (
        <ProfilePage email={parent?.email || ""} displayName={parent?.displayName} role={parent?.roles?.includes("HealthcareProfessional") ? "HealthcareProfessional" : parent?.roles?.includes("Admin") ? "Admin" : "Parent"} token={parent?.accessToken} onGoHome={() => setCurrentPage("babyList")} onDisplayNameChange={displayName => setParent(current => ({ ...current, displayName }))} />
      )}

      {accountReady && currentPage === "settings" && authenticated && (
        <SettingsPage settings={siteSettings} onChange={setSiteSettings} />
      )}

      {accountReady && currentPage === "about" && authenticated && <AboutPage />}

      {accountReady && currentPage === "information" && authenticated && <InformationPage token={parent?.accessToken} role={parent?.roles?.includes("Admin") ? "Admin" : parent?.roles?.includes("HealthcareProfessional") ? "HealthcareProfessional" : "Parent"} />}

      {accountReady && currentPage === "adminDashboard" && parent?.roles?.includes("Admin") && (
        <AdminDashboard token={parent.accessToken} />
      )}

      {accountReady && currentPage === "medicalDashboard" && parent?.roles?.includes("HealthcareProfessional") && (
        <MedicalDashboard token={parent.accessToken} onPrescribeTreatment={child => {
          setSavedChildren([child]);
          setCurrentChildIndex(0);
          setSelectedIds([]);
          setMedicalTreatmentFlow(true);
          setCurrentPage("treatmentSelection");
        }} />
      )}

      {accountReady && currentPage === "medicalAccess" && parent?.roles?.includes("Parent") && (
        <MedicalAccessPage token={parent.accessToken} />
      )}

      {accountReady && currentPage === "notifications" && parent?.roles?.includes("Parent") && (
        <ParentNotificationsPage token={parent.accessToken} onOpenDiary={request => {
          setFoodDiaryChild({ babyId: request.babyId, name: request.childName });
          setFoodDiaryDate(request.requestedDate);
          setCurrentPage("foodDiary");
        }} onOpenTreatment={notification => {
          setTreatmentChild({ babyId: notification.babyId, name: notification.childName });
          setCurrentPage("treatmentHistory");
        }} />
      )}


      {accountReady && currentPage === "childRegistration" && (
        <ThirdPage
          numChildren={numberOfChildren}
          token={parent?.accessToken}
          onBack={() => setCurrentPage("babyList")}
          onSaved={() => {
            setCurrentPage("babyList");
          }}
        />
      )}

      {accountReady && currentPage === "selection" && savedChildren[currentChildIndex] && (
        <SelectionPage
          key={savedChildren[currentChildIndex].babyId}
          babyId={savedChildren[currentChildIndex].babyId}
          child={savedChildren[currentChildIndex]}
          onBack={() => setCurrentPage("babyList")}
          onStart={(ids) => {
            setSelectedIds(ids);
            setCurrentPage("details");
          }}
        />
      )}

      {accountReady && currentPage === "details" && savedChildren[currentChildIndex] && (
        <SymptomDetails
          key={savedChildren[currentChildIndex].babyId}
          babyId={savedChildren[currentChildIndex].babyId}
          child={savedChildren[currentChildIndex]}
          selectedIds={selectedIds}
          onBack={() => setCurrentPage("selection")}
          onFinish={() => {
            if (currentChildIndex < savedChildren.length - 1) {
              setCurrentChildIndex((index) => index + 1);
              setSelectedIds([]);
              setCurrentPage("selection");
            } else {
              setCurrentPage("babyList");
            }
          }}
        />
      )}

      {accountReady && currentPage === "treatmentSelection" && savedChildren[currentChildIndex] && (
        <TreatmentSelectionPage
          key={savedChildren[currentChildIndex].babyId}
          child={savedChildren[currentChildIndex]}
          medicalMode={medicalTreatmentFlow}
          onBack={() => setCurrentPage(medicalTreatmentFlow ? "medicalDashboard" : "babyList")}
          onStart={(ids) => {
            setSelectedIds(ids);
            setCurrentPage("treatmentDetails");
          }}
        />
      )}

      {accountReady && currentPage === "treatmentDetails" && savedChildren[currentChildIndex] && (
        <TreatmentDetails
          key={savedChildren[currentChildIndex].babyId}
          child={savedChildren[currentChildIndex]}
          selectedIds={selectedIds}
          medicalMode={medicalTreatmentFlow}
          onBack={() => setCurrentPage("treatmentSelection")}
          onFinish={() => {
            if (medicalTreatmentFlow) {
              setMedicalTreatmentFlow(false);
              setCurrentPage("medicalDashboard");
            } else setCurrentPage("babyList");
          }}
        />
      )}

      {accountReady && currentPage === "treatmentHistory" && treatmentChild && (
        <TreatmentHistory
          child={treatmentChild}
          onBack={() => setCurrentPage("babyList")}
          onOpenVersion={(versionId) => {
            const newTab = window.open(
              `/treatment-report-view?versionId=${versionId}`,
              "_blank"
            );
            if (!newTab) {
              alert("Разрешете изскачащите прозорци за този сайт.");
            }
          }}
        />
      )}

      {currentPage === "treatmentVersion" && treatmentVersionId && (
        <TreatmentVersionPage
          child={treatmentChild}
          versionId={treatmentVersionId}
        />
      )}

      {currentPage === "history" && historyChild && (
        <ReportHistory
          babyId={historyChild.babyId}
          child={historyChild}
          token={parent?.accessToken}
          onBack={() => setCurrentPage("babyList")}
        />
      )}

      {accountReady && currentPage === "foodDiary" && foodDiaryChild && (
        <FoodDiaryPage
          child={foodDiaryChild}
          token={parent?.accessToken}
          initialDate={foodDiaryDate}
          canFulfillRequests={parent?.roles?.includes("Parent")}
          onBack={() => setCurrentPage("babyList")}
        />
      )}
    </div>
  );
}
