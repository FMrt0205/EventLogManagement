const API_BASE_URL = "http://localhost:5000/api/EventLog";

function getAuthHeaders() {
  const token = localStorage.getItem("token");
  return {
    Authorization: `Bearer ${token}`,
    "Content-Type": "application/json",
  };
}

function setupSidebar(role) {
  var roleDisplay = document.getElementById("displayRole");
  var currentPage =
    window.location.pathname.split("/").pop() || "dashboard.html";

  if (roleDisplay) {
    roleDisplay.innerText =
      role.toLowerCase() === "admin" ? "Adminisztrátor" : "Felhasználó";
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
    if (activeElement) activeElement.classList.add("active");
  }
}

function getFilterParams() {
  var params = new URLSearchParams({ status: "active" });
  var date = document.getElementById("filterDate").value;
  var away = document.getElementById("filterAway").value.trim();
  var verseny = document.getElementById("filterVerseny").value.trim();

  if (date) params.set("matchtime", date);
  if (away) params.set("awayteam", away);
  if (verseny) params.set("competitionName", verseny);
  return params;
}

function vanSzures() {
  var params = getFilterParams();
  return params.has("matchtime") || params.has("awayteam") || params.has("competitionName");
}

async function getNaplok() {
  try {
    const response = await fetch(`${API_BASE_URL}/search?${getFilterParams()}`, {
      headers: getAuthHeaders(),
    });

    if (response.status === 401) {
      window.location.href = "../index.html";
      return [];
    }

    if (!response.ok) throw new Error("Hiba a lekérdezés során");
    return await response.json();
  } catch (error) {
    console.error("Fetch hiba:", error);
    return [];
  }
}

async function betoltes() {
  var kontener = document.getElementById("logList");
  if (!kontener) return;

  var naplok = await getNaplok();

  if (naplok.length === 0) {
    kontener.innerHTML =
      '<p style="text-align:center; color:#999; margin-top:50px;">' +
      (vanSzures() ? "Nincs a keresésnek megfelelő eseménynapló." : "Nincs aktív eseménynapló.") +
      "</p>";
    return;
  }

  kontener.innerHTML = naplok
    .map(function (n) {
      var home = n.homeTeam || n.HomeTeam || "";
      var away = n.awayTeam || n.AwayTeam || "";
      var comp = n.competitionName || n.CompetitionName || "";
      var id = n.eventLogid || n.EventLogid;
      var matchTime = n.matchTime || n.MatchTime;
      var finalResults =
        n.finalResults || n.FinalResults || n.FinalResult || "";
      var statusId = n.statusid || n.Statusid || n.statusId || 0;

      var varFigyelmeztetés = statusId === 4;
      var cim = `${comp}: ${home} - ${away}`;
      var datum = matchTime
        ? new Date(matchTime).toLocaleString("hu-HU")
        : "Nincs dátum";

      var warningIcon = varFigyelmeztetés
        ? `<span title="Adatkitöltésre vár!" style="color: #e67e22; margin-right: 10px; font-size: 1.2rem; cursor:help;">⚠️</span>`
        : "";

      var extraStyle = varFigyelmeztetés
        ? "border-left: 5px solid #e67e22; background-color: #fffaf5;"
        : "";

      return `
        <div class="log-item ${varFigyelmeztetés ? "waiting-archive" : ""}" 
             data-log-id="${id}"
             style="${extraStyle}">
            <div style="display: flex; align-items: center;">
                ${warningIcon}
                <div style="display: flex; flex-direction: column;">
                    <span class="teams-name">${cim} ${finalResults ? `<strong>(${finalResults})</strong>` : ""}</span>
                    <small style="color: #999;">${datum}</small>
                    ${varFigyelmeztetés ? `<small style="color: #e67e22; margin-top: 3px;">Adatkitöltésre vár – kérlek szerkeszd meg!</small>` : ""}
                </div>
            </div>
            <div style="display: flex; align-items: center; gap: 15px;" class="actions">
                <button class="edit-log-btn" data-edit-id="${id}" style="background:none; border:none; color:#666; cursor:pointer;" title="Szerkesztés">
                    <svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><path d="M17 3a2.828 2.828 0 1 1 4 4L7.5 20.5 2 22l1.5-5.5L17 3z"></path></svg>
                </button>
                <button class="archive-log-btn" data-archive-id="${id}"
                    style="background:none; border:none; color:${varFigyelmeztetés ? "#ccc" : "var(--eto-zold)"}; cursor:${varFigyelmeztetés ? "not-allowed" : "pointer"};"
                    title="${varFigyelmeztetés ? "Töltsd ki a hiányzó adatokat!" : "Véglegesítés / Archiválás"}"
                    ${varFigyelmeztetés ? "disabled" : ""}>
                    <svg width="22" height="22" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round"><polyline points="20 6 9 17 4 12"></polyline></svg>
                </button>
                <button class="delete-log-btn" data-delete-id="${id}" style="background:none; border:none; color:#ff0000; cursor:pointer;" title="Törlés">
                    <svg width="22" height="22" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2">
                        <polyline points="3 6 5 6 21 6"></polyline>
                        <path d="M19 6v14a2 2 0 0 1-2 2H7a2 2 0 0 1-2-2V6m3 0V4a2 2 0 0 1 2-2h4a2 2 0 0 1 2 2v2"></path>
                    </svg>
                </button>
            </div>
        </div>`;
    })
    .join("");
}

async function archivalas(id) {
  showModal(
    "Biztosan véglegesíteni és archiválni akarod ezt a naplót?",
    async function () {
      try {
        const putRes = await fetch(`${API_BASE_URL}/${id}/archive`, {
          method: "PUT",
          headers: getAuthHeaders(),
        });

        if (putRes.ok) {
          showToast("Sikeresen archiválva!", "siker");
          betoltes();
        } else {
          const hiba = await putRes.text();
          showToast("Hiba: " + hiba, "hiba");
          betoltes();
        }
      } catch (err) {
        showToast("Hálózati hiba történt az archiválás során.", "hiba");
      }
    },
  );
}

async function torles(id) {
  showModal(
    "Biztosan törölni akarod? Ez a művelet nem visszavonható!",
    async function () {
      try {
        const response = await fetch(`${API_BASE_URL}/${id}`, {
          method: "DELETE",
          headers: getAuthHeaders(),
        });

        if (response.ok) {
          showToast("Sikeresen törölve!", "siker");
          betoltes();
        } else {
          const hiba = await response.text();
          showToast("Törlés sikertelen: " + hiba, "hiba");
        }
      } catch (err) {
        showToast("Hálózati hiba a törlés közben.", "hiba");
      }
    },
  );
}

var keresesIdozito;
function kesleltetettKereses() {
  clearTimeout(keresesIdozito);
  keresesIdozito = setTimeout(betoltes, 300);
}

document.addEventListener("DOMContentLoaded", function () {
  var role = localStorage.getItem("userRole") || "felhasznalo";
  var logList = document.getElementById("logList");

  setupSidebar(role);
  betoltes();

  ["filterDate", "filterAway", "filterVerseny"].forEach(function (id) {
    var el = document.getElementById(id);
    if (el) el.addEventListener("input", kesleltetettKereses);
  });

  if (logList) {
    logList.addEventListener("click", function (event) {
      var editBtn = event.target.closest(".edit-log-btn");
      var archiveBtn = event.target.closest(".archive-log-btn");
      var deleteBtn = event.target.closest(".delete-log-btn");

      if (editBtn) {
        window.location.href =
          "uj-naplo.html?id=" + editBtn.getAttribute("data-edit-id");
        return;
      }
      if (archiveBtn && !archiveBtn.disabled) {
        archivalas(Number(archiveBtn.getAttribute("data-archive-id")));
        return;
      }
      if (deleteBtn) {
        torles(Number(deleteBtn.getAttribute("data-delete-id")));
        return;
      }

      var row = event.target.closest(".log-item");
      if (row && !event.target.closest(".actions")) {
        window.location.href =
          "megtekintes.html?id=" + row.getAttribute("data-log-id");
      }
    });
  }
});
