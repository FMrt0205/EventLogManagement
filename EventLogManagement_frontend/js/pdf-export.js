
function pdfJoined(parts) {
  const filtered = (parts || []).filter((part) => part && part !== "null");
  return filtered.length > 0 ? filtered.join(" | ") : "-";
}

function pdfDate(dateString) {
  if (!dateString) return "-";
  return dateString.replace("T", " ").substring(0, 16);
}

async function exportEventLogToPDF(adat, options) {
  if (!window.jspdf || !window.jspdf.jsPDF) return;

  const opts = options || {};
  const title = opts.title || "ESEMÉNYNAPLÓ";
  const fileName = opts.fileName || `Naplo_${adat.eventLogid || "letoltes"}.pdf`;

  const doc = new window.jspdf.jsPDF();
  const pdfFont = await registerPdfFonts(doc);
  const match = (adat.homeTeam || "") + " - " + (adat.awayTeam || "");

  doc.setFontSize(18);
  doc.text(title, 105, 20, { align: "center" });

  doc.setFontSize(12);
  doc.text(`Verseny: ${adat.competitionName || "-"}`, 20, 35);
  doc.text(`Mérkőzés: ${match}`, 20, 43);
  doc.text(`Dátum: ${pdfDate(adat.matchTime)}`, 20, 51);

  doc.autoTable({
    startY: 60,
    head: [["Megnevezés", "Érték"]],
    body: [
      [
        "Biztonsági felelős",
        pdfJoined([adat.securityOfficerName, adat.securityOfficerContact]),
      ],
      ["Rendező", adat.organizerName || "-"],
      ["Főrendező", adat.chiefOrganizer || "-"],
      [
        "Eseménynapló vezető",
        pdfJoined([adat.eventLogOfficerName, adat.eventLogOfficerContact]),
      ],
      ["Telefonszám", adat.phoneNumber || "-"],
      [
        "Egészségügyi felelős",
        pdfJoined([adat.medicalOrganization, adat.medicalResponsible]),
      ],
      [
        "Katasztrófavédelmi felelős",
        pdfJoined([adat.disasterSafetyOrganization, adat.disasterSafetyResponsible]),
      ],
      ["Végeredmény", adat.finalResult || "-"],
    ],
    theme: "grid",
    styles: { font: pdfFont },
    headStyles: { fillColor: [0, 106, 50] },
  });

  const sorok = adat.eventRows || [];
  doc.autoTable({
    startY: doc.lastAutoTable.finalY + 10,
    head: [["Ssz.", "Idő", "Jelenti", "Esemény", "Intézkedés", "Eredmény"]],
    body: sorok.map((s, i) => [
      i + 1,
      s.eventTime ? s.eventTime.slice(0, 5) : "",
      s.reportedBy || "",
      s.eventDescription || "",
      s.actionBy || "",
      s.resultBy || "",
    ]),
    theme: "striped",
    styles: { font: pdfFont },
    headStyles: { fillColor: [0, 106, 50] },
  });

  doc.save(fileName);
}
