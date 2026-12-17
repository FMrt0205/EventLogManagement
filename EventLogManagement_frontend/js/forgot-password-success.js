document.addEventListener('DOMContentLoaded', function () {
    var resendBtn = document.getElementById('resendBtn');
    if (!resendBtn) {
        return;
    }

    resendBtn.removeAttribute('onclick');
});