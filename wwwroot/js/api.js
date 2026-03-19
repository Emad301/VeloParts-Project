// Small API client used by all frontend pages.
// Keeps fetch logic centralized and adds the JWT token header when available.

window.VeloApi = (() => {
  const getToken = () => localStorage.getItem("velo_token");

  function decodeJwt(token) {
    // Decodes payload only (no signature verification).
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

  function getUserIdFromToken() {
    const token = getToken();
    if (!token) return null;
    const payload = decodeJwt(token);
    if (!payload) return null;
    // Our AuthService uses "sub" as userId string.
    if (payload.sub) return Number(payload.sub);
    if (payload.nameid) return Number(payload.nameid);
    return null;
  }

  async function apiFetch(path, options = {}) {
    const token = getToken();
    const headers = new Headers(options.headers || {});

    headers.set("Accept", "application/json");
    if (!(options.body instanceof FormData)) {
      headers.set("Content-Type", "application/json");
    }

    if (token) headers.set("Authorization", `Bearer ${token}`);

    const resp = await fetch(path, {
      ...options,
      headers,
    });

    // Try to return JSON (otherwise bubble a useful message).
    const contentType = resp.headers.get("content-type") || "";
    if (contentType.includes("application/json")) {
      const data = await resp.json();
      if (!resp.ok) throw new Error(data?.message || `Request failed: ${resp.status}`);
      return data;
    }

    if (!resp.ok) throw new Error(`Request failed: ${resp.status}`);
    return await resp.text();
  }

  return { apiFetch, getUserIdFromToken };
})();

