// Products page: lists products, shows images, hover details, and supports add-to-cart.

(function () {
  function formatMoney(v) {
    if (v === null || v === undefined) return "-";
    try {
      return new Intl.NumberFormat(undefined, { style: "currency", currency: "USD" }).format(v);
    } catch {
      return `$${v}`;
    }
  }

  function getUserId() {
    return window.VeloApi?.getUserIdFromToken?.() ?? null;
  }

  function showToast(message) {
    const toast = document.getElementById("toast");
    if (!toast) return;
    toast.textContent = message;
    toast.classList.add("show");
    toast.classList.add("pop");
    setTimeout(() => toast.classList.remove("pop"), 220);
    setTimeout(() => toast.classList.remove("show"), 2200);
  }

  function renderStars(avg) {
    const val = Math.round(avg * 10) / 10;
    const full = Math.floor(val);
    const half = val - full >= 0.5 ? 1 : 0;
    const empty = 5 - full - half;
    return "★".repeat(full) + (half ? "☆" : "") + "✩".repeat(empty);
  }

  async function getRatingAvg(productId, userId) {
    // Backend route includes userId in path, but service only uses productId.
    const reviews = await window.VeloApi.apiFetch(`/api/users/${userId}/products/${productId}/reviews`);
    if (!reviews || !reviews.length) return null;
    const sum = reviews.reduce((a, r) => a + Number(r.rating || 0), 0);
    return sum / reviews.length;
  }

  async function init() {
    window.VeloLayout?.init?.();

    const grid = document.getElementById("productGrid");
    if (!grid) return;

    let products = [];
    try {
      products = await window.VeloApi.apiFetch("/api/products");
    } catch (e) {
      products = [];
    }

    const userId = getUserId();

    // Build UI placeholders first (fast).
    const list = products || [];
    grid.innerHTML = list.map(p => {
      const img = p.imageUrl ? p.imageUrl : "/images/products/product-placeholder.svg";
      const desc = p.description ? p.description : "—";
      return `
        <div class="card col-3 product-card" data-product="${p.productId}">
          <div class="product-img">
            <img alt="${p.productName}" src="${img}">
          </div>
          <div class="card-inner">
            <div class="row" style="justify-content:space-between;">
              <div style="font-weight:800; line-height:1.2;">${p.productName}</div>
              <div class="pill">${formatMoney(p.unitPrice)}</div>
            </div>

            <div class="muted" style="margin-top:8px; font-size:13px; min-height:40px;">
              ${desc}
            </div>

            <div class="row" style="margin-top:10px; justify-content:space-between;">
              <div class="pill">${p.categoryName ?? "Category"}</div>
              <div class="pill">${p.supplierName ?? "Supplier"}</div>
            </div>

            <div style="margin-top:10px;">
              <div id="rating-${p.productId}" class="pill" style="display:inline-block;">
                ${userId ? "Loading rating..." : "Login to view rating"}
              </div>
            </div>

            <div style="margin-top:12px; display:flex; gap:10px; flex-wrap:wrap; align-items:center;">
              <button class="btn btn-primary" ${userId ? "" : "disabled"} data-add="${p.productId}">
                Add to Cart
              </button>
            </div>
          </div>

          <div class="overlay" aria-hidden="true">
            <div class="overlay-content">
              <div class="details">
                SKU: <b>${p.sku ?? ""}</b><br/>
                Part #: <b>${p.partNumber ?? ""}</b>
              </div>
            </div>
          </div>
        </div>
      `;
    }).join("");

    // Rating: keep it lightweight by only calculating for first 8 items.
    if (userId) {
      const first = list.slice(0, 8);
      await Promise.all(first.map(async p => {
        try {
          const avg = await getRatingAvg(p.productId, userId);
          const el = document.getElementById(`rating-${p.productId}`);
          if (el) {
            el.textContent = avg === null ? "No ratings" : `Rating: ${avg.toFixed(1)} / 5`;
          }
        } catch {
          const el = document.getElementById(`rating-${p.productId}`);
          if (el) el.textContent = "Rating unavailable";
        }
      }));
    }

    // Add-to-cart actions (with lightweight cart update feedback).
    grid.querySelectorAll("[data-add]").forEach(btn => {
      btn.addEventListener("click", async () => {
        const uid = getUserId();
        if (!uid) return window.location.href = "/login.html";
        const productId = Number(btn.getAttribute("data-add"));
        try {
          await window.VeloApi.apiFetch(`/api/users/${uid}/cart/items`, {
            method: "POST",
            body: JSON.stringify({ productId, quantity: 1 })
          });
          showToast("Added to cart");
        } catch (e) {
          showToast(e.message || "Failed to add to cart");
        }
      });
    });
  }

  window.addEventListener("DOMContentLoaded", init);
})();

