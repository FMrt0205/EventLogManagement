function getNaplok() {
    return JSON.parse(localStorage.getItem('eto_naplok')) || [];
}

function setupSidebar(role) {
    var roleDisplay = document.getElementById('displayRole');
    var adminLinkContainer = document.getElementById('adminOnlyLink');
    var currentPage = window.location.pathname.split('/').pop() || 'dashboard-en.html';

    if (roleDisplay) {
        roleDisplay.innerText = role === 'admin' ? 'Administrator' : 'User';
    }

    if (adminLinkContainer) {
        adminLinkContainer.innerHTML = '';
    }

    var navMap = {
        'dashboard-en.html': 'nav-dashboard',
        'uj-naplo-en.html': 'nav-uj-naplo',
        'uj-naplo-tabla-en.html': 'nav-uj-naplo',
        'aktiv-en.html': 'nav-aktiv',
        'archivalt-en.html': 'nav-archivalt',
        'settings-en.html': 'nav-settings'
    };

    var activeId = navMap[currentPage];
    if (activeId) {
        var activeElement = document.getElementById(activeId);
        if (activeElement) {
            activeElement.classList.add('active');
        }
    }
}

function betoltes() {
    var kontener = document.getElementById('listaKontener');
    var naplok = getNaplok();
    var role = localStorage.getItem('userRole') || 'user';

    if (!kontener) {
        return;
    }

    var szurtNaplok = naplok.filter(function (n) {
        return n.statusz === 'archivalt';
    });

    if (szurtNaplok.length === 0) {
        kontener.innerHTML = '<p style="text-align:center; color:#999; margin-top:50px;">No archived logs.</p>';
        return;
    }

    kontener.innerHTML = szurtNaplok.map(function (n) {
        var cim = n.cim || n.csapatok || '';
        return (
            '<div class="log-item" data-log-id="' + n.id + '">' +
                ' data-date="' + ((n.datum || '').slice(0, 10)) + '"' +
                ' data-away="' + ((n.alapadatok && n.alapadatok.vendeg) || '').toLowerCase() + '"' +
                ' data-verseny="' + ((n.alapadatok && n.alapadatok.v_rendszer) || '').toLowerCase() + '">' +
                '<div style="display: flex; flex-direction: column;">' +
                    '<span class="teams-name">' + cim + '</span>' +
                    '<small style="color: #999;">' + (n.datum || 'No date') + '</small>' +
                '</div>' +
                '<div style="display: flex; align-items: center; gap: 15px;" class="actions">' +
                    '<button class="export-pdf-btn" data-export-id="' + n.id + '" style="background:none; border:none; color:var(--eto-zold); cursor:pointer;" title="Download PDF">' +
                        '<svg width="22" height="22" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><path d="M21 15v4a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2v-4"></path><polyline points="7 10 12 15 17 10"></polyline><line x1="12" y1="15" x2="12" y2="3"></line></svg>' +
                    '</button>' +
                    (role === 'admin'
                        ? '<button class="delete-log-btn" data-delete-id="' + n.id + '" style="background:none; border:none; color:#ff0000; cursor:pointer;" title="Delete">' +
                            '<svg width="22" height="22" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><polyline points="3 6 5 6 21 6"></polyline><path d="M19 6v14a2 2 0 0 1-2 2H7a2 2 0 0 1-2-2V6m3 0V4a2 2 0 0 1 2-2h4a2 2 0 0 1 2 2v2"></path></svg>' +
                          '</button>'
                        : '') +
                '</div>' +
            '</div>'
        );
    }).join('');
}

function torles(id) {
    if (!window.confirm('Are you sure you want to permanently delete this archived log?')) {
        return;
    }

    var naplok = getNaplok().filter(function (n) {
        return n.id !== id;
    });

    localStorage.setItem('eto_naplok', JSON.stringify(naplok));
    betoltes();
    szures();
}

function szures() {
    var dateVal = (document.getElementById('filterDate') || {}).value || '';
    var awayVal = ((document.getElementById('filterAway') || {}).value || '').toLowerCase().trim();
    var versenyVal = ((document.getElementById('filterVerseny') || {}).value || '').toLowerCase().trim();
    var items = document.getElementsByClassName('log-item');
    Array.prototype.forEach.call(items, function (item) {
        var itemDate = item.getAttribute('data-date') || '';
        var itemAway = (item.getAttribute('data-away') || '').toLowerCase();
        var itemVerseny = (item.getAttribute('data-verseny') || '').toLowerCase();
        var dateMatch = !dateVal || itemDate === dateVal;
        var awayMatch = !awayVal || itemAway.indexOf(awayVal) > -1;
        var versenyMatch = !versenyVal || itemVerseny.indexOf(versenyVal) > -1;
        item.style.display = (dateMatch && awayMatch && versenyMatch) ? 'flex' : 'none';
    });
}

async function exportToPDF(id) {
    if (!window.jspdf || !window.jspdf.jsPDF) {
        return;
    }

    var jsPDF = window.jspdf.jsPDF;
    var doc = new jsPDF();
    var pdfFont = await registerPdfFonts(doc);
    var naplok = getNaplok();
    var adat = naplok.find(function (n) {
        return n.id === id;
    });

    if (!adat) {
        return;
    }

    var cim = adat.cim || adat.csapatok || '';

    doc.setFontSize(18);
    doc.text('EVENT LOG - ARCHIVED', 105, 20, { align: 'center' });

    doc.setFontSize(12);
    doc.text('Match: ' + cim, 20, 40);
    doc.text('Date: ' + (adat.datum || 'No date'), 20, 48);

    var rows = Array.isArray(adat.tablazat)
        ? adat.tablazat.map(function (s, index) {
            return [
                s.ssz || String(index + 1),
                s.ido || '',
                s.leiras || '',
                s.eredmeny || ''
            ];
        })
        : [];

    doc.autoTable({
        startY: 60,
        head: [['No.', 'Time', 'Event Description', 'Result']],
        body: rows,
        theme: 'striped',
        styles: { font: pdfFont },
        headStyles: { fillColor: [0, 106, 50] }
    });

    doc.save('ETO_Naplo_Archivalt_' + cim.replace(/\s/g, '_') + '.pdf');
}

document.addEventListener('DOMContentLoaded', function () {
    var role = localStorage.getItem('userRole') || 'user';
    var kontener = document.getElementById('listaKontener');

    setupSidebar(role);
    betoltes();
    ['filterDate', 'filterAway', 'filterVerseny'].forEach(function(id) {
        var el = document.getElementById(id);
        if (el) el.addEventListener('input', szures);
    });

    if (kontener) {
        kontener.addEventListener('click', function (event) {
            var actionContainer = event.target.closest('.actions');
            if (actionContainer) {
                event.stopPropagation();
            }

            var exportBtn = event.target.closest('.export-pdf-btn');
            if (exportBtn) {
                exportToPDF(Number(exportBtn.getAttribute('data-export-id')));
                return;
            }

            var deleteBtn = event.target.closest('.delete-log-btn');
            if (deleteBtn) {
                torles(Number(deleteBtn.getAttribute('data-delete-id')));
                return;
            }

            var row = event.target.closest('.log-item');
            if (row) {
                window.location.href = 'megtekintes-en.html?id=' + row.getAttribute('data-log-id');
            }
        });
    }
});
