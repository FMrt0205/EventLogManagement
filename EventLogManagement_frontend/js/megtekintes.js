document.addEventListener("DOMContentLoaded", async function () {
  const vissza = document.getElementById("vissza-btn");
  const pdfBtn = document.getElementById("pdf-btn");

  if (vissza) {
    vissza.addEventListener("click", () => window.history.back());
  }

  const urlParams = new URLSearchParams(window.location.search);
  const id = urlParams.get("id");

  if (!id) {
    alert("Nincs megadva napló azonosító!");
    window.location.href = "dashboard.html";
    return;
  }

  try {
    const token = localStorage.getItem("token");
    const response = await fetch(
      `http://localhost:5000/api/EventLog/${id}`,
      {
        headers: { Authorization: `Bearer ${token}` },
      },
    );

    if (!response.ok) {
      throw new Error("Nem sikerült lekérni a naplót a szerverről.");
    }

    const adat = await response.json();
    renderNaploAdatok(adat);

    if (pdfBtn) {
      pdfBtn.onclick = () => exportEventLogToPDF(adat);
    }
  } catch (err) {
    console.error(err);
    alert("Hiba történt az adatok betöltésekor!");
  }
});

function renderNaploAdatok(adat) {
  const setElement = (id, value) => {
    const el = document.getElementById(id);
    if (el) el.innerText = value || "-";
  };

  const pdfBtn = document.getElementById("pdf-btn");
  if (pdfBtn) {
    if (adat.statusId === 2) {
      pdfBtn.style.display = "none";
    } else {
      pdfBtn.style.display = "block";
    }
  }

  setElement(
    "viewTitle",
    (adat.homeTeam || "") + " - " + (adat.awayTeam || ""),
  );
  setElement("viewVerseny", adat.competitionName);
  setElement("viewHazai", adat.homeTeam);
  setElement("viewVendeg", adat.awayTeam);
  setElement("viewDatum", formatDateFriendly(adat.matchTime));
  setElement("viewDatumTeljes", formatDateFriendly(adat.matchTime));

  setElement(
    "viewBiztonsagi",
    formatJoined(
      [adat.securityOfficerName, adat.securityOfficerContact],
      " | ",
    ),
  );
  setElement("viewRendezo", adat.organizerName);
  setElement("viewForendezo", adat.chiefOrganizer);
  setElement(
    "viewNaploVezeto",
    formatJoined(
      [adat.eventLogOfficerName, adat.eventLogOfficerContact],
      " | ",
    ),
  );
  setElement("viewTelefon", adat.phoneNumber || "-");
  setElement(
    "viewEgeszsegugy",
    formatJoined([adat.medicalOrganization, adat.medicalResponsible], " | "),
  );
  setElement(
    "viewKatasztrofavedelem",
    formatJoined(
      [adat.disasterSafetyOrganization, adat.disasterSafetyResponsible],
      " | ",
    ),
  );

  const viewTableBody = document.getElementById("viewTableBody");
  const sorok = adat.eventRows || adat.events || [];

  if (viewTableBody) {
    viewTableBody.innerHTML = sorok
      .map(
        (s, index) => `
            <tr>
                <td>${index + 1}.</td>
                <td>${s.eventTime || ""}</td>
                <td>${s.reportedBy || ""}</td>
                <td>${s.eventDescription || ""}</td>
                <td>${s.actionBy || ""}</td>
                <td>${s.resultBy || ""}</td>
            </tr>
        `,
      )
      .join("");
  }

  const finalResult =
    adat.finalResult ||
    adat.FinalResult ||
    adat.finalResults ||
    adat.FinalResults ||
    "";
  setElement("viewEredmeny", finalResult);
}


function formatDateFriendly(dateString) {
  if (!dateString) return "-";
  return dateString.replace("T", " ").substring(0, 16);
}

function formatJoined(parts, separator) {
  const filtered = (parts || []).filter((part) => part && part !== "null");
  return filtered.length > 0 ? filtered.join(separator) : "-";
}
