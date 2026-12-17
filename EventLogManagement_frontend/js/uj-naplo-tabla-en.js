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

function ujSor() {
    var tbody = document.querySelector('#naploTable tbody');
    if (!tbody) {
        return;
    }

    var sorSzam = tbody.rows.length + 1;
    var tr = document.createElement('tr');
    tr.innerHTML =
        '<td class="ssz">' + sorSzam + '.</td>' +
        '<td><input type="text" placeholder="00:00" class="t-idopont" maxlength="5" style="text-align: center;"></td>' +
        '<td><input type="text" placeholder="Name"></td>' +
        '<td><input type="text" placeholder="Description..."></td>' +
        '<td><input type="text" placeholder="Name"></td>' +
        '<td><input type="text" placeholder="Result..." class="t-eredmeny"></td>';
    tbody.appendChild(tr);
}

function formatTimeInput(input) {
    var digits = input.value.replace(/\D/g, '').slice(0, 4);
    if (digits.length > 2) {
        input.value = digits.slice(0, 2) + ':' + digits.slice(2);
    } else {
        input.value = digits;
    }
}

function veglegesMentes(statusz) {
    var alapadatok = JSON.parse(localStorage.getItem('temp_naplo_adatok'));

    if (!alapadatok || !alapadatok.hazai) {
        window.alert('Please fill in the team names on the Data tab!');
        window.location.href = 'uj-naplo-en.html';
        return;
    }

    var sorok = [];
    var trs = document.querySelectorAll('#naploTable tbody tr');

    trs.forEach(function (tr) {
        var inputs = tr.querySelectorAll('input');
        if (inputs.length >= 5) {
            sorok.push({
                ssz: tr.querySelector('.ssz').innerText,
                ido: inputs[0].value,
                jelenti: inputs[1].value,
                leiras: inputs[2].value,
                intezkedes: inputs[3].value,
                eredmeny: inputs[4].value
            });
        }
    });

    var ujBejegyzes = {
        id: Date.now(),
        alapadatok: alapadatok,
        cim: alapadatok.hazai + ' - ' + alapadatok.vendeg,
        datum: alapadatok.datum_teljes,
        tablazat: sorok,
        statusz: statusz
    };

    var osszesNaplo = JSON.parse(localStorage.getItem('eto_naplok')) || [];
    var szerkesztendoId = localStorage.getItem('szerkesztes_id');

    if (szerkesztendoId) {
        osszesNaplo = osszesNaplo.filter(function (n) {
            return n.id != szerkesztendoId;
        });
        localStorage.removeItem('szerkesztes_id');
    }

    osszesNaplo.push(ujBejegyzes);
    localStorage.setItem('eto_naplok', JSON.stringify(osszesNaplo));
    localStorage.removeItem('temp_naplo_adatok');

    window.location.href = statusz === 'aktiv' ? 'aktiv-en.html' : 'archivalt-en.html';
}

function loadSzerkesztesAdatok() {
    var szerkesztendoId = localStorage.getItem('szerkesztes_id');
    if (!szerkesztendoId) {
        return;
    }

    var osszes = JSON.parse(localStorage.getItem('eto_naplok')) || [];
    var adat = osszes.find(function (n) {
        return n.id == szerkesztendoId;
    });

    if (!adat || !adat.tablazat || adat.tablazat.length === 0) {
        return;
    }

    var tbody = document.querySelector('#naploTable tbody');
    if (!tbody) {
        return;
    }

    tbody.innerHTML = '';
    adat.tablazat.forEach(function (sor) {
        var tr = document.createElement('tr');
        tr.innerHTML =
            '<td class="ssz">' + escapeHtml(sor.ssz || '') + '</td>' +
            '<td><input type="text" value="' + escapeHtml(sor.ido || '') + '" class="t-idopont" style="text-align: center;"></td>' +
            '<td><input type="text" value="' + escapeHtml(sor.jelenti || '') + '"></td>' +
            '<td><input type="text" value="' + escapeHtml(sor.leiras || '') + '"></td>' +
            '<td><input type="text" value="' + escapeHtml(sor.intezkedes || '') + '"></td>' +
            '<td><input type="text" value="' + escapeHtml(sor.eredmeny || '') + '" class="t-eredmeny"></td>';
        tbody.appendChild(tr);
    });
}

function escapeHtml(value) {
    return String(value)
        .replace(/&/g, '&amp;')
        .replace(/"/g, '&quot;')
        .replace(/</g, '&lt;')
        .replace(/>/g, '&gt;');
}

document.addEventListener('DOMContentLoaded', function () {
    var role = localStorage.getItem('userRole') || 'user';
    var addRowBtn = document.getElementById('addRowBtn');
    var saveActiveBtn = document.getElementById('saveActiveBtn');
    var saveArchiveBtn = document.getElementById('saveArchiveBtn');

    setupSidebar(role);
    loadSzerkesztesAdatok();

    var naploTable = document.getElementById('naploTable');
    if (naploTable) {
        naploTable.addEventListener('input', function (e) {
            if (e.target && e.target.classList.contains('t-idopont')) {
                formatTimeInput(e.target);
            }
        });
    }

    if (addRowBtn) {
        addRowBtn.addEventListener('click', function () {
            ujSor();
        });
    }

    if (saveActiveBtn) {
        saveActiveBtn.addEventListener('click', function () {
            veglegesMentes('aktiv');
        });
    }

    if (saveArchiveBtn) {
        saveArchiveBtn.addEventListener('click', function () {
            veglegesMentes('archivalt');
        });
    }
});
