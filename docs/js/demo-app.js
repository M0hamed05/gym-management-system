// VIP Gym Static Demo App - 1:1 mirror of Views/ & ClientApp/
(function () {
  const Store = window.VipDemoStore;

  const esc = (v) =>
    String(v ?? '')
      .replace(/&/g, '&amp;')
      .replace(/</g, '&lt;')
      .replace(/>/g, '&gt;')
      .replace(/"/g, '&quot;')
      .replace(/'/g, '&#39;');

  const fmtDate = (iso) => {
    if (!iso) return '-';
    const d = new Date(iso);
    if (Number.isNaN(d.getTime())) return iso;
    return d.toLocaleDateString('en-GB', { day: '2-digit', month: 'short', year: 'numeric' });
  };

  const fmtTime = (iso) => {
    if (!iso) return '-';
    const d = new Date(iso);
    if (Number.isNaN(d.getTime())) return iso;
    return d.toLocaleTimeString('en-US', { hour: '2-digit', minute: '2-digit' });
  };

  const fmtMoney = (n) => Number(n || 0).toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 });
  const fmtDateTime = (iso) => `${fmtDate(iso)} ${fmtTime(iso)}`;
  const formatDateLong = fmtDate;
  const formatTime = fmtTime;
  const todayIso = () => Store.isoDate(0);
  const uid = (p) => Store.uid(p);
  const isoNow = (m) => Store.isoNow(m);

  function toast(message, type = 'success') {
    let container = document.querySelector('.vip-toast-container');
    if (!container) {
      container = document.createElement('div');
      container.className = 'vip-toast-container';
      document.body.appendChild(container);
    }
    const cls = type === 'danger' ? 'vip-alert-danger' : type === 'warning' ? 'vip-alert-warning' : 'vip-alert-success';
    const el = document.createElement('div');
    el.className = `${cls} vip-toast-item`;
    el.setAttribute('data-alert', '');
    el.setAttribute('data-toast-mounted', 'true');
    el.innerHTML = `<span>${esc(message)}</span><button type="button" class="text-xs font-bold opacity-70 hover:opacity-100">&times;</button>`;
    const dismiss = () => {
      el.style.opacity = '0';
      el.style.transform = 'translateY(8px)';
      setTimeout(() => {
        el.remove();
        if (container && container.children.length === 0) container.remove();
      }, 250);
    };
    el.querySelector('button').addEventListener('click', dismiss);
    container.appendChild(el);
    setTimeout(dismiss, 2000);
  }

  const eyeBtnHtml = (targetId) => `
    <button type="button" class="absolute right-3 top-1/2 -translate-y-1/2 text-neutral-500 transition hover:text-red-600 dark:text-neutral-400 dark:hover:text-red-400" data-toggle-password="${esc(targetId)}" aria-label="Show password" title="Show password">
      <svg data-eye-show xmlns="http://www.w3.org/2000/svg" class="h-4 w-4" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2">
        <path stroke-linecap="round" stroke-linejoin="round" d="M15 12a3 3 0 11-6 0 3 3 0 016 0z" />
        <path stroke-linecap="round" stroke-linejoin="round" d="M2.458 12C3.732 7.943 7.523 5 12 5c4.478 0 8.268 2.943 9.542 7-1.274 4.057-5.064 7-9.542 7-4.477 0-8.268-2.943-9.542-7z" />
      </svg>
      <svg data-eye-hide xmlns="http://www.w3.org/2000/svg" class="hidden h-4 w-4" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2">
        <path stroke-linecap="round" stroke-linejoin="round" d="M13.875 18.825A10.05 10.05 0 0112 19c-4.478 0-8.268-2.943-9.543-7a9.97 9.97 0 011.563-3.029m5.858.908a3 3 0 114.243 4.243M9.878 9.878l4.242 4.242M9.88 9.88l-3.29-3.29m7.532 7.532l3.29 3.29M3 3l3.59 3.59m0 0A9.953 9.953 0 0112 5c4.478 0 8.268 2.943 9.543 7a10.025 10.025 0 01-4.132 5.411m0 0L21 21" />
      </svg>
    </button>`;

  function wirePasswordToggles(root = document) {
    root.querySelectorAll('[data-toggle-password]').forEach((btn) => {
      if (btn.dataset.pwWired === '1') return;
      btn.dataset.pwWired = '1';
      btn.addEventListener('click', () => {
        const input = document.getElementById(btn.getAttribute('data-toggle-password'));
        if (!input) return;
        const show = input.type === 'password';
        input.type = show ? 'text' : 'password';
        btn.querySelector('[data-eye-show]')?.classList.toggle('hidden', show);
        btn.querySelector('[data-eye-hide]')?.classList.toggle('hidden', !show);
      });
    });
  }

  function attachColumnFilter(input, table) {
    if (!input || !table || input.dataset.colFilterAttached === '1') return;
    input.dataset.colFilterAttached = '1';
    const headers = Array.from(table.querySelectorAll('thead th'));
    if (headers.length === 0) return;

    const selectWrap = document.createElement('div');
    selectWrap.className = 'relative shrink-0 w-full sm:w-44';
    const select = document.createElement('select');
    select.className = 'vip-select appearance-none pr-9 w-full';
    select.setAttribute('aria-label', 'Filter by column');

    const noneOpt = document.createElement('option');
    noneOpt.value = '-1';
    noneOpt.textContent = 'None';
    select.appendChild(noneOpt);

    headers.forEach((th, idx) => {
      const label = th.textContent.trim();
      if (!label || label.toLowerCase() === 'actions') return;
      const opt = document.createElement('option');
      opt.value = String(idx);
      opt.textContent = label;
      select.appendChild(opt);
    });

    const chevron = document.createElement('span');
    chevron.className = 'pointer-events-none absolute right-3 top-1/2 -translate-y-1/2 text-neutral-500 dark:text-neutral-400';
    chevron.innerHTML = '<svg xmlns="http://www.w3.org/2000/svg" class="h-4 w-4" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2"><path stroke-linecap="round" stroke-linejoin="round" d="M19 9l-7 7-7-7" /></svg>';
    selectWrap.appendChild(select);
    selectWrap.appendChild(chevron);

    const wrap = document.createElement('div');
    wrap.className = 'flex flex-1 flex-col gap-2 sm:flex-row sm:items-center';
    input.parentElement.insertBefore(wrap, input);
    wrap.appendChild(input);
    wrap.appendChild(selectWrap);

    const apply = () => {
      const q = input.value.trim().toLowerCase();
      const colIdx = parseInt(select.value, 10);
      table.querySelectorAll('tbody tr').forEach((row) => {
        if (row.hasAttribute('data-empty-row')) return;
        const txt = colIdx >= 0 && row.children[colIdx] ? row.children[colIdx].textContent.toLowerCase() : row.textContent.toLowerCase();
        row.style.display = txt.includes(q) ? '' : 'none';
      });
    };
    input.addEventListener('input', apply);
    select.addEventListener('change', apply);
  }

  function wireTableFilters(root = document) {
    root.querySelectorAll('[data-table-filter]').forEach((input) => {
      const table = root.querySelector(input.getAttribute('data-table-filter')) || document.querySelector(input.getAttribute('data-table-filter'));
      if (table) attachColumnFilter(input, table);
    });
    root.querySelectorAll('form input[name="search"]').forEach((input) => {
      if (input.hasAttribute('data-table-filter')) return;
      const table = root.querySelector('.vip-table') || document.querySelector('.vip-table');
      if (table) attachColumnFilter(input, table);
    });
  }

  // Push Side Drawer
  let drawerState = { open: false, trigger: null, key: null };

  function restoreDrawerTrigger() {
    const btn = drawerState.trigger;
    if (btn) {
      if (btn.dataset.origText !== undefined) btn.textContent = btn.dataset.origText;
      if (btn.dataset.origClass !== undefined) btn.className = btn.dataset.origClass;
    }
    drawerState.trigger = null;
  }

  function closeDrawer() {
    document.getElementById('vip-drawer-backdrop')?.remove();
    document.getElementById('vip-drawer-panel')?.remove();
    restoreDrawerTrigger();
    drawerState.open = false;
    drawerState.key = null;
  }

  function openDrawer(trigger, key, title, bodyHtml, onMount) {
    if (drawerState.open && drawerState.key === key && drawerState.trigger === trigger) {
      closeDrawer();
      return;
    }
    restoreDrawerTrigger();
    drawerState = { open: true, trigger, key };

    if (trigger) {
      if (trigger.dataset.origText === undefined) trigger.dataset.origText = trigger.textContent.trim();
      if (trigger.dataset.origClass === undefined) trigger.dataset.origClass = trigger.className;
      trigger.textContent = 'Close';
      trigger.className = trigger.className.replace(/\bvip-btn-primary\b/g, 'vip-btn-outline').replace(/\bvip-btn-dark\b/g, 'vip-btn-outline');
    }

    const shell = document.getElementById('vip-drawer-shell');
    let backdrop = document.getElementById('vip-drawer-backdrop');
    if (!backdrop) {
      backdrop = document.createElement('div');
      backdrop.id = 'vip-drawer-backdrop';
      backdrop.className = 'vip-drawer-backdrop';
      backdrop.addEventListener('click', closeDrawer);
      shell.appendChild(backdrop);
    }

    let panel = document.getElementById('vip-drawer-panel');
    if (!panel) {
      panel = document.createElement('aside');
      panel.id = 'vip-drawer-panel';
      panel.className = 'vip-drawer-panel';
      shell.appendChild(panel);
    }

    panel.innerHTML = `
      <div class="flex items-center justify-between border-b border-neutral-200 px-5 py-3.5 dark:border-neutral-800">
        <h2 class="vip-drawer-title text-base font-bold text-neutral-950 dark:text-white">${esc(title)}</h2>
        <button type="button" data-drawer-close class="inline-flex h-8 w-8 items-center justify-center rounded border border-neutral-200 text-neutral-600 transition hover:bg-neutral-100 hover:text-neutral-950 dark:border-neutral-700 dark:text-neutral-300 dark:hover:bg-neutral-800 dark:hover:text-white" aria-label="Close panel">&times;</button>
      </div>
      <div class="vip-drawer-body flex-1 overflow-y-auto p-5">${bodyHtml}</div>
    `;
    panel.querySelector('[data-drawer-close]').addEventListener('click', closeDrawer);
    panel.querySelectorAll('[data-drawer-cancel]').forEach((b) => b.addEventListener('click', closeDrawer));
    wirePasswordToggles(panel);
    if (onMount) onMount(panel);
  }

  let currentRoute = '#/';
  let openDropdown = null;
  let mobileMenuOpen = false;
  let activeSection = 'home';
  let activeOpsTab = sessionStorage.getItem('vip_active_tab_manager-ops') || 'tab-financials';
  let opsMemberId = null;
  let tnMemberId = null;

  const LAST_ROUTE_KEY = 'vip_demo_last_route_v1';

  function getDefaultRouteForUser(user) {
    if (!user) return '#/';
    if (user.role === 'Member') return '#/member-portal';
    if (user.role === 'Trainer') return '#/trainer-dashboard';
    return '#/dashboard';
  }

  function getRoute() {
    const rawHash = window.location.hash || '';
    const user = Store.getSession();
    if ((!rawHash || rawHash === '#' || rawHash === '#/') && user) {
      const saved = localStorage.getItem(LAST_ROUTE_KEY);
      const target = (saved && saved !== '#/' && saved !== '#/login' && saved !== '#/register')
        ? saved
        : getDefaultRouteForUser(user);
      if (target && target !== '#/') {
        window.history.replaceState(null, '', target);
        return target.split('?')[0];
      }
    }
    return (rawHash || '#/').split('?')[0];
  }

  function navigate(hash) {
    closeDrawer();
    openDropdown = null;
    mobileMenuOpen = false;
    if (window.location.hash === hash) render();
    else window.location.hash = hash;
  }

  // Exact 1:1 VipNavbar
  function renderNavbar() {
    const root = document.getElementById('vip-navbar-root');
    const user = Store.getSession();
    const isAuth = !!user;
    const role = user?.role || '';
    const isManager = role === 'GymManager';
    const isStaff = role === 'GymManager' || role === 'Receptionist';
    const isTrainer = role === 'Trainer';
    const isMember = role === 'Member';
    const isLanding = currentRoute === '#/' || currentRoute === '';
    const isDark = document.documentElement.classList.contains('dark');
    const scrolled = window.scrollY > 24;

    const navLinkCls = (active) =>
      `-mb-px inline-flex h-full items-center border-b-2 px-2.5 text-sm font-medium transition-colors ${
        active
          ? 'border-red-600 font-semibold text-red-600 dark:border-red-500 dark:text-red-400'
          : 'border-transparent text-neutral-500 hover:border-neutral-300 hover:text-neutral-950 dark:text-neutral-400 dark:hover:border-neutral-700 dark:hover:text-white'
      }`;

    const dropCls = (active) =>
      `block rounded px-3 py-2 text-sm transition ${
        active ? 'bg-red-600 font-semibold text-white' : 'text-neutral-700 hover:bg-neutral-100 dark:text-neutral-200 dark:hover:bg-neutral-800'
      }`;

    const isMembersAct = ['#/members', '#/subscriptions', '#/plans', '#/attendance'].includes(currentRoute);
    const isInvAct = ['#/products', '#/categories', '#/inventory'].includes(currentRoute);
    const isAdminAct = ['#/trainers', '#/trainer-notes', '#/staff-accounts', '#/audit-logs'].includes(currentRoute);

    root.className = `fixed top-0 left-0 right-0 z-40 border-b transition-all duration-200 ${
      scrolled
        ? 'border-neutral-200/80 bg-white/75 backdrop-blur-md shadow-sm dark:border-neutral-800/80 dark:bg-neutral-950/75'
        : 'border-neutral-200 bg-white dark:border-neutral-800 dark:bg-neutral-950'
    }`;

    root.innerHTML = `
      <div class="mx-auto flex h-16 max-w-[1600px] items-center justify-between gap-4 px-4 sm:px-6 lg:px-10">
        <div class="flex h-full items-center gap-7">
          <a href="#/" class="inline-flex items-center" aria-label="VIP Home">
            <span class="vip-logo-font inline-flex items-center justify-center rounded bg-red-600 px-3.5 py-1 text-xl leading-none text-white transition hover:bg-red-500">VIP</span>
          </a>
          <nav class="hidden h-full items-stretch gap-2 lg:flex">
            ${!isAuth ? `
              <a href="#/" data-scroll-target="hero" class="${navLinkCls(isLanding && activeSection === 'home')}">Home</a>
              <a href="#/" data-scroll-target="about" class="${navLinkCls(isLanding && activeSection === 'about')}">About</a>
              <a href="#/" data-scroll-target="services" class="${navLinkCls(isLanding && activeSection === 'services')}">Services</a>
              <a href="#/" data-scroll-target="features" class="${navLinkCls(isLanding && activeSection === 'features')}">Features</a>
              <a href="#/" data-scroll-target="faq" class="${navLinkCls(isLanding && activeSection === 'faq')}">FAQ</a>
            ` : ''}
            ${isAuth && isMember ? `<a href="#/member-portal" class="${navLinkCls(currentRoute === '#/member-portal')}">My Portal</a><a href="#/product-qna" class="${navLinkCls(currentRoute === '#/product-qna')}">Product Q&amp;A</a>` : ''}
            ${isAuth && !isMember ? `<a href="${isTrainer ? '#/trainer-dashboard' : '#/dashboard'}" class="${navLinkCls(currentRoute === '#/dashboard' || currentRoute === '#/trainer-dashboard')}">Dashboard</a>` : ''}
            ${isStaff ? `
              <div class="relative flex h-full items-stretch">
                <button type="button" data-dd-toggle="members" class="${navLinkCls(isMembersAct)} gap-1">
                  <span>Members &amp; Plans</span>
                  <svg class="h-4 w-4 opacity-70" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2"><path stroke-linecap="round" stroke-linejoin="round" d="M19 9l-7 7-7-7"/></svg>
                </button>
                ${openDropdown === 'members' ? `
                  <div class="absolute left-0 top-full mt-1.5 w-52 rounded-md border border-neutral-200 bg-white p-1.5 shadow-lg dark:border-neutral-700 dark:bg-neutral-900">
                    <a href="#/members" class="${dropCls(currentRoute === '#/members')}">Members</a>
                    <a href="#/subscriptions" class="${dropCls(currentRoute === '#/subscriptions')}">Subscriptions</a>
                    <a href="#/plans" class="${dropCls(currentRoute === '#/plans')}">Membership Plans</a>
                    <div class="my-1 border-t border-neutral-100 dark:border-neutral-800"></div>
                    <a href="#/attendance" class="${dropCls(currentRoute === '#/attendance')}">Attendance</a>
                  </div>` : ''}
              </div>
              <div class="relative flex h-full items-stretch">
                <button type="button" data-dd-toggle="inventory" class="${navLinkCls(isInvAct)} gap-1">
                  <span>Store &amp; Inventory</span>
                  <svg class="h-4 w-4 opacity-70" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2"><path stroke-linecap="round" stroke-linejoin="round" d="M19 9l-7 7-7-7"/></svg>
                </button>
                ${openDropdown === 'inventory' ? `
                  <div class="absolute left-0 top-full mt-1.5 w-48 rounded-md border border-neutral-200 bg-white p-1.5 shadow-lg dark:border-neutral-700 dark:bg-neutral-900">
                    <a href="#/products" class="${dropCls(currentRoute === '#/products')}">Products</a>
                    <a href="#/categories" class="${dropCls(currentRoute === '#/categories')}">Categories</a>
                    <a href="#/inventory" class="${dropCls(currentRoute === '#/inventory')}">Inventory</a>
                  </div>` : ''}
              </div>
              <a href="#/operations" class="${navLinkCls(currentRoute === '#/operations')}">Operations</a>
              <a href="#/requests" class="${navLinkCls(currentRoute === '#/requests')}">Requests</a>
              <a href="#/product-qna" class="${navLinkCls(currentRoute === '#/product-qna')}">Product Q&amp;A</a>
            ` : ''}
            ${isManager ? `
              <div class="relative flex h-full items-stretch">
                <button type="button" data-dd-toggle="admin" class="${navLinkCls(isAdminAct)} gap-1">
                  <span>Administration</span>
                  <svg class="h-4 w-4 opacity-70" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2"><path stroke-linecap="round" stroke-linejoin="round" d="M19 9l-7 7-7-7"/></svg>
                </button>
                ${openDropdown === 'admin' ? `
                  <div class="absolute left-0 top-full mt-1.5 w-48 rounded-md border border-neutral-200 bg-white p-1.5 shadow-lg dark:border-neutral-700 dark:bg-neutral-900">
                    <a href="#/trainers" class="${dropCls(currentRoute === '#/trainers')}">Trainers</a>
                    <a href="#/trainer-notes" class="${dropCls(currentRoute === '#/trainer-notes')}">Trainer Notes</a>
                    <a href="#/staff-accounts" class="${dropCls(currentRoute === '#/staff-accounts')}">Staff Accounts</a>
                    <div class="my-1 border-t border-neutral-100 dark:border-neutral-800"></div>
                    <a href="#/audit-logs" class="${dropCls(currentRoute === '#/audit-logs')}">Audit Logs</a>
                  </div>` : ''}
              </div>
            ` : ''}
            ${!isManager && isTrainer ? `<a href="#/trainer-notes" class="${navLinkCls(currentRoute === '#/trainer-notes')}">Trainer Notes</a><a href="#/product-qna" class="${navLinkCls(currentRoute === '#/product-qna')}">Product Q&amp;A</a>` : ''}
          </nav>
        </div>

        <div class="flex items-center gap-2.5">
          <button type="button" id="vip-theme-toggle" class="inline-flex h-9 w-9 items-center justify-center rounded border border-neutral-200 bg-white text-neutral-700 transition hover:bg-neutral-100 hover:text-neutral-950 dark:border-neutral-700 dark:bg-neutral-900 dark:text-neutral-300 dark:hover:bg-neutral-800 dark:hover:text-white" aria-label="${isDark ? 'Switch to light mode' : 'Switch to dark mode'}" title="${isDark ? 'Switch to light mode' : 'Switch to dark mode'}">
            ${isDark
              ? '<svg class="h-4 w-4 text-white" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2"><circle cx="12" cy="12" r="4"/><path d="M12 2v2m0 16v2M4.93 4.93l1.41 1.41m11.32 11.32l1.41 1.41M2 12h2m16 0h2M6.34 17.66l-1.41 1.41M19.07 4.93l-1.41 1.41"/></svg>'
              : '<svg class="h-4 w-4 text-neutral-900" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2"><path stroke-linecap="round" stroke-linejoin="round" d="M21 12.79A9 9 0 1111.21 3 7 7 0 0021 12.79z"/></svg>'}
          </button>

          <div class="hidden items-center gap-2.5 lg:flex">
            ${isAuth ? `
              <span class="inline-flex h-9 items-center gap-1.5 rounded border border-neutral-200 bg-neutral-100 px-3 text-xs font-medium text-neutral-800 dark:border-neutral-800 dark:bg-neutral-900 dark:text-neutral-200">
                <svg class="h-3.5 w-3.5 text-red-600 dark:text-red-400" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2"><path stroke-linecap="round" stroke-linejoin="round" d="M20 21v-2a4 4 0 00-4-4H8a4 4 0 00-4 4v2"/><circle cx="12" cy="7" r="4"/></svg>
                ${esc(user.email)}
              </span>
              <button type="button" id="vip-logout-btn" class="vip-btn-sm vip-btn-outline h-9 px-3.5">Logout</button>
            ` : `
              <a href="#/login" class="vip-btn-sm vip-btn-outline h-9 px-3.5">Login</a>
              <a href="#/register" class="vip-btn-sm vip-btn-primary h-9 px-3.5">Join VIP</a>
            `}
          </div>

          <button type="button" id="vip-mobile-toggle" class="inline-flex h-9 w-9 items-center justify-center rounded border border-neutral-200 bg-white text-neutral-800 lg:hidden dark:border-neutral-700 dark:bg-neutral-900 dark:text-neutral-200" aria-label="Toggle navigation menu">
            ${mobileMenuOpen ? '&times;' : '&#9776;'}
          </button>
        </div>
      </div>

      ${mobileMenuOpen ? `
        <div class="border-t border-neutral-200 bg-white px-4 py-4 lg:hidden dark:border-neutral-800 dark:bg-neutral-950">
          <div class="flex flex-col gap-1">
            ${!isAuth ? `
              <a href="#/" data-scroll-target="hero" class="border-l-2 px-3 py-2 text-sm font-medium">Home</a>
              <a href="#/" data-scroll-target="about" class="border-l-2 border-transparent px-3 py-2 text-sm">About</a>
              <a href="#/" data-scroll-target="services" class="border-l-2 border-transparent px-3 py-2 text-sm">Services</a>
              <a href="#/" data-scroll-target="features" class="border-l-2 border-transparent px-3 py-2 text-sm">Features</a>
              <a href="#/" data-scroll-target="faq" class="border-l-2 border-transparent px-3 py-2 text-sm">FAQ</a>
            ` : ''}
            ${isAuth && isMember ? '<a href="#/member-portal" class="px-3 py-2 text-sm font-medium">My Portal</a><a href="#/product-qna" class="px-3 py-2 text-sm font-medium">Product Q&amp;A</a>' : ''}
            ${isAuth && !isMember ? `<a href="${isTrainer ? '#/trainer-dashboard' : '#/dashboard'}" class="px-3 py-2 text-sm font-medium">Dashboard</a>` : ''}
            ${isStaff ? `
              <div class="mt-2 px-3 text-xs font-semibold uppercase tracking-wider text-neutral-400">Members &amp; Plans</div>
              <a href="#/members" class="px-3 py-2 text-sm">Members</a>
              <a href="#/subscriptions" class="px-3 py-2 text-sm">Subscriptions</a>
              <a href="#/plans" class="px-3 py-2 text-sm">Membership Plans</a>
              <a href="#/attendance" class="px-3 py-2 text-sm">Attendance</a>
              <div class="mt-2 px-3 text-xs font-semibold uppercase tracking-wider text-neutral-400">Store &amp; Inventory</div>
              <a href="#/products" class="px-3 py-2 text-sm">Products</a>
              <a href="#/categories" class="px-3 py-2 text-sm">Categories</a>
              <a href="#/inventory" class="px-3 py-2 text-sm">Inventory</a>
              <a href="#/operations" class="px-3 py-2 text-sm">Operations</a>
              <a href="#/requests" class="px-3 py-2 text-sm">Requests</a>
              <a href="#/product-qna" class="px-3 py-2 text-sm">Product Q&amp;A</a>
            ` : ''}
            ${isManager ? `
              <div class="mt-2 px-3 text-xs font-semibold uppercase tracking-wider text-neutral-400">Administration</div>
              <a href="#/trainers" class="px-3 py-2 text-sm">Trainers</a>
              <a href="#/trainer-notes" class="px-3 py-2 text-sm">Trainer Notes</a>
              <a href="#/staff-accounts" class="px-3 py-2 text-sm">Staff Accounts</a>
              <a href="#/audit-logs" class="px-3 py-2 text-sm">Audit Logs</a>
            ` : ''}
            ${!isManager && isTrainer ? '<a href="#/trainer-notes" class="px-3 py-2 text-sm">Trainer Notes</a><a href="#/product-qna" class="px-3 py-2 text-sm">Product Q&amp;A</a>' : ''}
          </div>
          <div class="mt-4 border-t border-neutral-200 pt-4 dark:border-neutral-800">
            ${isAuth ? `<button type="button" id="vip-logout-mobile" class="vip-btn-sm vip-btn-outline h-9 w-full">Logout (${esc(user.email)})</button>` : '<div class="grid grid-cols-2 gap-2"><a href="#/login" class="vip-btn vip-btn-outline text-center">Login</a><a href="#/register" class="vip-btn vip-btn-primary text-center">Join VIP</a></div>'}
          </div>
        </div>
      ` : ''}
    `;

    root.querySelector('#vip-theme-toggle')?.addEventListener('click', () => {
      const nextDark = !document.documentElement.classList.contains('dark');
      document.documentElement.classList.toggle('dark', nextDark);
      localStorage.setItem('vip_theme', nextDark ? 'dark' : 'light');
      renderNavbar();
    });

    root.querySelector('#vip-mobile-toggle')?.addEventListener('click', () => {
      mobileMenuOpen = !mobileMenuOpen;
      renderNavbar();
    });

    root.querySelectorAll('[data-dd-toggle]').forEach((btn) => {
      btn.addEventListener('click', (e) => {
        e.stopPropagation();
        const k = btn.getAttribute('data-dd-toggle');
        openDropdown = openDropdown === k ? null : k;
        renderNavbar();
      });
    });

    root.querySelectorAll('[data-scroll-target]').forEach((a) => {
      a.addEventListener('click', (e) => {
        e.preventDefault();
        const target = a.getAttribute('data-scroll-target');
        mobileMenuOpen = false;
        if (currentRoute !== '#/') {
          navigate('#/');
          setTimeout(() => document.getElementById(target)?.scrollIntoView({ behavior: 'smooth' }), 60);
        } else {
          document.getElementById(target)?.scrollIntoView({ behavior: 'smooth' });
        }
      });
    });

    const doLogout = () => { localStorage.removeItem(LAST_ROUTE_KEY); Store.logout(); navigate('#/'); };
    root.querySelector('#vip-logout-btn')?.addEventListener('click', doLogout);
    root.querySelector('#vip-logout-mobile')?.addEventListener('click', doLogout);
  }

  // Exact 1:1 VipFooter
  function renderFooter() {
    const root = document.getElementById('vip-footer-root');
    const user = Store.getSession();
    const isMember = user?.role === 'Member';
    const isTrainer = user?.role === 'Trainer';
    root.className = 'mt-auto border-t border-neutral-200 bg-white text-neutral-600 dark:border-neutral-800 dark:bg-neutral-950 dark:text-neutral-400';
    root.innerHTML = `
      <div class="mx-auto max-w-[1600px] px-4 py-12 sm:px-6 lg:px-10">
        <div class="grid gap-10 md:grid-cols-4">
          <div class="md:col-span-2">
            <a href="#/" class="inline-flex items-center" aria-label="VIP Home">
              <span class="vip-logo-font inline-flex items-center justify-center rounded bg-red-600 px-3.5 py-1 text-xl leading-none text-white">VIP</span>
            </a>
            <p class="mt-4 max-w-md text-sm leading-relaxed text-neutral-600 dark:text-neutral-400">
              Focused strength training, personal coaching, barcode check-ins, InBody progress tracking, and a transparent member experience&mdash;built for calm, clutter-free daily training.
            </p>
          </div>
          <div>
            <h3 class="text-xs font-bold uppercase tracking-wider text-neutral-950 dark:text-white">Explore</h3>
            <ul class="mt-4 space-y-2.5 text-sm">
              <li><a href="#/" data-scroll-footer="about" class="transition hover:text-neutral-950 dark:hover:text-white">About VIP</a></li>
              <li><a href="#/" data-scroll-footer="services" class="transition hover:text-neutral-950 dark:hover:text-white">Services</a></li>
              <li><a href="#/" data-scroll-footer="features" class="transition hover:text-neutral-950 dark:hover:text-white">Features &amp; Why VIP</a></li>
              <li><a href="#/" data-scroll-footer="faq" class="transition hover:text-neutral-950 dark:hover:text-white">FAQ</a></li>
            </ul>
          </div>
          <div>
            <h3 class="text-xs font-bold uppercase tracking-wider text-neutral-950 dark:text-white">Account &amp; Info</h3>
            <ul class="mt-4 space-y-2.5 text-sm">
              ${user ? `
                <li><a href="${isMember ? '#/member-portal' : isTrainer ? '#/trainer-dashboard' : '#/dashboard'}" class="transition hover:text-neutral-950 dark:hover:text-white">${isMember ? 'My Member Portal' : 'Dashboard'}</a></li>
              ` : `
                <li><a href="#/register" class="transition hover:text-neutral-950 dark:hover:text-white">Join VIP</a></li>
                <li><a href="#/login" class="transition hover:text-neutral-950 dark:hover:text-white">Member Login</a></li>
              `}
              <li><a href="#/privacy" class="transition hover:text-neutral-950 dark:hover:text-white">Privacy Policy</a></li>
            </ul>
          </div>
        </div>
        <div class="mt-10 flex flex-wrap items-center justify-between gap-4 border-t border-neutral-200 pt-6 text-xs text-neutral-500 dark:border-neutral-800 dark:text-neutral-500">
          <p>&copy; 2026 <strong class="font-semibold text-neutral-800 dark:text-neutral-200">VIP Gym</strong>. All rights reserved.</p>
          <p>Cash-only desk payments &bull; Barcode check-in &bull; Daily data backups</p>
        </div>
      </div>
    `;
    root.querySelectorAll('[data-scroll-footer]').forEach((a) => {
      a.addEventListener('click', (e) => {
        e.preventDefault();
        const t = a.getAttribute('data-scroll-footer');
        if (currentRoute !== '#/') {
          navigate('#/');
          setTimeout(() => document.getElementById(t)?.scrollIntoView({ behavior: 'smooth' }), 60);
        } else {
          document.getElementById(t)?.scrollIntoView({ behavior: 'smooth' });
        }
      });
    });
  }

  // Exact 1:1 Landing Page (Views/Landing/Index.cshtml)
  function viewLanding() {
    return `
      <div class="space-y-20 py-2">
        <section id="hero" class="relative flex min-h-[500px] items-center justify-center overflow-hidden rounded-md border border-neutral-800 bg-neutral-950 text-white shadow-xl scroll-mt-24">
          <div class="absolute inset-0 bg-cover bg-center" style="background-image: url('./images/background.jpg');"></div>
          <div class="absolute inset-0 bg-gradient-to-b from-black/70 via-black/55 to-black/80"></div>
          <div class="relative mx-auto flex max-w-3xl flex-col items-center justify-center px-6 py-16 text-center sm:px-12 sm:py-24">
            <span class="inline-flex items-center rounded border border-red-500/40 bg-red-600/20 px-4 py-1 text-xs font-bold uppercase tracking-widest text-red-400 backdrop-blur-xs">VIP GYM &bull; TRAIN SMARTER. GET STRONGER.</span>
            <h1 class="mt-6 text-4xl font-extrabold tracking-tight text-white sm:text-5xl lg:text-6xl">Build Your Best Self.<br /><span class="text-red-500">One Workout</span> at a Time.</h1>
            <p class="mt-5 max-w-xl text-base leading-relaxed text-neutral-200 sm:text-lg">Welcome to <strong class="text-white">VIP Gym</strong> &mdash; where expert coaching, structured membership plans, and real-time progress tracking come together in one calm, focused space.</p>
            <div class="mt-8 flex flex-wrap items-center justify-center gap-3">
              <a href="#/register" class="vip-btn vip-btn-primary rounded px-6 py-3 text-base">Join VIP Gym</a>
              <a href="#/login" class="vip-btn rounded border border-white/30 bg-white/10 px-6 py-3 text-base text-white backdrop-blur-xs hover:bg-white/20 focus:ring-white">Member Login</a>
            </div>
            <div class="mt-10 flex flex-wrap items-center justify-center gap-6 text-sm text-neutral-200">
              <span><strong class="text-white">Expert</strong> Trainers</span><span class="text-neutral-500">&bull;</span><span><strong class="text-white">Personal</strong> Guidance</span><span class="text-neutral-500">&bull;</span><span><strong class="text-white">Progress</strong> Tracking</span>
            </div>
          </div>
        </section>

        <section id="about" class="scroll-mt-24">
          <div class="grid gap-10 lg:grid-cols-12 lg:items-center">
            <div class="lg:col-span-5">
              <span class="text-xs font-bold uppercase tracking-widest text-red-600 dark:text-red-400">About VIP</span>
              <h2 class="mt-2 text-3xl font-bold tracking-tight text-neutral-950 dark:text-white">A Focused Space Built for Real Strength and Consistency</h2>
              <p class="mt-4 text-sm leading-relaxed text-neutral-600 dark:text-neutral-400 sm:text-base">VIP Gym is a dedicated fitness club built for people who take their training seriously. With well-maintained strength and conditioning equipment, attentive coaches, and a calm, uncluttered atmosphere, we give every member the structure and support needed to show up consistently and achieve lasting results.</p>
            </div>
            <div class="grid gap-4 sm:grid-cols-3 lg:col-span-7">
              <div class="vip-card p-5"><div class="text-xs font-bold uppercase tracking-wider text-neutral-400">01</div><h3 class="mt-2 text-base font-bold text-neutral-950 dark:text-white">Strength &amp; Conditioning Floor</h3><p class="mt-1.5 text-sm leading-relaxed text-neutral-600 dark:text-neutral-400">Dedicated free-weight zones, strength machines, and cardio stations kept clean and ready for daily sessions.</p></div>
              <div class="vip-card p-5"><div class="text-xs font-bold uppercase tracking-wider text-neutral-400">02</div><h3 class="mt-2 text-base font-bold text-neutral-950 dark:text-white">Attentive Personal Coaches</h3><p class="mt-1.5 text-sm leading-relaxed text-neutral-600 dark:text-neutral-400">Trainers who guide your form, respect injury limits, and follow your progress closely every week.</p></div>
              <div class="vip-card p-5"><div class="text-xs font-bold uppercase tracking-wider text-neutral-400">03</div><h3 class="mt-2 text-base font-bold text-neutral-950 dark:text-white">Body &amp; Nutrition Support</h3><p class="mt-1.5 text-sm leading-relaxed text-neutral-600 dark:text-neutral-400">Periodic InBody assessments, tailored meal guidance, and quality on-site supplements under one roof.</p></div>
            </div>
          </div>
        </section>

        <section id="services" class="scroll-mt-24">
          <div class="mx-auto max-w-2xl text-center">
            <span class="text-xs font-bold uppercase tracking-widest text-red-600 dark:text-red-400">Services</span>
            <h2 class="mt-2 text-3xl font-bold tracking-tight text-neutral-950 dark:text-white">Focused Services for Every Member</h2>
            <p class="mt-2 text-sm text-neutral-600 dark:text-neutral-400 sm:text-base">Clear plans, dedicated personal trainers, body composition tracking, and on-site essentials.</p>
          </div>
          <div class="mt-10 grid gap-6 sm:grid-cols-2 lg:grid-cols-4">
            <div class="vip-card flex flex-col justify-between p-6 transition hover:-translate-y-0.5 hover:shadow-md"><div><span class="vip-badge vip-badge-neutral">Memberships</span><h3 class="mt-4 text-lg font-bold text-neutral-950 dark:text-white">Flexible Plans &amp; Freezes</h3><p class="mt-2 text-sm leading-relaxed text-neutral-600 dark:text-neutral-400">Plans tracked by time and sessions, 3-day advance WhatsApp and portal renewal reminders, plus free freezes once every two months.</p></div></div>
            <div class="vip-card flex flex-col justify-between p-6 transition hover:-translate-y-0.5 hover:shadow-md"><div><span class="vip-badge vip-badge-neutral">Coaching</span><h3 class="mt-4 text-lg font-bold text-neutral-950 dark:text-white">Personal Training</h3><p class="mt-2 text-sm leading-relaxed text-neutral-600 dark:text-neutral-400">General workouts included on 3+ month packages alongside optional private coaching, dated workout notes, and trainer-switch support.</p></div></div>
            <div class="vip-card flex flex-col justify-between p-6 transition hover:-translate-y-0.5 hover:shadow-md"><div><span class="vip-badge vip-badge-neutral">Nutrition</span><h3 class="mt-4 text-lg font-bold text-neutral-950 dark:text-white">InBody &amp; AI Diet Plans</h3><p class="mt-2 text-sm leading-relaxed text-neutral-600 dark:text-neutral-400">Free periodic InBody measurements every 3 months and paid AI meal plans with grams, macros, and substitutes approved by your trainer.</p></div></div>
            <div class="vip-card flex flex-col justify-between p-6 transition hover:-translate-y-0.5 hover:shadow-md"><div><span class="vip-badge vip-badge-neutral">Reception Store</span><h3 class="mt-4 text-lg font-bold text-neutral-950 dark:text-white">Supplements &amp; Gear</h3><p class="mt-2 text-sm leading-relaxed text-neutral-600 dark:text-neutral-400">Full-container supplements (protein, creatine), 2L water, beverages, and gym accessories&mdash;with usage FAQs written by our trainers.</p></div></div>
          </div>
        </section>

        <section id="features" class="scroll-mt-24 rounded-md border border-neutral-200 bg-white p-6 sm:p-10 dark:border-neutral-800 dark:bg-neutral-900">
          <div class="mx-auto max-w-2xl text-center">
            <span class="text-xs font-bold uppercase tracking-widest text-red-600 dark:text-red-400">Platform Features</span>
            <h2 class="mt-2 text-3xl font-bold tracking-tight text-neutral-950 dark:text-white">Smart Tools Built Into Your Experience</h2>
            <p class="mt-2 text-sm text-neutral-600 dark:text-neutral-400 sm:text-base">Real-time visibility for members, focused workflows for trainers, and accountable operations at the desk.</p>
          </div>
          <div class="mt-10 grid gap-5 sm:grid-cols-2 lg:grid-cols-3">
            <div class="rounded border border-neutral-200 bg-neutral-50 p-5 dark:border-neutral-800 dark:bg-neutral-950/60"><h3 class="text-base font-bold text-neutral-950 dark:text-white">Entrance QR &amp; Barcode Check-In</h3><p class="mt-1.5 text-sm leading-relaxed text-neutral-600 dark:text-neutral-400">Self-register from the entrance QR code, get approved at reception, and scan your personal barcode for instant entry.</p></div>
            <div class="rounded border border-neutral-200 bg-neutral-50 p-5 dark:border-neutral-800 dark:bg-neutral-950/60"><h3 class="text-base font-bold text-neutral-950 dark:text-white">Live Crowd Occupancy</h3><p class="mt-1.5 text-sm leading-relaxed text-neutral-600 dark:text-neutral-400">Check the approximate live occupancy inside the gym from your Member Portal before you arrive.</p></div>
            <div class="rounded border border-neutral-200 bg-neutral-50 p-5 dark:border-neutral-800 dark:bg-neutral-950/60"><h3 class="text-base font-bold text-neutral-950 dark:text-white">Member Self-Service Portal</h3><p class="mt-1.5 text-sm leading-relaxed text-neutral-600 dark:text-neutral-400">Priority-first dashboard showing workout &amp; diet plans, personal barcode, remaining days/sessions, and InBody charts.</p></div>
            <div class="rounded border border-neutral-200 bg-neutral-50 p-5 dark:border-neutral-800 dark:bg-neutral-950/60"><h3 class="text-base font-bold text-neutral-950 dark:text-white">Online Freeze &amp; Trainer Requests</h3><p class="mt-1.5 text-sm leading-relaxed text-neutral-600 dark:text-neutral-400">Request a subscription freeze with an optional prescription or switch to another trainer under 80% capacity online.</p></div>
            <div class="rounded border border-neutral-200 bg-neutral-50 p-5 dark:border-neutral-800 dark:bg-neutral-950/60"><h3 class="text-base font-bold text-neutral-950 dark:text-white">Trainer-Verified AI Diets</h3><p class="mt-1.5 text-sm leading-relaxed text-neutral-600 dark:text-neutral-400">AI calculates meals, macros in grams, and food substitutes from your InBody data&mdash;always approved by your trainer first.</p></div>
            <div class="rounded border border-neutral-200 bg-neutral-50 p-5 dark:border-neutral-800 dark:bg-neutral-950/60"><h3 class="text-base font-bold text-neutral-950 dark:text-white">Injury Alerts &amp; Safety First</h3><p class="mt-1.5 text-sm leading-relaxed text-neutral-600 dark:text-neutral-400">Trainers see clear red injury alerts, medical history, and past notes so every session stays safe and tailored.</p></div>
          </div>

          <div class="mt-12 border-t border-neutral-200 pt-10 dark:border-neutral-800">
            <div class="mx-auto max-w-2xl text-center">
              <span class="text-xs font-bold uppercase tracking-widest text-red-600 dark:text-red-400">Why Train With VIP</span>
              <h3 class="mt-2 text-2xl font-bold tracking-tight text-neutral-950 dark:text-white">Everything You Need to Move Forward</h3>
              <p class="mt-2 text-sm text-neutral-600 dark:text-neutral-400">A clear, supportive fitness experience from your very first visit.</p>
            </div>
            <div class="mt-8 grid gap-6 md:grid-cols-3">
              <div class="vip-card p-6 transition hover:-translate-y-0.5 hover:shadow-md">
                <div class="mb-4 flex h-11 w-11 items-center justify-center rounded bg-red-600 text-white"><svg xmlns="http://www.w3.org/2000/svg" class="h-5 w-5" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2"><path stroke-linecap="round" stroke-linejoin="round" d="M17 20h5v-2a3 3 0 00-5.356-1.857M17 20H7m10 0v-2c0-.656-.126-1.283-.356-1.857M7 20H2v-2a3 3 0 015.356-1.857M7 20v-2c0-.656.126-1.283.356-1.857m0 0a5.002 5.002 0 019.288 0M15 7a3 3 0 11-6 0 3 3 0 016 0z" /></svg></div>
                <h4 class="text-lg font-bold text-neutral-950 dark:text-white">80% Trainer Capacity Cap</h4>
                <p class="mt-2 text-sm leading-relaxed text-neutral-600 dark:text-neutral-400">Trainers are capped at 80% capacity for focused attention&mdash;with seamless substitute and redistribution backup if a coach is away.</p>
              </div>
              <div class="vip-card p-6 transition hover:-translate-y-0.5 hover:shadow-md">
                <div class="mb-4 flex h-11 w-11 items-center justify-center rounded bg-red-600 text-white"><svg xmlns="http://www.w3.org/2000/svg" class="h-5 w-5" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2"><path stroke-linecap="round" stroke-linejoin="round" d="M13 7h8m0 0v8m0-8l-8 8-4-4-6 6" /></svg></div>
                <h4 class="text-lg font-bold text-neutral-950 dark:text-white">Track Your Progress</h4>
                <p class="mt-2 text-sm leading-relaxed text-neutral-600 dark:text-neutral-400">Keep an eye on your membership days, remaining sessions, check-in history, dated trainer notes, and InBody charts without asking at the desk.</p>
              </div>
              <div class="vip-card p-6 transition hover:-translate-y-0.5 hover:shadow-md">
                <div class="mb-4 flex h-11 w-11 items-center justify-center rounded bg-red-600 text-white"><svg xmlns="http://www.w3.org/2000/svg" class="h-5 w-5" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2"><path stroke-linecap="round" stroke-linejoin="round" d="M9 12l2 2 4-4m6 2a9 9 0 11-18 0 9 9 0 0118 0z" /></svg></div>
                <h4 class="text-lg font-bold text-neutral-950 dark:text-white">Fair &amp; Transparent Policies</h4>
                <p class="mt-2 text-sm leading-relaxed text-neutral-600 dark:text-neutral-400">Cash-only clarity, free freezes that save your days, and automated 3-day advance expiry alerts keep every subscription straightforward.</p>
              </div>
            </div>
          </div>
        </section>

        <section id="faq" class="scroll-mt-24">
          <div class="mx-auto max-w-2xl text-center">
            <span class="text-xs font-bold uppercase tracking-widest text-red-600 dark:text-red-400">FAQ</span>
            <h2 class="mt-2 text-3xl font-bold tracking-tight text-neutral-950 dark:text-white">Frequently Asked Questions</h2>
            <p class="mt-2 text-sm text-neutral-600 dark:text-neutral-400 sm:text-base">Straight answers about VIP memberships, freezes, trainers, nutrition, and payments.</p>
          </div>
          <div class="mx-auto mt-10 max-w-3xl space-y-3">
            <details class="vip-card group p-5" open><summary class="flex cursor-pointer list-none items-center justify-between gap-4 font-semibold text-neutral-950 dark:text-white"><span>How do I register and check in at VIP Gym?</span><span class="text-neutral-400 transition group-open:rotate-45">+</span></summary><p class="mt-3 text-sm leading-relaxed text-neutral-600 dark:text-neutral-400">Scan the entrance QR code to submit your name, mobile, age, height, weight, goal, and medical history&mdash;or register directly at reception. Once reception approves your profile and collects cash payment, you receive a personal barcode for fast check-in.</p></details>
            <details class="vip-card group p-5"><summary class="flex cursor-pointer list-none items-center justify-between gap-4 font-semibold text-neutral-950 dark:text-white"><span>How do subscription freezes work?</span><span class="text-neutral-400 transition group-open:rotate-45">+</span></summary><p class="mt-3 text-sm leading-relaxed text-neutral-600 dark:text-neutral-400">Membership freezes are free and can be requested once every two months through your Member Portal with a reason and optional prescription. After manager approval, your remaining days and sessions are saved and automatically resume on your freeze end date.</p></details>
            <details class="vip-card group p-5"><summary class="flex cursor-pointer list-none items-center justify-between gap-4 font-semibold text-neutral-950 dark:text-white"><span>Can I change my assigned trainer later?</span><span class="text-neutral-400 transition group-open:rotate-45">+</span></summary><p class="mt-3 text-sm leading-relaxed text-neutral-600 dark:text-neutral-400">Yes. You can switch trainers online from your Member Portal as long as the new trainer is currently below the 80% trainee capacity limit.</p></details>
            <details class="vip-card group p-5"><summary class="flex cursor-pointer list-none items-center justify-between gap-4 font-semibold text-neutral-950 dark:text-white"><span>Are InBody scans and AI diet plans included?</span><span class="text-neutral-400 transition group-open:rotate-45">+</span></summary><p class="mt-3 text-sm leading-relaxed text-neutral-600 dark:text-neutral-400">Periodic InBody measurements and subscription freezes are free, and general workout guidance is free on 3+ month packages. Personalized AI diet plans (with exact calories, macros in grams, and food substitutes) and private training are paid services&mdash;and every AI diet is reviewed and approved by a trainer before it appears in your portal.</p></details>
            <details class="vip-card group p-5"><summary class="flex cursor-pointer list-none items-center justify-between gap-4 font-semibold text-neutral-950 dark:text-white"><span>What payment methods and store returns are supported?</span><span class="text-neutral-400 transition group-open:rotate-45">+</span></summary><p class="mt-3 text-sm leading-relaxed text-neutral-600 dark:text-neutral-400">VIP Gym accepts cash-only payments at reception for subscriptions, renewals, supplements, beverages, and accessories (cards and online transfers are not used). Store returns apply strictly to unused, unopened products.</p></details>
            <details class="vip-card group p-5"><summary class="flex cursor-pointer list-none items-center justify-between gap-4 font-semibold text-neutral-950 dark:text-white"><span>What information is shown inside the Member Portal?</span><span class="text-neutral-400 transition group-open:rotate-45">+</span></summary><p class="mt-3 text-sm leading-relaxed text-neutral-600 dark:text-neutral-400">Your portal shows priority info first: active workout and approved diet plans with trainer notes, your personal barcode, remaining days and sessions, approximate live gym occupancy, personal details, InBody progress chart, and trainer product-usage FAQs.</p></details>
          </div>
        </section>

        <section class="rounded-md border border-neutral-800 bg-neutral-950 px-6 py-12 text-center text-white shadow-lg sm:px-12">
          <div class="vip-logo-font mx-auto inline-flex items-center justify-center rounded bg-red-600 px-4 py-1 text-2xl leading-none text-white">VIP</div>
          <h2 class="mt-4 text-3xl font-bold tracking-tight">Ready to Start at VIP Gym?</h2>
          <p class="mt-2 text-neutral-300">Create your member account, choose an available trainer, and get your check-in barcode.</p>
          <div class="mt-6 flex flex-wrap items-center justify-center gap-3">
            <a href="#/register" class="vip-btn vip-btn-primary rounded px-8 py-3 text-base">Create Your Account</a>
            <a href="#/login" class="vip-btn rounded border border-white/25 bg-white/10 px-8 py-3 text-base text-white hover:bg-white/20 focus:ring-white">Member Login</a>
          </div>
        </section>
      </div>`;
  }

  // Exact 1:1 Login.cshtml
  function viewLogin() {
    return `
      <div class="mx-auto max-w-md py-8">
        <div class="mb-6 text-center">
          <h1 class="vip-page-title">Welcome Back</h1>
          <p class="vip-page-subtitle">Sign in to your VIP Gym account</p>
        </div>
        <div class="vip-card p-6 sm:p-8">
          <form id="vip-login-form" class="space-y-4">
            <div id="vip-login-error" class="vip-alert-danger hidden"></div>
            <div>
              <label class="vip-label" for="loginEmail">Email</label>
              <input id="loginEmail" name="Email" type="email" class="vip-input" autocomplete="username" placeholder="name@example.com" required />
            </div>
            <div>
              <label class="vip-label" for="loginPassword">Password</label>
              <div class="relative">
                <input id="loginPassword" name="Password" type="password" class="vip-input pr-10" autocomplete="current-password" required />
                ${eyeBtnHtml('loginPassword')}
              </div>
            </div>
            <label class="flex items-center gap-2 text-sm text-neutral-600 dark:text-neutral-300">
              <input type="checkbox" class="vip-checkbox" />
              <span>Remember me</span>
            </label>
            <button type="submit" class="vip-btn vip-btn-primary w-full py-2.5">Sign In</button>
          </form>
          <p class="mt-5 text-center text-sm text-neutral-500 dark:text-neutral-400">
            New to VIP Gym?
            <a href="#/register" class="font-semibold text-red-600 hover:underline dark:text-red-400">Create an account</a>
          </p>
        </div>
      </div>`;
  }

  function wireLogin() {
    document.getElementById('vip-login-form')?.addEventListener('submit', (e) => {
      e.preventDefault();
      const user = Store.login(document.getElementById('loginEmail').value, document.getElementById('loginPassword').value);
      if (!user) {
        const err = document.getElementById('vip-login-error');
        err.textContent = 'Invalid login attempt.';
        err.classList.remove('hidden');
        return;
      }
      if (user.role === 'Member') navigate('#/member-portal');
      else if (user.role === 'Trainer') navigate('#/trainer-dashboard');
      else navigate('#/dashboard');
    });
  }

  // Exact 1:1 Register.cshtml
  function viewRegister() {
    const db = Store.load();
    const availableTrainers = db.trainers.filter((t) => {
      if (!t.isActive) return false;
      const count = db.trainerAssignments.filter((a) => a.trainerId === t.id && a.isActive).length;
      return count < Math.floor(t.maxMembersCapacity * 0.8);
    });
    return `
      <div class="mx-auto max-w-3xl py-4">
        <div class="mb-6 text-center">
          <span class="vip-badge vip-badge-warning mb-2">MEMBER REGISTRATION</span>
          <h1 class="vip-page-title">Start Your Fitness Journey</h1>
          <p class="vip-page-subtitle">Create your VIP Gym account, choose your trainer, and take the first step.</p>
        </div>
        <div class="vip-card p-6 sm:p-8">
          <form id="vip-register-form" class="space-y-6">
            <div id="vip-reg-error" class="vip-alert-danger hidden"></div>
            <div>
              <h2 class="mb-4 text-base font-bold text-neutral-900 dark:text-white">Personal Information</h2>
              <div class="grid gap-4 sm:grid-cols-2">
                <div><label class="vip-label">Full Name</label><input name="FullName" class="vip-input" required /></div>
                <div><label class="vip-label">Phone</label><input name="Phone" class="vip-input" required /></div>
                <div><label class="vip-label">Email</label><input name="Email" type="email" class="vip-input" required /></div>
                <div><label class="vip-label">Birth Date</label><input name="BirthDate" type="date" class="vip-input" /></div>
                <div><label class="vip-label">Gender</label><select name="Gender" class="vip-select"><option value="">Select gender</option><option value="Male">Male</option><option value="Female">Female</option></select></div>
                <div><label class="vip-label">Address</label><input name="Address" class="vip-input" /></div>
              </div>
            </div>
            <hr class="border-neutral-200 dark:border-neutral-800" />
            <div>
              <h2 class="mb-3 text-base font-bold text-neutral-900 dark:text-white">Choose Your Trainer</h2>
              <select name="TrainerId" class="vip-select" required><option value="">Select an available trainer</option>${availableTrainers.map((t) => `<option value="${esc(t.id)}">${esc(t.fullName)}</option>`).join('')}</select>
            </div>
            <hr class="border-neutral-200 dark:border-neutral-800" />
            <div>
              <h2 class="mb-4 text-base font-bold text-neutral-900 dark:text-white">Secure Your Account</h2>
              <div class="grid gap-4 sm:grid-cols-2">
                <div><label class="vip-label">Password</label><div class="relative"><input id="regPassword" name="Password" type="password" class="vip-input pr-10" minlength="6" required />${eyeBtnHtml('regPassword')}</div></div>
                <div><label class="vip-label">Confirm Password</label><div class="relative"><input id="regConfirmPassword" name="ConfirmPassword" type="password" class="vip-input pr-10" minlength="6" required />${eyeBtnHtml('regConfirmPassword')}</div></div>
              </div>
            </div>
            <button type="submit" class="vip-btn vip-btn-primary w-full py-3" ${availableTrainers.length === 0 ? 'disabled' : ''}>Create My Account</button>
            <p class="text-center text-sm text-neutral-500 dark:text-neutral-400">Already a member? <a href="#/login" class="font-semibold text-red-600 hover:underline dark:text-red-400">Sign in</a></p>
          </form>
        </div>
      </div>`;
  }

  function wireRegister() {
    document.getElementById('vip-register-form')?.addEventListener('submit', (e) => {
      e.preventDefault();
      const fd = new FormData(e.target);
      const err = document.getElementById('vip-reg-error');
      if (fd.get('Password') !== fd.get('ConfirmPassword')) {
        err.textContent = 'Passwords do not match.';
        err.classList.remove('hidden');
        return;
      }
      const res = Store.registerMember({
        fullName: fd.get('FullName'),
        phone: fd.get('Phone'),
        email: fd.get('Email'),
        birthDate: fd.get('BirthDate'),
        gender: fd.get('Gender'),
        address: fd.get('Address'),
        trainerId: fd.get('TrainerId'),
        password: fd.get('Password')
      });
      if (res.error) { err.textContent = res.error; err.classList.remove('hidden'); return; }
      navigate('#/member-portal');
    });
  }

  // Exact 1:1 Dashboard.cshtml
  function viewDashboard() {
    const db = Store.load();
    const today = Store.isoDate(0);
    const activeMembers = db.members.filter((m) => m.isActive).length;
    const activeSubs = db.subscriptions.filter((s) => s.status === 'Active').length;
    const expiringSoon = db.subscriptions.filter((s) => {
      if (s.status !== 'Active' || !s.endDate) return false;
      const diff = (new Date(s.endDate) - new Date(today)) / 86400000;
      return diff >= 0 && diff <= 3;
    }).length;
    const activeTrainers = db.trainers.filter((t) => t.isActive).length;
    const todayAtt = db.attendance.filter((a) => a.attendanceDate === today);
    const inside = todayAtt.filter((a) => !a.checkOutTime).length;
    const todaySales = db.sales.filter((s) => s.saleDate.slice(0, 10) === today).reduce((acc, s) => acc + Number(s.paidAmount), 0);
    const todayExpenses = db.expenses.filter((x) => x.expenseDate.slice(0, 10) === today).reduce((acc, x) => acc + Number(x.amount), 0);
    const lowStock = db.products.filter((p) => p.isActive && p.currentStock <= p.minimumStock).length;
    const jobCounts = {};
    db.employees.filter((e) => e.isActive).forEach((e) => { jobCounts[e.jobTitle] = (jobCounts[e.jobTitle] || 0) + 1; });
    const user = Store.getSession();
    const isManager = user?.role === 'GymManager';
    const canEditMember = user?.role === 'GymManager' || user?.role === 'Receptionist';
    const nowStr = `${fmtDate(new Date().toISOString())} - ${fmtTime(new Date().toISOString())}`;

    return `
      <div class="space-y-8">
        <div class="vip-page-header">
          <div><h1 class="vip-page-title">VIP Gym Dashboard</h1></div>
          <div class="text-xs font-medium text-neutral-500 dark:text-neutral-400">Last updated: ${nowStr}</div>
        </div>
        <div class="grid gap-4 sm:grid-cols-2 xl:grid-cols-4">
          <div class="vip-card p-5"><div class="vip-stat-label">Active Members</div><div class="vip-stat-value">${activeMembers}</div><p class="mt-1 text-xs text-neutral-500 dark:text-neutral-400">Registered active members</p></div>
          <div class="vip-card p-5"><div class="vip-stat-label">Active Subscriptions</div><div class="vip-stat-value text-emerald-600 dark:text-emerald-400">${activeSubs}</div><p class="mt-1 text-xs text-neutral-500 dark:text-neutral-400">Valid by date &amp; sessions</p></div>
          <div class="vip-card p-5"><div class="vip-stat-label">Expiring Soon</div><div class="vip-stat-value text-neutral-950 dark:text-white">${expiringSoon}</div><p class="mt-1 text-xs text-neutral-500 dark:text-neutral-400">Within the next 3 days</p></div>
          <div class="vip-card p-5"><div class="vip-stat-label">Active Trainers</div><div class="vip-stat-value">${activeTrainers}</div><p class="mt-1 text-xs text-neutral-500 dark:text-neutral-400">Currently active trainers</p></div>
        </div>
        <div class="grid gap-6 lg:grid-cols-2">
          <section>
            <div class="mb-3 flex items-center justify-between"><h2 class="text-base font-bold text-neutral-950 dark:text-white">Attendance Today</h2><a href="#/attendance" class="text-xs font-semibold text-red-600 hover:underline dark:text-red-400">Manage Attendance &rarr;</a></div>
            <div class="grid gap-4 sm:grid-cols-2">
              <div class="vip-card flex min-h-[118px] flex-col justify-between p-5"><div><div class="vip-stat-label">Today's Check-ins</div><div class="vip-stat-value">${todayAtt.length}</div></div><p class="mt-1 text-xs text-neutral-500 dark:text-neutral-400">Total records today</p></div>
              <div class="vip-card flex min-h-[118px] flex-col justify-between p-5"><div><div class="vip-stat-label">Currently Inside</div><div class="vip-stat-value text-neutral-950 dark:text-white">${inside}</div></div><p class="mt-1 text-xs text-neutral-500 dark:text-neutral-400">Not yet checked out</p></div>
            </div>
          </section>
          <section>
            <div class="mb-3 flex items-center justify-between"><h2 class="text-base font-bold text-neutral-950 dark:text-white">Today's Financial Summary</h2><a href="#/operations" class="text-xs font-semibold text-red-600 hover:underline dark:text-red-400">Operations &rarr;</a></div>
            <div class="grid gap-4 sm:grid-cols-2">
              <div class="vip-card flex min-h-[118px] flex-col justify-between p-5"><div><div class="vip-stat-label">Product Sales (Paid)</div><div class="vip-stat-value text-emerald-600 dark:text-emerald-400">${fmtMoney(todaySales)} <span class="text-sm font-normal text-neutral-500">EGP</span></div></div><p class="mt-1 text-xs text-neutral-500 dark:text-neutral-400">Paid store sales today</p></div>
              <div class="vip-card flex min-h-[118px] flex-col justify-between p-5"><div><div class="vip-stat-label">Recorded Expenses</div><div class="vip-stat-value text-rose-600 dark:text-rose-400">${fmtMoney(todayExpenses)} <span class="text-sm font-normal text-neutral-500">EGP</span></div></div><p class="mt-1 text-xs text-neutral-500 dark:text-neutral-400">Operational expenses today</p></div>
            </div>
          </section>
        </div>
        <section>
          <div class="mb-3 flex items-center justify-between"><h2 class="text-base font-bold text-neutral-950 dark:text-white">Inventory Alerts</h2><a href="#/inventory" class="text-xs font-semibold text-red-600 hover:underline dark:text-red-400">View Inventory &rarr;</a></div>
          <div class="vip-card flex items-center justify-between gap-4 p-5">
            <div><div class="font-semibold text-neutral-950 dark:text-white">Low-stock products</div><div class="text-sm text-neutral-500 dark:text-neutral-400">Active products at or below their minimum stock level</div></div>
            <div class="text-3xl font-bold ${lowStock > 0 ? 'text-rose-600 dark:text-rose-400' : 'text-emerald-600 dark:text-emerald-400'}">${lowStock}</div>
          </div>
        </section>
        ${isManager ? `
          <section>
            <h2 class="mb-3 text-base font-bold text-neutral-950 dark:text-white">Active Employees by Job Title</h2>
            <div class="vip-card overflow-hidden">
              <div class="vip-table-wrap"><table class="vip-table"><thead><tr><th>Job Title</th><th class="text-right">Active Employees</th></tr></thead><tbody>
                ${Object.entries(jobCounts).map(([title, count]) => `<tr><td class="font-medium text-neutral-950 dark:text-white">${esc(title)}</td><td class="text-right font-bold">${count}</td></tr>`).join('')}
              </tbody></table></div>
            </div>
          </section>` : ''}
      </div>`;
  }

  // Exact 1:1 Members/Index + Search/Reset + Drawer Create/Edit
  function viewMembers() {
    const db = Store.load();
    const user = Store.getSession();
    const isManager = user?.role === 'GymManager';
    const canEditMember = isManager || user?.role === 'Receptionist';
    return `
      <div class="space-y-3.5">
        <div class="vip-page-header">
          <div><h1 class="vip-page-title">Members</h1></div>
          <button type="button" id="btn-add-member" data-vip-drawer-trigger class="vip-btn vip-btn-primary">+ Add New Member</button>
        </div>
        <div class="vip-card p-4">
          <form id="vip-members-search-form" class="flex flex-col gap-3 sm:flex-row sm:items-center">
            <input type="text" name="search" class="vip-input flex-1" placeholder="Search by name, phone, email or barcode..." />
            <div class="flex gap-2">
              <button type="submit" class="vip-btn vip-btn-dark">Search</button>
              <button type="button" id="vip-members-reset" class="vip-btn vip-btn-outline">Reset</button>
            </div>
          </form>
        </div>
        <div class="vip-card overflow-hidden">
          <div class="vip-card-header">
            <span class="font-bold text-neutral-900 dark:text-white">Members List</span>
            <span class="vip-badge vip-badge-neutral">${db.members.length} total</span>
          </div>
          <div class="vip-table-wrap">
            <table class="vip-table">
              <thead><tr><th>Name</th><th>Phone</th><th>Email</th><th>Barcode</th><th>Status</th><th>Registered</th><th class="text-right">Actions</th></tr></thead>
              <tbody>
                ${db.members.map((m) => `
                  <tr>
                    <td class="font-semibold text-neutral-900 dark:text-white">${esc(m.fullName)}</td>
                    <td>${esc(m.phone)}</td>
                    <td>${esc(m.email || '-')}</td>
                    <td><code class="rounded bg-neutral-100 px-2 py-0.5 text-xs dark:bg-neutral-800">${esc(m.barcode)}</code></td>
                    <td>${m.isActive ? '<span class="vip-badge vip-badge-success">Active</span>' : '<span class="vip-badge vip-badge-neutral">Inactive</span>'}</td>
                    <td class="whitespace-nowrap">${fmtDate(m.createdAt)}</td>
                    <td class="text-right whitespace-nowrap">
                      <div class="inline-flex items-center gap-1.5">
                        ${canEditMember ? `<button type="button" data-edit-member="${esc(m.id)}" data-vip-drawer-trigger class="vip-btn-sm vip-btn-outline">Edit</button>` : ''}
                        ${isManager && m.isActive ? `<button type="button" data-deact-member="${esc(m.id)}" class="vip-btn-sm vip-btn-danger-outline">Deactivate</button>` : ''}
                      </div>
                    </td>
                  </tr>`).join('')}
              </tbody>
            </table>
          </div>
        </div>
      </div>`;
  }

  function openMemberDrawer(trigger, memberId = null) {
    const db = Store.load();
    const member = memberId ? db.members.find((m) => m.id === memberId) : null;
    const html = `
      <form id="drawer-member-form" class="space-y-4">
        <div class="grid gap-4 sm:grid-cols-2">
          <div><label class="vip-label">Full Name *</label><input name="fullName" class="vip-input" required value="${esc(member?.fullName || '')}" /></div>
          <div><label class="vip-label">Phone *</label><input name="phone" class="vip-input" required value="${esc(member?.phone || '')}" /></div>
          <div><label class="vip-label">Email *</label><input name="email" type="email" class="vip-input" required value="${esc(member?.email || '')}" /></div>
          <div><label class="vip-label">Barcode (optional)</label><input name="barcode" class="vip-input" placeholder="Leave blank to auto-generate" value="${esc(member?.barcode || '')}" /></div>
          <div><label class="vip-label">Birth Date</label><input name="birthDate" type="date" class="vip-input" value="${esc(member?.birthDate || '')}" /></div>
          <div><label class="vip-label">Gender *</label><select name="gender" class="vip-select"><option value="Male" ${member?.gender === 'Male' ? 'selected' : ''}>Male</option><option value="Female" ${member?.gender === 'Female' ? 'selected' : ''}>Female</option></select></div>
          <div class="sm:col-span-2"><label class="vip-label">Address</label><input name="address" class="vip-input" value="${esc(member?.address || '')}" /></div>
        </div>
        <p class="text-xs text-neutral-500 dark:text-neutral-400">Login password for new members: <strong>12345678</strong></p>
        <div class="flex gap-2 pt-2"><button type="submit" class="vip-btn vip-btn-primary px-6">Save Member</button><button type="button" data-drawer-cancel class="vip-btn vip-btn-outline">Cancel</button></div>
      </form>`;
    openDrawer(trigger, `member-${memberId || 'new'}`, member ? 'Edit Member' : 'Add New Member', html, (panel) => {
      panel.querySelector('#drawer-member-form').addEventListener('submit', (e) => {
        e.preventDefault();
        const fd = new FormData(e.target);
        const payload = Object.fromEntries(fd.entries());
        const cur = Store.load();
        const barcode = (payload.barcode || '').trim();
        if (barcode && cur.members.some(m => (m.barcode||'').toLowerCase() === barcode.toLowerCase() && m.id !== memberId)) {
          toast('Barcode already exists.', 'danger'); return;
        }
        if (memberId) {
          const target = cur.members.find((m) => m.id === memberId);
          Object.assign(target, payload);
          target.barcode = barcode || target.barcode;
          const acc = cur.accounts.find((a) => a.memberId === memberId);
          if (acc) { acc.fullName = payload.fullName; acc.email = payload.email; }
          toast('Member profile updated.');
        } else {
          const newId = uid('m');
          const finalBarcode = barcode || `VIP-${1001 + cur.members.length}`;
          cur.members.unshift({ id: newId, ...payload, barcode: finalBarcode, isActive: true, createdAt: isoNow(0) });
          cur.accounts.push({ id: uid('u'), fullName: payload.fullName, email: payload.email, password: '12345678', role: 'Member', memberId: newId });
          toast('Member created successfully.');
        }
        Store.save(cur);
        closeDrawer();
        renderMain();
      });
    });
  }

  function wireMembers() {
    document.getElementById('vip-members-search-form')?.addEventListener('submit', (e) => e.preventDefault());
    document.getElementById('vip-members-reset')?.addEventListener('click', () => renderMain());
    document.getElementById('btn-add-member')?.addEventListener('click', (e) => openMemberDrawer(e.currentTarget, null));
    document.querySelectorAll('[data-edit-member]').forEach((b) => b.addEventListener('click', (e) => openMemberDrawer(e.currentTarget, b.getAttribute('data-edit-member'))));
    document.querySelectorAll('[data-deact-member]').forEach((b) => b.addEventListener('click', () => {
      if (!confirm('Deactivate this member?')) return;
      const cur = Store.load();
      const m = cur.members.find((x) => x.id === b.getAttribute('data-deact-member'));
      if (m) { m.isActive = false; Store.save(cur); toast('Member deactivated successfully.'); renderMain(); }
    }));
  }

  // Exact 1:1 MembershipPlans/Index + Create/Edit Drawer + Deactivate
  function viewPlans() {
    const db = Store.load();
    return `
      <div class="space-y-3.5">
        <div class="vip-page-header">
          <div><h1 class="vip-page-title">Membership Plans</h1></div>
          <button type="button" id="btn-add-plan" data-vip-drawer-trigger class="vip-btn vip-btn-primary">+ Create New Plan</button>
        </div>
        <div class="vip-card overflow-hidden">
          <div class="vip-table-wrap">
            <table class="vip-table">
              <thead><tr><th>Name</th><th>Type</th><th>Price</th><th>Duration</th><th>Sessions</th><th>Status</th><th class="text-right">Actions</th></tr></thead>
              <tbody>
                ${db.plans.map((p) => `
                  <tr>
                    <td class="font-semibold text-neutral-900 dark:text-white">${esc(p.name)}</td>
                    <td>${esc(p.type)}</td>
                    <td class="font-semibold">${fmtMoney(p.price)} EGP</td>
                    <td>${p.durationInDays ? `${p.durationInDays} days` : '-'}</td>
                    <td>${p.totalSessions ?? '-'}</td>
                    <td>${p.isActive ? '<span class="vip-badge vip-badge-success">Active</span>' : '<span class="vip-badge vip-badge-neutral">Inactive</span>'}</td>
                    <td class="text-right whitespace-nowrap">
                      <div class="inline-flex items-center gap-1.5">
                        <button type="button" data-edit-plan="${esc(p.id)}" data-vip-drawer-trigger class="vip-btn-sm vip-btn-outline">Edit</button>
                        ${p.isActive ? `<button type="button" data-deact-plan="${esc(p.id)}" class="vip-btn-sm vip-btn-danger-outline">Deactivate</button>` : ''}
                      </div>
                    </td>
                  </tr>`).join('')}
              </tbody>
            </table>
          </div>
        </div>
      </div>`;
  }

  function openPlanDrawer(trigger, planId = null) {
    const db = Store.load();
    const p = planId ? db.plans.find((x) => x.id === planId) : null;
    const html = `
      <form id="drawer-plan-form" class="space-y-4">
        <div><label class="vip-label">Plan Name</label><input name="Name" class="vip-input" value="${esc(p?.name || '')}" required maxlength="150" /></div>
        <div><label class="vip-label">Description</label><textarea name="Description" class="vip-textarea" rows="3">${esc(p?.description || '')}</textarea></div>
        <div class="grid gap-4 sm:grid-cols-2">
          <div><label class="vip-label">Membership Type</label><select name="Type" id="planType" class="vip-select"><option value="TimeBased" ${p?.type === 'TimeBased' ? 'selected' : ''}>TimeBased</option><option value="SessionBased" ${p?.type === 'SessionBased' ? 'selected' : ''}>SessionBased</option><option value="Both" ${p?.type === 'Both' ? 'selected' : ''}>Both</option></select></div>
          <div><label class="vip-label">Price (EGP)</label><input name="Price" type="number" class="vip-input" min="0" step="0.01" value="${esc(p?.price ?? '')}" required /></div>
        </div>
        <div class="grid gap-4 sm:grid-cols-2">
          <div id="durationGroup"><label class="vip-label">Duration (Days)</label><input name="DurationInDays" type="number" class="vip-input" min="1" value="${esc(p?.durationInDays ?? '')}" /></div>
          <div id="sessionsGroup"><label class="vip-label">Total Sessions</label><input name="TotalSessions" type="number" class="vip-input" min="1" value="${esc(p?.totalSessions ?? '')}" /></div>
        </div>
        <div class="flex gap-2 pt-2">
          <button type="submit" class="vip-btn vip-btn-primary px-6">${p ? 'Save Changes' : 'Create Plan'}</button>
          <button type="button" data-drawer-cancel class="vip-btn vip-btn-outline">Cancel</button>
        </div>
      </form>`;
    openDrawer(trigger, `plan-${planId || 'new'}`, p ? 'Edit Membership Plan' : 'Create Membership Plan', html, (panel) => {
      const pt = panel.querySelector('#planType');
      const dg = panel.querySelector('#durationGroup');
      const sg = panel.querySelector('#sessionsGroup');
      const syncFields = () => {
        dg.style.display = pt.value === 'TimeBased' || pt.value === 'Both' ? '' : 'none';
        sg.style.display = pt.value === 'SessionBased' || pt.value === 'Both' ? '' : 'none';
      };
      pt.addEventListener('change', syncFields);
      syncFields();

      panel.querySelector('#drawer-plan-form').addEventListener('submit', (e) => {
        e.preventDefault();
        const fd = new FormData(e.target);
        const cur = Store.load();
        const payload = {
          name: fd.get('Name').trim(),
          description: fd.get('Description').trim(),
          type: fd.get('Type'),
          price: Number(fd.get('Price') || 0),
          durationInDays: fd.get('DurationInDays') ? Number(fd.get('DurationInDays')) : null,
          totalSessions: fd.get('TotalSessions') ? Number(fd.get('TotalSessions')) : null,
          isActive: true
        };
        if (p) { Object.assign(cur.plans.find((x) => x.id === p.id), payload); toast('Plan updated successfully.'); }
        else { cur.plans.unshift({ id: Store.uid('pl'), ...payload }); toast('Plan created successfully.'); }
        Store.save(cur);
        closeDrawer();
        renderMain();
      });
    });
  }

  function wirePlans() {
    document.getElementById('btn-add-plan')?.addEventListener('click', (e) => openPlanDrawer(e.currentTarget, null));
    document.querySelectorAll('[data-edit-plan]').forEach((b) => b.addEventListener('click', (e) => openPlanDrawer(e.currentTarget, b.getAttribute('data-edit-plan'))));
    document.querySelectorAll('[data-deact-plan]').forEach((b) => b.addEventListener('click', () => {
      if (!confirm('Are you sure you want to deactivate this plan?')) return;
      const cur = Store.load();
      const pl = cur.plans.find((x) => x.id === b.getAttribute('data-deact-plan'));
      if (pl) { pl.isActive = false; Store.save(cur); toast('Plan deactivated.'); renderMain(); }
    }));
  }

  // Subscriptions + receptionist discount/freeze requests (admin approves)
  function viewSubscriptions() {
    const db = Store.load();
    const user = Store.getSession();
    const isManager = user?.role === 'GymManager';
    const isReception = user?.role === 'Receptionist';
    const pending = (db.deskRequests||[]).filter(r=>r.status==='Pending').sort((a,b)=>new Date(b.createdAt)-new Date(a.createdAt));
    return `
      <div class="space-y-3.5">
        <div class="vip-page-header">
          <div><h1 class="vip-page-title">Subscriptions</h1><p class="mt-1 text-sm text-neutral-500 dark:text-neutral-400">Manage subscriptions and send requests to admin when approval is needed.</p></div>
          <div class="flex gap-2"><a href="#/requests" class="vip-btn vip-btn-outline">Requests</a><button type="button" id="btn-add-sub" data-vip-drawer-trigger data-drawer-title="Create Subscription" class="vip-btn vip-btn-primary">+ Create Subscription</button></div>
        </div>

        ${pending.length ? `
        <div class="vip-card p-4">
          <div class="flex items-center justify-between gap-3 mb-3">
            <div><h2 class="text-sm font-bold text-neutral-900 dark:text-white">Pending Requests (${pending.length})</h2><p class="text-xs text-neutral-500 dark:text-neutral-400">Reception can submit requests. Only admin can approve or reject.</p></div>
            <a href="#/requests?status=Pending" class="vip-btn-sm vip-btn-outline">Open Requests</a>
          </div>
          <div class="space-y-2">${pending.slice(0,5).map(r=>{ const m=db.members.find(x=>x.id===r.memberId); const s=db.subscriptions.find(x=>x.id===r.subscriptionId); const p=db.plans.find(x=>x.id===s?.planId); return `<div class="flex flex-wrap items-center justify-between gap-2 rounded border border-neutral-200 px-3 py-2 text-sm dark:border-neutral-800"><div><span class="font-semibold text-neutral-900 dark:text-white">${esc(m?.fullName||'')}</span> <span class="text-neutral-500">- ${esc(p?.name||'-')}</span> <span class="ml-2 vip-badge ${r.type==='FreezeSubscription'?'vip-badge-info':'vip-badge-warning'}">${r.type==='FreezeSubscription'?('Freeze '+r.freezeDays+'d'):('Discount '+fmtMoney(r.discountAmount||0)+' EGP')}</span></div><div class="text-xs text-neutral-500">Requested by ${esc(r.requestedByName||'')} (${esc(r.requestedByRole||'')}) · <span class="text-amber-600 font-medium">Pending</span></div></div>`; }).join('')}</div>
        </div>` : ''}

        ${db.subscriptions.length === 0 ? `
          <div class="vip-card p-10 text-center"><h2 class="text-base font-bold text-neutral-900 dark:text-white">No subscriptions found</h2><p class="mt-1 text-sm text-neutral-500 dark:text-neutral-400">Create a subscription to assign a membership plan to a member.</p><div class="mt-4"><button type="button" id="btn-add-sub-empty" data-vip-drawer-trigger data-drawer-title="Create Subscription" class="vip-btn vip-btn-primary">Create Subscription</button></div></div>
        ` : `
          <div class="vip-card flex flex-wrap items-center justify-between gap-3 p-4">
            <input type="text" class="vip-input max-w-md" data-table-filter="#subscriptionsTable" placeholder="Quick filter by member, plan, or status..." />
            <span class="text-xs font-medium text-neutral-500 dark:text-neutral-400">Showing ${db.subscriptions.length} subscription(s)</span>
          </div>
          <div class="vip-card overflow-hidden">
            <div class="vip-table-wrap">
              <table id="subscriptionsTable" class="vip-table">
                <thead><tr><th>Member</th><th>Plan</th><th>Start</th><th>End</th><th>Sessions</th><th>Discount</th><th>Status</th><th class="text-right">Actions</th></tr></thead>
                <tbody>
                  ${db.subscriptions.map((s) => {
                    const m = db.members.find((x) => x.id === s.memberId);
                    const p = db.plans.find((x) => x.id === s.planId);
                    const badge = s.status === 'Active' ? 'vip-badge-success' : s.status === 'Frozen' ? 'vip-badge-info' : s.status === 'Expired' ? 'vip-badge-warning' : 'vip-badge-danger';
                    const pendingFreeze = pending.find(r=>r.subscriptionId===s.id && r.type==='FreezeSubscription');
                    const pendingDiscount = pending.find(r=>r.subscriptionId===s.id && r.type==='Discount');
                    return `<tr>
                      <td class="font-semibold text-neutral-900 dark:text-white">${esc(m?.fullName || 'Unknown')}</td>
                      <td>${esc(p?.name || 'Unknown')}</td>
                      <td class="whitespace-nowrap">${fmtDate(s.startDate)}</td>
                      <td class="whitespace-nowrap">${s.endDate ? fmtDate(s.endDate) : '-'}</td>
                      <td>${s.totalSessions != null ? `${s.remainingSessions} / ${s.totalSessions}` : '-'}</td>
                      <td>${fmtMoney(s.discount || 0)}</td>
                      <td>
                        <span class="vip-badge ${badge}">${esc(s.status)}</span>
                        ${pendingFreeze ? '<div class="mt-1"><span class="vip-badge vip-badge-warning">Freeze requested</span></div>' : ''}
                        ${pendingDiscount ? '<div class="mt-1"><span class="vip-badge vip-badge-warning">Discount requested</span></div>' : ''}
                      </td>
                      <td class="text-right">
                        <div class="inline-flex flex-col items-end gap-2">
                          <div class="inline-flex flex-wrap items-center justify-end gap-1.5">
                            ${s.status !== 'Cancelled' ? `<button type="button" data-renew-sub="${s.id}" data-vip-drawer-trigger data-drawer-title="Renew Subscription" class="vip-btn-sm vip-btn-outline">Renew</button>` : ''}
                            ${isManager && s.status === 'Active' ? `<div class="inline-flex items-center gap-1"><input type="number" min="1" max="365" value="7" class="vip-input-sm w-16" data-freeze-days="${s.id}" /><button type="button" data-freeze-sub="${s.id}" class="vip-btn-sm vip-btn-outline">Freeze</button></div>` : ''}
                            ${isManager && s.status === 'Frozen' ? `<button type="button" data-resume-sub="${s.id}" class="vip-btn-sm vip-btn-success">Unfreeze</button>` : ''}
                            ${isManager && s.status !== 'Cancelled' && s.status !== 'Expired' ? `<button type="button" data-cancel-sub="${s.id}" class="vip-btn-sm vip-btn-danger-outline">Cancel</button>` : ''}
                          </div>
                          ${isReception && s.status === 'Active' && !pendingFreeze ? `
                            <form class="inline-flex flex-wrap items-center justify-end gap-1" data-req-freeze-form>
                              <input type="hidden" name="memberId" value="${esc(s.memberId)}" />
                              <input type="hidden" name="subscriptionId" value="${esc(s.id)}" />
                              <input type="number" name="freezeDays" min="1" max="365" class="vip-input-sm w-16" placeholder="Days" required />
                              <input type="text" name="reason" class="vip-input-sm w-28" placeholder="Reason" />
                              <button type="submit" class="vip-btn-sm vip-btn-outline">Ask Admin to Freeze</button>
                            </form>` : ''}
                          ${isReception && s.status !== 'Cancelled' && !pendingDiscount ? `
                            <form class="inline-flex flex-wrap items-center justify-end gap-1" data-req-discount-form>
                              <input type="hidden" name="memberId" value="${esc(s.memberId)}" />
                              <input type="hidden" name="subscriptionId" value="${esc(s.id)}" />
                              <input type="number" name="discountAmount" min="0.01" step="0.01" class="vip-input-sm w-24" placeholder="EGP" required />
                              <input type="text" name="reason" class="vip-input-sm w-28" placeholder="Reason" />
                              <button type="submit" class="vip-btn-sm vip-btn-outline">Ask Admin for Discount</button>
                            </form>` : ''}
                          ${isReception && (pendingFreeze || pendingDiscount) ? '<div class="text-xs text-amber-600">Request pending admin review</div>' : ''}
                        </div>
                      </td>
                    </tr>`;
                  }).join('')}
                </tbody>
              </table>
            </div>
          </div>
        `}
      </div>`;
  }

  function openSubDrawer(trigger, subId = null) {
    const db = Store.load();
    const existing = subId ? db.subscriptions.find((x) => x.id === subId) : null;
    const activeMembers = db.members.filter((m) => m.isActive);
    const activePlans = db.plans.filter((p) => p.isActive);
    const html = `
      <form id="drawer-sub-form" class="space-y-4">
        <div>
          <label class="vip-label">Member *</label>
          <select name="memberId" class="vip-select" ${existing ? 'disabled' : 'required'}>
            <option value="">Select member</option>
            ${activeMembers.map((m) => `<option value="${esc(m.id)}" ${existing?.memberId === m.id ? 'selected' : ''}>${esc(m.fullName)} (${esc(m.phone)})</option>`).join('')}
          </select>
          ${existing ? `<input type="hidden" name="memberId" value="${esc(existing.memberId)}" />` : ''}
        </div>
        <div>
          <label class="vip-label">Membership Plan *</label>
          <select name="planId" class="vip-select" required>
            <option value="">Select plan</option>
            ${activePlans.map((p) => `<option value="${esc(p.id)}" ${existing?.planId === p.id ? 'selected' : ''}>${esc(p.name)} - ${fmtMoney(p.price)} EGP</option>`).join('')}
          </select>
        </div>
        <div class="grid gap-4 sm:grid-cols-2">
          <div><label class="vip-label">Start Date *</label><input name="startDate" type="date" class="vip-input" value="${Store.isoDate(0)}" required /></div>
          <div><label class="vip-label">Discount (EGP)</label><input name="discount" type="number" min="0" step="0.01" class="vip-input" value="0" /></div>
        </div>
        <div class="flex gap-2 pt-2">
          <button type="submit" class="vip-btn vip-btn-primary px-6">${existing ? 'Renew Subscription' : 'Create Subscription'}</button>
          <button type="button" data-drawer-cancel class="vip-btn vip-btn-outline">Cancel</button>
        </div>
      </form>`;
    openDrawer(trigger, `sub-${subId || 'new'}`, existing ? 'Renew Subscription' : 'Create Subscription', html, (panel) => {
      panel.querySelector('#drawer-sub-form').addEventListener('submit', (e) => {
        e.preventDefault();
        const fd = new FormData(e.target);
        const cur = Store.load();
        const memberId = fd.get('memberId');
        const planId = fd.get('planId');
        const startDate = fd.get('startDate') || Store.isoDate(0);
        const discount = Number(fd.get('discount') || 0);
        const plan = cur.plans.find((p) => p.id === planId);
        if (!memberId || !plan) { toast('Please select a valid member and plan.', 'danger'); return; }
        let endDate = null;
        if (plan.durationInDays) {
          const d = new Date(startDate);
          d.setDate(d.getDate() + Number(plan.durationInDays));
          endDate = d.toISOString().slice(0, 10);
        }
        const totalSessions = plan.totalSessions ?? null;
        if (existing) {
          const target = cur.subscriptions.find((x) => x.id === existing.id);
          if (target) {
            target.planId = plan.id;
            target.startDate = startDate;
            target.endDate = endDate;
            target.totalSessions = totalSessions;
            target.remainingSessions = totalSessions;
            target.discount = discount;
            target.status = 'Active';
          }
          Store.addAudit(cur, 'Modified', 'Subscription', existing.id, `Renewed ${plan.name}`);
          toast('Subscription renewed successfully.');
        } else {
          const id = Store.uid('sub');
          cur.subscriptions.unshift({
            id,
            memberId,
            planId: plan.id,
            startDate,
            endDate,
            totalSessions,
            remainingSessions: totalSessions,
            status: 'Active',
            freezeCount: 0,
            discount
          });
          Store.addAudit(cur, 'Added', 'Subscription', id, `Created ${plan.name}`);
          toast('Subscription created successfully.');
        }
        Store.save(cur);
        closeDrawer();
        renderMain();
      });
    });
  }

  function wireSubscriptions() {
    const db = Store.load();
    const user = Store.getSession();
    document.getElementById('btn-add-sub')?.addEventListener('click', (e) => openSubDrawer(e.currentTarget, null));
    document.getElementById('btn-add-sub-empty')?.addEventListener('click', (e) => openSubDrawer(e.currentTarget, null));
    document.querySelectorAll('[data-renew-sub]').forEach((b) => b.addEventListener('click', (e) => openSubDrawer(e.currentTarget, b.getAttribute('data-renew-sub'))));
    document.querySelectorAll('[data-freeze-sub]').forEach((b) => b.addEventListener('click', () => {
      const id = b.getAttribute('data-freeze-sub');
      const days = Number(document.querySelector(`[data-freeze-days="${id}"]`)?.value || 7);
      const cur = Store.load();
      const s = cur.subscriptions.find((x) => x.id === id);
      if (s) { s.status = 'Frozen'; s.freezeCount = (s.freezeCount||0) + 1; Store.save(cur); toast(`Subscription frozen for ${days} days.`); renderMain(); }
    }));
    document.querySelectorAll('[data-resume-sub]').forEach((b) => b.addEventListener('click', () => {
      const cur = Store.load();
      const s = cur.subscriptions.find((x) => x.id === b.getAttribute('data-resume-sub'));
      if (s) { s.status = 'Active'; Store.save(cur); toast('Subscription unfrozen successfully.'); renderMain(); }
    }));
    document.querySelectorAll('[data-cancel-sub]').forEach((b) => b.addEventListener('click', () => {
      if (!confirm('Cancel this subscription?')) return;
      const cur = Store.load();
      const s = cur.subscriptions.find((x) => x.id === b.getAttribute('data-cancel-sub'));
      if (s) { s.status = 'Cancelled'; Store.save(cur); toast('Subscription cancelled.'); renderMain(); }
    }));

    document.querySelectorAll('[data-req-freeze-form]').forEach(form => form.addEventListener('submit', (e)=>{
      e.preventDefault();
      const fd = new FormData(form);
      const cur = Store.load(); cur.deskRequests = cur.deskRequests||[];
      const subId = fd.get('subscriptionId');
      if(cur.deskRequests.some(r=>r.subscriptionId===subId && r.type==='FreezeSubscription' && r.status==='Pending')){ toast('There is already a pending freeze request for this subscription.','danger'); return; }
      cur.deskRequests.unshift({ id: uid('req'), type:'FreezeSubscription', status:'Pending', memberId: fd.get('memberId'), subscriptionId: subId, freezeDays: Number(fd.get('freezeDays')||0), discountAmount:null, reason:(fd.get('reason')||'').toString().trim()||null, requestedByName:user?.fullName||'Receptionist', requestedByRole:'Receptionist', createdAt:new Date().toISOString(), resolvedByName:null, resolvedAt:null, resolutionNote:null });
      Store.save(cur); toast('Freeze request sent to admin for approval.'); renderMain();
    }));
    document.querySelectorAll('[data-req-discount-form]').forEach(form => form.addEventListener('submit', (e)=>{
      e.preventDefault();
      const fd = new FormData(form);
      const cur = Store.load(); cur.deskRequests = cur.deskRequests||[];
      const subId = fd.get('subscriptionId');
      if(cur.deskRequests.some(r=>r.subscriptionId===subId && r.type==='Discount' && r.status==='Pending')){ toast('There is already a pending discount request for this subscription.','danger'); return; }
      const amount = Number(fd.get('discountAmount')||0);
      if(amount<=0){ toast('Discount amount must be greater than zero.','danger'); return; }
      cur.deskRequests.unshift({ id: uid('req'), type:'Discount', status:'Pending', memberId: fd.get('memberId'), subscriptionId: subId, freezeDays:null, discountAmount:amount, reason:(fd.get('reason')||'').toString().trim()||null, requestedByName:user?.fullName||'Receptionist', requestedByRole:'Receptionist', createdAt:new Date().toISOString(), resolvedByName:null, resolvedAt:null, resolutionNote:null });
      Store.save(cur); toast('Discount request sent to admin for approval.'); renderMain();
    }));
  }

  // Exact 1:1 Attendance/Index
  function closeStaleAttendance(db){
    const today = todayIso();
    let changed=false;
    (db.attendance||[]).forEach(a=>{
      if(!a.checkOutTime && a.attendanceDate < today){
        a.checkOutTime = a.attendanceDate + 'T21:59:59.000Z';
        a.notes = (a.notes ? a.notes + ' | ' : '') + 'Auto-closed';
        changed=true;
      }
    });
    if(changed) Store.save(db);
    return db;
  }

  // Attendance: default shows people currently inside gym for today; past-day open sessions auto-closed; filters by day/status.
  function viewAttendance() {
    let db = Store.load();
    db = closeStaleAttendance(db);
    const todayStr = todayIso();
    const params = new URLSearchParams((location.hash.split('?')[1]||''));
    const mode = ['inside','all','completed'].includes(params.get('mode')) ? params.get('mode') : 'inside';
    const date = params.get('date') || todayStr;
    let records = db.attendance.filter(a => a.attendanceDate === date);
    if(mode === 'inside') records = db.attendance.filter(a => a.attendanceDate === todayStr && !a.checkOutTime);
    if(mode === 'completed') records = db.attendance.filter(a => a.attendanceDate === date && !!a.checkOutTime);
    if(mode === 'all') records = db.attendance.filter(a => a.attendanceDate === date);
    records.sort((a,b)=> (b.attendanceDate||'').localeCompare(a.attendanceDate||'') || new Date(b.checkInTime)-new Date(a.checkInTime));
    const insideNow = db.attendance.filter(a => a.attendanceDate === todayStr && !a.checkOutTime).length;
    const shownDate = (mode==='inside') ? todayStr : date;
    return `
      <div class="space-y-4">
        <div class="vip-page-header">
          <div>
            <h1 class="vip-page-title">Attendance Management</h1>
            <p class="mt-1 text-sm text-neutral-500 dark:text-neutral-400">Default view shows people currently inside the gym today. Past open sessions are auto-closed.</p>
          </div>
          <a href="#/dashboard" class="vip-btn vip-btn-outline">Back to Dashboard</a>
        </div>

        <div class="grid gap-4 md:grid-cols-3">
          <div class="vip-card p-5"><div class="vip-stat-label">Currently Inside (Today)</div><div class="vip-stat-value text-neutral-950 dark:text-white">${insideNow}</div></div>
          <div class="vip-card p-5"><div class="vip-stat-label">Records Shown</div><div class="vip-stat-value">${records.length}</div></div>
          <div class="vip-card p-5"><div class="vip-stat-label">Selected Date</div><div class="mt-1 text-xl font-bold text-neutral-900 dark:text-white">${formatDateLong(shownDate)}</div></div>
        </div>

        <div class="vip-card overflow-hidden">
          <div class="vip-card-header">
            <h2 class="text-base font-bold text-neutral-900 dark:text-white">Register Member Check-in</h2>
          </div>
          <div class="p-5">
            <form id="vip-checkin-form" class="flex flex-col gap-3 sm:flex-row sm:items-end">
              <div class="flex-1">
                <label for="searchTerm" class="vip-label">Barcode, member name, phone, or member ID</label>
                <input type="text" id="searchTerm" name="searchTerm" class="vip-input" placeholder="Scan barcode or enter member details" required autofocus />
              </div>
              <button type="submit" class="vip-btn vip-btn-primary sm:px-8">Check In</button>
            </form>
          </div>
        </div>

        <div class="vip-card overflow-hidden">
          <div class="vip-card-header flex-col items-start gap-3 sm:flex-row sm:items-center">
            <div>
              <h2 class="text-base font-bold text-neutral-900 dark:text-white">Attendance Records</h2>
              <p class="mt-0.5 text-xs text-neutral-500 dark:text-neutral-400">Filter by day or view status.</p>
            </div>
            <div class="flex flex-wrap items-center gap-2">
              <a href="#/attendance?mode=inside" class="vip-btn-sm ${mode==='inside'?'vip-btn-primary':'vip-btn-outline'}">Inside Now</a>
              <a href="#/attendance?mode=all&date=${esc(date)}" class="vip-btn-sm ${mode==='all'?'vip-btn-primary':'vip-btn-outline'}">All (Day)</a>
              <a href="#/attendance?mode=completed&date=${esc(date)}" class="vip-btn-sm ${mode==='completed'?'vip-btn-primary':'vip-btn-outline'}">Completed</a>
            </div>
          </div>
          <div class="border-b border-neutral-200 p-4 dark:border-neutral-800">
            <form id="att-filter-form" class="flex flex-col gap-3 sm:flex-row sm:items-end">
              <input type="hidden" name="mode" value="${esc(mode)}" />
              <div>
                <label class="vip-label">Day filter</label>
                <input type="date" name="date" value="${esc(date)}" class="vip-input" />
              </div>
              <button type="submit" class="vip-btn vip-btn-outline">Apply</button>
              <a href="#/attendance?mode=inside" class="vip-btn vip-btn-outline">Today / Inside</a>
            </form>
          </div>
          ${records.length === 0 ? `
            <div class="p-10 text-center">
              <p class="font-medium text-neutral-600 dark:text-neutral-300">No attendance records found</p>
              <p class="mt-1 text-xs text-neutral-500 dark:text-neutral-400">Try a different day or filter.</p>
            </div>
          ` : `
            <div class="vip-table-wrap">
              <table class="vip-table">
                <thead><tr><th>Date</th><th>Member</th><th>Phone</th><th>Check In</th><th>Check Out</th><th>Status</th><th class="text-right">Action</th></tr></thead>
                <tbody>
                  ${records.map((r) => {
                    const m = db.members.find((x) => x.id === r.memberId);
                    const isInside = !r.checkOutTime;
                    return `<tr>
                      <td class="whitespace-nowrap">${formatDateLong(r.attendanceDate)}</td>
                      <td class="font-semibold text-neutral-900 dark:text-white">${esc(m?.fullName || 'Unknown')}</td>
                      <td>${esc(m?.phone || '')}</td>
                      <td class="whitespace-nowrap">${formatTime(r.checkInTime)}</td>
                      <td class="whitespace-nowrap">${r.checkOutTime ? formatTime(r.checkOutTime) : '<span class="text-neutral-400">-</span>'}</td>
                      <td>${isInside ? '<span class="vip-badge vip-badge-success">Inside Gym</span>' : '<span class="vip-badge vip-badge-neutral">Completed</span>'}</td>
                      <td class="text-right">${isInside && r.attendanceDate===todayStr ? `<button type="button" class="vip-btn-sm vip-btn-danger-outline" data-checkout="${r.memberId}">Check Out</button>` : (isInside ? '<span class="text-xs text-amber-600">Open (past day)</span>' : '<span class="text-xs text-neutral-400">Done</span>')}</td>
                    </tr>`;
                  }).join('')}
                </tbody>
              </table>
            </div>
          `}
        </div>
      </div>
    `;
  }

function wireAttendance() {
    document.getElementById('att-filter-form')?.addEventListener('submit', (e) => {
      e.preventDefault();
      const fd = new FormData(e.target);
      const mode = fd.get('mode') || 'all';
      const date = fd.get('date') || todayIso();
      navigate('#/attendance?mode=' + encodeURIComponent(mode) + '&date=' + encodeURIComponent(date));
    });

    document.getElementById('vip-checkin-form')?.addEventListener('submit', (e) => {
      e.preventDefault();
      const searchTerm = document.getElementById('searchTerm').value.trim().toLowerCase();
      if (!searchTerm) return;
      const db = Store.load();
      closeStaleAttendance(db);
      const member = db.members.find((m) => m.isActive && (
        m.id.toLowerCase() === searchTerm ||
        (m.barcode || '').toLowerCase() === searchTerm ||
        m.phone === searchTerm ||
        m.fullName.toLowerCase().includes(searchTerm)
      ));
      if (!member) { toast('Active member was not found.', 'danger'); return; }
      const todayStr = todayIso();
      const sub = db.subscriptions.find((s) => s.memberId === member.id && s.status === 'Active' && (!s.endDate || s.endDate >= todayStr) && (s.remainingSessions == null || s.remainingSessions > 0));
      if (!sub) { toast('The member does not have an active subscription.', 'danger'); return; }
      if (db.attendance.some((a) => a.memberId === member.id && a.attendanceDate === todayStr && !a.checkOutTime)) { toast('This member is already checked in and inside the gym.', 'danger'); return; }
      if (sub.remainingSessions != null && sub.remainingSessions > 0) {
        sub.remainingSessions -= 1;
        if (sub.remainingSessions === 0) sub.status = 'Expired';
      }
      db.attendance.push({ id: Store.uid('att'), memberId: member.id, attendanceDate: todayStr, checkInTime: new Date().toISOString(), checkOutTime: null, notes: 'Barcode scan' });
      Store.save(db);
      toast('Check-in recorded for ' + member.fullName + '.');
      renderMain();
    });

    document.querySelectorAll('[data-checkout]').forEach((btn) => {
      btn.addEventListener('click', () => {
        const memberId = btn.getAttribute('data-checkout');
        const db = Store.load();
        closeStaleAttendance(db);
        const todayStr = todayIso();
        const rec = db.attendance.find((a) => a.memberId === memberId && a.attendanceDate === todayStr && !a.checkOutTime);
        if (!rec) { toast("Today's attendance record was not found.", 'danger'); return; }
        if (rec.checkOutTime) { toast('This member has already checked out.', 'danger'); return; }
        rec.checkOutTime = new Date().toISOString();
        Store.save(db);
        const m = db.members.find((x) => x.id === memberId);
        toast('Check-out recorded for ' + (m?.fullName || 'member') + '.');
        renderMain();
      });
    });
  }


  function viewRequests(){
    const db = Store.load();
    const user = Store.getSession();
    const isManager = user?.role === 'GymManager';
    const params = new URLSearchParams((location.hash.split('?')[1]||''));
    const status = params.get('status') || '';
    let items = (db.deskRequests||[]).slice().sort((a,b)=> new Date(b.createdAt)-new Date(a.createdAt));
    if(status) items = items.filter(r=>r.status===status);
    const badge = (s)=> s==='Pending'?'<span class="vip-badge vip-badge-warning">Pending</span>': s==='Approved'?'<span class="vip-badge vip-badge-success">Approved</span>':'<span class="vip-badge vip-badge-danger">Rejected</span>';
    const typeBadge = (t)=> t==='FreezeSubscription'?'<span class="vip-badge vip-badge-info">Freeze</span>':'<span class="vip-badge vip-badge-warning">Discount</span>';
    return `
      <div class="space-y-4">
        <div class="vip-page-header">
          <div>
            <h1 class="vip-page-title">Requests</h1>
            <p class="mt-1 text-sm text-neutral-500 dark:text-neutral-400">${isManager ? 'Review and approve/reject freeze and discount requests.' : 'View requests status. Only admin can approve or reject.'}</p>
          </div>
        </div>
        <div class="vip-card p-4 flex flex-wrap gap-2 items-center">
          <span class="text-sm font-medium text-neutral-700 dark:text-neutral-200">Filter:</span>
          <a href="#/requests" class="vip-btn-sm ${!status?'vip-btn-primary':'vip-btn-outline'}">All</a>
          <a href="#/requests?status=Pending" class="vip-btn-sm ${status==='Pending'?'vip-btn-primary':'vip-btn-outline'}">Pending</a>
          <a href="#/requests?status=Approved" class="vip-btn-sm ${status==='Approved'?'vip-btn-primary':'vip-btn-outline'}">Approved</a>
          <a href="#/requests?status=Rejected" class="vip-btn-sm ${status==='Rejected'?'vip-btn-primary':'vip-btn-outline'}">Rejected</a>
        </div>
        <div class="vip-card overflow-hidden">
          ${items.length===0 ? '<div class="p-10 text-center text-sm text-neutral-500 dark:text-neutral-400">No requests found.</div>' : `
          <div class="vip-table-wrap"><table class="vip-table">
            <thead><tr><th>Created</th><th>Type</th><th>Member</th><th>Plan</th><th>Details</th><th>Requested By</th><th>Status</th><th>Resolution</th>${isManager?'<th class="text-right">Action</th>':''}</tr></thead>
            <tbody>
              ${items.map(r=>{
                const m=db.members.find(x=>x.id===r.memberId); const s=db.subscriptions.find(x=>x.id===r.subscriptionId); const p=db.plans.find(x=>x.id===s?.planId);
                const details = r.type==='FreezeSubscription' ? (r.freezeDays+' day(s)') : (fmtMoney(r.discountAmount||0)+' EGP');
                return `<tr>
                  <td class="whitespace-nowrap text-xs">${fmtDateTime(r.createdAt)}</td>
                  <td>${typeBadge(r.type)}</td>
                  <td class="font-semibold text-neutral-900 dark:text-white">${esc(m?.fullName||'')}</td>
                  <td>${esc(p?.name||'-')}</td>
                  <td class="text-sm">${esc(details)}${r.reason?'<div class="text-xs text-neutral-500 mt-1">Reason: '+esc(r.reason)+'</div>':''}</td>
                  <td class="text-sm"><div>${esc(r.requestedByName||'')}</div><div class="text-xs text-neutral-500">${esc(r.requestedByRole||'')}</div></td>
                  <td>${badge(r.status)}</td>
                  <td class="text-xs text-neutral-500">${r.resolvedAt ? '<div>'+esc(r.resolvedByName||'')+'</div><div>'+fmtDateTime(r.resolvedAt)+'</div>'+(r.resolutionNote?'<div class="mt-1">Note: '+esc(r.resolutionNote)+'</div>':'') : '-'}</td>
                  ${isManager ? '<td class="text-right">'+(r.status==='Pending' ? `
                    <div class="flex flex-col gap-2 items-end">
                      <div class="flex gap-1 items-center"><input type="text" class="vip-input-sm w-28" placeholder="Note (opt.)" id="note-${r.id}" /><button class="vip-btn-sm vip-btn-success" data-approve-req="${r.id}">Approve</button></div>
                      <div class="flex gap-1 items-center"><button class="vip-btn-sm vip-btn-danger-outline" data-reject-req="${r.id}">Reject</button></div>
                    </div>` : '<span class="text-xs text-neutral-400">No action</span>')+'</td>' : ''}
                </tr>`;
              }).join('')}
            </tbody></table></div>`}
        </div>
      </div>`;
  }

  function wireRequests(){
    const db = Store.load();
    const user = Store.getSession();
    if(user?.role !== 'GymManager') return;
    document.querySelectorAll('[data-approve-req]').forEach(btn=>btn.addEventListener('click', ()=>{
      const id = btn.getAttribute('data-approve-req');
      const cur = Store.load();
      const req = (cur.deskRequests||[]).find(x=>x.id===id);
      if(!req || req.status!=='Pending') return;
      const note = (document.getElementById('note-'+id)?.value||'').trim();
      if(req.type==='FreezeSubscription'){
        const sub = cur.subscriptions.find(s=>s.id===req.subscriptionId);
        if(!sub || sub.status!=='Active'){ toast('Only active subscriptions can be frozen.','danger'); return; }
        sub.status='Frozen'; sub.freezeCount=(sub.freezeCount||0)+1; sub.lastFrozenAt = new Date().toISOString();
      } else if(req.type==='Discount'){
        const sub = cur.subscriptions.find(s=>s.id===req.subscriptionId);
        if(sub){ sub.discount = Number(req.discountAmount||0); sub.discountApprovedBy = user.fullName; sub.discountApprovedAt = new Date().toISOString(); }
      }
      req.status='Approved'; req.resolvedByName=user.fullName; req.resolvedAt=new Date().toISOString(); req.resolutionNote=note||null;
      Store.save(cur); toast('Request approved.'); renderMain();
    }));
    document.querySelectorAll('[data-reject-req]').forEach(btn=>btn.addEventListener('click', ()=>{
      const id = btn.getAttribute('data-reject-req');
      const cur = Store.load();
      const req = (cur.deskRequests||[]).find(x=>x.id===id);
      if(!req || req.status!=='Pending') return;
      const note = (document.getElementById('note-'+id)?.value||'').trim();
      req.status='Rejected'; req.resolvedByName=user.fullName; req.resolvedAt=new Date().toISOString(); req.resolutionNote=note||null;
      Store.save(cur); toast('Request rejected.'); renderMain();
    }));
  }
  let extra = null;
  function viewProductQna() {
    const db = Store.load();
    const user = Store.getSession();
    const canManage = user && (user.role === 'GymManager' || user.role === 'Trainer');
    const params = new URLSearchParams((location.hash.split('?')[1]) || '');
    const selectedProductId = params.get('productId') || '';
    const products = (db.products || []).filter(p => canManage ? true : p.isActive).sort((a,b)=> (a.name||'').localeCompare(b.name||''));
    let items = (db.productQnas || []).slice();
    if (selectedProductId) items = items.filter(x => x.productId === selectedProductId);
    // only show qnas for active products for non-managers
    if (!canManage) {
      const activeIds = new Set((db.products||[]).filter(p=>p.isActive).map(p=>p.id));
      items = items.filter(x => activeIds.has(x.productId));
    }
    const grouped = {};
    items.forEach(x => { const k = x.productId; (grouped[k]=grouped[k]||[]).push(x); });
    const groups = Object.keys(grouped).map(pid => {
      const p = (db.products||[]).find(x=>x.id===pid);
      const list = grouped[pid].sort((a,b)=> new Date(b.createdAt)-new Date(a.createdAt));
      return { productId: pid, productName: p?.name || 'Product', items: list };
    }).sort((a,b)=>a.productName.localeCompare(b.productName));

    const productOptions = ['<option value="">All products</option>'].concat(products.map(p => `<option value="${esc(p.id)}" ${selectedProductId===p.id?'selected':''}>${esc(p.name)}</option>`)).join('');

    return `
      <div class="space-y-4">
        <div class="vip-page-header">
          <div>
            <h1 class="vip-page-title">Product Q&A</h1>
            <p class="mt-1 text-sm text-neutral-500 dark:text-neutral-400">Simple guide for members: common questions and answers for each product. ${canManage ? 'Trainers and admins can add and maintain Q&As.' : 'Read before using a product you bought.'}</p>
          </div>
        </div>

        <div class="vip-card p-4">
          <form id="qna-filter-form" class="flex flex-col gap-3 sm:flex-row sm:items-end">
            <div class="flex-1">
              <label class="vip-label">Filter by product</label>
              <select name="productId" class="vip-select">${productOptions}</select>
            </div>
            <button type="submit" class="vip-btn vip-btn-outline">Filter</button>
            <button type="button" id="qna-clear-filter" class="vip-btn vip-btn-outline">Clear</button>
          </form>
        </div>

        ${canManage ? `
        <div class="vip-card overflow-hidden">
          <div class="vip-card-header"><h2 class="text-base font-bold text-neutral-900 dark:text-white">Add Q&A</h2></div>
          <div class="p-5">
            ${products.length===0 ? '<p class="text-sm text-neutral-500 dark:text-neutral-400">No products available. Add a product first.</p>' : `
            <form id="qna-create-form" class="space-y-3">
              <div>
                <label class="vip-label">Product *</label>
                <select name="productId" class="vip-select" required>
                  <option value="">Select product</option>
                  ${products.map(p=>`<option value="${esc(p.id)}" ${selectedProductId===p.id?'selected':''}>${esc(p.name)}</option>`).join('')}
                </select>
              </div>
              <div>
                <label class="vip-label">Question *</label>
                <input name="question" class="vip-input" maxlength="500" required placeholder="e.g. When should I take this?" />
              </div>
              <div>
                <label class="vip-label">Answer *</label>
                <textarea name="answer" class="vip-textarea" rows="3" maxlength="2000" required placeholder="Clear, simple answer for members..."></textarea>
              </div>
              <button type="submit" class="vip-btn vip-btn-primary">Add Q&A</button>
            </form>`}
          </div>
        </div>` : ''}

        ${groups.length===0 ? `
          <div class="vip-card p-10 text-center">
            <p class="font-medium text-neutral-700 dark:text-neutral-200">No product Q&As yet.</p>
            <p class="mt-1 text-sm text-neutral-500 dark:text-neutral-400">${canManage ? 'Add the first question and answer above.' : 'Ask a trainer or reception for product guidance.'}</p>
          </div>
        ` : groups.map(g => `
          <div class="vip-card overflow-hidden">
            <div class="vip-card-header flex items-center justify-between gap-3">
              <div>
                <h2 class="text-base font-bold text-neutral-900 dark:text-white">${esc(g.productName)}</h2>
                <p class="mt-0.5 text-xs text-neutral-500 dark:text-neutral-400">${g.items.length} Q&A(s)</p>
              </div>
            </div>
            <div class="divide-y divide-neutral-200 dark:divide-neutral-800">
              ${g.items.map(item => `
                <div class="p-5">
                  <p class="text-sm font-semibold text-neutral-900 dark:text-white">Q: ${esc(item.question)}</p>
                  <p class="mt-2 whitespace-pre-line text-sm text-neutral-700 dark:text-neutral-300">A: ${esc(item.answer)}</p>
                  <p class="mt-2 text-xs text-neutral-500 dark:text-neutral-400">By ${esc(item.createdByName || 'Staff')} (${esc(item.createdByRole || 'Staff')}) · ${fmtDateTime(item.createdAt)}</p>
                  ${canManage ? `
                    <details class="mt-3">
                      <summary class="cursor-pointer text-xs font-medium text-neutral-600 hover:text-neutral-900 dark:text-neutral-400 dark:hover:text-white">Edit / Delete</summary>
                      <div class="mt-3 space-y-3 rounded border border-neutral-200 p-3 dark:border-neutral-800">
                        <form class="qna-edit-form space-y-2" data-id="${esc(item.id)}">
                          <input name="question" class="vip-input" maxlength="500" value="${esc(item.question)}" required />
                          <textarea name="answer" class="vip-textarea" rows="3" maxlength="2000" required>${esc(item.answer)}</textarea>
                          <div class="flex gap-2"><button type="submit" class="vip-btn-sm vip-btn-outline">Save</button></div>
                        </form>
                        <form class="qna-delete-form" data-id="${esc(item.id)}">
                          <button type="submit" class="vip-btn-sm vip-btn-danger-outline">Delete</button>
                        </form>
                      </div>
                    </details>
                  ` : ''}
                </div>
              `).join('')}
            </div>
          </div>
        `).join('')}
      </div>`;
  }

  function wireProductQna() {
    const form = document.getElementById('qna-filter-form');
    form?.addEventListener('submit', (e) => {
      e.preventDefault();
      const pid = new FormData(form).get('productId');
      navigate(pid ? '#/product-qna?productId=' + encodeURIComponent(pid) : '#/product-qna');
    });
    document.getElementById('qna-clear-filter')?.addEventListener('click', () => navigate('#/product-qna'));

    const create = document.getElementById('qna-create-form');
    create?.addEventListener('submit', (e) => {
      e.preventDefault();
      const fd = new FormData(create);
      const productId = (fd.get('productId') || '').toString();
      const question = (fd.get('question') || '').toString().trim();
      const answer = (fd.get('answer') || '').toString().trim();
      if (!productId || !question || !answer) { toast('Product, question, and answer are required.', 'danger'); return; }
      const db = Store.load(); db.productQnas = db.productQnas || [];
      const user = Store.getSession();
      const role = user?.role === 'GymManager' ? 'Admin' : (user?.role === 'Trainer' ? 'Trainer' : 'Staff');
      db.productQnas.unshift({ id: Store.uid('pq'), productId, question, answer, createdByName: user?.fullName || role, createdByRole: role, createdAt: new Date().toISOString() });
      Store.save(db);
      toast('Q&A added.');
      renderMain();
    });

    document.querySelectorAll('.qna-edit-form').forEach(f => {
      f.addEventListener('submit', (e) => {
        e.preventDefault();
        const id = f.dataset.id;
        const fd = new FormData(f);
        const question = (fd.get('question') || '').toString().trim();
        const answer = (fd.get('answer') || '').toString().trim();
        if (!question || !answer) { toast('Question and answer are required.', 'danger'); return; }
        const db = Store.load(); db.productQnas = db.productQnas || [];
        const item = db.productQnas.find(x => x.id === id);
        if (!item) { toast('Q&A item not found.', 'danger'); return; }
        item.question = question; item.answer = answer;
        Store.save(db); toast('Q&A updated.'); renderMain();
      });
    });

    document.querySelectorAll('.qna-delete-form').forEach(f => {
      f.addEventListener('submit', (e) => {
        e.preventDefault();
        if (!confirm('Delete this Q&A?')) return;
        const id = f.dataset.id;
        const db = Store.load(); db.productQnas = (db.productQnas||[]).filter(x => x.id !== id);
        Store.save(db); toast('Q&A deleted.'); renderMain();
      });
    });
  }

  function renderMain() {
    const main = document.getElementById('vip-app-main');
    const user = Store.getSession();
    const role = user?.role || '';
    const isStaff = role === 'GymManager' || role === 'Receptionist';
    const isManager = role === 'GymManager';
    const isTrainer = role === 'Trainer';

    if (!extra) {
      extra = window.VipDemoExtraViews({ Store, esc, fmtDate, fmtTime, fmtMoney, toast, eyeBtnHtml, openDrawer, closeDrawer, renderMain });
    }

    const staffOnly = ['#/dashboard', '#/members', '#/subscriptions', '#/plans', '#/attendance', '#/products', '#/categories', '#/inventory', '#/operations', '#/requests'];
    const managerOnly = ['#/trainers', '#/staff-accounts', '#/audit-logs'];

    if ((staffOnly.includes(currentRoute) || managerOnly.includes(currentRoute) || ['#/trainer-dashboard', '#/trainer-notes', '#/member-portal', '#/product-qna'].includes(currentRoute)) && !user) {
      navigate('#/login');
      return;
    }
    if (managerOnly.includes(currentRoute) && !isManager) { main.innerHTML = extra.viewAccessDenied(); return; }
    if (staffOnly.includes(currentRoute) && !isStaff) { main.innerHTML = extra.viewAccessDenied(); return; }
    if (currentRoute === '#/trainer-notes' && !isManager && !isTrainer) { main.innerHTML = extra.viewAccessDenied(); return; }

    const setOpsState = (tab, mId) => {
      activeOpsTab = tab;
      sessionStorage.setItem('vip_active_tab_manager-ops', tab);
      if (mId !== undefined) opsMemberId = mId;
      renderMain();
    };
    const setTnMember = (mId) => { tnMemberId = mId; renderMain(); };

    const map = {
      '#/': [viewLanding, null],
      '#/login': [viewLogin, wireLogin],
      '#/register': [viewRegister, wireRegister],
      '#/dashboard': [viewDashboard, null],
      '#/members': [viewMembers, wireMembers],
      '#/plans': [viewPlans, wirePlans],
      '#/subscriptions': [viewSubscriptions, wireSubscriptions],
      '#/attendance': [viewAttendance, wireAttendance],
      '#/products': [extra.viewProducts, extra.wireProducts],
      '#/categories': [extra.viewCategories, extra.wireCategories],
      '#/inventory': [extra.viewInventory, null],
      '#/trainers': [extra.viewTrainers, extra.wireTrainers],
      '#/operations': [() => extra.viewOperations(activeOpsTab, opsMemberId), () => extra.wireOperations(setOpsState)],
      '#/requests': [viewRequests, wireRequests],
      '#/product-qna': [viewProductQna, wireProductQna],
      '#/trainer-dashboard': [extra.viewTrainerDashboard, null],
      '#/trainer-notes': [() => extra.viewTrainerNotes(tnMemberId), () => extra.wireTrainerNotes(setTnMember)],
      '#/member-portal': [extra.viewMemberPortal, extra.wireMemberPortal || null],
      '#/staff-accounts': [extra.viewStaffAccounts, extra.wireStaffAccounts],
      '#/audit-logs': [extra.viewAuditLogs, null],
      '#/privacy': [extra.viewPrivacy, null]
    };

    const [viewFn, wireFn] = map[currentRoute] || [viewLanding, null];
    main.innerHTML = viewFn();
    wirePasswordToggles(main);
    wireTableFilters(main);
    if (wireFn) wireFn();
  }

  function render() {
    currentRoute = getRoute();
    const user = Store.getSession();
    if (user && currentRoute && !['#/', '#/login', '#/register'].includes(currentRoute)) {
      localStorage.setItem(LAST_ROUTE_KEY, window.location.hash || currentRoute);
    }
    renderNavbar();
    renderMain();
    renderFooter();
  }

  window.addEventListener('hashchange', () => { closeDrawer(); openDropdown = null; mobileMenuOpen = false; render(); });

  window.addEventListener('scroll', () => {
    const header = document.getElementById('vip-navbar-root');
    if (header) {
      const scrolled = window.scrollY > 24;
      header.classList.toggle('bg-white/75', scrolled);
      header.classList.toggle('backdrop-blur-md', scrolled);
      header.classList.toggle('shadow-sm', scrolled);
      header.classList.toggle('dark:bg-neutral-950/75', scrolled);
    }
    if (currentRoute === '#/' || currentRoute === '') {
      const ids = ['faq', 'features', 'services', 'about'];
      let next = 'home';
      for (const id of ids) {
        const el = document.getElementById(id);
        if (el && el.getBoundingClientRect().top <= 140) { next = id; break; }
      }
      if (next !== activeSection) { activeSection = next; renderNavbar(); }
    }
  }, { passive: true });

  document.addEventListener('click', (e) => {
    if (openDropdown && !e.target.closest('#vip-navbar-root')) { openDropdown = null; renderNavbar(); }
  });

  document.addEventListener('keydown', (e) => {
    const tag = (e.target?.tagName || '').toLowerCase();
    const isTyping = tag === 'input' || tag === 'textarea' || tag === 'select' || e.target?.isContentEditable;
    if (e.key === 'Escape') {
      if (drawerState.open) closeDrawer();
      if (openDropdown || mobileMenuOpen) { openDropdown = null; mobileMenuOpen = false; renderNavbar(); }
    } else if (e.key === '/' && !isTyping && !e.ctrlKey && !e.metaKey && !e.altKey) {
      const s = document.querySelector('[data-table-filter], form input[name="search"]');
      if (s) { e.preventDefault(); s.focus(); }
    } else if (e.altKey && (e.key === 'n' || e.key === 'N')) {
      const t = document.querySelector('.vip-page-header [data-vip-drawer-trigger]');
      if (t) { e.preventDefault(); t.click(); }
    } else if (e.altKey && (e.key === 's' || e.key === 'S')) {
      const f = document.querySelector('#vip-drawer-panel form');
      if (f) { e.preventDefault(); f.requestSubmit ? f.requestSubmit() : f.submit(); }
    }
  });

  document.addEventListener('DOMContentLoaded', render);
})();




