
import "./Fon.css";
import React, { useState } from "react";
import ReportVersionPage from "./ReportVersionPage.jsx";
import RegisterPage from "./RegisterPage.jsx";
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

export default function App() {
  const [currentPage, setCurrentPage] = useState(
    window.location.pathname === "/report-view"
      ? "reportView"
      : window.location.pathname === "/treatment-report-view"
        ? "treatmentVersion"
        : "login"
);
  const [selectedIds, setSelectedIds] = useState([]);
  const [parent, setParent] = useState(null);
  const [numberOfChildren, setNumberOfChildren] = useState(1);

  const [savedChildren, setSavedChildren] = useState([]);
  const [currentChildIndex, setCurrentChildIndex] = useState(0);
  const [historyChild, setHistoryChild] = useState(null);
  const [treatmentChild, setTreatmentChild] = useState(null);
  const [foodDiaryChild, setFoodDiaryChild] = useState(null);
  const [treatmentVersionId] = useState(() => {
    const id = new URLSearchParams(window.location.search).get("versionId");
    return id ? Number(id) : null;
  });

  return (
    <div className="App">
      {currentPage === "reportView" && (
  <ReportVersionPage />
)}
    
      {currentPage === "login" && (
  <Stranica
    onSignUpClick={() => setCurrentPage("register")}
    onSignInClick={(parentData) => {
      setParent(parentData);
      setCurrentPage("babyList");
    }}
  />
)}

{currentPage === "register" && (
  <RegisterPage
    onBack={() => setCurrentPage("login")}
    onRegisterSuccess={(parentData) => {
      setParent(parentData);
      setNumberOfChildren(1);
      setCurrentPage("childRegistration");
    }}
  />
)}

      {currentPage === "babyList" && (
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
            setCurrentPage("foodDiary");
          }}
          onAddBaby={() => {
            setNumberOfChildren(1);
            setCurrentPage("childRegistration");
          }}
        />
      )}


      {currentPage === "childRegistration" && (
        <ThirdPage
          numChildren={numberOfChildren}
          token={parent?.accessToken}
          onBack={() => setCurrentPage("babyList")}
          onSaved={() => {
            setCurrentPage("babyList");
          }}
        />
      )}

      {currentPage === "selection" && savedChildren[currentChildIndex] && (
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

      {currentPage === "details" && savedChildren[currentChildIndex] && (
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

      {currentPage === "treatmentSelection" && savedChildren[currentChildIndex] && (
        <TreatmentSelectionPage
          key={savedChildren[currentChildIndex].babyId}
          child={savedChildren[currentChildIndex]}
          onBack={() => setCurrentPage("babyList")}
          onStart={(ids) => {
            setSelectedIds(ids);
            setCurrentPage("treatmentDetails");
          }}
        />
      )}

      {currentPage === "treatmentDetails" && savedChildren[currentChildIndex] && (
        <TreatmentDetails
          key={savedChildren[currentChildIndex].babyId}
          child={savedChildren[currentChildIndex]}
          selectedIds={selectedIds}
          onBack={() => setCurrentPage("treatmentSelection")}
          onFinish={() => {
            setCurrentPage("babyList");
          }}
        />
      )}

      {currentPage === "treatmentHistory" && treatmentChild && (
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

      {currentPage === "foodDiary" && foodDiaryChild && (
        <FoodDiaryPage
          child={foodDiaryChild}
          token={parent?.accessToken}
          onBack={() => setCurrentPage("babyList")}
        />
      )}
    </div>
  );
}
