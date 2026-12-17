const API_BASE_URL = "http://localhost:5000/api/EventLog";

function getAuthHeaders() {
  const token = localStorage.getItem("token");
  return {
    Authorization: `Bearer ${token}`,
    "Content-Type": "application/json",
  };
}

function getFilterParams() {
  const params = new URLSearchParams({ status: "archived" });
  const date = document.getElementById("filterDate").value;
  const away = document.getElementById("filterAway").value.trim();
  const verseny = document.getElementById("filterVerseny").value.trim();

  if (date) params.set("matchtime", date);
  if (away) params.set("awayteam", away);
  if (verseny) params.set("competitionName", verseny);
  return params;
}

function vanSzures() {
  const params = getFilterParams();
  return params.has("matchtime") || params.has("awayteam") || params.has("competitionName");
}

async function betoltes() {
  const kontener = document.getElementById("listaKontener");
  if (!kontener) return;

  try {
    const response = await fetch(`${API_BASE_URL}/search?${getFilterParams()}`, {
      method: "GET",
      headers: getAuthHeaders(),
    });

    if (!response.ok) {
      throw new Error("Nem sikerült az adatok lekérése.");
    }

    const naplok = await response.json();
    const role = localStorage.getItem("userRole") || "felhasznalo";

    if (naplok.length === 0) {
      kontener.innerHTML =
        '<p style="text-align:center; color:#999; margin-top:50px;">' +
        (vanSzures() ? "Nincs a keresésnek megfelelő eseménynapló." : "Nincs archivált eseménynapló.") +
        "</p>";
      return;
    }

    kontener.innerHTML = naplok
      .map(function (n) {
        const cim = `${n.competitionName}: ${n.homeTeam} - ${n.awayTeam}`;
        const datum = n.matchTime
          ? new Date(n.matchTime).toLocaleDateString("hu-HU")
          : "Nincs dátum";

        const vegeredmeny = n.finalResult ? n.finalResult : "-";

        return `
                <div class="log-item" data-log-id="${n.eventLogid}">
                    <div style="display: flex; flex-direction: column; flex-grow: 1;">
                        <span class="teams-name">${cim}</span>
                        <div style="display: flex; gap: 15px; align-items: center; margin-top: 4px;">
                            <small style="color: #999;">${datum}</small>
                            <span style="color: #006a32; font-weight: bold; font-size: 0.9em;">Eredmény: ${vegeredmeny}</span>
                        </div>
                    </div>
                    <div style="display: flex; align-items: center; gap: 15px;" class="actions">
                        <button class="export-pdf-btn" data-export-id="${n.eventLogid}" style="background:none; border:none; color:#006a32; cursor:pointer;" title="Letöltés PDF">
                            <svg width="22" height="22" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><path d="M21 15v4a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2v-4"></path><polyline points="7 10 12 15 17 10"></polyline><line x1="12" y1="15" x2="12" y2="3"></line></svg>
                        </button>
                        ${
                          role === "admin"
                            ? `
                            <button class="delete-log-btn" data-delete-id="${n.eventLogid}" style="background:none; border:none; color:#ff0000; cursor:pointer;" title="Törlés">
                                <svg width="22" height="22" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><polyline points="3 6 5 6 21 6"></polyline><path d="M19 6v14a2 2 0 0 1-2 2H7a2 2 0 0 1-2-2V6m3 0V4a2 2 0 0 1 2-2h4a2 2 0 0 1 2 2v2"></path></svg>
                            </button>`
                            : ""
                        }
                    </div>
                </div>`;
      })
      .join("");
  } catch (error) {
    console.error("Hiba:", error);
    kontener.innerHTML =
      '<p style="text-align:center; color:red;">Hiba történt a szerverrel való kapcsolódáskor.</p>';
  }
}

async function torles(id) {
  if (
    !window.confirm(
      "Biztosan véglegesen törölni akarod ezt az archivált naplót?",
    )
  )
    return;

  try {
    const response = await fetch(`${API_BASE_URL}/${id}`, {
      method: "DELETE",
      headers: getAuthHeaders(),
    });

    if (response.ok) {
      betoltes();
    } else {
      alert("Hiba történt a törlés során. Lehet, hogy nincs jogosultságod?");
    }
  } catch (error) {
    console.error("Hiba törléskor:", error);
  }
}

async function exportToPDF(id) {
  if (!window.jspdf) return;

  try {
    const response = await fetch(`${API_BASE_URL}/${id}`, {
      method: "GET",
      headers: getAuthHeaders(),
    });
    if (!response.ok) {
      throw new Error("A napló lekérése sikertelen: " + response.status);
    }
    const adat = await response.json();

    await exportEventLogToPDF(adat, {
      title: "ESEMÉNYNAPLÓ - ARCHIVÁLT",
      fileName: `ETO_Naplo_${id}.pdf`,
    });
  } catch (error) {
    console.error("Hiba az exportáláskor:", error);
    alert("Hiba a PDF generálása közben.");
  }
}

let keresesIdozito;
function kesleltetettKereses() {
  clearTimeout(keresesIdozito);
  keresesIdozito = setTimeout(betoltes, 300);
}

function setupSidebar(role) {
  const roleDisplay = document.getElementById("displayRole");
  if (roleDisplay) {
    roleDisplay.innerText = role === "admin" ? "Adminisztrátor" : "Felhasználó";
  }

  const currentPage =
    window.location.pathname.split("/").pop() || "dashboard.html";
  const navMap = {
    "dashboard.html": "nav-dashboard",
    "uj-naplo.html": "nav-uj-naplo",
    "aktiv.html": "nav-aktiv",
    "archivalt.html": "nav-archivalt",
  };

  const activeId = navMap[currentPage];
  if (activeId) {
    document.getElementById(activeId)?.classList.add("active");
  }
}

document.addEventListener("DOMContentLoaded", function () {
  var role = localStorage.getItem("userRole") || "felhasznalo";
  var kontener = document.getElementById("listaKontener");

  setupSidebar(role);
  betoltes();
  ["filterDate", "filterAway", "filterVerseny"].forEach(function (id) {
    var el = document.getElementById(id);
    if (el) el.addEventListener("input", kesleltetettKereses);
  });

  if (kontener) {
    kontener.addEventListener("click", (event) => {
      const logItem = event.target.closest(".log-item");
      if (!logItem) return;

      const id = logItem.getAttribute("data-log-id");

      if (event.target.closest(".export-pdf-btn")) {
        exportToPDF(id);
      } else if (event.target.closest(".delete-log-btn")) {
        torles(id);
      } else {
        window.location.href = `megtekintes.html?id=${id}`;
      }
    });
  }
});
