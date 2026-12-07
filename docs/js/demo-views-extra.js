// 1:1 Mirror of Management, ManagerOperations (6 tabs), Trainers, TrainerNotes, StaffAccounts, AuditLogs, MemberPortal, TrainerDashboard
(function (global) {
  function createExtraViews(ctx) {
    const {
      Store,
      esc,
      fmtDate,
      fmtTime,
      fmtMoney,
      toast,
      eyeBtnHtml,
      openDrawer,
      closeDrawer,
      renderMain,
    } = ctx;

    // ---- PRODUCTS ----
    function viewProducts() {
      const db = Store.load();
      return `
        <div class="space-y-3.5">
          <div class="vip-page-header">
            <div><h1 class="vip-page-title">Products</h1></div>
            <button type="button" id="btn-add-product" data-vip-drawer-trigger data-drawer-title="Add Product" class="vip-btn vip-btn-primary">+ Add Product</button>
          </div>
          <div class="vip-card flex flex-wrap items-center justify-between gap-3 p-4">
            <input type="text" class="vip-input max-w-md" data-table-filter="#productsTable" placeholder="Filter by product name, barcode, or category..." />
            <span class="text-xs font-medium text-neutral-500 dark:text-neutral-400">${db.products.length} product(s)</span>
          </div>
          <div class="vip-card overflow-hidden">
            <div class="vip-table-wrap">
              <table id="productsTable" class="vip-table">
                <thead><tr><th>Name</th><th>Barcode</th><th>Category</th><th>Purchase</th><th>Selling</th><th>Stock</th><th>Status</th><th class="text-right">Actions</th></tr></thead>
                <tbody>
                  ${
                    db.products.length === 0
                      ? '<tr data-empty-row><td colspan="8" class="py-10 text-center text-neutral-500 dark:text-neutral-400">No products found.</td></tr>'
                      : db.products
                          .map((item) => {
                            const cat = db.categories.find(
                              (c) => c.id === item.categoryId,
                            );
                            const low = item.currentStock <= item.minimumStock;
                            return `
                          <tr>
                            <td class="font-semibold text-neutral-900 dark:text-white">${esc(item.name)}</td>
                            <td>${esc(item.barcode || "-")}</td>
                            <td>${esc(cat?.name || "-")}</td>
                            <td>${fmtMoney(item.purchasePrice)}</td>
                            <td class="font-semibold">${fmtMoney(item.sellingPrice)}</td>
                            <td>
                              <span>${item.currentStock}</span>
                              ${low ? '<span class="vip-badge vip-badge-danger ml-1">Low</span>' : ""}
                            </td>
                            <td>${item.isActive ? '<span class="vip-badge vip-badge-success">Active</span>' : '<span class="vip-badge vip-badge-neutral">Inactive</span>'}</td>
                            <td class="text-right"><button type="button" data-edit-product="${esc(item.id)}" data-vip-drawer-trigger data-drawer-title="Edit Product" class="vip-btn-sm vip-btn-outline">Edit</button></td>
                          </tr>`;
                          })
                          .join("")
                  }
                </tbody>
              </table>
            </div>
          </div>
        </div>`;
    }

    function openProductDrawer(trigger, productId = null) {
      const db = Store.load();
      const item = productId
        ? db.products.find((x) => x.id === productId)
        : null;
      const isEdit = !!item;
      const html = `
        <form id="drawer-product-form" class="space-y-4">
          <div class="grid gap-4 sm:grid-cols-2">
            <div><label class="vip-label">Product Name</label><input name="Name" class="vip-input" value="${esc(item?.name || "")}" required /></div>
            <div><label class="vip-label">Barcode</label><input name="Barcode" class="vip-input" value="${esc(item?.barcode || "")}" /></div>
            <div>
              <label class="vip-label">Category</label>
              <select name="CategoryId" class="vip-select" required>
                <option value="">Select category</option>
                ${db.categories
                  .filter((c) => c.isActive)
                  .map(
                    (c) =>
                      `<option value="${esc(c.id)}" ${item?.categoryId === c.id ? "selected" : ""}>${esc(c.name)}</option>`,
                  )
                  .join("")}
              </select>
            </div>
            <div><label class="vip-label">Description</label><input name="Description" class="vip-input" value="${esc(item?.description || "")}" /></div>
            <div><label class="vip-label">Purchase Price (EGP)</label><input name="PurchasePrice" type="number" min="0" step="0.01" class="vip-input" value="${esc(item?.purchasePrice ?? "")}" required /></div>
            <div><label class="vip-label">Selling Price (EGP)</label><input name="SellingPrice" type="number" min="0" step="0.01" class="vip-input" value="${esc(item?.sellingPrice ?? "")}" required /></div>
            ${!isEdit ? '<div><label class="vip-label">Opening Stock</label><input name="CurrentStock" type="number" min="0" class="vip-input" value="0" required /></div>' : ""}
            <div><label class="vip-label">Minimum Stock Alert</label><input name="MinimumStock" type="number" min="0" class="vip-input" value="${esc(item?.minimumStock ?? 5)}" required /></div>
            ${isEdit ? `<div class="sm:col-span-2"><label class="flex items-center gap-2 text-sm text-neutral-700 dark:text-neutral-300"><input name="IsActive" type="checkbox" class="vip-checkbox" ${item.isActive ? "checked" : ""} /><span>Active product</span></label></div>` : ""}
          </div>
          <div class="flex gap-2 pt-2">
            <button type="submit" class="vip-btn vip-btn-primary px-6">Save</button>
            <button type="button" data-drawer-cancel class="vip-btn vip-btn-outline">Cancel</button>
          </div>
        </form>`;
      openDrawer(
        trigger,
        `prd-${productId || "new"}`,
        isEdit ? "Edit Product" : "Create Product",
        html,
        (panel) => {
          panel
            .querySelector("#drawer-product-form")
            .addEventListener("submit", (e) => {
              e.preventDefault();
              const fd = new FormData(e.target);
              const cur = Store.load();
              if (isEdit) {
                const target = cur.products.find((x) => x.id === item.id);
                target.name = fd.get("Name").trim();
                target.barcode = fd.get("Barcode").trim();
                target.categoryId = fd.get("CategoryId");
                target.description = fd.get("Description").trim();
                target.purchasePrice = Number(fd.get("PurchasePrice") || 0);
                target.sellingPrice = Number(fd.get("SellingPrice") || 0);
                target.minimumStock = Number(fd.get("MinimumStock") || 0);
                target.isActive = fd.get("IsActive") === "on";
                Store.addAudit(
                  cur,
                  "Modified",
                  "Product",
                  target.id,
                  `Updated ${target.name}`,
                );
                toast("Product updated successfully.");
              } else {
                const id = Store.uid("prd");
                cur.products.unshift({
                  id,
                  name: fd.get("Name").trim(),
                  barcode: fd.get("Barcode").trim(),
                  categoryId: fd.get("CategoryId"),
                  description: fd.get("Description").trim(),
                  purchasePrice: Number(fd.get("PurchasePrice") || 0),
                  sellingPrice: Number(fd.get("SellingPrice") || 0),
                  currentStock: Number(fd.get("CurrentStock") || 0),
                  minimumStock: Number(fd.get("MinimumStock") || 0),
                  isActive: true,
                });
                Store.addAudit(
                  cur,
                  "Added",
                  "Product",
                  id,
                  `Created ${fd.get("Name").trim()}`,
                );
                toast("Product created successfully.");
              }
              Store.save(cur);
              closeDrawer();
              renderMain();
            });
        },
      );
    }

    function wireProducts() {
      document
        .getElementById("btn-add-product")
        ?.addEventListener("click", (e) =>
          openProductDrawer(e.currentTarget, null),
        );
      document
        .querySelectorAll("[data-edit-product]")
        .forEach((b) =>
          b.addEventListener("click", (e) =>
            openProductDrawer(
              e.currentTarget,
              b.getAttribute("data-edit-product"),
            ),
          ),
        );
    }

    // ---- CATEGORIES (1:1 inline add + inline edit table) ----
    function viewCategories() {
      const db = Store.load();
      return `
        <div class="space-y-4">
          <div class="vip-page-header"><div><h1 class="vip-page-title">Product Categories</h1></div></div>
          <div class="vip-card overflow-hidden">
            <div class="vip-card-header"><h2 class="text-base font-bold text-neutral-900 dark:text-white">Add Category</h2></div>
            <div class="p-5">
              <form id="vip-cat-add-form" class="grid gap-3 sm:grid-cols-12 sm:items-end">
                <div class="sm:col-span-4"><label class="vip-label" for="newCategoryName">Name</label><input id="newCategoryName" name="Name" class="vip-input" placeholder="Category name" required /></div>
                <div class="sm:col-span-6"><label class="vip-label" for="newCategoryDesc">Description</label><input id="newCategoryDesc" name="Description" class="vip-input" placeholder="Description (optional)" /></div>
                <div class="sm:col-span-2"><button class="vip-btn vip-btn-primary w-full" type="submit">Add</button></div>
              </form>
            </div>
          </div>
          <div class="vip-card overflow-hidden">
            <div class="vip-card-header"><h2 class="text-base font-bold text-neutral-900 dark:text-white">Existing Categories</h2></div>
            <div class="vip-table-wrap">
              <table class="vip-table">
                <thead><tr><th>Name</th><th>Description</th><th class="w-40">Status</th><th class="w-28 text-right">Update</th></tr></thead>
                <tbody>
                  ${db.categories
                    .map(
                      (cat) => `
                    <tr data-cat-row="${esc(cat.id)}">
                      <td><input name="Name" value="${esc(cat.name)}" class="vip-input-sm w-full" required /></td>
                      <td><input name="Description" value="${esc(cat.description || "")}" class="vip-input-sm w-full" /></td>
                      <td>
                        <select name="IsActive" class="vip-select-sm w-full">
                          <option value="true" ${cat.isActive ? "selected" : ""}>Active</option>
                          <option value="false" ${!cat.isActive ? "selected" : ""}>Inactive</option>
                        </select>
                      </td>
                      <td class="text-right"><button type="button" data-save-cat="${esc(cat.id)}" class="vip-btn-sm vip-btn-outline">Save</button></td>
                    </tr>`,
                    )
                    .join("")}
                </tbody>
              </table>
            </div>
          </div>
        </div>`;
    }

    function wireCategories() {
      document
        .getElementById("vip-cat-add-form")
        ?.addEventListener("submit", (e) => {
          e.preventDefault();
          const fd = new FormData(e.target);
          const cur = Store.load();
          cur.categories.push({
            id: Store.uid("cat"),
            name: fd.get("Name").trim(),
            description: fd.get("Description").trim(),
            isActive: true,
          });
          Store.save(cur);
          toast("Category created successfully.");
          renderMain();
        });
      document.querySelectorAll("[data-save-cat]").forEach((btn) => {
        btn.addEventListener("click", () => {
          const id = btn.getAttribute("data-save-cat");
          const row = document.querySelector(`[data-cat-row="${id}"]`);
          const cur = Store.load();
          const cat = cur.categories.find((c) => c.id === id);
          if (cat && row) {
            cat.name = row.querySelector('[name="Name"]').value.trim();
            cat.description = row
              .querySelector('[name="Description"]')
              .value.trim();
            cat.isActive =
              row.querySelector('[name="IsActive"]').value === "true";
            Store.save(cur);
            toast("Category updated.");
            renderMain();
          }
        });
      });
    }

    // ---- INVENTORY (1:1) ----
    function viewInventory() {
      const db = Store.load();
      const lowStock = db.products.filter(
        (p) => p.isActive && p.currentStock <= p.minimumStock,
      );
      return `
        <div class="space-y-4">
          <div class="vip-page-header">
            <div><h1 class="vip-page-title">Inventory Management</h1></div>
            <a href="#/products" class="vip-btn vip-btn-outline">Manage Products</a>
          </div>
          <div class="grid gap-4 sm:grid-cols-2">
            <div class="vip-card p-5"><div class="vip-stat-label">Total Products</div><div class="vip-stat-value">${db.products.length}</div></div>
            <div class="vip-card p-5"><div class="vip-stat-label">Low Stock Products</div><div class="vip-stat-value ${lowStock.length > 0 ? "text-rose-600 dark:text-rose-400" : "text-emerald-600 dark:text-emerald-400"}">${lowStock.length}</div></div>
          </div>
          <div class="vip-card overflow-hidden">
            <div class="vip-card-header"><h2 class="text-base font-bold text-neutral-900 dark:text-white">Low Stock Alerts</h2></div>
            ${
              lowStock.length === 0
                ? '<p class="p-6 text-sm text-neutral-500 dark:text-neutral-400">No low stock products.</p>'
                : `
              <div class="vip-table-wrap"><table class="vip-table"><thead><tr><th>Product</th><th>Barcode</th><th>Current Stock</th><th>Minimum Stock</th></tr></thead><tbody>
                ${lowStock.map((p) => `<tr><td class="font-semibold text-neutral-900 dark:text-white">${esc(p.name)}</td><td>${esc(p.barcode || "-")}</td><td class="font-bold text-rose-600 dark:text-rose-400">${p.currentStock}</td><td>${p.minimumStock}</td></tr>`).join("")}
              </tbody></table></div>`
            }
          </div>
          <div class="vip-card overflow-hidden">
            <div class="vip-card-header"><h2 class="text-base font-bold text-neutral-900 dark:text-white">Current Inventory</h2></div>
            <div class="vip-table-wrap"><table class="vip-table"><thead><tr><th>Product</th><th>Barcode</th><th>Current Stock</th><th>Minimum Stock</th><th>Status</th></tr></thead><tbody>
              ${db.products
                .map((p) => {
                  const low = p.currentStock <= p.minimumStock;
                  return `<tr><td class="font-semibold text-neutral-900 dark:text-white">${esc(p.name)}</td><td>${esc(p.barcode || "-")}</td><td>${p.currentStock}</td><td>${p.minimumStock}</td><td>${low ? '<span class="vip-badge vip-badge-danger">Low Stock</span>' : '<span class="vip-badge vip-badge-success">Normal</span>'}</td></tr>`;
                })
                .join("")}
            </tbody></table></div>
          </div>
          <div class="vip-card overflow-hidden">
            <div class="vip-card-header"><h2 class="text-base font-bold text-neutral-900 dark:text-white">Stock Movement History</h2></div>
            <div class="vip-table-wrap"><table class="vip-table"><thead><tr><th>Date</th><th>Product</th><th>Movement</th><th>Quantity</th><th>Reference</th><th>Notes</th></tr></thead><tbody>
              ${(db.stockMovements || []).map((m) => `<tr><td class="whitespace-nowrap">${fmtDate(m.movementDate)} ${fmtTime(m.movementDate)}</td><td class="font-semibold text-neutral-900 dark:text-white">${esc(m.productName)}</td><td>${esc(m.movementType)}</td><td class="font-semibold">${m.quantity}</td><td>${esc(m.referenceNumber || "-")}</td><td>${esc(m.notes || "-")}</td></tr>`).join("") || '<tr><td colspan="6" class="py-6 text-center text-neutral-500">No stock movements recorded.</td></tr>'}
            </tbody></table></div>
          </div>
        </div>`;
    }

    // ---- TRAINERS (1:1 with Capacity Save + Members Drawer + Edit Drawer + Deactivate) ----
    function viewTrainers() {
      const db = Store.load();
      return `
        <div class="space-y-3.5">
          <div class="vip-page-header">
            <div><h1 class="vip-page-title">Trainers Management</h1></div>
            <button type="button" id="btn-add-trainer" data-vip-drawer-trigger data-drawer-title="Add Trainer" class="vip-btn vip-btn-primary">+ Add Trainer</button>
          </div>
          <div class="vip-card overflow-hidden">
            <div class="vip-table-wrap">
              <table class="vip-table">
                <thead><tr><th>Name</th><th>Phone</th><th>Status</th><th>Active Members</th><th>Capacity</th><th>Allowed Limit (80%)</th><th class="text-right">Actions</th></tr></thead>
                <tbody>
                  ${db.trainers
                    .map((t) => {
                      const activeCount = db.trainerAssignments.filter(
                        (a) => a.trainerId === t.id && a.isActive,
                      ).length;
                      const cap80 = Math.floor(t.maxMembersCapacity * 0.8);
                      return `
                      <tr>
                        <td class="font-semibold text-neutral-900 dark:text-white">${esc(t.fullName)}</td>
                        <td>${esc(t.phone)}</td>
                        <td>${t.isActive ? '<span class="vip-badge vip-badge-success">Active</span>' : '<span class="vip-badge vip-badge-neutral">Inactive</span>'}</td>
                        <td>${activeCount}</td>
                        <td>
                          <div class="inline-flex items-center gap-1.5">
                            <input type="number" min="1" max="500" value="${t.maxMembersCapacity}" data-cap-input="${esc(t.id)}" class="vip-input-sm w-20" />
                            <button type="button" data-save-cap="${esc(t.id)}" class="vip-btn-sm vip-btn-outline">Save</button>
                          </div>
                        </td>
                        <td>${cap80}</td>
                        <td class="text-right whitespace-nowrap">
                          <div class="inline-flex items-center gap-1.5">
                            <button type="button" data-assign-trainer="${esc(t.id)}" data-vip-drawer-trigger data-drawer-title="Trainer Members" class="vip-btn-sm vip-btn-outline">Members</button>
                            <button type="button" data-edit-trainer="${esc(t.id)}" data-vip-drawer-trigger data-drawer-title="Edit Trainer" class="vip-btn-sm vip-btn-outline">Edit</button>
                            ${t.isActive ? `<button type="button" data-deact-trainer="${esc(t.id)}" class="vip-btn-sm vip-btn-danger-outline">Deactivate</button>` : ""}
                          </div>
                        </td>
                      </tr>`;
                    })
                    .join("")}
                </tbody>
              </table>
            </div>
          </div>
        </div>`;
    }

    function openTrainerDrawer(trigger, trainerId = null) {
      const db = Store.load();
      const t = trainerId ? db.trainers.find((x) => x.id === trainerId) : null;
      const html = `
        <form id="drawer-trainer-form" class="space-y-4">
          <div><label class="vip-label">Full Name</label><input name="FullName" class="vip-input" value="${esc(t?.fullName || "")}" required maxlength="150" /></div>
          <div class="grid gap-4 sm:grid-cols-2">
            <div><label class="vip-label">Phone</label><input name="Phone" class="vip-input" value="${esc(t?.phone || "")}" required maxlength="20" /></div>
            <div><label class="vip-label">Email</label><input name="Email" type="email" class="vip-input" value="${esc(t?.email || "")}" /></div>
          </div>
          <div class="grid gap-4 sm:grid-cols-2">
            <div>
              <label class="vip-label">Maximum Capacity</label>
              <input name="MaxMembersCapacity" type="number" min="1" class="vip-input" value="${esc(t?.maxMembersCapacity ?? 10)}" required />
              <p class="mt-1 text-xs text-neutral-500 dark:text-neutral-400">Allowed assignment limit is 80% of this capacity.</p>
            </div>
            ${!t ? '<div><label class="vip-label">Base Salary (EGP)</label><input name="BaseSalary" type="number" min="0" step="0.01" class="vip-input" value="7500" required /></div>' : ""}
          </div>
          <div class="flex gap-2 pt-2">
            <button type="submit" class="vip-btn vip-btn-primary px-6">${t ? "Save Changes" : "Save Trainer"}</button>
            <button type="button" data-drawer-cancel class="vip-btn vip-btn-outline">Cancel</button>
          </div>
        </form>`;
      openDrawer(
        trigger,
        `tr-${trainerId || "new"}`,
        t ? "Edit Trainer" : "Add Trainer",
        html,
        (panel) => {
          panel
            .querySelector("#drawer-trainer-form")
            .addEventListener("submit", (e) => {
              e.preventDefault();
              const fd = new FormData(e.target);
              const cur = Store.load();
              if (t) {
                const target = cur.trainers.find((x) => x.id === t.id);
                target.fullName = fd.get("FullName").trim();
                target.phone = fd.get("Phone").trim();
                target.email = fd.get("Email").trim();
                target.maxMembersCapacity = Number(
                  fd.get("MaxMembersCapacity") || 10,
                );
                toast("Trainer updated successfully.");
              } else {
                cur.trainers.unshift({
                  id: Store.uid("tr"),
                  fullName: fd.get("FullName").trim(),
                  phone: fd.get("Phone").trim(),
                  email: fd.get("Email").trim(),
                  maxMembersCapacity: Number(
                    fd.get("MaxMembersCapacity") || 10,
                  ),
                  isActive: true,
                });
                cur.employees.unshift({
                  id: Store.uid("emp"),
                  fullName: fd.get("FullName").trim(),
                  phone: fd.get("Phone").trim(),
                  jobTitle: "Trainer",
                  baseSalary: Number(fd.get("BaseSalary") || 7500),
                  isActive: true,
                });
                toast("Trainer created successfully.");
              }
              Store.save(cur);
              closeDrawer();
              renderMain();
            });
        },
      );
    }

    function openAssignDrawer(trigger, trainerId) {
      const db = Store.load();
      const t = db.trainers.find((x) => x.id === trainerId);
      const assigned = db.trainerAssignments.filter(
        (a) => a.trainerId === trainerId && a.isActive,
      );
      const html = `
        <div class="space-y-4">
          <div class="vip-card overflow-hidden">
            <div class="vip-card-header"><h2 class="text-base font-bold text-neutral-900 dark:text-white">Assign or Transfer a Member</h2></div>
            <div class="p-5">
              <form id="drawer-assign-form" class="space-y-4">
                <div>
                  <label class="vip-label">Select Member</label>
                  <select name="memberId" class="vip-select" required>
                    <option value="">Choose a member</option>
                    ${db.members
                      .filter((m) => m.isActive)
                      .map(
                        (m) =>
                          `<option value="${esc(m.id)}">${esc(m.fullName)} - ${esc(m.phone)}</option>`,
                      )
                      .join("")}
                  </select>
                </div>
                <button type="submit" class="vip-btn vip-btn-primary">Assign Member</button>
              </form>
            </div>
          </div>
          <div class="vip-card overflow-hidden">
            <div class="vip-card-header"><h2 class="text-base font-bold text-neutral-900 dark:text-white">Assigned Members (${assigned.length})</h2></div>
            <div class="p-5 space-y-2 text-sm">
              ${
                assigned
                  .map((a) => {
                    const m = db.members.find((x) => x.id === a.memberId);
                    return `<div class="flex items-center justify-between rounded border border-neutral-200 px-3 py-2 dark:border-neutral-800"><span>${esc(m?.fullName || "Member")}</span><span class="text-xs text-neutral-400">${fmtDate(a.assignedAt)}</span></div>`;
                  })
                  .join("") ||
                '<p class="text-neutral-500">No members assigned.</p>'
              }
            </div>
          </div>
        </div>`;
      openDrawer(trigger, `assign-${trainerId}`, t.fullName, html, (panel) => {
        panel
          .querySelector("#drawer-assign-form")
          .addEventListener("submit", (e) => {
            e.preventDefault();
            const memberId = new FormData(e.target).get("memberId");
            const cur = Store.load();
            cur.trainerAssignments.forEach((a) => {
              if (a.memberId === memberId) a.isActive = false;
            });
            cur.trainerAssignments.push({
              id: Store.uid("ta"),
              memberId,
              trainerId,
              assignedAt: Store.isoDate(0),
              isActive: true,
            });
            Store.save(cur);
            toast("Member assigned successfully.");
            closeDrawer();
            renderMain();
          });
      });
    }

    function wireTrainers() {
      document
        .getElementById("btn-add-trainer")
        ?.addEventListener("click", (e) =>
          openTrainerDrawer(e.currentTarget, null),
        );
      document
        .querySelectorAll("[data-edit-trainer]")
        .forEach((b) =>
          b.addEventListener("click", (e) =>
            openTrainerDrawer(
              e.currentTarget,
              b.getAttribute("data-edit-trainer"),
            ),
          ),
        );
      document
        .querySelectorAll("[data-assign-trainer]")
        .forEach((b) =>
          b.addEventListener("click", (e) =>
            openAssignDrawer(
              e.currentTarget,
              b.getAttribute("data-assign-trainer"),
            ),
          ),
        );
      document.querySelectorAll("[data-save-cap]").forEach((b) => {
        b.addEventListener("click", () => {
          const id = b.getAttribute("data-save-cap");
          const val = Number(
            document.querySelector(`[data-cap-input="${id}"]`)?.value || 10,
          );
          const cur = Store.load();
          const tr = cur.trainers.find((x) => x.id === id);
          if (tr) {
            tr.maxMembersCapacity = val;
            Store.save(cur);
            toast("Trainer capacity updated.");
            renderMain();
          }
        });
      });
      document.querySelectorAll("[data-deact-trainer]").forEach((b) => {
        b.addEventListener("click", () => {
          if (!confirm("Deactivate this trainer?")) return;
          const cur = Store.load();
          const tr = cur.trainers.find(
            (x) => x.id === b.getAttribute("data-deact-trainer"),
          );
          if (tr) {
            tr.isActive = false;
            Store.save(cur);
            toast("Trainer deactivated.");
            renderMain();
          }
        });
      });
    }

    // ---- MANAGER OPERATIONS (All 6 tabs matching ManagerOperations/Index.cshtml 1:1) ----
    function viewOperations(activeOpsTab, selectedMemberId) {
      const db = Store.load();
      const isManager = Store.getSession()?.role === "GymManager";
      const salesTotal = db.sales.reduce((s, x) => s + Number(x.paidAmount), 0);
      const subTotal = db.subscriptions.reduce((s, x) => {
        const pl = db.plans.find((p) => p.id === x.planId);
        return (
          s + Math.max(0, Number(pl?.price || 0) - Number(x.discount || 0))
        );
      }, 0);
      const expTotal = db.expenses.reduce((s, x) => s + Number(x.amount), 0);
      const totalIncome = salesTotal + subTotal;
      const netProfit = totalIncome - expTotal;
      const openShift = db.cashShifts.find((s) => !s.isClosed);
      const memberInBody = selectedMemberId
        ? db.inBodyRecords.filter((r) => r.memberId === selectedMemberId)
        : db.inBodyRecords;
      const memberInjuries = selectedMemberId
        ? db.injuries.filter((r) => r.memberId === selectedMemberId)
        : db.injuries;

      const tabBtn = (id, label) =>
        `<button type="button" data-ops-tab="${id}" class="whitespace-nowrap rounded px-4 py-2 text-sm font-semibold transition ${activeOpsTab === id ? "bg-red-600 text-white shadow-xs" : "text-neutral-600 hover:bg-neutral-100 dark:text-neutral-300 dark:hover:bg-neutral-800"}">${label}</button>`;

      return `
        <div class="space-y-4">
          <div class="vip-page-header">
            <div><h1 class="vip-page-title">Manager Operations</h1></div>
            <a href="#/dashboard" class="vip-btn vip-btn-outline">Back to Dashboard</a>
          </div>
          <div class="flex gap-1.5 overflow-x-auto rounded-md border border-neutral-200 bg-white p-1.5 dark:border-neutral-800 dark:bg-neutral-900">
            ${tabBtn("tab-financials", "Financials")}
            ${tabBtn("tab-pos", "POS &amp; Returns")}
            ${tabBtn("tab-purchases", "Purchases &amp; Suppliers")}
            ${tabBtn("tab-expenses", "Expenses &amp; Cash Shift")}
            ${isManager ? tabBtn("tab-payroll", "Employees &amp; Payroll") : ""}
            ${tabBtn("tab-member-records", "InBody &amp; Injuries")}
          </div>

          ${
            activeOpsTab === "tab-financials"
              ? `
            <div class="vip-card overflow-hidden">
              <div class="vip-card-header"><h2 class="text-base font-bold text-neutral-900 dark:text-white">Financial Overview</h2></div>
              <div class="p-5">
                <div class="grid gap-4 sm:grid-cols-2 lg:grid-cols-3">
                  <div class="rounded border border-neutral-200 bg-neutral-50 p-4 dark:border-neutral-800 dark:bg-neutral-800/50"><div class="vip-stat-label">Subscription Income</div><div class="mt-1 text-2xl font-bold text-neutral-900 dark:text-white">${fmtMoney(subTotal)}</div></div>
                  <div class="rounded border border-neutral-200 bg-neutral-50 p-4 dark:border-neutral-800 dark:bg-neutral-800/50"><div class="vip-stat-label">Sales Income</div><div class="mt-1 text-2xl font-bold text-neutral-900 dark:text-white">${fmtMoney(salesTotal)}</div></div>
                  <div class="rounded border border-neutral-200 bg-neutral-50 p-4 dark:border-neutral-800 dark:bg-neutral-800/50"><div class="vip-stat-label">Other Income</div><div class="mt-1 text-2xl font-bold text-neutral-900 dark:text-white">0.00</div></div>
                  <div class="rounded border border-neutral-200 bg-neutral-50 p-4 dark:border-neutral-800 dark:bg-neutral-800/50"><div class="vip-stat-label">Total Income</div><div class="mt-1 text-2xl font-bold text-emerald-600 dark:text-emerald-400">${fmtMoney(totalIncome)}</div></div>
                  <div class="rounded border border-neutral-200 bg-neutral-50 p-4 dark:border-neutral-800 dark:bg-neutral-800/50"><div class="vip-stat-label">Expenses</div><div class="mt-1 text-2xl font-bold text-rose-600 dark:text-rose-400">${fmtMoney(expTotal)}</div></div>
                  <div class="rounded border border-neutral-200 bg-neutral-50 p-4 dark:border-neutral-800 dark:bg-neutral-800/50"><div class="vip-stat-label">Net Profit</div><div class="mt-1 text-2xl font-bold text-neutral-900 dark:text-white">${fmtMoney(netProfit)}</div></div>
                </div>
              </div>
            </div>`
              : ""
          }

          ${
            activeOpsTab === "tab-pos"
              ? `
            <div class="space-y-4">
              <div class="grid gap-6 lg:grid-cols-2">
                <div class="vip-card overflow-hidden">
                  <div class="vip-card-header"><h2 class="text-base font-bold text-neutral-900 dark:text-white">Point of Sale</h2></div>
                  <div class="p-5">
                    <form id="vip-pos-form" class="space-y-3">
                      <select name="productId" class="vip-select" required>
                        ${db.products
                          .filter((p) => p.isActive && p.currentStock > 0)
                          .map(
                            (p) =>
                              `<option value="${esc(p.id)}">${esc(p.name)} - ${fmtMoney(p.sellingPrice)} (Stock: ${p.currentStock})</option>`,
                          )
                          .join("")}
                      </select>
                      <div class="grid grid-cols-2 gap-3">
                        <div><label class="vip-label">Quantity</label><input name="quantity" type="number" min="1" value="1" class="vip-input" required /></div>
                        <div><label class="vip-label">Discount</label><input name="discount" type="number" min="0" step="0.01" value="0" class="vip-input" /></div>
                      </div>
                      <button class="vip-btn vip-btn-primary w-full">Create Sale</button>
                    </form>
                  </div>
                </div>
                <div class="vip-card overflow-hidden">
                  <div class="vip-card-header"><h2 class="text-base font-bold text-neutral-900 dark:text-white">Sales Returns</h2></div>
                  <div class="p-5">
                    <form id="vip-return-form" class="space-y-3">
                      <div><label class="vip-label">Invoice Number</label><input name="invoice" class="vip-input" placeholder="e.g. INV-2026-001" required /></div>
                      <div class="grid grid-cols-2 gap-3">
                        <div><label class="vip-label">Refund Amount</label><input name="refund" type="number" min="1" step="0.01" class="vip-input" required /></div>
                        <div><label class="vip-label">Condition</label><select name="condition" class="vip-select"><option value="UnopenedUnused">Unopened / Unused</option><option value="Opened">Opened</option><option value="Used">Used</option></select></div>
                      </div>
                      <div><label class="vip-label">Reason</label><input name="reason" class="vip-input" placeholder="Optional reason" /></div>
                      <button class="vip-btn vip-btn-primary w-full">Record Return</button>
                    </form>
                  </div>
                </div>
              </div>
              <div class="vip-card overflow-hidden">
                <div class="vip-card-header"><h2 class="text-base font-bold text-neutral-900 dark:text-white">Recent Sales</h2></div>
                <div class="vip-table-wrap"><table class="vip-table"><thead><tr><th>Invoice</th><th>Date</th><th>Items</th><th>Total</th><th>Paid</th></tr></thead><tbody>
                  ${db.sales.map((s) => `<tr><td class="font-semibold text-neutral-900 dark:text-white">${esc(s.invoiceNumber)}</td><td class="whitespace-nowrap">${fmtDate(s.saleDate)}</td><td>${esc(s.productName || "-")}</td><td>${fmtMoney(s.totalAmount)}</td><td class="font-semibold">${fmtMoney(s.paidAmount)}</td></tr>`).join("")}
                </tbody></table></div>
              </div>
              <div class="vip-card overflow-hidden">
                <div class="vip-card-header"><h2 class="text-base font-bold text-neutral-900 dark:text-white">Recorded Returns</h2></div>
                <div class="vip-table-wrap"><table class="vip-table"><thead><tr><th>Return</th><th>Date</th><th>Invoice</th><th>Refund</th><th>Reason</th></tr></thead><tbody>
                  ${(db.returns || []).map((r) => `<tr><td class="font-semibold">${esc(r.returnNumber)}</td><td>${fmtDate(r.returnDate)}</td><td>${esc(r.invoice)}</td><td>${fmtMoney(r.refund)}</td><td>${esc(r.reason || "-")}</td></tr>`).join("") || '<tr><td colspan="5" class="py-6 text-center text-neutral-500">No returns recorded.</td></tr>'}
                </tbody></table></div>
              </div>
            </div>`
              : ""
          }

          ${
            activeOpsTab === "tab-purchases"
              ? `
            <div class="space-y-4">
              <div class="grid gap-6 lg:grid-cols-2">
                <div class="vip-card overflow-hidden">
                  <div class="vip-card-header"><h2 class="text-base font-bold text-neutral-900 dark:text-white">New Purchase Invoice</h2></div>
                  <div class="p-5">
                    <form id="vip-purchase-form" class="space-y-3">
                      <select name="supplierId" class="vip-select" required>${db.suppliers.map((s) => `<option value="${esc(s.id)}">${esc(s.name)}</option>`).join("")}</select>
                      <select name="productId" class="vip-select" required>${db.products.map((p) => `<option value="${esc(p.id)}">${esc(p.name)}</option>`).join("")}</select>
                      <div class="grid grid-cols-2 gap-2">
                        <input name="qty" type="number" min="1" value="10" class="vip-input" placeholder="Quantity" required />
                        <input name="unitCost" type="number" min="1" step="0.01" value="500" class="vip-input" placeholder="Unit cost" required />
                      </div>
                      <input name="notes" class="vip-input" placeholder="Notes" />
                      <button class="vip-btn vip-btn-primary w-full">Save Purchase Invoice</button>
                    </form>
                  </div>
                </div>
                <div class="vip-card overflow-hidden">
                  <div class="vip-card-header"><h2 class="text-base font-bold text-neutral-900 dark:text-white">Suppliers</h2></div>
                  <div class="space-y-4 p-5">
                    <form id="vip-supplier-form" class="space-y-3">
                      <div class="grid gap-2 sm:grid-cols-2">
                        <input name="Name" class="vip-input" placeholder="Supplier name *" required />
                        <input name="Phone" class="vip-input" placeholder="Phone" />
                      </div>
                      <button class="vip-btn vip-btn-primary w-full">Add Supplier</button>
                    </form>
                    <div class="vip-table-wrap"><table class="vip-table"><thead><tr><th>Name</th><th>Phone</th><th>Status</th></tr></thead><tbody>
                      ${db.suppliers.map((s) => `<tr><td class="font-semibold">${esc(s.name)}</td><td>${esc(s.phone || "-")}</td><td><span class="vip-badge vip-badge-success">Active</span></td></tr>`).join("")}
                    </tbody></table></div>
                  </div>
                </div>
              </div>
              <div class="vip-card overflow-hidden">
                <div class="vip-card-header"><h2 class="text-base font-bold text-neutral-900 dark:text-white">Purchase Invoices</h2></div>
                <div class="vip-table-wrap"><table class="vip-table"><thead><tr><th>Invoice</th><th>Supplier</th><th>Date</th><th>Total</th><th>Notes</th></tr></thead><tbody>
                  ${(db.purchases || []).map((p) => `<tr><td class="font-semibold">${esc(p.invoiceNumber)}</td><td>${esc(p.supplierName)}</td><td>${fmtDate(p.invoiceDate)}</td><td class="font-semibold">${fmtMoney(p.totalAmount)}</td><td>${esc(p.notes || "-")}</td></tr>`).join("")}
                </tbody></table></div>
              </div>
            </div>`
              : ""
          }

          ${
            activeOpsTab === "tab-expenses"
              ? `
            <div class="space-y-4">
              <div class="grid gap-6 lg:grid-cols-2">
                <div class="vip-card overflow-hidden">
                  <div class="vip-card-header"><h2 class="text-base font-bold text-neutral-900 dark:text-white">Record Expense</h2></div>
                  <div class="p-5">
                    <form id="vip-exp-form" class="space-y-3">
                      <div><label class="vip-label">Category</label><input name="Category" class="vip-input" placeholder="e.g. Utilities, Maintenance" required /></div>
                      <div><label class="vip-label">Description</label><input name="Description" class="vip-input" placeholder="Expense description" required /></div>
                      <div class="grid grid-cols-2 gap-3">
                        <div><label class="vip-label">Amount</label><input name="Amount" type="number" min="0.01" step="0.01" class="vip-input" required /></div>
                        <div><label class="vip-label">Paid To</label><input name="PaidTo" class="vip-input" placeholder="Recipient" /></div>
                      </div>
                      <button class="vip-btn vip-btn-primary w-full">Save Expense</button>
                    </form>
                  </div>
                </div>
                <div class="vip-card overflow-hidden">
                  <div class="vip-card-header"><h2 class="text-base font-bold text-neutral-900 dark:text-white">Cash Shift</h2></div>
                  <div class="p-5">
                    ${
                      !openShift
                        ? `
                      <div class="mb-4 rounded border border-neutral-200 bg-neutral-50 p-4 text-sm text-neutral-600 dark:border-neutral-800 dark:bg-neutral-800/50 dark:text-neutral-300">There is currently no open cash shift.</div>
                      <form id="vip-open-shift-form" class="space-y-3">
                        <div><label class="vip-label">Opening Balance</label><input name="openingBalance" type="number" min="0" step="0.01" class="vip-input" required /></div>
                        <button class="vip-btn vip-btn-success w-full">Open Cash Shift</button>
                      </form>`
                        : `
                      <div class="mb-4 space-y-1 rounded border border-neutral-200 bg-neutral-50 p-4 text-sm dark:border-neutral-800 dark:bg-neutral-800/50">
                        <div><strong>Opened by:</strong> ${esc(openShift.openedBy)}</div>
                        <div><strong>Opened at:</strong> ${fmtDate(openShift.openedAt)} ${fmtTime(openShift.openedAt)}</div>
                        <div><strong>Opening balance:</strong> ${fmtMoney(openShift.openingBalance)}</div>
                      </div>
                      <form id="vip-close-shift-form" class="space-y-3">
                        <div><label class="vip-label">Actual Closing Balance</label><input name="actualBalance" type="number" min="0" step="0.01" class="vip-input" required /></div>
                        <button class="vip-btn vip-btn-danger w-full">Close Cash Shift</button>
                      </form>`
                    }
                  </div>
                </div>
              </div>
              <div class="vip-card overflow-hidden">
                <div class="vip-card-header"><h2 class="text-base font-bold text-neutral-900 dark:text-white">Expenses</h2></div>
                <div class="vip-table-wrap"><table class="vip-table"><thead><tr><th>Date</th><th>Category</th><th>Description</th><th>Amount</th><th>Paid To</th></tr></thead><tbody>
                  ${db.expenses.map((x) => `<tr><td>${fmtDate(x.expenseDate)}</td><td>${esc(x.category)}</td><td>${esc(x.description)}</td><td class="font-semibold text-rose-600 dark:text-rose-400">${fmtMoney(x.amount)}</td><td>${esc(x.paidTo || "-")}</td></tr>`).join("")}
                </tbody></table></div>
              </div>
            </div>`
              : ""
          }

          ${
            activeOpsTab === "tab-payroll" && isManager
              ? `
            <div class="space-y-4">
              <div class="grid gap-6 lg:grid-cols-2">
                <div class="vip-card overflow-hidden">
                  <div class="vip-card-header"><h2 class="text-base font-bold text-neutral-900 dark:text-white">Add Gym Staff</h2></div>
                  <div class="space-y-3 p-5">
                    <p class="text-sm text-neutral-500 dark:text-neutral-400">Create the employee profile, login email, password, job role and salary together from one place.</p>
                    <a href="#/staff-accounts" class="vip-btn vip-btn-primary w-full">Create Staff Account</a>
                  </div>
                </div>
                <div class="vip-card overflow-hidden">
                  <div class="vip-card-header"><h2 class="text-base font-bold text-neutral-900 dark:text-white">Record Salary Payment</h2></div>
                  <div class="p-5">
                    <form id="vip-salary-form" class="space-y-3">
                      <select name="EmployeeId" class="vip-select" required>
                        <option value="">Select employee</option>
                        ${db.employees
                          .filter((e) => e.isActive)
                          .map(
                            (e) =>
                              `<option value="${esc(e.id)}" data-salary="${e.baseSalary}">${esc(e.fullName)} - ${esc(e.jobTitle)}</option>`,
                          )
                          .join("")}
                      </select>
                      <div class="grid grid-cols-2 gap-3">
                        <input name="Month" type="number" min="1" max="12" value="${new Date().getMonth() + 1}" class="vip-input" />
                        <input name="Year" type="number" min="2000" value="${new Date().getFullYear()}" class="vip-input" />
                      </div>
                      <input id="salaryPaymentAmount" name="Amount" type="number" min="0.01" step="0.01" class="vip-input" placeholder="Amount" required />
                      <button class="vip-btn vip-btn-primary w-full">Pay Salary</button>
                    </form>
                  </div>
                </div>
              </div>
              <div class="vip-card overflow-hidden">
                <div class="vip-card-header"><h2 class="text-base font-bold text-neutral-900 dark:text-white">Employees</h2></div>
                <div class="vip-table-wrap"><table class="vip-table"><thead><tr><th>Name</th><th>Phone</th><th>Job Title</th><th>Base Salary</th><th>Status</th></tr></thead><tbody>
                  ${db.employees.map((e) => `<tr><td class="font-semibold text-neutral-900 dark:text-white">${esc(e.fullName)}</td><td>${esc(e.phone || "-")}</td><td>${esc(e.jobTitle)}</td><td>${fmtMoney(e.baseSalary)}</td><td><span class="vip-badge ${e.isActive ? "vip-badge-success" : "vip-badge-neutral"}">${e.isActive ? "Active" : "Inactive"}</span></td></tr>`).join("")}
                </tbody></table></div>
              </div>
              <div class="vip-card overflow-hidden">
                <div class="vip-card-header"><h2 class="text-base font-bold text-neutral-900 dark:text-white">Payroll Payments - Current Month</h2></div>
                <div class="vip-table-wrap"><table class="vip-table"><thead><tr><th>Employee</th><th>Month</th><th>Year</th><th>Amount</th><th>Payment Date</th></tr></thead><tbody>
                  ${(db.payroll || []).map((p) => `<tr><td class="font-semibold">${esc(p.employeeName)}</td><td>${p.month}</td><td>${p.year}</td><td class="font-semibold">${fmtMoney(p.amount)}</td><td>${fmtDate(p.paymentDate)}</td></tr>`).join("")}
                </tbody></table></div>
              </div>
            </div>`
              : ""
          }

          ${
            activeOpsTab === "tab-member-records"
              ? `
            <div class="space-y-4">
              <div class="vip-card p-5">
                <div class="flex flex-col gap-3 sm:flex-row sm:items-end">
                  <div class="flex-1">
                    <label class="vip-label">Select Member to Load InBody &amp; Injury History</label>
                    <select id="ops-member-filter" class="vip-select">
                      <option value="">All members</option>
                      ${db.members.map((m) => `<option value="${esc(m.id)}" ${selectedMemberId === m.id ? "selected" : ""}>${esc(m.fullName)}</option>`).join("")}
                    </select>
                  </div>
                </div>
              </div>
              <div class="grid gap-6 lg:grid-cols-2">
                <div class="vip-card overflow-hidden">
                  <div class="vip-card-header"><h2 class="text-base font-bold text-neutral-900 dark:text-white">InBody Measurements</h2></div>
                  <div class="p-5">
                    <form id="vip-inbody-form" class="space-y-3">
                      <select name="MemberId" class="vip-select" required>${db.members.map((m) => `<option value="${esc(m.id)}" ${selectedMemberId === m.id ? "selected" : ""}>${esc(m.fullName)}</option>`).join("")}</select>
                      <div class="grid grid-cols-2 gap-3">
                        <input name="Weight" type="number" step="0.01" class="vip-input" placeholder="Weight (kg)" required />
                        <input name="Height" type="number" step="0.01" class="vip-input" placeholder="Height (cm)" />
                        <input name="BodyFatPercentage" type="number" step="0.01" class="vip-input" placeholder="Body fat %" />
                        <input name="MuscleMass" type="number" step="0.01" class="vip-input" placeholder="Muscle mass" />
                      </div>
                      <button class="vip-btn vip-btn-primary w-full">Save Measurement</button>
                    </form>
                    <hr class="my-5 border-neutral-200 dark:border-neutral-800" />
                    <div class="vip-table-wrap"><table class="vip-table"><thead><tr><th>Date</th><th>Weight</th><th>Body Fat</th><th>Muscle</th></tr></thead><tbody>
                      ${memberInBody.map((r) => `<tr><td>${fmtDate(r.measurementDate)}</td><td>${r.weight}</td><td>${r.bodyFatPercentage}</td><td>${r.muscleMass}</td></tr>`).join("")}
                    </tbody></table></div>
                  </div>
                </div>
                <div class="vip-card overflow-hidden">
                  <div class="vip-card-header"><h2 class="text-base font-bold text-neutral-900 dark:text-white">Injury Records</h2></div>
                  <div class="p-5">
                    <form id="vip-injury-form" class="space-y-3">
                      <select name="MemberId" class="vip-select" required>${db.members.map((m) => `<option value="${esc(m.id)}" ${selectedMemberId === m.id ? "selected" : ""}>${esc(m.fullName)}</option>`).join("")}</select>
                      <select name="Severity" class="vip-select"><option value="Mild">Mild</option><option value="Moderate">Moderate</option><option value="Severe">Severe</option></select>
                      <textarea name="Description" class="vip-textarea" rows="2" placeholder="Injury description" required></textarea>
                      <button class="vip-btn vip-btn-primary w-full">Save Injury</button>
                    </form>
                    <hr class="my-5 border-neutral-200 dark:border-neutral-800" />
                    <div class="space-y-3">
                      ${memberInjuries
                        .map(
                          (inj) => `
                        <div class="rounded border border-neutral-200 bg-neutral-50 p-3 dark:border-neutral-800 dark:bg-neutral-800/40">
                          <div class="flex items-start justify-between gap-2"><strong class="text-sm">${esc(inj.description)}</strong><span class="vip-badge vip-badge-neutral">${esc(inj.status)}</span></div>
                          <div class="mt-1 mb-2 text-xs text-neutral-500">${fmtDate(inj.injuryDate)} &middot; ${esc(inj.severity)}</div>
                          <div class="grid gap-2 sm:grid-cols-12 sm:items-center">
                            <select data-inj-status="${esc(inj.id)}" class="vip-select-sm sm:col-span-5">
                              <option value="Active" ${inj.status === "Active" ? "selected" : ""}>Active</option>
                              <option value="Recovering" ${inj.status === "Recovering" ? "selected" : ""}>Recovering</option>
                              <option value="Recovered" ${inj.status === "Recovered" ? "selected" : ""}>Recovered</option>
                            </select>
                            <button type="button" data-upd-inj="${esc(inj.id)}" class="vip-btn-sm vip-btn-outline sm:col-span-4">Update</button>
                          </div>
                        </div>`,
                        )
                        .join("")}
                    </div>
                  </div>
                </div>
              </div>
            </div>`
              : ""
          }
        </div>`;
    }

    function wireOperations(setOpsState) {
      document
        .querySelectorAll("[data-ops-tab]")
        .forEach((b) =>
          b.addEventListener("click", () =>
            setOpsState(b.getAttribute("data-ops-tab"), null),
          ),
        );

      document
        .getElementById("vip-pos-form")
        ?.addEventListener("submit", (e) => {
          e.preventDefault();
          const fd = new FormData(e.target);
          const qty = Math.max(1, Number(fd.get("quantity") || 1));
          const disc = Number(fd.get("discount") || 0);
          const cur = Store.load();
          const prd = cur.products.find((p) => p.id === fd.get("productId"));
          if (!prd || prd.currentStock < qty) {
            toast("Insufficient stock.", "danger");
            return;
          }
          prd.currentStock -= qty;
          const sub = prd.sellingPrice * qty;
          const tot = Math.max(0, sub - disc);
          const inv = `INV-2026-00${cur.sales.length + 1}`;
          cur.sales.unshift({
            id: Store.uid("sale"),
            invoiceNumber: inv,
            saleDate: Store.isoNow(0),
            subTotal: sub,
            discount: disc,
            totalAmount: tot,
            paidAmount: tot,
            productName: `${prd.name} x${qty}`,
          });
          Store.addAudit(
            cur,
            "Added",
            "Sale",
            inv,
            `POS sale ${prd.name} x${qty}`,
          );
          Store.save(cur);
          toast(`Sale ${inv} recorded.`);
          renderMain();
        });

      document
        .getElementById("vip-return-form")
        ?.addEventListener("submit", (e) => {
          e.preventDefault();
          const fd = new FormData(e.target);
          if (fd.get("condition") !== "UnopenedUnused") {
            toast("Only unopened/unused items can be returned.", "danger");
            return;
          }
          const cur = Store.load();
          cur.returns.unshift({
            id: Store.uid("ret"),
            returnNumber: `RET-${cur.returns.length + 1}`,
            returnDate: Store.isoNow(0),
            invoice: fd.get("invoice"),
            refund: Number(fd.get("refund")),
            reason: fd.get("reason"),
          });
          Store.save(cur);
          toast("Return recorded.");
          renderMain();
        });

      document
        .getElementById("vip-purchase-form")
        ?.addEventListener("submit", (e) => {
          e.preventDefault();
          const fd = new FormData(e.target);
          const cur = Store.load();
          const sup = cur.suppliers.find((s) => s.id === fd.get("supplierId"));
          const prd = cur.products.find((p) => p.id === fd.get("productId"));
          const qty = Number(fd.get("qty") || 0);
          const cost = Number(fd.get("unitCost") || 0);
          if (prd) prd.currentStock += qty;
          cur.purchases.unshift({
            id: Store.uid("pur"),
            invoiceNumber: `PUR-2026-00${cur.purchases.length + 1}`,
            supplierName: sup?.name || "-",
            invoiceDate: Store.isoNow(0),
            totalAmount: qty * cost,
            notes: fd.get("notes"),
          });
          Store.save(cur);
          toast("Purchase invoice saved.");
          renderMain();
        });

      document
        .getElementById("vip-supplier-form")
        ?.addEventListener("submit", (e) => {
          e.preventDefault();
          const fd = new FormData(e.target);
          const cur = Store.load();
          cur.suppliers.push({
            id: Store.uid("sup"),
            name: fd.get("Name").trim(),
            phone: fd.get("Phone").trim(),
            isActive: true,
          });
          Store.save(cur);
          toast("Supplier added.");
          renderMain();
        });

      document
        .getElementById("vip-exp-form")
        ?.addEventListener("submit", (e) => {
          e.preventDefault();
          const fd = new FormData(e.target);
          const cur = Store.load();
          cur.expenses.unshift({
            id: Store.uid("exp"),
            category: fd.get("Category").trim(),
            description: fd.get("Description").trim(),
            amount: Number(fd.get("Amount") || 0),
            paidTo: fd.get("PaidTo").trim(),
            expenseDate: Store.isoNow(0),
          });
          Store.save(cur);
          toast("Expense saved.");
          renderMain();
        });

      document
        .getElementById("vip-open-shift-form")
        ?.addEventListener("submit", (e) => {
          e.preventDefault();
          const cur = Store.load();
          cur.cashShifts.unshift({
            id: Store.uid("sh"),
            openedBy: Store.getSession()?.email || "admin",
            openedAt: Store.isoNow(0),
            openingBalance: Number(
              new FormData(e.target).get("openingBalance") || 0,
            ),
            isClosed: false,
          });
          Store.save(cur);
          toast("Cash shift opened.");
          renderMain();
        });

      document
        .getElementById("vip-close-shift-form")
        ?.addEventListener("submit", (e) => {
          e.preventDefault();
          if (!confirm("Close the current cash shift?")) return;
          const cur = Store.load();
          const sh = cur.cashShifts.find((s) => !s.isClosed);
          if (sh) {
            sh.isClosed = true;
            sh.actualClosingBalance = Number(
              new FormData(e.target).get("actualBalance") || 0,
            );
            Store.save(cur);
            toast("Cash shift closed.");
            renderMain();
          }
        });

      const empSel = document.querySelector('select[name="EmployeeId"]');
      const salInput = document.getElementById("salaryPaymentAmount");
      empSel?.addEventListener("change", () => {
        const s = empSel.selectedOptions[0]?.dataset.salary;
        if (s !== undefined && salInput) salInput.value = s;
      });

      document
        .getElementById("vip-salary-form")
        ?.addEventListener("submit", (e) => {
          e.preventDefault();
          const fd = new FormData(e.target);
          const cur = Store.load();
          const emp = cur.employees.find((x) => x.id === fd.get("EmployeeId"));
          cur.payroll.unshift({
            id: Store.uid("pay"),
            employeeName: emp?.fullName || "-",
            month: Number(fd.get("Month")),
            year: Number(fd.get("Year")),
            amount: Number(fd.get("Amount")),
            paymentDate: Store.isoNow(0),
          });
          Store.save(cur);
          toast("Salary payment recorded.");
          renderMain();
        });

      document
        .getElementById("ops-member-filter")
        ?.addEventListener("change", (e) =>
          setOpsState("tab-member-records", e.target.value || null),
        );

      document
        .getElementById("vip-inbody-form")
        ?.addEventListener("submit", (e) => {
          e.preventDefault();
          const fd = new FormData(e.target);
          const cur = Store.load();
          cur.inBodyRecords.unshift({
            id: Store.uid("ib"),
            memberId: fd.get("MemberId"),
            measurementDate: Store.isoDate(0),
            weight: Number(fd.get("Weight")),
            height: Number(fd.get("Height") || 0),
            bodyFatPercentage: Number(fd.get("BodyFatPercentage") || 0),
            muscleMass: Number(fd.get("MuscleMass") || 0),
          });
          Store.save(cur);
          toast("InBody measurement saved.");
          renderMain();
        });

      document
        .getElementById("vip-injury-form")
        ?.addEventListener("submit", (e) => {
          e.preventDefault();
          const fd = new FormData(e.target);
          const cur = Store.load();
          cur.injuries.unshift({
            id: Store.uid("inj"),
            memberId: fd.get("MemberId"),
            trainerId: Store.getSession()?.trainerId || null,
            severity: fd.get("Severity"),
            status: "Active",
            injuryDate: Store.isoDate(0),
            recordedAt: Store.isoNow(0),
            recoveryDate: null,
            treatmentNotes: "",
            description: fd.get("Description").trim(),
          });
          Store.save(cur);
          toast("Injury record saved.");
          renderMain();
        });

      document.querySelectorAll("[data-upd-inj]").forEach((b) => {
        b.addEventListener("click", () => {
          const id = b.getAttribute("data-upd-inj");
          const st = document.querySelector(`[data-inj-status="${id}"]`)?.value;
          const cur = Store.load();
          const inj = cur.injuries.find((x) => x.id === id);
          if (inj && st) {
            inj.status = st;
            Store.save(cur);
            toast("Injury status updated.");
            renderMain();
          }
        });
      });
    }

    // ---- TRAINER DASHBOARD, TRAINER NOTES, MEMBER PORTAL, STAFF ACCOUNTS, AUDIT LOGS, PRIVACY, ACCESS DENIED ----
    function viewTrainerDashboard() {
      const db = Store.load();
      const user = Store.getSession();
      const trainer =
        db.trainers.find((t) => t.id === user?.trainerId) || db.trainers[0];
      const assigned = db.trainerAssignments.filter(
        (a) => a.trainerId === trainer?.id && a.isActive,
      );
      const memberIds = new Set(assigned.map((a) => a.memberId));
      const injuries = (db.injuries || [])
        .filter((i) => memberIds.has(i.memberId))
        .sort(
          (a, b) =>
            (a.status === "Recovered" ? 1 : 0) -
              (b.status === "Recovered" ? 1 : 0) ||
            (b.injuryDate || "").localeCompare(a.injuryDate || ""),
        );
      const badge = (s) =>
        s === "Recovered"
          ? '<span class="vip-badge vip-badge-success">Recovered</span>'
          : s === "Recovering"
            ? '<span class="vip-badge vip-badge-warning">Recovering</span>'
            : '<span class="vip-badge vip-badge-danger">Active</span>';
      return `
        <div class="space-y-4">
          <div class="vip-page-header">
            <div><h1 class="vip-page-title">Trainer Dashboard</h1><p class="vip-page-subtitle">Welcome, ${esc(trainer?.fullName || user?.fullName)}</p></div>
            <a href="#/trainer-notes" class="vip-btn vip-btn-outline">Training Notes</a>
          </div>
          <div class="grid gap-4 sm:grid-cols-2 lg:grid-cols-3">
            <div class="vip-card p-5"><div class="vip-stat-label">My Active Members</div><div class="vip-stat-value text-neutral-950 dark:text-white">${assigned.length}</div><p class="mt-1 text-xs text-neutral-500 dark:text-neutral-400">Members currently assigned to you</p></div>
            <div class="vip-card p-5"><div class="vip-stat-label">Active Injuries</div><div class="vip-stat-value text-rose-600">${injuries.filter((i) => i.status !== "Recovered").length}</div><p class="mt-1 text-xs text-neutral-500 dark:text-neutral-400">Among your assigned members</p></div>
          </div>
          <div class="vip-card overflow-hidden">
            <div class="vip-card-header"><h2 class="text-base font-bold text-neutral-900 dark:text-white">My Members</h2></div>
            <div class="vip-table-wrap"><table class="vip-table"><thead><tr><th>Member Name</th><th>Assigned Since</th><th class="text-right">Actions</th></tr></thead><tbody>
              ${
                assigned
                  .map((a) => {
                    const m = db.members.find((x) => x.id === a.memberId);
                    return `<tr><td class="font-semibold text-neutral-900 dark:text-white">${esc(m?.fullName || "Member")}</td><td>${fmtDate(a.assignedAt)}</td><td class="text-right"><a href="#/trainer-notes" class="vip-btn-sm vip-btn-outline">View Notes</a></td></tr>`;
                  })
                  .join("") ||
                '<tr><td colspan="3" class="p-6 text-neutral-500">No active members assigned to you.</td></tr>'
              }
            </tbody></table></div>
          </div>
          <div class="vip-card overflow-hidden">
            <div class="vip-card-header"><h2 class="text-base font-bold text-neutral-900 dark:text-white">Member Injuries</h2></div>
            <div class="p-5">
              ${
                injuries.length === 0
                  ? '<p class="text-sm text-neutral-500 dark:text-neutral-400">No injury records for your assigned members.</p>'
                  : `<div class="space-y-3">${injuries
                      .map((inj) => {
                        const m = db.members.find((x) => x.id === inj.memberId);
                        return `<div class="rounded border border-neutral-200 p-3 dark:border-neutral-800"><div class="flex items-center justify-between gap-2"><div><span class="text-sm font-semibold text-neutral-900 dark:text-white">${esc(m?.fullName || "Member")}</span> <span class="text-sm text-neutral-600 dark:text-neutral-300">— ${esc(inj.description || "")}</span></div>${badge(inj.status)}</div><div class="mt-1 text-xs text-neutral-500">${fmtDate(inj.injuryDate)} · Severity: ${esc(inj.severity || "")}</div>${inj.treatmentNotes ? '<div class="mt-1 text-xs text-neutral-600 dark:text-neutral-300">Notes: ' + esc(inj.treatmentNotes) + "</div>" : ""}</div>`;
                      })
                      .join("")}</div>`
              }
            </div>
          </div>
        </div>`;
    }

    function viewTrainerNotes(selectedMemberId) {
      const db = Store.load();
      const selId = selectedMemberId || db.members[0]?.id;
      const notes = selId
        ? db.trainerNotes.filter((n) => n.memberId === selId)
        : [];
      const isManager = Store.getSession()?.role === "GymManager";
      return `
        <div class="space-y-4">
          <div class="vip-page-header"><div><h1 class="vip-page-title">Trainer Notes</h1></div></div>
          <div class="vip-card p-5">
            <div class="grid gap-3 sm:grid-cols-2 lg:grid-cols-5 lg:items-end">
              <div class="lg:col-span-2">
                <label class="vip-label" for="tnMemberSel">Member</label>
                <select id="tnMemberSel" class="vip-select">
                  ${db.members.map((m) => `<option value="${esc(m.id)}" ${selId === m.id ? "selected" : ""}>${esc(m.fullName)}</option>`).join("")}
                </select>
              </div>
            </div>
          </div>
          ${
            !isManager && selId
              ? `
            <div class="vip-card overflow-hidden">
              <div class="vip-card-header"><h2 class="text-base font-bold text-neutral-900 dark:text-white">Add New Note</h2></div>
              <div class="p-5">
                <form id="vip-tn-form" class="space-y-4">
                  <input type="hidden" name="memberId" value="${esc(selId)}" />
                  <div><label class="vip-label">Note</label><textarea name="content" class="vip-textarea" rows="4" required placeholder="Write training observations, progress, or recommendations..."></textarea></div>
                  <button type="submit" class="vip-btn vip-btn-primary px-6">Save Note</button>
                </form>
              </div>
            </div>`
              : ""
          }
          <div class="vip-card overflow-hidden">
            <div class="vip-card-header"><h2 class="text-base font-bold text-neutral-900 dark:text-white">Notes History</h2></div>
            <div class="p-5">
              ${
                notes.length === 0
                  ? '<p class="text-sm text-neutral-500">No notes have been recorded for this member yet.</p>'
                  : `
                <div class="divide-y divide-neutral-100 dark:divide-neutral-800">
                  ${notes
                    .map((n) => {
                      const tr = db.trainers.find((t) => t.id === n.trainerId);
                      return `<div class="py-3.5 first:pt-0 last:pb-0"><div class="flex justify-between gap-2"><span class="font-semibold text-neutral-900 dark:text-white">${esc(tr?.fullName || "Trainer")}</span><span class="text-xs text-neutral-400">${fmtDate(n.createdAt)} ${fmtTime(n.createdAt)}</span></div><p class="mt-1.5 text-sm text-neutral-600 dark:text-neutral-300">${esc(n.content)}</p></div>`;
                    })
                    .join("")}
                </div>`
              }
            </div>
          </div>
        </div>`;
    }

    function wireTrainerNotes(setTnMember) {
      document
        .getElementById("tnMemberSel")
        ?.addEventListener("change", (e) => setTnMember(e.target.value));
      document
        .getElementById("vip-tn-form")
        ?.addEventListener("submit", (e) => {
          e.preventDefault();
          const fd = new FormData(e.target);
          const cur = Store.load();
          const user = Store.getSession();
          cur.trainerNotes.unshift({
            id: Store.uid("tn"),
            memberId: fd.get("memberId"),
            trainerId: user?.trainerId || cur.trainers[0]?.id,
            content: fd.get("content").trim(),
            createdAt: Store.isoNow(0),
          });
          Store.save(cur);
          toast("Training note saved.");
          renderMain();
        });
    }

    function viewMemberPortal() {
      const db = Store.load();
      const user = Store.getSession();
      const member =
        db.members.find((m) => m.id === user?.memberId) || db.members[0];
      const assign = db.trainerAssignments.find(
        (a) => a.memberId === member.id && a.isActive,
      );
      const trainer = assign
        ? db.trainers.find((t) => t.id === assign.trainerId)
        : null;
      const sub =
        db.subscriptions.find(
          (s) =>
            s.memberId === member.id &&
            (s.status === "Active" || s.status === "Frozen"),
        ) || db.subscriptions.find((s) => s.memberId === member.id);
      const plan = sub ? db.plans.find((p) => p.id === sub.planId) : null;
      const att = (db.attendance || [])
        .filter((a) => a.memberId === member.id)
        .sort((a, b) =>
          (b.attendanceDate || "").localeCompare(a.attendanceDate || ""),
        );
      const notes = (db.trainerNotes || []).filter(
        (n) => n.memberId === member.id,
      );
      const myReqs = (db.deskRequests || [])
        .filter((r) => r.memberId === member.id)
        .sort((a, b) => new Date(b.createdAt) - new Date(a.createdAt));
      const injuries = (db.injuries || [])
        .filter((i) => i.memberId === member.id)
        .sort((a, b) => (b.injuryDate || "").localeCompare(a.injuryDate || ""));
      const pendingFreeze = sub
        ? myReqs.find(
            (r) =>
              r.subscriptionId === sub.id &&
              r.type === "FreezeSubscription" &&
              r.status === "Pending",
          )
        : null;
      const statusBadge = (s) =>
        s === "Pending"
          ? '<span class="vip-badge vip-badge-warning">Pending</span>'
          : s === "Approved"
            ? '<span class="vip-badge vip-badge-success">Approved</span>'
            : '<span class="vip-badge vip-badge-danger">Rejected</span>';
      const injBadge = (s) =>
        s === "Recovered"
          ? '<span class="vip-badge vip-badge-success">Recovered</span>'
          : s === "Recovering"
            ? '<span class="vip-badge vip-badge-warning">Recovering</span>'
            : '<span class="vip-badge vip-badge-danger">Active</span>';
      return `
        <div class="space-y-4">
          <div class="rounded-md border border-neutral-800 bg-neutral-950 p-6 text-white shadow-lg sm:p-8">
            <span class="text-xs font-bold uppercase tracking-widest text-red-500">VIP Member Portal</span>
            <h1 class="mt-2 text-2xl font-bold sm:text-3xl">Welcome, ${esc(member.fullName)}</h1>
            <p class="mt-1 text-sm text-neutral-300">Your fitness journey at VIP Gym, all in one place.</p>
          </div>
          <div class="grid gap-4 md:grid-cols-3">
            <div class="vip-card p-5"><div class="vip-stat-label">My Trainer</div><div class="mt-2 text-lg font-bold text-neutral-900 dark:text-white">${esc(trainer?.fullName || "Not assigned")}</div><p class="mt-1 text-xs text-neutral-500 dark:text-neutral-400">Your current training coach</p></div>
            <div class="vip-card p-5">
              <div class="vip-stat-label">Membership Plan</div>
              <div class="mt-2 text-lg font-bold text-neutral-900 dark:text-white">${esc(plan?.name || "No subscription")}</div>
              <p class="mt-1 text-xs text-neutral-500 dark:text-neutral-400">Status: ${esc(sub?.status || "N/A")}</p>
              ${
                sub && sub.status === "Active"
                  ? `
                <div class="mt-3 border-t border-neutral-200 pt-3 dark:border-neutral-800">
                  <div class="text-xs font-semibold text-neutral-700 dark:text-neutral-200 mb-2">Need to freeze?</div>
                  ${
                    pendingFreeze
                      ? '<div class="text-xs text-amber-600">Freeze request pending admin review (' +
                        esc(String(pendingFreeze.freezeDays || 0)) +
                        " day(s)).</div>"
                      : `
                    <form id="member-freeze-form" class="flex flex-wrap items-end gap-2">
                      <input type="hidden" name="subscriptionId" value="${esc(sub.id)}" />
                      <div><label class="vip-label text-xs">Days</label><input type="number" name="freezeDays" min="1" max="365" class="vip-input-sm w-20" required /></div>
                      <div class="flex-1 min-w-[140px]"><label class="vip-label text-xs">Reason (optional)</label><input type="text" name="reason" class="vip-input-sm w-full" placeholder="Travel, injury..." /></div>
                      <button type="submit" class="vip-btn-sm vip-btn-outline">Ask to Freeze</button>
                    </form>
                    <p class="mt-1 text-[11px] text-neutral-500">Request goes to reception/admin for approval. No action is taken until approved.</p>`
                  }
                </div>`
                  : sub && sub.status === "Frozen"
                    ? '<div class="mt-2 text-xs text-blue-600">Your subscription is currently frozen.</div>'
                    : ""
              }
            </div>
            <div class="vip-card p-5"><div class="vip-stat-label">Remaining Sessions</div><div class="mt-2 text-lg font-bold text-neutral-950 dark:text-white">${esc(sub?.remainingSessions ?? "N/A")}</div><p class="mt-1 text-xs text-neutral-500 dark:text-neutral-400">End date: ${fmtDate(sub?.endDate)}</p></div>
          </div>
          <div class="grid gap-6 lg:grid-cols-2">
            <div class="vip-card overflow-hidden">
              <div class="vip-card-header"><h2 class="text-base font-bold text-neutral-900 dark:text-white">My Requests</h2></div>
              <div class="p-5">${
                myReqs.length === 0
                  ? '<p class="text-sm text-neutral-500 dark:text-neutral-400">No requests yet. You can ask to freeze your active subscription from the card above.</p>'
                  : `<div class="space-y-3">${myReqs
                      .slice(0, 10)
                      .map((r) => {
                        const p = db.plans.find(
                          (x) =>
                            x.id ===
                            db.subscriptions.find(
                              (s) => s.id === r.subscriptionId,
                            )?.planId,
                        );
                        return `<div class="rounded border border-neutral-200 p-3 dark:border-neutral-800"><div class="flex items-center justify-between gap-2"><div class="text-sm font-semibold text-neutral-900 dark:text-white">${r.type === "FreezeSubscription" ? "Freeze (" + esc(String(r.freezeDays || 0)) + " day(s))" : "Discount (" + fmtMoney(r.discountAmount || 0) + " EGP)"}</div>${statusBadge(r.status)}</div><div class="mt-1 text-xs text-neutral-500">${esc(p?.name || "-")} · ${fmtDate(r.createdAt)} ${fmtTime(r.createdAt)}</div>${r.reason ? '<div class="mt-1 text-xs text-neutral-500">Reason: ' + esc(r.reason) + "</div>" : ""}${r.resolutionNote ? '<div class="mt-1 text-xs text-neutral-500">Admin note: ' + esc(r.resolutionNote) + "</div>" : ""}</div>`;
                      })
                      .join("")}</div>`
              }</div>
            </div>
            <div class="vip-card overflow-hidden">
              <div class="vip-card-header"><h2 class="text-base font-bold text-neutral-900 dark:text-white">Injuries / Health Notes</h2></div>
              <div class="p-5">${
                injuries.length === 0
                  ? '<p class="text-sm text-neutral-500 dark:text-neutral-400">No injury records.</p>'
                  : `<div class="space-y-3">${injuries
                      .map((inj) => {
                        const tr = db.trainers.find(
                          (x) => x.id === inj.trainerId,
                        );
                        return `<div class="rounded border border-neutral-200 p-3 dark:border-neutral-800"><div class="flex items-center justify-between gap-2"><span class="text-sm font-semibold text-neutral-900 dark:text-white">${esc(inj.description || "")}</span>${injBadge(inj.status)}</div><div class="mt-1 text-xs text-neutral-500">${fmtDate(inj.injuryDate)} · ${esc(inj.severity || "")} ${tr ? "· " + esc(tr.fullName) : ""}</div>${inj.treatmentNotes ? '<div class="mt-1 text-xs text-neutral-600 dark:text-neutral-300">Notes: ' + esc(inj.treatmentNotes) + "</div>" : ""}</div>`;
                      })
                      .join("")}</div>`
              }</div>
            </div>
          </div>
          <div class="grid gap-6 lg:grid-cols-2">
            <div class="vip-card overflow-hidden">
              <div class="vip-card-header"><h2 class="text-base font-bold text-neutral-900 dark:text-white">My Attendance</h2></div>
              <div class="vip-table-wrap"><table class="vip-table"><thead><tr><th>Date</th><th>Check In</th><th>Check Out</th></tr></thead><tbody>
                ${
                  att
                    .slice(0, 15)
                    .map(
                      (a) =>
                        `<tr><td>${fmtDate(a.attendanceDate)}</td><td>${fmtTime(a.checkInTime)}</td><td>${a.checkOutTime ? fmtTime(a.checkOutTime) : '<span class="vip-badge vip-badge-success">Still inside</span>'}</td></tr>`,
                    )
                    .join("") ||
                  '<tr><td colspan="3" class="p-6 text-neutral-500">No attendance records yet.</td></tr>'
                }
              </tbody></table></div>
            </div>
            <div class="vip-card overflow-hidden">
              <div class="vip-card-header"><h2 class="text-base font-bold text-neutral-900 dark:text-white">Training Notes</h2></div>
              <div class="p-5">${notes.length === 0 ? '<p class="text-sm text-neutral-500">Your trainer has not added notes yet.</p>' : `<div class="divide-y divide-neutral-100 dark:divide-neutral-800">${notes.map((n) => `<div class="py-3.5 first:pt-0 last:pb-0"><div class="flex justify-between gap-2"><span class="font-semibold text-neutral-900 dark:text-white">${esc(trainer?.fullName || "Trainer")}</span><span class="text-xs text-neutral-400">${fmtDate(n.createdAt)}</span></div><p class="mt-1.5 text-sm text-neutral-600 dark:text-neutral-300">${esc(n.content)}</p></div>`).join("")}</div>`}</div>
            </div>
          </div>
          <div class="vip-card overflow-hidden">
            <div class="vip-card-header"><h2 class="text-base font-bold text-neutral-900 dark:text-white">My Profile</h2></div>
            <div class="grid gap-4 p-5 sm:grid-cols-3">
              <div><div class="vip-stat-label">Email</div><div class="mt-1 font-medium text-neutral-900 dark:text-white">${esc(member.email || "-")}</div></div>
              <div><div class="vip-stat-label">Phone</div><div class="mt-1 font-medium text-neutral-900 dark:text-white">${esc(member.phone)}</div></div>
              <div><div class="vip-stat-label">Member Barcode</div><div class="mt-1"><code class="rounded bg-neutral-100 px-2 py-0.5 text-xs dark:bg-neutral-800">${esc(member.barcode)}</code></div><div class="vip-stat-label mt-2">Member ID</div><div class="mt-1 text-xs">${esc(member.id)}</div></div>
            </div>
          </div>
        </div>`;
    }

    function viewStaffAccounts() {
      return `
        <div class="mx-auto max-w-xl">
          <div class="vip-page-header"><div><h1 class="vip-page-title">Create Staff / Trainer Account</h1></div></div>
          <div class="vip-card p-6">
            <form id="vip-staff-form" class="space-y-4">
              <div><label class="vip-label">Full Name</label><input name="FullName" class="vip-input" required /></div>
              <div><label class="vip-label">Email</label><input name="Email" type="email" class="vip-input" required /></div>
              <div><label class="vip-label">Temporary Password</label><div class="relative"><input id="staffPassword" name="Password" type="password" class="vip-input pr-10" minlength="6" required />${eyeBtnHtml("staffPassword")}</div></div>
              <div><label class="vip-label">Role</label><select name="Role" class="vip-select" required><option value="">Select role</option><option value="Receptionist">Receptionist</option><option value="Trainer">Trainer</option></select></div>
              <div class="pt-2"><button type="submit" class="vip-btn vip-btn-primary px-6">Create Account</button></div>
            </form>
          </div>
        </div>`;
    }

    function wireStaffAccounts() {
      document
        .getElementById("vip-staff-form")
        ?.addEventListener("submit", (e) => {
          e.preventDefault();
          const fd = new FormData(e.target);
          const cur = Store.load();
          cur.accounts.push({
            id: Store.uid("u"),
            fullName: fd.get("FullName").trim(),
            email: fd.get("Email").trim(),
            password: fd.get("Password"),
            role: fd.get("Role"),
          });
          Store.addAudit(
            cur,
            "Added",
            "StaffAccount",
            fd.get("Email").trim(),
            `Created ${fd.get("Role")} account`,
          );
          Store.save(cur);
          toast("Account created successfully.");
          e.target.reset();
        });
    }

    function viewAuditLogs() {
      const db = Store.load();
      return `
        <div class="space-y-3.5">
          <div class="vip-page-header"><div><h1 class="vip-page-title">Audit Logs</h1></div></div>
          <div class="vip-card overflow-hidden">
            <div class="vip-table-wrap">
              <table class="vip-table">
                <thead><tr><th>Time</th><th>User</th><th>Action</th><th>Entity</th><th>Entity ID</th><th>Details</th></tr></thead>
                <tbody>
                  ${db.auditLogs
                    .map(
                      (l) => `
                    <tr>
                      <td class="whitespace-nowrap">${fmtDate(l.occurredAt)} ${fmtTime(l.occurredAt)}</td>
                      <td>${esc(l.userName || "System")}</td>
                      <td><span class="vip-badge ${l.action === "Added" ? "vip-badge-success" : l.action === "Deleted" ? "vip-badge-danger" : "vip-badge-warning"}">${esc(l.action)}</span></td>
                      <td class="font-semibold text-neutral-900 dark:text-white">${esc(l.entityName)}</td>
                      <td><code class="rounded bg-neutral-100 px-1.5 py-0.5 text-xs dark:bg-neutral-800">${esc(l.entityId)}</code></td>
                      <td><details><summary class="cursor-pointer text-xs font-semibold text-neutral-900 hover:underline dark:text-neutral-200">View changes</summary><pre class="mt-2 rounded border border-neutral-200 bg-neutral-50 p-2 text-xs whitespace-pre-wrap dark:border-neutral-700 dark:bg-neutral-800"><code>${esc(l.summary || "")}</code></pre></details></td>
                    </tr>`,
                    )
                    .join("")}
                </tbody>
              </table>
            </div>
          </div>
        </div>`;
    }

    function viewPrivacy() {
      return `
        <div class="mx-auto max-w-3xl py-2">
          <div class="vip-page-header"><div><h1 class="vip-page-title">Privacy Policy</h1><p class="vip-page-subtitle">How member and staff data is handled at VIP Gym.</p></div></div>
          <div class="vip-card space-y-5 p-6">
            <div><h2 class="text-base font-bold text-neutral-900 dark:text-white">Data Collection &amp; Usage</h2><p class="mt-1.5 text-sm leading-relaxed text-neutral-600 dark:text-neutral-400">Member profiles, attendance check-ins, subscription records, and training notes are stored solely to deliver VIP Gym services, manage memberships, and support your assigned trainer.</p></div>
            <div><h2 class="text-base font-bold text-neutral-900 dark:text-white">Access Control</h2><p class="mt-1.5 text-sm leading-relaxed text-neutral-600 dark:text-neutral-400">Access to member records, financial summaries, and audit logs is restricted by role to authorized VIP Gym staff only.</p></div>
          </div>
        </div>`;
    }

    function viewAccessDenied() {
      return `
        <div class="mx-auto max-w-md py-12">
          <div class="vip-card border-rose-200 p-8 text-center dark:border-rose-500/30">
            <h1 class="text-xl font-bold text-rose-600 dark:text-rose-400">Access Denied</h1>
            <p class="mt-2 text-sm text-neutral-500 dark:text-neutral-400">You do not have permission to view this page.</p>
            <div class="mt-6"><a href="#/" class="vip-btn vip-btn-primary">Return Home</a></div>
          </div>
        </div>`;
    }

    function wireMemberPortal() {
      document
        .getElementById("member-freeze-form")
        ?.addEventListener("submit", (e) => {
          e.preventDefault();
          const fd = new FormData(e.target);
          const cur = Store.load();
          cur.deskRequests = cur.deskRequests || [];
          const user = Store.getSession();
          const member = cur.members.find((m) => m.id === user?.memberId);
          const subId = fd.get("subscriptionId");
          if (!member || !subId) return;
          if (
            cur.deskRequests.some(
              (r) =>
                r.subscriptionId === subId &&
                r.type === "FreezeSubscription" &&
                r.status === "Pending",
            )
          ) {
            toast(
              "There is already a pending freeze request for this subscription.",
              "danger",
            );
            return;
          }
          const days = Number(fd.get("freezeDays") || 0);
          if (days <= 0) {
            toast("Freeze days must be between 1 and 365.", "danger");
            return;
          }
          cur.deskRequests.unshift({
            id: Store.uid("req"),
            type: "FreezeSubscription",
            status: "Pending",
            memberId: member.id,
            subscriptionId: subId,
            freezeDays: days,
            discountAmount: null,
            reason: (fd.get("reason") || "").toString().trim() || null,
            requestedByName: member.fullName,
            requestedByRole: "Member",
            createdAt: new Date().toISOString(),
            resolvedByName: null,
            resolvedAt: null,
            resolutionNote: null,
          });
          Store.save(cur);
          toast(
            "Your freeze request was sent to reception/admin. You will see the status here once reviewed.",
          );
          renderMain();
        });
    }

    return {
      viewProducts,
      wireProducts,
      viewCategories,
      wireCategories,
      viewInventory,
      viewTrainers,
      wireTrainers,
      viewOperations,
      wireOperations,
      viewTrainerDashboard,
      viewTrainerNotes,
      wireTrainerNotes,
      viewMemberPortal,
      wireMemberPortal,
      viewStaffAccounts,
      wireStaffAccounts,
      viewAuditLogs,
      viewPrivacy,
      viewAccessDenied,
    };
  }

  global.VipDemoExtraViews = createExtraViews;
})(window);
