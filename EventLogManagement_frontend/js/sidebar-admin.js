function normalizeSidebarRole(rawRole) {
    return rawRole === 'admin' ? 'admin' : 'user';
}

function parseJwtSafely(token) {
    try {
        var base64 = token.split('.')[1];
        if (!base64) return null;

        var jsonPayload = decodeURIComponent(atob(base64).split('').map(function(c) {
            return '%' + ('00' + c.charCodeAt(0).toString(16)).slice(-2);
        }).join(''));

        return JSON.parse(jsonPayload);
    } catch (error) {
        return null;
    }
}

function getLoggedInUserName() {
    var storedUserName = localStorage.getItem('userName');
    if (storedUserName && storedUserName.trim()) {
        return storedUserName.trim();
    }

    var token = localStorage.getItem('token') || localStorage.getItem('userToken');
    if (!token) return '';

    var decoded = parseJwtSafely(token);
    if (!decoded) return '';

    var firstName = decoded['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/givenname'] || decoded.given_name || '';
    var lastName = decoded['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/surname'] || decoded.family_name || '';
    var fullName = (firstName + ' ' + lastName).trim();

    if (!fullName) {
        fullName = decoded.name || decoded.unique_name || '';
    }

    if (fullName) {
        localStorage.setItem('userName', fullName);
    }

    return fullName;
}

function updateSidebarProfileName() {
    var profileName = document.querySelector('.profile-name');
    if (!profileName) return;

    var userName = getLoggedInUserName();
    if (userName) {
        profileName.textContent = userName;
    }
}

function getSidebarOpenThreshold() {
    var cssValue = window.getComputedStyle(document.documentElement).getPropertyValue('--sidebar-width');
    var parsed = parseInt(cssValue, 10);
    return Number.isNaN(parsed) ? 280 : parsed;
}

function applySidebarPointerState(x) {
    var hasLayout = document.querySelector('.sidebar') && document.querySelector('.main-content');
    if (!hasLayout) return;

    var shouldOpen = typeof x === 'number' && x <= getSidebarOpenThreshold();
    document.body.classList.toggle('sidebar-force-open', shouldOpen);
}

function setupSidebarPointerPersistence() {
    if (!window.matchMedia('(hover: hover) and (pointer: fine)').matches) return;

    var storedX = parseInt(sessionStorage.getItem('sidebarMouseX'), 10);
    if (!Number.isNaN(storedX)) {
        applySidebarPointerState(storedX);
    }

    document.addEventListener('mousemove', function(event) {
        var x = event.clientX;
        sessionStorage.setItem('sidebarMouseX', String(x));
        applySidebarPointerState(x);
    }, { passive: true });
}

function updateAdminOnlySidebarLinks() {
    var role = normalizeSidebarRole(localStorage.getItem('userRole'));
    var adminOnlyLinks = document.querySelectorAll('[data-admin-only="true"]');
    var showAdminLinks = role === 'admin';

    Array.prototype.forEach.call(adminOnlyLinks, function(link) {
        link.hidden = !showAdminLinks;
        link.setAttribute('aria-hidden', showAdminLinks ? 'false' : 'true');
        link.style.display = showAdminLinks ? '' : 'none';
    });
}

function initializeSidebarAdminUi() {
    updateSidebarProfileName();
    updateAdminOnlySidebarLinks();
    setupSidebarPointerPersistence();
}

if (document.readyState === 'loading') {
    document.addEventListener('DOMContentLoaded', initializeSidebarAdminUi);
} else {
    initializeSidebarAdminUi();
}