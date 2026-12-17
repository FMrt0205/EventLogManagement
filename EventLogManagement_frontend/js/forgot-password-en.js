document.addEventListener("DOMContentLoaded", function () {
  document
    .getElementById("forgotPasswordForm")
    .addEventListener("submit", async function (event) {
      event.preventDefault();

      const emailValue = document.getElementById("forgotEmail").value;

      try {
        const response = await fetch(
          "http://localhost:5000/api/Auth/forgot-password",
          {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify({ email: emailValue }),
          },
        );

        if (response.ok) {
          localStorage.setItem("resetEmail", emailValue);
          window.location.href = "forgot-password-success-en.html";
        } else {
          const hiba = await response.text();
          let uzenet = hiba;
          try {
            const adat = JSON.parse(hiba);
            if (Array.isArray(adat)) {
              uzenet = adat.map((er) => er.errorMessage).join("\n");
            }
          } catch (e) {
          }
          alert("Error: " + uzenet);
        }
      } catch (error) {
        console.error("Network error:", error);
        alert("Server not available!");
      }
    });
});
