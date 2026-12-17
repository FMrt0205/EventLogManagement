document.addEventListener('DOMContentLoaded', function () {
    var vissza = document.getElementById('vissza-btn');
    var pdfBtn = document.getElementById('pdf-btn');
    if (vissza) {
        vissza.addEventListener('click', function () {
            window.history.back();
        });
    }

    var urlParams = new URLSearchParams(window.location.search);
    var id = parseInt(urlParams.get('id'), 10);
    var naplok = JSON.parse(localStorage.getItem('eto_naplok')) || [];
    var adat = naplok.find(function (n) {
        return n.id === id;
    });

    if (!adat) {
        return;
    }

    var alapadatok = adat.alapadatok || {};

    var viewTitle = document.getElementById('viewTitle');
    var viewVerseny = document.getElementById('viewVerseny');
    var viewHazai = document.getElementById('viewHazai');
    var viewVendeg = document.getElementById('viewVendeg');
    var viewDatum = document.getElementById('viewDatum');
    var viewEredmeny = document.getElementById('viewEredmeny');
    var viewTableBody = document.getElementById('viewTableBody');
    var viewDatumTeljes = document.getElementById('viewDatumTeljes');
    var viewBiztonsagi = document.getElementById('viewBiztonsagi');
    var viewRendezo = document.getElementById('viewRendezo');
    var viewForendezo = document.getElementById('viewForendezo');
    var viewNaploVezeto = document.getElementById('viewNaploVezeto');
    var viewEgeszsegugy = document.getElementById('viewEgeszsegugy');
    var viewKatasztrofavedelem = document.getElementById('viewKatasztrofavedelem');
    var adminActionContainer = document.getElementById('adminActionContainer');
    var displayedTitle = adat.csapatok || adat.cim || '';
    var displayedCompetition = alapadatok.v_rendszer || alapadatok.verseny || '';
    var displayedDate = alapadatok.datum_teljes || adat.datum || '';
    var displayedResult = adat.eredmeny || getLastResult(adat.tablazat);

    if (viewTitle) {
        viewTitle.innerText = displayedTitle;
    }
    if (viewVerseny) {
        viewVerseny.innerText = displayedCompetition;
    }
    if (viewHazai) {
        viewHazai.innerText = alapadatok.hazai || '';
    }
    if (viewVendeg) {
        viewVendeg.innerText = alapadatok.vendeg || '';
    }
    if (viewDatum) {
        viewDatum.innerText = displayedDate;
    }
    if (viewEredmeny) {
        viewEredmeny.innerText = displayedResult;
    }
    if (viewDatumTeljes) {
        viewDatumTeljes.innerText = displayedDate || '-';
    }
    if (viewBiztonsagi) {
        viewBiztonsagi.innerText = formatJoined([alapadatok.bizt_nev, alapadatok.bizt_tel], ' | ');
    }
    if (viewRendezo) {
        viewRendezo.innerText = alapadatok.rendezo || '-';
    }
    if (viewForendezo) {
        viewForendezo.innerText = alapadatok.forendezo || '-';
    }
    if (viewNaploVezeto) {
        viewNaploVezeto.innerText = formatJoined([alapadatok.naplo_nev, alapadatok.naplo_tel], ' | ');
    }
    if (viewEgeszsegugy) {
        viewEgeszsegugy.innerText = formatJoined([alapadatok.eu_szerv, alapadatok.eu_szemely], ' | ');
    }
    if (viewKatasztrofavedelem) {
        viewKatasztrofavedelem.innerText = formatJoined([alapadatok.kat_szerv, alapadatok.kat_szemely], ' | ');
    }

    if (viewTableBody && Array.isArray(adat.tablazat)) {
        viewTableBody.innerHTML = adat.tablazat.map(function (s) {
            return (
                '<tr>' +
                    '<td>' + (s.ssz || '') + '</td>' +
                    '<td>' + (s.ido || '') + '</td>' +
                    '<td>' + (s.jelenti || '') + '</td>' +
                    '<td>' + (s.leiras || '') + '</td>' +
                    '<td>' + (s.intezkedes || '') + '</td>' +
                    '<td>' + (s.eredmeny || '') + '</td>' +
                '</tr>'
            );
        }).join('');
    }

    if (pdfBtn) {
        pdfBtn.addEventListener('click', function () {
            exportToPDF(adat, displayedTitle, displayedCompetition, displayedDate, displayedResult);
        });
    }

    if (adminActionContainer && adat.statusz === 'aktiv') {
        adminActionContainer.innerHTML = '<button id="archive-btn" class="btn-primary">Finalize and Archive</button>';
        var archiveBtn = document.getElementById('archive-btn');
        if (archiveBtn) {
            archiveBtn.addEventListener('click', function () {
                archiveLog(adat.id);
            });
        }
    }
});

function formatJoined(parts, separator) {
    var filtered = (parts || []).filter(function (part) {
        return part;
    });
    return filtered.length > 0 ? filtered.join(separator) : '-';
}

function getLastResult(rows) {
    if (!Array.isArray(rows) || rows.length === 0) {
        return '';
    }
    return rows[rows.length - 1].eredmeny || '';
}

async function exportToPDF(adat, displayedTitle, displayedCompetition, displayedDate, displayedResult) {
    if (!window.jspdf || !window.jspdf.jsPDF || !adat) {
        return;
    }

    var doc = new window.jspdf.jsPDF();
    var pdfFont = await registerPdfFonts(doc);
    var info = adat.alapadatok || {};

    doc.setFontSize(18);
    doc.text('EVENT LOG', 105, 20, { align: 'center' });
    doc.setFontSize(12);
    doc.text('Competition: ' + (displayedCompetition || '-'), 20, 35);
    doc.text('Match: ' + (displayedTitle || '-'), 20, 43);
    doc.text('Date: ' + (displayedDate || '-'), 20, 51);
    doc.text('Final Result: ' + (displayedResult || '-'), 20, 59);

    doc.autoTable({
        startY: 70,
        head: [['Field', 'Value']],
        body: [
            ['Security officer', formatJoined([info.bizt_nev, info.bizt_tel], ' | ')],
            ['Organizer', info.rendezo || '-'],
            ['Main organizer', info.forendezo || '-'],
            ['Event log keeper', formatJoined([info.naplo_nev, info.naplo_tel], ' | ')],
            ['Health coverage', formatJoined([info.eu_szerv, info.eu_szemely], ' | ')],
            ['Disaster management', formatJoined([info.kat_szerv, info.kat_szemely], ' | ')]
        ],
        theme: 'grid',
        styles: { font: pdfFont },
        headStyles: { fillColor: [0, 106, 50] }
    });

    doc.autoTable({
        startY: doc.lastAutoTable.finalY + 10,
        head: [['No.', 'Time', 'Reported By', 'Event', 'Action', 'Result']],
        body: Array.isArray(adat.tablazat)
            ? adat.tablazat.map(function (s) {
                return [s.ssz || '', s.ido || '', s.jelenti || '', s.leiras || '', s.intezkedes || '', s.eredmeny || ''];
            })
            : [],
        theme: 'striped',
        styles: { font: pdfFont },
        headStyles: { fillColor: [0, 106, 50] }
    });

    doc.save('Log_' + adat.id + '.pdf');
}

function archiveLog(logId) {
    if (!window.confirm('Are you sure you want to finalize this log?')) {
        return;
    }

    var naplok = JSON.parse(localStorage.getItem('eto_naplok')) || [];
    var idx = naplok.findIndex(function (n) {
        return Number(n.id) === Number(logId);
    });

    if (idx !== -1) {
        naplok[idx].statusz = 'archivalt';
        localStorage.setItem('eto_naplok', JSON.stringify(naplok));
        window.location.href = 'archivalt-en.html';
    }
}
