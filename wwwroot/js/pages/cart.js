// Cart page: loads cart, allows quantity updates + removes items.

(function () {
  function getUserId() {
    return window.VeloApi?.getUserIdFromToken?.() ?? null;
  }

  function formatMoney(v) {
    if (v === null || v === undefined) return "-";
    try {
      return new Intl.NumberFormat(undefined, { style: "currency", currency: "USD" }).format(v);
    } catch {
      return `$${v}`;
    }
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

  function productImg(item) {
    return item.imageUrl ? item.imageUrl : "/images/products/product-placeholder.svg";
  }

  function renderItems(cart) {
    const grid = document.getElementById("cartItems");
    const totalPill = document.getElementById("cartTotalPill");
    if (!grid || !totalPill) return;

    const items = cart?.items ?? [];
    totalPill.textContent = `Total items: ${cart.totalQuantity ?? items.reduce((s, i) => s + i.quantity, 0)}`;

    if (!items.length) {
      grid.innerHTML = `
        <div class="card col-12">
          <div class="card-inner">
            <h3 style="margin:0 0 6px;">Your cart is empty</h3>
            <p class="muted" style="margin:0;">Add products to see them here.</p>
            <div style="margin-top:14px;">
              <a class="btn btn-primary" href="/products.html">Browse Products</a>
            </div>
          </div>
        </div>
      `;
      return;
    }

    grid.innerHTML = items.map(item => {
      return `
        <div class="card col-4 product-card" data-product="${item.productId}">
          <div class="product-img" style="height:160px;">
            <img alt="${item.productName}" src="${productImg(item)}">
          </div>
          <div class="card-inner">
            <div class="row" style="justify-content:space-between; align-items:flex-start;">
              <div>
                <div style="font-weight:850; line-height:1.2;">${item.productName}</div>
                <div class="muted" style="font-size:13px; margin-top:6px;">
                  SKU: ${item.sku}<br/>
                  Part #: ${item.partNumber}
                </div>
              </div>
              <div class="pill">${formatMoney(item.unitPrice)}</div>
            </div>

            <div class="hr"></div>

            <div class="row" style="justify-content:space-between;">
              <div class="pill">Qty</div>
              <div class="pill" style="min-width:56px; text-align:center;" data-qty>${item.quantity}</div>
            </div>

            <div class="row" style="margin-top:12px;">
              <button class="btn" data-minus type="button">-</button>
              <button class="btn" data-plus type="button">+</button>
              <button class="btn btn-danger" data-remove type="button">Remove</button>
            </div>
          </div>
        </div>
      `;
    }).join("");

    // Hook up actions.
    grid.querySelectorAll("[data-product]").forEach(card => {
      const productId = Number(card.getAttribute("data-product"));
      const qtyEl = card.querySelector("[data-qty]");

      card.querySelector("[data-plus]").addEventListener("click", async () => {
        const uid = getUserId();
        const current = Number(qtyEl.textContent);
        const next = current + 1;
        await updateQuantity(uid, productId, next);
      });

      card.querySelector("[data-minus]").addEventListener("click", async () => {
        const uid = getUserId();
        const current = Number(qtyEl.textContent);
        const next = current - 1;
        if (next <= 0) {
          await removeItem(uid, productId, card);
          return;
        }
        await updateQuantity(uid, productId, next);
      });

      card.querySelector("[data-remove]").addEventListener("click", async () => {
        const uid = getUserId();
        await removeItem(uid, productId, card);
      });
    });
  }

  async function refreshCart(userId) {
    const cart = await window.VeloApi.apiFetch(`/api/users/${userId}/cart`);
    renderItems(cart);
  }

  async function updateQuantity(userId, productId, quantity) {
    if (!userId) return window.location.href = "/login.html";
    await window.VeloApi.apiFetch(`/api/users/${userId}/cart/items/${productId}`, {
      method: "PUT",
      body: JSON.stringify({ quantity })
    });
    showToast("Cart updated");
    await refreshCart(userId);
  }

  async function removeItem(userId, productId, cardEl) {
    if (!userId) return window.location.href = "/login.html";

    // Lightweight UI animation before refresh.
    cardEl.style.transition = "opacity .18s ease, transform .18s ease";
    cardEl.style.opacity = "0";
    cardEl.style.transform = "translateY(6px)";

    await window.VeloApi.apiFetch(`/api/users/${userId}/cart/items/${productId}`, { method: "DELETE" });
    showToast("Removed from cart");

    // Ensure cart reflects changes.
    await refreshCart(userId);
  }

  async function init() {
    window.VeloLayout?.init?.();

    const userId = getUserId();
    if (!userId) {
      const grid = document.getElementById("cartItems");
      if (grid) {
        grid.innerHTML = `
          <div class="card col-12">
            <div class="card-inner">
              <h3 style="margin:0 0 8px;">Login required</h3>
              <p class="muted" style="margin:0 0 14px;">Your cart is linked to your account.</p>
              <a class="btn btn-primary" href="/login.html">Go to Login</a>
            </div>
          </div>
        `;
      }
      return;
    }

    await refreshCart(userId);
  }

  window.addEventListener("DOMContentLoaded", init);
})();

