var dictionary = {
    hu: {
        notif: 'Értesítések',
        lang: 'Nyelv',
        prof_data: 'Profil adatok',
        account_type: 'Fiók típusa:',
        pass_placeholder: 'Új jelszó',
        logout: 'Kijelentkezés'
    },
    en: {
        notif: 'Notifications',
        lang: 'Language',
        prof_data: 'Profile Details',
        account_type: 'Account type:',
        pass_placeholder: 'New password',
        logout: 'Log out'
    }
};

function normalizeRole(rawRole) {
    return rawRole === 'admin' ? 'admin' : 'user';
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

function changeLanguage() {
    var langSelect = document.getElementById('langSelect');
    if (!langSelect) {
        return;
    }

    var lang = langSelect.value;
    if (lang === 'hu') {
        window.location.href = 'settings.html';
        return;
    }

    var entries = dictionary.en;
    var translatable = document.querySelectorAll('[data-lang]');

    Array.prototype.forEach.call(translatable, function (el) {
        var key = el.getAttribute('data-lang');
        if (!entries[key]) {
            return;
        }

        if (el.tagName === 'INPUT') {
            el.placeholder = entries[key];
        } else {
            el.innerText = entries[key];
        }
    });
}

function toggleProfile() {
    var details = document.getElementById('profileDetails');
    if (details) {
        details.classList.toggle('active');
    }
}

function setRole(role) {
    var normalizedRole = role === 'Admin' ? 'admin' : 'user';
    var adminBtn = document.getElementById('adminBtn');
    var userBtn = document.getElementById('userBtn');
    var roleDisplay = document.getElementById('displayRole');
    var adminSettings = document.getElementById('adminOnlySettings');

    if (adminBtn && userBtn) {
        adminBtn.classList.toggle('active', role === 'Admin');
        userBtn.classList.toggle('active', role === 'User');
    }

    localStorage.setItem('userRole', normalizedRole);

    if (roleDisplay) {
        roleDisplay.innerText = normalizedRole === 'admin' ? 'Administrator' : 'User';
    }

    if (adminSettings) {
        adminSettings.style.display = normalizedRole === 'admin' ? '' : 'none';
    }

    if (window.updateAdminOnlySidebarLinks) {
        window.updateAdminOnlySidebarLinks();
    }
}

document.addEventListener('DOMContentLoaded', function () {
    var role = normalizeRole(localStorage.getItem('userRole'));
    var adminSettings = document.getElementById('adminOnlySettings');
    var langSelect = document.getElementById('langSelect');
    var toggleProfileRow = document.getElementById('toggleProfileRow');
    var adminBtn = document.getElementById('adminBtn');
    var userBtn = document.getElementById('userBtn');

    setupSidebar(role);

    if (adminSettings && role !== 'admin') {
        adminSettings.style.display = 'none';
    }

    if (langSelect) {
        langSelect.value = 'en';
        langSelect.addEventListener('change', changeLanguage);
    }

    if (toggleProfileRow) {
        toggleProfileRow.addEventListener('click', toggleProfile);
    }

    if (adminBtn) {
        adminBtn.addEventListener('click', function (event) {
            event.stopPropagation();
            setRole('Admin');
        });
    }

    if (userBtn) {
        userBtn.addEventListener('click', function (event) {
            event.stopPropagation();
            setRole('User');
        });
    }

    if (adminBtn && userBtn) {
        adminBtn.classList.toggle('active', role === 'admin');
        userBtn.classList.toggle('active', role !== 'admin');
    }
});