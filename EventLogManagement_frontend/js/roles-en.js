document.addEventListener('DOMContentLoaded', function () {
    var roleOptions = document.querySelectorAll('.role-option');

    roleOptions.forEach(function (option) {
        var role = option.getAttribute('data-role');
        if (!role) {
            return;
        }

        function selectRole() {
            localStorage.setItem('userRole', role);
            window.location.href = 'dashboard-en.html';
        }

        option.addEventListener('click', function () {
            selectRole();
        });

        option.addEventListener('keydown', function (event) {
            if (event.key === 'Enter' || event.key === ' ') {
                event.preventDefault();
                selectRole();
            }
        });
    });
});
