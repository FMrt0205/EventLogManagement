document.addEventListener("DOMContentLoaded", function () {
  var loginForm = document.getElementById("loginForm");
  var emailInput = document.getElementById("email");
  var passwordInput = document.getElementById("password");
  var errorMessage = document.getElementById("loginError");

  function clearLoginError() {
    emailInput.classList.remove("input-error");
    passwordInput.classList.remove("input-error");
    if (errorMessage) {
      errorMessage.hidden = true;
      errorMessage.textContent = "";
    }
  }

  function showLoginError(message) {
    emailInput.classList.add("input-error");
    passwordInput.classList.add("input-error");
    if (errorMessage) {
      errorMessage.textContent = message;
      errorMessage.hidden = false;
    }
  }

  emailInput.addEventListener("input", clearLoginError);
  passwordInput.addEventListener("input", clearLoginError);

  loginForm.addEventListener("submit", async function (event) {
    event.preventDefault();

    clearLoginError();

    var emailValue = emailInput.value;
    var passwordValue = passwordInput.value;

    try {
      const response = await fetch(
        "http://localhost:5000/api/Auth/login",
        {
          method: "POST",
          headers: { "Content-Type": "application/json" },
          body: JSON.stringify({ email: emailValue, password: passwordValue }),
        },
      );

      if (response.ok) {
        const result = await response.json();
        localStorage.setItem("token", result.token);

        const decoded = parseJwt(result.token);
        const role =
          decoded[
            "http://schemas.microsoft.com/ws/2008/06/identity/claims/role"
          ];
        const firstName =
          decoded[
            "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/givenname"
          ];
        const lastName =
          decoded[
            "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/surname"
          ];

        localStorage.setItem(
          "userRole",
          String(role || "").toLowerCase() === "admin" ? "admin" : "user",
        );
        localStorage.setItem("userName", (firstName + " " + lastName).trim());

        window.location.href = "pages/dashboard-en.html";
      } else {
        showLoginError("The email and/or password is incorrect.");
      }
    } catch (error) {
      console.error("Network error:", error);
      alert("The server is unavailable!");
    }
  });
});

function parseJwt(token) {
  const base64 = token.split(".")[1];
  const jsonPayload = decodeURIComponent(
    atob(base64)
      .split("")
      .map(function (c) {
        return "%" + ("00" + c.charCodeAt(0).toString(16)).slice(-2);
      })
      .join(""),
  );
  return JSON.parse(jsonPayload);
}
