document.addEventListener("DOMContentLoaded", function () {
  const urlParams = new URLSearchParams(window.location.search);
  const token = urlParams.get("token");

  if (!token) {
    alert("Érvénytelen vagy lejárt link!");
    window.location.href = "../index.html";
    return;
  }

  document
    .getElementById("resetPasswordForm")
    .addEventListener("submit", async function (event) {
      event.preventDefault();

      const newPassword = document.getElementById("newPassword").value;
      const confirmPassword = document.getElementById("confirmPassword").value;

      if (newPassword !== confirmPassword) {
        alert("A két jelszó nem egyezik!");
        return;
      }

      try {
        const response = await fetch(
          "http://localhost:5000/api/Auth/reset-password",
          {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify({ token: token, newPassword: newPassword }),
          },
        );

        if (response.ok) {
          alert("Jelszó sikeresen megváltoztatva!");
          window.location.href = "../index.html";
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
          alert("Hiba: " + uzenet);
        }
      } catch (error) {
        console.error("Hálózati hiba:", error);
        alert("A szerver nem elérhető!");
      }
    });
});
