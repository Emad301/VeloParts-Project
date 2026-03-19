// Home page: featured brands carousel + featured products grid.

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

  function getUserId() {
    return window.VeloApi?.getUserIdFromToken?.() ?? null;
  }

  async function renderBrandsCarousel() {
    const track = document.getElementById("brandTrack");
    if (!track) return;

    // Fetch brands from backend (logos are stored in LogoUrl).
    let brands = [];
    try {
      brands = await window.VeloApi.apiFetch("/api/carbrands");
    } catch (e) {
      // If backend has no brands yet, show placeholders.
      brands = [];
    }

    const list = (brands && brands.length)
      ? brands.slice(0, 5)
      : [
          { brandId: 0, brandName: "Brand", logoUrl: null, country: null },
          { brandId: 1, brandName: "Brand", logoUrl: null, country: null },
          { brandId: 2, brandName: "Brand", logoUrl: null, country: null },
          { brandId: 3, brandName: "Brand", logoUrl: null, country: null },
          { brandId: 4, brandName: "Brand", logoUrl: null, country: null }
        ];

    // Simple slider: each item uses full width.
    let index = 0;
    track.innerHTML = list.map(b => {
      const logo = b.logoUrl ? b.logoUrl : "/images/brands/brand-placeholder.svg";
      return `
        <div class="carousel-item">
          <div class="carousel-brand">
            <div class="carousel-logo">
              <img alt="${b.brandName}" src="${logo}">
            </div>
            <div>
              <h3>${b.brandName}</h3>
              <p class="model-hint">${b.country ? b.country : "Car maker"}</p>
              <div style="margin-top:10px;">
                <img id="modelImg-${b.brandId}" alt="Model placeholder" src="/images/models/model-placeholder.svg"
                     style="height:46px; width:46px; border-radius:16px; border:1px solid rgba(255,255,255,.12); background:rgba(255,255,255,.04); object-fit:contain;">
              </div>
            </div>
          </div>
        </div>
      `;
    }).join("");

    function update() {
      track.style.transform = `translateX(${-index * 100}%)`;
    }

    // Try to enrich the active brand with its first model name (lightweight).
    async function updateModelHint() {
      try {
        if (!brands || !brands[index] || !brands[index].brandId) return;
        const brandId = brands[index].brandId;
        const models = await window.VeloApi.apiFetch(`/api/carbrands/${brandId}/carmodels`);
        const active = track.children[index];
        if (active && models && models.length) {
          const hint = active.querySelector(".model-hint");
          if (hint) {
            hint.textContent = `Featured model: ${models[0].modelName} (${models[0].yearStart}-${models[0].yearEnd})`;
          }

          // We don't store model images; use a consistent placeholder image.
          const modelImg = active.querySelector(`#modelImg-${brandId}`);
          if (modelImg) modelImg.src = "/images/models/model-placeholder.svg";
        }
      } catch {
        // ignore
      }
    }

    update();
    await updateModelHint();

    setInterval(async () => {
      index = (index + 1) % list.length;
      update();
      await updateModelHint();
    }, 4200);
  }

  function formatMoney(v) {
    if (v === null || v === undefined) return "-";
    try {
      return new Intl.NumberFormat(undefined, { style: "currency", currency: "USD" }).format(v);
    } catch {
      return `$${v}`;
    }
  }

  async function renderFeaturedProducts() {
    const grid = document.getElementById("featuredProducts");
    if (!grid) return;

    let products = [];
    try {
      products = await window.VeloApi.apiFetch("/api/products");
    } catch (e) {
      products = [];
    }

    const list = (products && products.length)
      ? products.slice(0, 8)
      : [];

    if (!list.length) {
      grid.innerHTML = `<div class="card col-12"><div class="card-inner muted">No products yet.</div></div>`;
      return;
    }

    const tokenUserId = getUserId();

    grid.innerHTML = list.map(p => {
      const img = p.imageUrl ? p.imageUrl : "/images/products/product-placeholder.svg";
      const desc = p.description ? p.description : "—";
      const canAdd = tokenUserId && tokenUserId > 0;

      return `
        <div class="card col-3 product-card">
          <div class="product-img">
            <img alt="${p.productName}" src="${img}">
          </div>
          <div class="card-inner">
            <div class="row" style="justify-content:space-between;">
              <div style="font-weight:800; line-height:1.2;">${p.productName}</div>
              <div class="pill">${formatMoney(p.unitPrice)}</div>
            </div>
            <div style="color:var(--muted); margin-top:8px; font-size:13px; min-height:38px;">
              ${desc}
            </div>
            <div class="product-meta">
              <div class="pill">${p.categoryName ?? "Category"}</div>
              <div class="pill">${p.supplierName ?? "Supplier"}</div>
            </div>

            <div style="margin-top:12px; display:flex; gap:10px; align-items:center; flex-wrap:wrap;">
              <button class="btn btn-primary" ${canAdd ? "" : "disabled"} data-add="${p.productId}">
                Add to Cart
              </button>
              <a class="btn" href="/products.html" style="padding:10px 12px;">Details</a>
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

    // Hook up add-to-cart.
    grid.querySelectorAll("[data-add]").forEach(btn => {
      btn.addEventListener("click", async () => {
        const userId = getUserId();
        const productId = Number(btn.getAttribute("data-add"));
        if (!userId) {
          window.location.href = "/login.html";
          return;
        }
        try {
          await window.VeloApi.apiFetch(`/api/users/${userId}/cart/items`, {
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

  async function init() {
    window.VeloLayout?.init?.();
    renderBrandsCarousel();
    await renderFeaturedProducts();
  }

  window.addEventListener("DOMContentLoaded", init);
})();

