function updateDashboardSidebar(role) {
    var adminLinkContainer = document.getElementById('adminOnlyLink');
    var currentPage = window.location.pathname.split('/').pop() || 'dashboard-en.html';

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

document.addEventListener('DOMContentLoaded', function () {
    var role = localStorage.getItem('userRole') || 'user';
    var roleDisplay = document.getElementById('displayRole');
    var welcomeText = document.getElementById('welcomeText');

    if (roleDisplay) {
        roleDisplay.innerText = role === 'admin' ? 'Administrator' : 'User';
    }

    updateDashboardSidebar(role);

    if (welcomeText) {
        var currentText = welcomeText.innerText || '';
        var userName = localStorage.getItem('userName') || 'Name XY';

        if (currentText.indexOf('Welcome') === 0) {
            welcomeText.innerText = 'Welcome, ' + userName + '!';
        }
    }
});
