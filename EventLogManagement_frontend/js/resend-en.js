document.getElementById('resendBtn').addEventListener('click', async function() {
    const savedEmail = localStorage.getItem('resetEmail');

    if (!savedEmail) {
        alert("Error: Email not found. Please try the process again!");
        window.location.href = 'forgot-password-en.html';
        return;
    }

    const btn = this;
    btn.disabled = true;
    btn.innerText = "Sending...";

    try {
        const response = await fetch('http://localhost:5000/api/Auth/forgot-password', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({ email: savedEmail })
        });

        if (response.ok) {
            alert("The link has been resent!");
        } else {
            alert("An error occurred while resending the link.");
        }
    } catch (error) {
        console.error("Error:", error);
    } finally {
        btn.disabled = false;
        btn.innerText = "Resend";
    }
});