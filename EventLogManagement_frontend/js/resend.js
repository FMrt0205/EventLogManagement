document.getElementById('resendBtn').addEventListener('click', async function() {
    const savedEmail = localStorage.getItem('resetEmail');

    if (!savedEmail) {
        alert("Hiba: Nem találtuk az email címet. Kérlek próbáld újra a folyamatot!");
        window.location.href = 'forgot-password.html';
        return;
    }

    const btn = this;
    btn.disabled = true;
    btn.innerText = "Küldés folyamatban...";

    try {
        const response = await fetch('http://localhost:5000/api/Auth/forgot-password', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({ email: savedEmail })
        });

        if (response.ok) {
            alert("A linket újra elküldtük!");
        } else {
            alert("Hiba történt az újraküldés során.");
        }
    } catch (error) {
        console.error("Hiba:", error);
    } finally {
        btn.disabled = false;
        btn.innerText = "Újraküldés";
    }
});