// Global UI helpers
document.addEventListener("DOMContentLoaded", function () {
    // Password visibility toggles
    document.querySelectorAll("[data-toggle-password]").forEach(function (btn) {
        btn.addEventListener("click", function () {
            var targetId = btn.getAttribute("data-toggle-password");
            var input = document.getElementById(targetId);
            if (!input) return;
            var isPassword = input.type === "password";
            input.type = isPassword ? "text" : "password";
            btn.textContent = isPassword ? "Hide" : "Show";
            btn.setAttribute("aria-label", isPassword ? "Hide password" : "Show password");
        });
    });

    // Client-side table filtering
    document.querySelectorAll("[data-table-filter]").forEach(function (input) {
        var selector = input.getAttribute("data-table-filter");
        var table = document.querySelector(selector);
        if (!table) return;

        input.addEventListener("input", function () {
            var query = input.value.trim().toLowerCase();
            var rows = table.querySelectorAll("tbody tr");
            rows.forEach(function (row) {
                if (row.hasAttribute("data-empty-row")) return;
                var text = row.textContent.toLowerCase();
                row.style.display = text.indexOf(query) !== -1 ? "" : "none";
            });
        });
    });

    // Persist Bootstrap tab selection across form posts
    document.querySelectorAll("[data-persist-tabs]").forEach(function (tabList) {
        var storageKey = "gym_active_tab_" + tabList.getAttribute("data-persist-tabs");
        var urlParams = new URLSearchParams(window.location.search);

        // If memberId query param is present on ManagerOperations, open InBody & Injuries tab
        if (urlParams.has("memberId") && urlParams.get("memberId")) {
            var memberTab = tabList.querySelector('[data-bs-target="#tab-member-records"]');
            if (memberTab && window.bootstrap) {
                new bootstrap.Tab(memberTab).show();
            }
        } else if (urlParams.has("from") || urlParams.has("to")) {
            var financeTab = tabList.querySelector('[data-bs-target="#tab-financials"]');
            if (financeTab && window.bootstrap) {
                new bootstrap.Tab(financeTab).show();
            }
        } else {
            var savedTarget = sessionStorage.getItem(storageKey);
            if (savedTarget) {
                var savedTab = tabList.querySelector('[data-bs-target="' + savedTarget + '"]');
                if (savedTab && window.bootstrap) {
                    new bootstrap.Tab(savedTab).show();
                }
            }
        }

        tabList.querySelectorAll('[data-bs-toggle="tab"]').forEach(function (tabEl) {
            tabEl.addEventListener("shown.bs.tab", function (event) {
                var target = event.target.getAttribute("data-bs-target");
                if (target) {
                    sessionStorage.setItem(storageKey, target);
                }
            });
        });
    });
});
