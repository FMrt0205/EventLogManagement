function updateDashboardSidebar(role) {
  var adminLinkContainer = document.getElementById("adminOnlyLink");
  var currentPage =
    window.location.pathname.split("/").pop() || "dashboard.html";

  if (adminLinkContainer) {
    adminLinkContainer.innerHTML = "";
  }

  var navMap = {
    "dashboard.html": "nav-dashboard",
    "uj-naplo.html": "nav-uj-naplo",
    "uj-naplo-tabla.html": "nav-uj-naplo",
    "aktiv.html": "nav-aktiv",
    "archivalt.html": "nav-archivalt",
    "settings.html": "nav-settings",
  };

  var activeId = navMap[currentPage];
  if (activeId) {
    var activeElement = document.getElementById(activeId);
    if (activeElement) {
      activeElement.classList.add("active");
    }
  }
}

async function betoltMeccsek() {
  const token = localStorage.getItem("token");
  const kontener = document.querySelector(".content-page");
  if (!kontener) return;

  try {
    const response = await fetch(
      "http://localhost:5000/api/EventLog/eventlogs?status=upcoming",
      {
        headers: { Authorization: `Bearer ${token}` },
      },
    );

    if (!response.ok) return;

    const naplok = await response.json();

    document.querySelectorAll(".match-card").forEach((card) => card.remove());

    if (naplok.length === 0) {
      kontener.insertAdjacentHTML(
        "beforeend",
        '<p style="text-align:center; color:#999;">Nincsenek közelgő meccsek.</p>',
      );
      return;
    }

    naplok.forEach(function (naplo) {
      var datum = naplo.matchTime
        ? new Date(naplo.matchTime).toLocaleString("hu-HU")
        : "Nincs dátum";
      var cim = naplo.homeTeam + " vs " + naplo.awayTeam;

      kontener.insertAdjacentHTML(
        "beforeend",
        `
                <div class="match-card">
                    <div class="match-teams">${cim}</div>
                    <div class="match-time">${datum}</div>
                </div>
            `,
      );
    });
  } catch (error) {
    console.error("Hiba a meccsek betöltésekor:", error);
  }
}

document.addEventListener("DOMContentLoaded", function () {
  const token = localStorage.getItem("token");
  if (!token) {
    window.location.href = "../index.html";
    return;
  }

  var role = localStorage.getItem("userRole") || "felhasznalo";
  var roleDisplay = document.getElementById("displayRole");
  var welcomeText = document.getElementById("welcomeText");

  if (roleDisplay) {
    roleDisplay.innerText = role === "admin" ? "Adminisztrátor" : "Felhasználó";
  }

  updateDashboardSidebar(role);

  if (welcomeText) {
    var userName = localStorage.getItem("userName") || "Név XY";
    welcomeText.innerText = "Üdvözlünk, " + userName + "!";
  }

  betoltMeccsek();
});
