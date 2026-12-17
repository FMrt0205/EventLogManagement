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

function loadSavedData() {
    var mentett = localStorage.getItem('temp_naplo_adatok');
    if (!mentett) {
        return;
    }

    var d = JSON.parse(mentett);
    setInputValue('v_rendszer', d.v_rendszer || '');
    setInputValue('hazai_csapat', sanitizeTeamName(d.hazai || ''));
    setInputValue('vendeg_csapat', sanitizeTeamName(d.vendeg || ''));

    if (d.datum_teljes) {
        var parts = d.datum_teljes.split(' ');
        setInputValue('m_datum', parts[0] || '');
        if (parts[1]) {
            var time = parts[1].split(':');
            setInputValue('m_ora', time[0] || '');
            setInputValue('m_perc', time[1] || '');
        }
    }

    setInputValue('bizt_nev', d.bizt_nev || '');
    setInputValue('bizt_tel', d.bizt_tel || '');
    setInputValue('rendezo_szerv', d.rendezo || '');
    setInputValue('forendezo', d.forendezo || '');
    setInputValue('naplo_nev', d.naplo_nev || '');
    setInputValue('naplo_tel', d.naplo_tel || '');
    setInputValue('eu_szerv', d.eu_szerv || '');
    setInputValue('eu_szemely', d.eu_szemely || '');
    setInputValue('kat_szerv', d.kat_szerv || '');
    setInputValue('kat_szemely', d.kat_szemely || '');
}

function sanitizeTeamName(value) {
    var trimmed = String(value || '').trim();
    var normalized = trimmed.toLowerCase();

    if (
        normalized === 'hazai' ||
        normalized === 'vendeg' ||
        normalized === 'vendég' ||
        normalized === 'home' ||
        normalized === 'guest' ||
        normalized === 'away'
    ) {
        return '';
    }

    return trimmed;
}

function setInputValue(id, value) {
    var element = document.getElementById(id);
    if (element) {
        element.value = value;
    }
}

document.addEventListener('DOMContentLoaded', function () {
    var role = localStorage.getItem('userRole') || 'user';
    var form = document.getElementById('ujNaploForm');

    setupSidebar(role);
    loadSavedData();

    if (!form) {
        return;
    }

    form.addEventListener('submit', function (event) {
        event.preventDefault();

        var datumTeljes = (document.getElementById('m_datum').value || '') +
            ' ' + (document.getElementById('m_ora').value || '') +
            ':' + (document.getElementById('m_perc').value || '');

        var adatok = {
            v_rendszer: document.getElementById('v_rendszer').value,
            hazai: document.getElementById('hazai_csapat').value,
            vendeg: document.getElementById('vendeg_csapat').value,
            datum_teljes: datumTeljes.trim(),
            bizt_nev: document.getElementById('bizt_nev').value,
            bizt_tel: document.getElementById('bizt_tel').value,
            rendezo: document.getElementById('rendezo_szerv').value,
            forendezo: document.getElementById('forendezo').value,
            naplo_nev: document.getElementById('naplo_nev').value,
            naplo_tel: document.getElementById('naplo_tel').value,
            eu_szerv: document.getElementById('eu_szerv').value,
            eu_szemely: document.getElementById('eu_szemely').value,
            kat_szerv: document.getElementById('kat_szerv').value,
            kat_szemely: document.getElementById('kat_szemely').value
        };

        localStorage.setItem('temp_naplo_adatok', JSON.stringify(adatok));
        window.location.href = 'uj-naplo-tabla-en.html';
    });
});
