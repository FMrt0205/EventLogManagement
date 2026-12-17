var users = [];
var pendingDeleteUserId = null;

var API_BASE = 'http://localhost:5000/api';

function getAuthHeaders() {
    var token = localStorage.getItem('token');
    return {
        'Content-Type': 'application/json',
        'Authorization': 'Bearer ' + token
    };
}

async function readErrorMessage(response) {
    var text = await response.text();
    try {
        var data = JSON.parse(text);
        if (Array.isArray(data)) {
            return data.map(function (er) { return er.errorMessage; }).join('\n');
        }
    } catch (e) {
    }
    return text || ('Error: ' + response.status);
}

async function fetchUsers() {
    try {
        var response = await fetch(API_BASE + '/Auth/users', {
            method: 'GET',
            headers: getAuthHeaders()
        });
        if (response.status === 401 || response.status === 403) {
            window.location.href = '../index-en.html';
            return;
        }
        if (!response.ok) throw new Error('Network error: ' + response.status);
        var data = await response.json();
        users = data.map(function(u) {
            return {
                id: u.userid,
                nev: ((u.first_name || '') + ' ' + (u.last_name || '')).trim(),
                email: u.email,
                role: u.roleid === 1 ? 'Administrator' : 'User',
                last: '-'
            };
        });
        renderUsers();
    } catch (error) {
        console.error('Error loading users:', error);
        alert('Failed to load users!');
    }
}

function setupSidebar(role) {
    var roleDisplay = document.getElementById('displayRole');
    var adminLinkContainer = document.getElementById('adminOnlyLink');
    var currentPage = window.location.pathname.split('/').pop() || 'dashboard-en.html';
    var navMap = {
        'dashboard-en.html': 'nav-dashboard',
        'uj-naplo-en.html': 'nav-uj-naplo',
        'uj-naplo-tabla-en.html': 'nav-uj-naplo',
        'aktiv-en.html': 'nav-aktiv',
        'archivalt-en.html': 'nav-archivalt',
        'settings-en.html': 'nav-settings'
    };

    if (roleDisplay) {
        roleDisplay.innerText = role === 'admin' ? 'Administrator' : 'User';
    }

    if (adminLinkContainer) {
        adminLinkContainer.innerHTML = '';
    }

    var activeId = navMap[currentPage];
    if (activeId) {
        var activeElement = document.getElementById(activeId);
        if (activeElement) {
            activeElement.classList.add('active');
        }
    }
}

function escapeHtml(value) {
    return String(value)
        .replace(/&/g, '&amp;')
        .replace(/</g, '&lt;')
        .replace(/>/g, '&gt;')
        .replace(/"/g, '&quot;');
}

function renderUsers() {
    var userTable = document.getElementById('userTableBody');
    if (!userTable) {
        return;
    }

    userTable.innerHTML = users.map(function (user) {
        var roleClass = user.role === 'Administrator' ? 'admin-color' : 'user-color';
        return (
            '<tr>' +
                '<td><b>' + escapeHtml(user.nev) + '</b></td>' +
                '<td><a href="mailto:' + escapeHtml(user.email) + '" class="email-cell">' + escapeHtml(user.email) + '</a></td>' +
                '<td><span class="role-text ' + roleClass + '">' + escapeHtml(user.role) + '</span></td>' +
                '<td style="color: #999;">' + escapeHtml(user.last) + '</td>' +
                '<td>' +
                    '<button class="delete-btn" onclick="openDeleteModal(' + user.id + ')" title="Delete user">' +
                        '<svg width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round">' +
                            '<polyline points="3 6 5 6 21 6"/>' +
                            '<path d="M19 6l-1 14a2 2 0 0 1-2 2H8a2 2 0 0 1-2-2L5 6"/>' +
                            '<path d="M10 11v6"/><path d="M14 11v6"/>' +
                            '<path d="M9 6V4a1 1 0 0 1 1-1h4a1 1 0 0 1 1 1v2"/>' +
                        '</svg>' +
                    '</button>' +
                '</td>' +
            '</tr>'
        );
    }).join('');
}

function openAddModal() {
    document.getElementById('addUserForm').reset();
    document.getElementById('addUserModal').classList.add('active');
}

function closeAddModal() {
    document.getElementById('addUserModal').classList.remove('active');
}

function openDeleteModal(userId) {
    pendingDeleteUserId = userId;
    document.getElementById('deleteModal').classList.add('active');
}

function closeDeleteModal() {
    pendingDeleteUserId = null;
    document.getElementById('deleteModal').classList.remove('active');
}

document.addEventListener('DOMContentLoaded', function () {
    var role = localStorage.getItem('userRole') || 'user';

    if (role !== 'admin') {
        window.location.href = 'dashboard-en.html';
        return;
    }

    setupSidebar(role);
    fetchUsers();

    document.getElementById('addUserBtn').addEventListener('click', openAddModal);
    document.getElementById('cancelAddBtn').addEventListener('click', closeAddModal);

    document.getElementById('addUserForm').addEventListener('submit', async function (e) {
        e.preventDefault();
        var nev = document.getElementById('newName').value.trim();
        var email = document.getElementById('newEmail').value.trim();
        var phone = document.getElementById('newPhone').value.trim();
        var password = document.getElementById('newPassword').value;
        var roleid = parseInt(document.getElementById('newRole').value, 10);

        if (!nev || !email || !phone || !password) return;

        var nameParts = nev.split(' ');
        var firstName = nameParts.slice(0, -1).join(' ') || nev;
        var lastName = nameParts.length > 1 ? nameParts[nameParts.length - 1] : '';

        try {
            var response = await fetch(API_BASE + '/Auth/create-user', {
                method: 'POST',
                headers: getAuthHeaders(),
                body: JSON.stringify({
                    email: email,
                    password: password,
                    first_name: firstName,
                    last_name: lastName,
                    phone_number: phone,
                    roleid: roleid
                })
            });
            if (response.status === 401 || response.status === 403) { window.location.href = '../index-en.html'; return; }
            if (!response.ok) {
                alert(await readErrorMessage(response));
                return;
            }
            closeAddModal();
            await fetchUsers();
        } catch (error) {
            console.error('Error adding user:', error);
            alert('Failed to add user!');
        }
    });

    document.getElementById('cancelDeleteBtn').addEventListener('click', closeDeleteModal);

    document.getElementById('confirmDeleteBtn').addEventListener('click', async function () {
        if (pendingDeleteUserId !== null) {
            try {
                var response = await fetch(API_BASE + '/Auth/delete-user/' + pendingDeleteUserId, {
                    method: 'DELETE',
                    headers: getAuthHeaders()
                });
                if (response.status === 401 || response.status === 403) { window.location.href = '../index-en.html'; return; }
                if (!response.ok) {
                    alert(await readErrorMessage(response));
                    closeDeleteModal();
                    return;
                }
                closeDeleteModal();
                await fetchUsers();
            } catch (error) {
                console.error('Delete error:', error);
                alert('Failed to delete user!');
            }
        }
    });

    document.getElementById('addUserModal').addEventListener('click', function (e) {
        if (e.target === this) closeAddModal();
    });

    document.getElementById('deleteModal').addEventListener('click', function (e) {
        if (e.target === this) closeDeleteModal();
    });
});
