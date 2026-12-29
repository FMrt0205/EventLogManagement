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

function sanitizeTeamName(value) {
  var trimmed = String(value || "").trim();
  var normalized = trimmed.toLowerCase();
  if (
    ["hazai", "vendeg", "vendég", "home", "guest", "away"].includes(normalized)
  )
    return "";
  return trimmed;
}

function setInputValue(id, value) {
  var element = document.getElementById(id);
  if (element) element.value = value;
}

function getFormAdatok() {
  var finalResElement = document.getElementById("finalResults");
  return {
    v_rendszer: document.getElementById("v_rendszer").value,
    hazai: document.getElementById("hazai_csapat").value,
    vendeg: document.getElementById("vendeg_csapat").value,
    datum_teljes: document.getElementById("m_datum").value.trim(),
    bizt_nev: document.getElementById("bizt_nev").value,
    bizt_tel: document.getElementById("bizt_tel").value,
    rendezo: document.getElementById("rendezo_szerv").value,
    forendezo: document.getElementById("forendezo").value,
    naplo_nev: document.getElementById("naplo_nev").value,
    naplo_tel: document.getElementById("naplo_tel").value,
    telefon: document.getElementById("telefon").value.trim(),
    eu_szerv: document.getElementById("eu_szerv")
      ? document.getElementById("eu_szerv").value
      : "",
    eu_szemely: document.getElementById("eu_szemely").value,
    kat_szerv: document.getElementById("kat_szerv")
      ? document.getElementById("kat_szerv").value
      : "",
    kat_szemely: document.getElementById("kat_szemely").value,
    finalResults: finalResElement ? finalResElement.value : "",
  };
}

function isUpcoming(datumString) {
  if (!datumString) return false;
  var meccsIdo = new Date(datumString);
  var limitIdo = new Date(Date.now() + 2 * 60 * 60 * 1000);
  return meccsIdo > limitIdo;
}

function ellenorizDatumot(datumEllenorzesKikapcsolva) {
  if (datumEllenorzesKikapcsolva) return;

  var datumMezo = document.getElementById("m_datum");
  var form = document.getElementById("ujNaploForm");
  if (!datumMezo || !form) return;

  var submitGomb = form.querySelector('button[type="submit"]');
  if (!submitGomb) return;

  var kivalasztottDatum = new Date(datumMezo.value);
  var limitIdo = new Date(Date.now() - 2 * 60 * 60 * 1000);

  if (datumMezo.value && kivalasztottDatum <= limitIdo) {
    submitGomb.disabled = true;
    submitGomb.style.opacity = "0.5";
    submitGomb.style.cursor = "not-allowed";
  } else {
    submitGomb.disabled = false;
    submitGomb.style.opacity = "1";
    submitGomb.style.cursor = "pointer";
  }
}

function setupTabKattintas(editId, datumEllenorzesKikapcsolva) {
  var tabTabla = document.getElementById("tab-tabla");
  if (!tabTabla) return;

  tabTabla.addEventListener("click", function (e) {
    e.preventDefault();

    var adatok = getFormAdatok();
    for (const id of ["bizt_tel", "naplo_tel", "telefon"]) {
      if (!document.getElementById(id).reportValidity()) return;
    }

    var currentEditId = editId || localStorage.getItem("szerkesztes_id");
    if (currentEditId) adatok._editId = currentEditId;

    if (!datumEllenorzesKikapcsolva && isUpcoming(adatok.datum_teljes)) {
      showToast(
        "A mérkőzés több mint 2 óra múlva kezdődik. Az eseménynapló táblázat csak a meccs előtt 2 órával válik elérhetővé.",
        "hiba",
      );
      return;
    }

    if (!adatok.datum_teljes) {
      showToast("Kérlek add meg a mérkőzés időpontját!", "hiba");
      return;
    }

    localStorage.setItem("temp_naplo_adatok", JSON.stringify(adatok));

    if (currentEditId) {
      window.location.href = `uj-naplo-tabla.html?id=${currentEditId}`;
    } else {
      window.location.href = "uj-naplo-tabla.html";
    }
  });

  var datumMezo = document.getElementById("m_datum");
  if (datumMezo) {
    datumMezo.addEventListener("input", function () {
      if (!datumEllenorzesKikapcsolva) {
        frissitTabStilus(tabTabla, datumMezo.value);
      }
    });
    if (!datumEllenorzesKikapcsolva) {
      frissitTabStilus(tabTabla, datumMezo.value);
    }
  }
}

function frissitTabStilus(tabTabla, datumErtek) {
  if (isUpcoming(datumErtek) || !datumErtek) {
    tabTabla.style.opacity = "0.4";
    tabTabla.style.cursor = "not-allowed";
    tabTabla.title = "A mérkőzés több mint 2 óra múlva kezdődik";
  } else {
    tabTabla.style.opacity = "1";
    tabTabla.style.cursor = "pointer";
    tabTabla.title = "";
  }
}

async function mentesEsNavigalas(adatok, editId) {
  const token = localStorage.getItem("token");
  const decoded = parseJwt(token);
  const userId =
    decoded[
      "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier"
    ];

  const payload = {
    competitionName: adatok.v_rendszer,
    homeTeam: adatok.hazai,
    awayTeam: adatok.vendeg,
    matchTime: adatok.datum_teljes,
    securityOfficerName: adatok.bizt_nev,
    securityOfficerContact: adatok.bizt_tel || null,
    organizerName: adatok.rendezo,
    chiefOrganizer: adatok.forendezo,
    eventLogOfficerName: adatok.naplo_nev,
    eventLogOfficerContact: adatok.naplo_tel || null,
    phoneNumber: adatok.telefon,
    medicalOrganization: adatok.eu_szerv || null,
    medicalResponsible: adatok.eu_szemely,
    disasterSafetyOrganization: adatok.kat_szerv || null,
    disasterSafetyResponsible: adatok.kat_szemely,
    userid: parseInt(userId),
    FinalResult: adatok.finalResults || "",
    statusid: 1,
    eventRows: [],
  };

  const url = editId
    ? `http://localhost:5000/api/EventLog/${editId}`
    : "http://localhost:5000/api/EventLog";
  const method = editId ? "PUT" : "POST";

  try {
    const response = await fetch(url, {
      method: method,
      headers: {
        "Content-Type": "application/json",
        Authorization: `Bearer ${token}`,
      },
      body: JSON.stringify(payload),
    });

    if (response.ok) {
      localStorage.removeItem("temp_naplo_adatok");
      localStorage.removeItem("szerkesztes_id");
      window.location.href = "dashboard.html";
    } else {
      const hibaText = await response.text();
      showToast("Hiba mentés közben: " + hibaText, "hiba");
    }
  } catch (err) {
    console.error("Hálózati hiba:", err);
    showToast("Hálózati hiba történt mentés közben.", "hiba");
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

document.addEventListener("DOMContentLoaded", async function () {
  var role = localStorage.getItem("userRole") || "felhasznalo";
  var form = document.getElementById("ujNaploForm");
  var datumMezo = document.getElementById("m_datum");

  setupSidebar(role);

  const urlParams = new URLSearchParams(window.location.search);
  const editId = urlParams.get("id");

  var datumEllenorzesKikapcsolva = false;

  if (editId) {
    localStorage.setItem("szerkesztes_id", editId);
    localStorage.removeItem("temp_naplo_adatok");

    const pageTitle = document.getElementById("page-title");
    if (pageTitle) pageTitle.textContent = "Eseménynapló szerkesztése";

    const tabAdatok = document.getElementById("tab-adatok");
    const tabTabla = document.getElementById("tab-tabla");
    if (tabAdatok) tabAdatok.href = `uj-naplo.html?id=${editId}`;
    if (tabTabla) tabTabla.removeAttribute("href");

    const token = localStorage.getItem("token");
    try {
      const response = await fetch(
        `http://localhost:5000/api/EventLog/${editId}`,
        {
          headers: { Authorization: `Bearer ${token}` },
        },
      );

      if (!response.ok) throw new Error("Hiba a napló betöltésekor");

      const naplo = await response.json();

      var statusId = naplo.statusid || naplo.Statusid || naplo.statusId || 0;
      if (statusId === 4) {
        datumEllenorzesKikapcsolva = true;

        var submitGomb = form
          ? form.querySelector('button[type="submit"]')
          : null;
        if (submitGomb) {
          submitGomb.disabled = false;
          submitGomb.style.opacity = "1";
          submitGomb.style.cursor = "pointer";
        }

        if (tabTabla) {
          tabTabla.style.opacity = "1";
          tabTabla.style.cursor = "pointer";
          tabTabla.title = "";
        }
      }

      setInputValue("v_rendszer", naplo.competitionName || "");
      setInputValue("hazai_csapat", naplo.homeTeam || "");
      setInputValue("vendeg_csapat", naplo.awayTeam || "");
      setInputValue(
        "m_datum",
        naplo.matchTime ? naplo.matchTime.slice(0, 16) : "",
      );
      setInputValue("bizt_nev", naplo.securityOfficerName || "");
      setInputValue("bizt_tel", naplo.securityOfficerContact || "");
      setInputValue("rendezo_szerv", naplo.organizerName || "");
      setInputValue("forendezo", naplo.chiefOrganizer || "");
      setInputValue("naplo_nev", naplo.eventLogOfficerName || "");
      setInputValue("naplo_tel", naplo.eventLogOfficerContact || "");
      setInputValue("telefon", naplo.phoneNumber || "");
      setInputValue("eu_szerv", naplo.medicalOrganization || "");
      setInputValue("eu_szemely", naplo.medicalResponsible || "");
      setInputValue("kat_szerv", naplo.disasterSafetyOrganization || "");
      setInputValue("kat_szemely", naplo.disasterSafetyResponsible || "");
      setInputValue("finalResults", naplo.finalResult || "");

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
    } catch (err) {
      console.error("Hiba az eseménynapló betöltésekor:", err);
      showToast(
        "Nem sikerült betölteni a napló adatait. Kérlek próbáld újra.",
        "hiba",
      );
    }
  } else {
    localStorage.removeItem("szerkesztes_id");
    localStorage.removeItem("temp_naplo_adatok");

    var tabTabla = document.getElementById("tab-tabla");
    if (tabTabla) tabTabla.removeAttribute("href");
  }

  setupTabKattintas(editId, datumEllenorzesKikapcsolva);

  if (datumMezo && !datumEllenorzesKikapcsolva) {
    ellenorizDatumot(false);
    datumMezo.addEventListener("input", function () {
      ellenorizDatumot(false);
    });
  }

  if (!form) return;

  form.addEventListener("submit", function (event) {
    event.preventDefault();

    var adatok = getFormAdatok();
    const currentEditId = localStorage.getItem("szerkesztes_id");
    if (currentEditId) adatok._editId = currentEditId;
    localStorage.setItem("temp_naplo_adatok", JSON.stringify(adatok));

    if (!datumEllenorzesKikapcsolva && isUpcoming(adatok.datum_teljes)) {
      mentesEsNavigalas(adatok, currentEditId);
      return;
    }

    if (currentEditId) {
      window.location.href = `uj-naplo-tabla.html?id=${currentEditId}`;
    } else {
      window.location.href = "uj-naplo-tabla.html";
    }
  });
});
