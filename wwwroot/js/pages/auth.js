// Login/Register page logic.

(function () {
  function showToast(message) {
    const toast = document.getElementById("toast");
    if (!toast) return;
    toast.textContent = message;
    toast.classList.add("show");
    toast.classList.add("pop");
    setTimeout(() => toast.classList.remove("pop"), 220);
    setTimeout(() => toast.classList.remove("show"), 2200);
  }

  function decodeJwt(token) {
    try {
      const parts = token.split(".");
      if (parts.length !== 3) return null;
      const payload = parts[1].replace(/-/g, "+").replace(/_/g, "/");
      const json = atob(payload);
      return JSON.parse(decodeURIComponent(
        json.split("").map(c => "%" + ("00" + c.charCodeAt(0).toString(16)).slice(-2)).join("")
      ));
    } catch {
      return null;
    }
  }

  async function onRegister(e) {
    e.preventDefault();
    const form = e.target;
    const msg = document.getElementById("registerMsg");
    msg.textContent = "";

    const payload = {
      username: form.username.value,
      email: form.email.value,
      password: form.password.value,
      roleName: form.roleName ? form.roleName.value : null
    };

    try {
      await window.VeloApi.apiFetch("/api/auth/register", {
        method: "POST",
        body: JSON.stringify(payload)
      });
      msg.innerHTML = "Account created. You can now login.";
      showToast("Registered successfully");
      form.reset();
    } catch (err) {
      msg.textContent = err.message || "Registration failed";
    }
  }

  async function onLogin(e) {
    e.preventDefault();
    const form = e.target;
    const msg = document.getElementById("loginMsg");
    msg.textContent = "";

    try {
      const resp = await window.VeloApi.apiFetch("/api/auth/login", {
        method: "POST",
        body: JSON.stringify({
          usernameOrEmail: form.usernameOrEmail.value,
          password: form.password.value
        })
      });

      // Persist token for API calls.
      localStorage.setItem("velo_token", resp.token);
      localStorage.setItem("velo_username", resp.username);

      showToast("Login successful");
      setTimeout(() => window.location.href = "/products.html", 450);
    } catch (err) {
      msg.textContent = err.message || "Login failed";
    }
  }

  function init() {
    window.VeloLayout?.init?.();
    const registerForm = document.getElementById("registerForm");
    if (registerForm) registerForm.addEventListener("submit", onRegister);
    const loginForm = document.getElementById("loginForm");
    if (loginForm) loginForm.addEventListener("submit", onLogin);
  }

  window.addEventListener("DOMContentLoaded", init);
})();

