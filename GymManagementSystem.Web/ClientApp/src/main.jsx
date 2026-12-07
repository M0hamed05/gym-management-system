import React from 'react';
import { createRoot } from 'react-dom/client';
import './app.css';
import VipNavbar from './components/VipNavbar';
import VipFooter from './components/VipFooter';

function mountToast(alertEl) {
  if (!alertEl || alertEl.getAttribute('data-toast-mounted') === 'true') return;

  let container = document.querySelector('.vip-toast-container');
  if (!container) {
    container = document.createElement('div');
    container.className = 'vip-toast-container';
    document.body.appendChild(container);
  }

  alertEl.setAttribute('data-toast-mounted', 'true');
  alertEl.classList.add('vip-toast-item');
  container.appendChild(alertEl);

  const dismiss = () => {
    alertEl.style.opacity = '0';
    alertEl.style.transform = 'translateY(8px)';
    setTimeout(() => {
      alertEl.remove();
      if (container && container.children.length === 0) {
        container.remove();
      }
    }, 250);
  };

  const closeBtn = alertEl.querySelector('[data-dismiss-alert]');
  if (closeBtn) {
    closeBtn.addEventListener('click', dismiss);
  }

  setTimeout(dismiss, 2000);
}

function initPasswordToggles(root = document) {
  root.querySelectorAll('[data-toggle-password]').forEach((btn) => {
    if (btn.dataset.pwWired === '1') return;
    btn.dataset.pwWired = '1';
    btn.addEventListener('click', () => {
      const targetId = btn.getAttribute('data-toggle-password');
      const input = document.getElementById(targetId) || root.querySelector(`#${CSS.escape(targetId)}`);
      if (!input) return;
      const showText = input.type === 'password';
      input.type = showText ? 'text' : 'password';

      const eyeShow = btn.querySelector('[data-eye-show]');
      const eyeHide = btn.querySelector('[data-eye-hide]');
      if (eyeShow && eyeHide) {
        eyeShow.classList.toggle('hidden', showText);
        eyeHide.classList.toggle('hidden', !showText);
      }
      btn.setAttribute('aria-label', showText ? 'Hide password' : 'Show password');
      btn.setAttribute('title', showText ? 'Hide password' : 'Show password');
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

  if (input.parentElement) {
    const wrap = document.createElement('div');
    wrap.className = 'flex flex-1 flex-col gap-2 sm:flex-row sm:items-center';
    input.parentElement.insertBefore(wrap, input);
    wrap.appendChild(input);
    wrap.appendChild(selectWrap);
  }

  const applyFilter = () => {
    const query = input.value.trim().toLowerCase();
    const colIdx = parseInt(select.value, 10);

    table.querySelectorAll('tbody tr').forEach((row) => {
      if (row.hasAttribute('data-empty-row')) return;
      let text = '';
      if (colIdx >= 0 && row.children[colIdx]) {
        text = row.children[colIdx].textContent.toLowerCase();
      } else {
        text = row.textContent.toLowerCase();
      }
      row.style.display = text.includes(query) ? '' : 'none';
    });
  };

  input.addEventListener('input', applyFilter);
  select.addEventListener('change', applyFilter);
}

function initTableFilters(root = document) {
  root.querySelectorAll('[data-table-filter]').forEach((input) => {
    const selector = input.getAttribute('data-table-filter');
    const table = root.querySelector(selector) || document.querySelector(selector);
    if (table) attachColumnFilter(input, table);
  });

  root.querySelectorAll('form input[name="search"]').forEach((input) => {
    if (input.hasAttribute('data-table-filter')) return;
    const table = root.querySelector('.vip-table') || document.querySelector('.vip-table');
    if (table) attachColumnFilter(input, table);
  });
}

function initPlanTypeToggle(root) {
  const planType = root.querySelector('#planType');
  const durationGroup = root.querySelector('#durationGroup');
  const sessionsGroup = root.querySelector('#sessionsGroup');
  if (!planType || !durationGroup || !sessionsGroup) return;

  const updatePlanFields = () => {
    const type = planType.value;
    durationGroup.style.display = type === '0' || type === '2' ? '' : 'none';
    sessionsGroup.style.display = type === '1' || type === '2' ? '' : 'none';
  };

  planType.addEventListener('change', updatePlanFields);
  updatePlanFields();
}

function initTabs(root = document) {
  root.querySelectorAll('[data-vip-tabs]').forEach((tabContainer) => {
    if (tabContainer.dataset.tabsWired === '1') return;
    tabContainer.dataset.tabsWired = '1';

    const storageKey = 'vip_active_tab_' + tabContainer.getAttribute('data-vip-tabs');
    const buttons = Array.from(tabContainer.querySelectorAll('[data-tab-target]'));
    const panels = Array.from(root.querySelectorAll('[data-tab-panel]'));

    const activateTab = (targetId) => {
      buttons.forEach((btn) => {
        const active = btn.getAttribute('data-tab-target') === targetId;
        btn.setAttribute('aria-selected', active ? 'true' : 'false');
        btn.classList.toggle('bg-red-600', active);
        btn.classList.toggle('text-white', active);
        btn.classList.toggle('shadow-xs', active);
        btn.classList.toggle('text-neutral-600', !active);
        btn.classList.toggle('dark:text-neutral-300', !active);
        btn.classList.toggle('hover:bg-neutral-100', !active);
        btn.classList.toggle('dark:hover:bg-neutral-800', !active);
      });

      panels.forEach((panel) => {
        const match = panel.getAttribute('data-tab-panel') === targetId;
        panel.classList.toggle('hidden', !match);
      });
    };

    const urlParams = new URLSearchParams(window.location.search);
    let initialTarget = buttons[0]?.getAttribute('data-tab-target');

    if (urlParams.has('memberId') && urlParams.get('memberId')) {
      initialTarget = 'tab-member-records';
    } else if (urlParams.has('from') || urlParams.has('to')) {
      initialTarget = 'tab-financials';
    } else {
      const saved = sessionStorage.getItem(storageKey);
      if (saved && buttons.some((b) => b.getAttribute('data-tab-target') === saved)) {
        initialTarget = saved;
      }
    }

    if (initialTarget) activateTab(initialTarget);

    buttons.forEach((btn) => {
      btn.addEventListener('click', () => {
        const target = btn.getAttribute('data-tab-target');
        if (target) {
          activateTab(target);
          sessionStorage.setItem(storageKey, target);
        }
      });
    });
  });
}

// Reusable Right-Side Push Panel (Side Drawer)
function initPushDrawer() {
  const mainEl = document.querySelector('main');
  if (!mainEl) return;

  let activeTrigger = null;
  let activeUrl = null;
  let shellEl = null;
  let drawerMainEl = null;
  let backdropEl = null;
  let panelEl = null;

  const restoreTrigger = (btn) => {
    if (!btn) return;
    if (btn.dataset.origText !== undefined) {
      btn.textContent = btn.dataset.origText;
    }
    if (btn.dataset.origClass !== undefined) {
      btn.className = btn.dataset.origClass;
    }
  };

  const setTriggerToClose = (btn) => {
    if (!btn) return;
    if (btn.dataset.origText === undefined) {
      btn.dataset.origText = btn.textContent.trim();
    }
    if (btn.dataset.origClass === undefined) {
      btn.dataset.origClass = btn.className;
    }
    btn.textContent = 'Close';
    btn.className = btn.className
      .replace(/\bvip-btn-primary\b/g, 'vip-btn-outline')
      .replace(/\bvip-btn-dark\b/g, 'vip-btn-outline');
  };

  const ensureShell = () => {
    if (shellEl && document.body.contains(shellEl)) return;
    shellEl = document.createElement('div');
    shellEl.className = 'vip-drawer-shell';

    drawerMainEl = document.createElement('div');
    drawerMainEl.className = 'vip-drawer-main';

    while (mainEl.firstChild) {
      drawerMainEl.appendChild(mainEl.firstChild);
    }
    shellEl.appendChild(drawerMainEl);
    mainEl.appendChild(shellEl);
  };

  const closeDrawer = () => {
    if (backdropEl) {
      backdropEl.remove();
      backdropEl = null;
    }
    if (panelEl) {
      panelEl.remove();
      panelEl = null;
    }
    restoreTrigger(activeTrigger);
    activeTrigger = null;
    activeUrl = null;
  };

  const renderDrawerHtml = (htmlText, fallbackTitle) => {
    const parser = new DOMParser();
    const doc = parser.parseFromString(htmlText, 'text/html');
    const docMain = doc.querySelector('main') || doc.body;
    const titleEl = docMain.querySelector('.vip-page-title');
    const titleText = fallbackTitle || titleEl?.textContent.trim() || 'Details';

    // Remove redundant page header inside drawer so drawer header is clean
    const header = docMain.querySelector('.vip-page-header');
    if (header) header.remove();

    // Collect alerts if any inside loaded doc
    docMain.querySelectorAll('[data-alert]').forEach((a) => {
      mountToast(a.cloneNode(true));
      a.remove();
    });

    const bodyEl = panelEl.querySelector('.vip-drawer-body');
    const headerTitleEl = panelEl.querySelector('.vip-drawer-title');
    if (headerTitleEl) headerTitleEl.textContent = titleText;

    bodyEl.innerHTML = '';
    const wrapper = document.createElement('div');
    wrapper.className = 'space-y-4';
    while (docMain.firstChild) {
      wrapper.appendChild(docMain.firstChild);
    }

    // Remove nested outer card padding duplication if single vip-card
    bodyEl.appendChild(wrapper);

    initPasswordToggles(bodyEl);
    initPlanTypeToggle(bodyEl);

    if (window.jQuery && window.jQuery.validator && window.jQuery.validator.unobtrusive) {
      window.jQuery.validator.unobtrusive.parse(bodyEl);
    }

    // Wire "Cancel" or "Back to ..." links inside drawer to close drawer
    bodyEl.querySelectorAll('a.vip-btn, a.vip-btn-outline').forEach((link) => {
      const txt = link.textContent.trim().toLowerCase();
      if (txt === 'cancel' || txt.startsWith('back to')) {
        link.addEventListener('click', (e) => {
          e.preventDefault();
          closeDrawer();
        });
      }
    });

    // Intercept form submission inside drawer
    bodyEl.querySelectorAll('form').forEach((form) => {
      form.addEventListener('submit', async (e) => {
        e.preventDefault();

        if (window.jQuery && typeof window.jQuery(form).valid === 'function') {
          if (!window.jQuery(form).valid()) return;
        }

        const submitBtn = form.querySelector('button[type="submit"], input[type="submit"]');
        if (submitBtn) submitBtn.disabled = true;

        try {
          const actionUrl = form.getAttribute('action') || activeUrl;
          const resp = await fetch(actionUrl, {
            method: (form.getAttribute('method') || 'post').toUpperCase(),
            body: new FormData(form),
            credentials: 'same-origin'
          });
          const respHtml = await resp.text();
          const respDoc = new DOMParser().parseFromString(respHtml, 'text/html');
          const respMain = respDoc.querySelector('main') || respDoc.body;

          const hasErrors =
            respMain.querySelector('.field-validation-error:not(:empty)') ||
            respMain.querySelector('.validation-summary-errors');

          const stayedOnForm = respMain.querySelector('form') && !respMain.querySelector('.vip-table');

          if (hasErrors || (stayedOnForm && resp.url === actionUrl)) {
            renderDrawerHtml(respHtml, titleText);
            return;
          }

          // Success: close drawer and sync main table/content immediately
          closeDrawer();

          // Mount any TempData feedback toast from the response
          respMain.querySelectorAll('[data-alert]').forEach((a) => {
            mountToast(a.cloneNode(true));
            a.remove();
          });

          if (drawerMainEl) {
            drawerMainEl.innerHTML = '';
            while (respMain.firstChild) {
              drawerMainEl.appendChild(respMain.firstChild);
            }
            initTableFilters(drawerMainEl);
            initTabs(drawerMainEl);
          }
        } catch {
          if (submitBtn) submitBtn.disabled = false;
        }
      });
    });
  };

  const openDrawer = async (trigger, url, title) => {
    ensureShell();

    if (activeTrigger === trigger && panelEl) {
      closeDrawer();
      return;
    }

    restoreTrigger(activeTrigger);
    activeTrigger = trigger;
    activeUrl = url;
    setTriggerToClose(trigger);

    if (!backdropEl) {
      backdropEl = document.createElement('div');
      backdropEl.className = 'vip-drawer-backdrop';
      backdropEl.addEventListener('click', closeDrawer);
      shellEl.appendChild(backdropEl);
    }

    if (!panelEl) {
      panelEl = document.createElement('aside');
      panelEl.className = 'vip-drawer-panel';
      panelEl.innerHTML = `
        <div class="flex items-center justify-between border-b border-neutral-200 px-5 py-3.5 dark:border-neutral-800">
          <h2 class="vip-drawer-title text-base font-bold text-neutral-950 dark:text-white"></h2>
          <button type="button" data-drawer-close class="inline-flex h-8 w-8 items-center justify-center rounded border border-neutral-200 text-neutral-600 transition hover:bg-neutral-100 hover:text-neutral-950 dark:border-neutral-700 dark:text-neutral-300 dark:hover:bg-neutral-800 dark:hover:text-white" aria-label="Close panel">
            &times;
          </button>
        </div>
        <div class="vip-drawer-body flex-1 overflow-y-auto p-5">
          <div class="py-10 text-center text-sm text-neutral-500 dark:text-neutral-400">Loading...</div>
        </div>
      `;
      panelEl.querySelector('[data-drawer-close]').addEventListener('click', closeDrawer);
      shellEl.appendChild(panelEl);
    } else {
      panelEl.querySelector('.vip-drawer-body').innerHTML =
        '<div class="py-10 text-center text-sm text-neutral-500 dark:text-neutral-400">Loading...</div>';
    }

    try {
      const resp = await fetch(url, { credentials: 'same-origin' });
      const html = await resp.text();
      renderDrawerHtml(html, title);
    } catch {
      panelEl.querySelector('.vip-drawer-body').innerHTML =
        '<div class="vip-alert-danger">Failed to load form. Please try again.</div>';
    }
  };

  // Event delegation so re-synced tables automatically keep drawer triggers working
  document.addEventListener('click', (e) => {
    const trigger = e.target.closest('[data-vip-drawer-trigger]');
    if (!trigger) return;
    if (e.metaKey || e.ctrlKey || e.shiftKey || e.altKey) return;
    const href = trigger.getAttribute('href');
    if (!href) return;
    e.preventDefault();
    const title = trigger.getAttribute('data-drawer-title') || trigger.textContent.trim();
    openDrawer(trigger, href, title);
  });

  document.addEventListener('keydown', (e) => {
    if (e.key === 'Escape' && panelEl) {
      closeDrawer();
    }
  });
}

document.addEventListener('DOMContentLoaded', () => {
  // Mount React Navbar
  const navRoot = document.getElementById('vip-navbar-root');
  let sharedConfig = {};
  if (navRoot) {
    try {
      sharedConfig = JSON.parse(navRoot.getAttribute('data-config') || '{}');
    } catch {
      sharedConfig = {};
    }
    createRoot(navRoot).render(<VipNavbar config={sharedConfig} />);
  }

  // Mount React Footer
  const footerRoot = document.getElementById('vip-footer-root');
  if (footerRoot) {
    const privacyUrl = footerRoot.getAttribute('data-privacy-url') || '/Home/Privacy';
    createRoot(footerRoot).render(<VipFooter config={sharedConfig} privacyUrl={privacyUrl} />);
  }

  // Mount any server-rendered TempData alerts into bottom-left 2s toast stack
  document.querySelectorAll('[data-alert]').forEach(mountToast);

  initPasswordToggles(document);
  initTableFilters(document);
  initTabs(document);
  initPushDrawer();

  // Global keyboard shortcuts: '/' focuses search, 'Alt+N' opens new drawer, 'Alt+S' submits drawer form
  document.addEventListener('keydown', (e) => {
    const tag = (e.target?.tagName || '').toLowerCase();
    const isTyping = tag === 'input' || tag === 'textarea' || tag === 'select' || e.target?.isContentEditable;

    if (e.key === '/' && !isTyping && !e.ctrlKey && !e.metaKey && !e.altKey) {
      const searchInput = document.querySelector('[data-table-filter], form input[name="search"]');
      if (searchInput) {
        e.preventDefault();
        searchInput.focus();
        searchInput.select?.();
      }
    } else if (e.altKey && (e.key === 'n' || e.key === 'N')) {
      const primaryTrigger = document.querySelector('.vip-page-header [data-vip-drawer-trigger]');
      if (primaryTrigger) {
        e.preventDefault();
        primaryTrigger.click();
      }
    } else if (e.altKey && (e.key === 's' || e.key === 'S')) {
      const drawerForm = document.querySelector('.vip-drawer-panel form');
      if (drawerForm) {
        e.preventDefault();
        drawerForm.requestSubmit ? drawerForm.requestSubmit() : drawerForm.submit();
      }
    }
  });
});
