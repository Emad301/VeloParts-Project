// Renders the top navigation header and user menu.
// Called by each page on load.

window.VeloLayout = (() => {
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

  function getUsername() {
    const token = localStorage.getItem("velo_token");
    if (!token) return null;
    const payload = decodeJwt(token);
    if (!payload) return null;

    // ClaimTypes.Name usually maps to a long URI. Try common keys.
    return payload["name"] ||
      payload["http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name"] ||
      payload["unique_name"] ||
      null;
  }

  function logout() {
    localStorage.removeItem("velo_token");
    localStorage.removeItem("velo_username");
    // Redirect to home (hard navigation).
    window.location.href = "/index.html";
  }

  function renderActiveNav() {
    const path = window.location.pathname.split("/").pop() || "";
    document.querySelectorAll("[data-nav]").forEach(el => {
      const href = el.getAttribute("data-nav");
      el.classList.toggle("active", href === path);
    });
  }

  function init() {
    const el = document.getElementById("header");
    if (!el) return;

    const username = getUsername();
    if (username && !localStorage.getItem("velo_username")) {
      localStorage.setItem("velo_username", username);
    }

    el.innerHTML = `
      <div class="header-inner">
        <div class="brand">
          <div class="brand-mark" aria-hidden="true"></div>
          <span>VeloParts</span>
        </div>
        <nav class="nav" aria-label="Primary navigation">
          <a data-nav="index.html" href="/index.html">Home</a>
          <a data-nav="products.html" href="/products.html">Products</a>
          <a data-nav="cart.html" href="/cart.html">Cart</a>
        </nav>
        <div class="row" style="justify-content:flex-end">
          ${username
            ? `<button class="btn" id="logoutBtn" type="button">Logout</button><span class="pill" id="userPill">${username}</span>`
            : `<a class="btn btn-primary" href="/login.html">Login</a>`}
        </div>
      </div>
    `;

    renderActiveNav();
    const logoutBtn = document.getElementById("logoutBtn");
    if (logoutBtn) logoutBtn.addEventListener("click", logout);
  }

  return { init };
})();

