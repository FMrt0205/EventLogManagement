function setupSidebar(role) {
  var roleDisplay = document.getElementById("displayRole");
  var adminLinkContainer = document.getElementById("adminOnlyLink");
  var currentPage =
    window.location.pathname.split("/").pop() || "dashboard.html";

  if (roleDisplay) {
    roleDisplay.innerText = role === "admin" ? "Adminisztrátor" : "Felhasználó";
  }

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
    if (activeElement) activeElement.classList.add("active");
  }
}

function ujSor() {
  var tbody = document.querySelector("#naploTable tbody");
  if (!tbody) return;

  var tr = document.createElement("tr");
  tr.innerHTML =
    '<td class="ssz"></td>' +
    '<td><input type="text" placeholder="00:00" class="t-idopont" style="text-align: center;" oninput="formatIdopont(this)"></td>' +
    '<td><input type="text" placeholder="Bejelentő"></td>' +
    '<td><input type="text" placeholder="Esemény..."></td>' +
    '<td><input type="text" placeholder="Intézkedő"></td>' +
    '<td><input type="text" placeholder="Eredmény..." class="t-eredmeny"></td>' +
    "<td>" +
    torlesGombHTML() +
    "</td>";
  tbody.appendChild(tr);
  frissitSorszamok();
}

function torlesGombHTML() {
  return `<button type="button" class="delete-row-btn" title="Sor törlése" style="background:none; border:none; color:#ff0000; cursor:pointer; padding:4px;">
        <svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2">
            <polyline points="3 6 5 6 21 6"></polyline>
            <path d="M19 6v14a2 2 0 0 1-2 2H7a2 2 0 0 1-2-2V6m3 0V4a2 2 0 0 1 2-2h4a2 2 0 0 1 2 2v2"></path>
        </svg>
    </button>`;
}

function frissitSorszamok() {
  var tbody = document.querySelector("#naploTable tbody");
  if (!tbody) return;
  Array.from(tbody.rows).forEach(function (tr, index) {
    var ssz = tr.querySelector(".ssz");
    if (ssz) ssz.innerText = index + 1 + ".";
  });
}

async function torlesSor(tr) {
  const rowId = tr.getAttribute("data-id");

  if (rowId) {
    showModal("Ez a művelet nem visszavonható!", async function () {
      const token = localStorage.getItem("token");
      try {
        const response = await fetch(
          `http://localhost:5000/api/Event/${rowId}`,
          {
            method: "DELETE",
            headers: { Authorization: `Bearer ${token}` },
          },
        );
        if (!response.ok) {
          const hiba = await response.text();
          showToast("Törlés sikertelen: " + hiba, "hiba");
          return;
        }
        tr.remove();
        frissitSorszamok();
      } catch (err) {
        showToast("Hálózati hiba a sor törlésekor.", "hiba");
      }
    });
    return;
  }

  tr.remove();
  frissitSorszamok();
}

function formatTimeInput(input) {
  var digits = input.value.replace(/\D/g, "").slice(0, 4);
  if (digits.length > 2) {
    input.value = digits.slice(0, 2) + ":" + digits.slice(2);
  } else {
    input.value = digits;
  }
}

async function naploLezarasa(id, token) {
  try {
    const response = await fetch(
      `http://localhost:5000/api/EventLog/${id}/archive`,
      {
        method: "PUT",
        headers: { Authorization: `Bearer ${token}` },
      },
    );
    if (response.ok) return { ok: true };
    return { ok: false, uzenet: await response.text() };
  } catch (error) {
    console.error("Hálózati hiba a lezárásnál:", error);
    return { ok: false, uzenet: "Hálózati hiba történt a lezárás közben." };
  }
}

function mentesGombokTiltasa(tiltva) {
  ["saveActiveBtn", "saveArchiveBtn"].forEach(function (id) {
    var gomb = document.getElementById(id);
    if (gomb) gomb.disabled = tiltva;
  });
}

async function veglegesMentes(statusz) {
  const alapadatok = JSON.parse(localStorage.getItem("temp_naplo_adatok"));
  const szerkesztesId = localStorage.getItem("szerkesztes_id");

  const kihagyDatumEllenorzest = Boolean(szerkesztesId);

  if (!kihagyDatumEllenorzest && alapadatok && alapadatok.datum_teljes) {
    const meccsIdo = new Date(alapadatok.datum_teljes);
    const ma = new Date();
    ma.setHours(0, 0, 0, 0);
    if (meccsIdo < ma) {
      showToast("Múltbeli dátumú naplót nem lehet menteni!", "hiba");
      return;
    }
  }

  if (!alapadatok || !alapadatok.hazai) {
    showToast("Kérlek, töltsd ki a csapatok nevét az Adatok fülön!", "hiba");
    return;
  }

  var sorok = [];
  var trs = document.querySelectorAll("#naploTable tbody tr");
  trs.forEach(function (tr) {
    var inputs = tr.querySelectorAll("td input");
    var rowId = tr.getAttribute("data-id");

    if (inputs.length >= 5 && inputs[2].value.trim() !== "") {
      let esemeny = {
        eventTime: inputs[0].value || "00:00",
        reportedBy: inputs[1].value,
        eventDescription: inputs[2].value,
        actionBy: inputs[3].value,
        resultBy: inputs[4].value,
      };
      if (rowId) esemeny.eventid = parseInt(rowId);
      sorok.push(esemeny);
    }
  });

  const token = localStorage.getItem("token");
  const decoded = parseJwt(token);
  const userId =
    decoded[
      "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier"
    ];

  const payload = {
    competitionName: alapadatok.v_rendszer,
    homeTeam: alapadatok.hazai,
    awayTeam: alapadatok.vendeg,
    matchTime: alapadatok.datum_teljes,
    securityOfficerName: alapadatok.bizt_nev,
    securityOfficerContact: alapadatok.bizt_tel || null,
    organizerName: alapadatok.rendezo,
    chiefOrganizer: alapadatok.forendezo,
    eventLogOfficerName: alapadatok.naplo_nev,
    eventLogOfficerContact: alapadatok.naplo_tel || null,
    phoneNumber: alapadatok.telefon,
    medicalOrganization: alapadatok.eu_szerv || null,
    medicalResponsible: alapadatok.eu_szemely,
    disasterSafetyOrganization: alapadatok.kat_szerv || null,
    disasterSafetyResponsible: alapadatok.kat_szemely,
    userid: parseInt(userId),
    FinalResult: alapadatok.finalResults || "",
    eventRows: sorok,
  };

  const url = szerkesztesId
    ? `http://localhost:5000/api/EventLog/${szerkesztesId}`
    : "http://localhost:5000/api/EventLog";
  const method = szerkesztesId ? "PUT" : "POST";

  mentesGombokTiltasa(true);

  try {
    const response = await fetch(url, {
      method: method,
      headers: {
        "Content-Type": "application/json",
        Authorization: `Bearer ${token}`,
      },
      body: JSON.stringify(payload),
    });

    if (!response.ok) {
      const hibaText = await response.text();
      showToast("Hiba mentés közben: " + hibaText, "hiba");
      mentesGombokTiltasa(false);
      return;
    }

    localStorage.removeItem("temp_naplo_adatok");
    localStorage.removeItem("szerkesztes_id");

    if (statusz !== "archivalt") {
      showToast("Sikeres mentés!", "siker");
      setTimeout(function () {
        window.location.href = "aktiv.html";
      }, 1500);
      return;
    }

    let naploId = szerkesztesId;
    if (!naploId) {
      const letrehozott = await response.json();
      naploId = letrehozott.eventLogid;
    }

    const lezaras = await naploLezarasa(naploId, token);
    if (lezaras.ok) {
      showToast("Sikeres mentés és lezárás!", "siker");
      setTimeout(function () {
        window.location.href = "archivalt.html";
      }, 1500);
    } else {
      showToast(
        "Az adatok mentve, de a napló nem zárható le: " + lezaras.uzenet,
        "hiba",
      );
      setTimeout(function () {
        window.location.href = "aktiv.html";
      }, 3500);
    }
  } catch (error) {
    console.error("Hálózati hiba:", error);
    showToast("Hálózati hiba történt mentés közben.", "hiba");
    mentesGombokTiltasa(false);
  }
}

async function loadSzerkesztesAdatok() {
  const urlParams = new URLSearchParams(window.location.search);
  let editId = urlParams.get("id");

  if (!editId) {
    editId = localStorage.getItem("szerkesztes_id");
  }

  if (editId) {
    localStorage.setItem("szerkesztes_id", editId);
    const headerTitle = document.querySelector("h1");
    if (headerTitle) headerTitle.innerText = "Eseménynapló szerkesztése";

    const tabs = document.querySelectorAll(".nav-tabs a, .tabs a");
    tabs.forEach((tab) => {
      let href = tab.getAttribute("href");
      if (href && !href.includes("id=")) {
        tab.href = href.includes("?")
          ? `${href}&id=${editId}`
          : `${href}?id=${editId}`;
      }
    });
  }

  if (!editId) {
    ujSor();
    return;
  }

  try {
    const token = localStorage.getItem("token");
    const response = await fetch(
      `http://localhost:5000/api/EventLog/${editId}`,
      {
        headers: { Authorization: `Bearer ${token}` },
      },
    );

    if (!response.ok) return;

    const naplo = await response.json();

    var meglevoTemp = localStorage.getItem("temp_naplo_adatok");
    var meglevoAdatok = meglevoTemp ? JSON.parse(meglevoTemp) : null;

    if (
      !meglevoAdatok ||
      !meglevoAdatok.hazai ||
      meglevoAdatok._editId !== editId
    ) {
      var tempAdatok = {
        v_rendszer: naplo.competitionName || "",
        hazai: naplo.homeTeam || "",
        vendeg: naplo.awayTeam || "",
        datum_teljes: naplo.matchTime ? naplo.matchTime.slice(0, 16) : "",
        bizt_nev: naplo.securityOfficerName || "",
        bizt_tel: naplo.securityOfficerContact || "",
        rendezo: naplo.organizerName || "",
        forendezo: naplo.chiefOrganizer || "",
        naplo_nev: naplo.eventLogOfficerName || "",
        naplo_tel: naplo.eventLogOfficerContact || "",
        telefon: naplo.phoneNumber || "",
        eu_szerv: naplo.medicalOrganization || "",
        eu_szemely: naplo.medicalResponsible || "",
        kat_szerv: naplo.disasterSafetyOrganization || "",
        kat_szemely: naplo.disasterSafetyResponsible || "",
        finalResults: naplo.finalResult || "",
        _editId: editId,
      };
      localStorage.setItem("temp_naplo_adatok", JSON.stringify(tempAdatok));
    }

    const sorok = naplo.events || naplo.eventRows || naplo.Events || [];
    var tbody = document.querySelector("#naploTable tbody");
    if (!tbody) return;

    tbody.innerHTML = "";

    if (sorok.length > 0) {
      sorok.forEach(function (sor, index) {
        var tr = document.createElement("tr");
        const sId = sor.eventid || sor.Eventid;
        if (sId) tr.setAttribute("data-id", sId);

        const ido = sor.eventTime || sor.EventTime || "";
        const bejelento = sor.reportedBy || sor.ReportedBy || "";
        const leiras = sor.eventDescription || sor.EventDescription || "";
        const intezkedo = sor.actionBy || sor.ActionBy || "";
        const eredmeny = sor.resultBy || sor.ResultBy || "";

        tr.innerHTML =
          '<td class="ssz">' +
          (index + 1) +
          ".</td>" +
          '<td><input type="text" value="' +
          escapeHtml(ido) +
          '" class="t-idopont" style="text-align: center;" oninput="formatIdopont(this)"></td>' +
          '<td><input type="text" value="' +
          escapeHtml(bejelento) +
          '"></td>' +
          '<td><input type="text" value="' +
          escapeHtml(leiras) +
          '"></td>' +
          '<td><input type="text" value="' +
          escapeHtml(intezkedo) +
          '"></td>' +
          '<td><input type="text" value="' +
          escapeHtml(eredmeny) +
          '" class="t-eredmeny"></td>' +
          "<td>" +
          torlesGombHTML() +
          "</td>";
        tbody.appendChild(tr);
      });
    } else {
      ujSor();
    }
  } catch (err) {
    console.error("Hiba a szerkesztési adatok betöltésekor:", err);
  }
}

function parseJwt(token) {
  const base64 = token.split(".")[1];
  const jsonPayload = decodeURIComponent(
    atob(base64)
      .split("")
      .map(function (c) {
        return "%" + ("00" + c.charCodeAt(0).toString(16)).slice(-2);
      })
      .join(""),
  );
  return JSON.parse(jsonPayload);
}

function escapeHtml(value) {
  return String(value)
    .replace(/&/g, "&amp;")
    .replace(/"/g, "&quot;")
    .replace(/</g, "&lt;")
    .replace(/>/g, "&gt;");
}

function formatIdopont(input) {
  let v = input.value.replace(/\D/g, "");
  if (v.length >= 2) {
    v = v.substring(0, 2) + ":" + v.substring(2, 4);
  }
  input.value = v.substring(0, 5);
}

document.addEventListener("DOMContentLoaded", function () {
  var role = localStorage.getItem("userRole") || "felhasznalo";
  setupSidebar(role);
  loadSzerkesztesAdatok();

  const addRowBtn = document.getElementById("addRowBtn");
  if (addRowBtn) addRowBtn.onclick = ujSor;

  const saveActiveBtn = document.getElementById("saveActiveBtn");
  if (saveActiveBtn) saveActiveBtn.onclick = () => veglegesMentes("aktiv");

  const saveArchiveBtn = document.getElementById("saveArchiveBtn");
  if (saveArchiveBtn)
    saveArchiveBtn.onclick = () => veglegesMentes("archivalt");

  const tabla = document.getElementById("naploTable");
  if (tabla) {
    tabla.addEventListener("click", function (event) {
      const btn = event.target.closest(".delete-row-btn");
      if (btn) {
        const tr = btn.closest("tr");
        if (tr) torlesSor(tr);
      }
    });
  }
});
