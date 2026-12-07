import React, { useState, useEffect, useRef } from 'react';
import { Sun, Moon, Menu, X, ChevronDown, LogOut, User } from 'lucide-react';

function ThemeToggle() {
  const [isDark, setIsDark] = useState(() => {
    if (typeof document !== 'undefined') {
      return document.documentElement.classList.contains('dark');
    }
    return false;
  });

  const toggleTheme = () => {
    const nextDark = !isDark;
    setIsDark(nextDark);
    if (nextDark) {
      document.documentElement.classList.add('dark');
      localStorage.setItem('vip_theme', 'dark');
    } else {
      document.documentElement.classList.remove('dark');
      localStorage.setItem('vip_theme', 'light');
    }
  };

  return (
    <button
      type="button"
      onClick={toggleTheme}
      className="inline-flex h-9 w-9 items-center justify-center rounded border border-neutral-200 bg-white text-neutral-700 transition hover:bg-neutral-100 hover:text-neutral-950 dark:border-neutral-700 dark:bg-neutral-900 dark:text-neutral-300 dark:hover:bg-neutral-800 dark:hover:text-white"
      aria-label={isDark ? 'Switch to light mode' : 'Switch to dark mode'}
      title={isDark ? 'Switch to light mode' : 'Switch to dark mode'}
    >
      {isDark ? <Sun className="h-4 w-4 text-white" /> : <Moon className="h-4 w-4 text-neutral-900" />}
    </button>
  );
}

export default function VipNavbar({ config }) {
  const [mobileOpen, setMobileOpen] = useState(false);
  const [openDropdown, setOpenDropdown] = useState(null);
  const [scrolled, setScrolled] = useState(false);
  const [activeSection, setActiveSection] = useState('home');
  const navRef = useRef(null);

  const {
    isAuthenticated,
    userName,
    roles = [],
    currentController = '',
    currentAction = '',
    logoutAction = '/Account/Logout',
    antiForgeryToken = '',
    urls = {}
  } = config || {};

  const isManager = roles.includes('GymManager');
  const isReceptionist = roles.includes('Receptionist');
  const isTrainer = roles.includes('Trainer');
  const isMember = roles.includes('Member');
  const isStaff = isManager || isReceptionist;
  const isLanding = currentController === 'Landing';

  useEffect(() => {
    const handleScroll = () => {
      setScrolled(window.scrollY > 24);

      if (isLanding) {
        const sectionIds = ['faq', 'features', 'services', 'about'];
        let current = 'home';

        for (const id of sectionIds) {
          const el = document.getElementById(id);
          if (el) {
            const rect = el.getBoundingClientRect();
            if (rect.top <= 140) {
              current = id;
              break;
            }
          }
        }
        setActiveSection(current);
      }
    };

    handleScroll();
    window.addEventListener('scroll', handleScroll, { passive: true });
    return () => window.removeEventListener('scroll', handleScroll);
  }, [isLanding]);

  useEffect(() => {
    const handleClickOutside = (e) => {
      if (navRef.current && !navRef.current.contains(e.target)) {
        setOpenDropdown(null);
      }
    };
    const handleEsc = (e) => {
      if (e.key === 'Escape') {
        setOpenDropdown(null);
        setMobileOpen(false);
      }
    };
    document.addEventListener('mousedown', handleClickOutside);
    document.addEventListener('keydown', handleEsc);
    return () => {
      document.removeEventListener('mousedown', handleClickOutside);
      document.removeEventListener('keydown', handleEsc);
    };
  }, []);

  const navLinkClass = (active) =>
    `-mb-px inline-flex h-full items-center border-b-2 px-2.5 text-sm font-medium transition-colors ${
      active
        ? 'border-red-600 font-semibold text-red-600 dark:border-red-500 dark:text-red-400'
        : 'border-transparent text-neutral-500 hover:border-neutral-300 hover:text-neutral-950 dark:text-neutral-400 dark:hover:border-neutral-700 dark:hover:text-white'
    }`;

  const mobileLinkClass = (active) =>
    `border-l-2 px-3 py-2 text-sm font-medium transition-colors ${
      active
        ? 'border-red-600 font-semibold text-red-600 dark:border-red-500 dark:text-red-400'
        : 'border-transparent text-neutral-600 hover:text-neutral-950 dark:text-neutral-400 dark:hover:text-white'
    }`;

  const dropdownItemClass = (active) =>
    `block rounded px-3 py-2 text-sm transition ${
      active
        ? 'bg-red-600 font-semibold text-white'
        : 'text-neutral-700 hover:bg-neutral-100 dark:text-neutral-200 dark:hover:bg-neutral-800'
    }`;

  const isMembersActive = ['Members', 'Subscriptions', 'MembershipPlans', 'Attendance'].includes(currentController);
  const isInventoryActive = currentController === 'Management';
  const isAdminActive = ['Trainers', 'AuditLogs', 'StaffAccounts'].includes(currentController) || (currentController === 'TrainerNotes' && isManager);
  const isDashboardActive = currentController === 'Home' && ['Index', 'Dashboard', 'TrainerDashboard'].includes(currentAction);
  const landingUrl = urls.landing || '/';

  return (
    <header
      ref={navRef}
      className={`fixed top-0 left-0 right-0 z-40 border-b transition-all duration-200 ${
        scrolled
          ? 'border-neutral-200/80 bg-white/75 backdrop-blur-md shadow-sm dark:border-neutral-800/80 dark:bg-neutral-950/75'
          : 'border-neutral-200 bg-white dark:border-neutral-800 dark:bg-neutral-950'
      }`}
    >
      <div className="mx-auto flex h-16 max-w-[1600px] items-center justify-between gap-4 px-4 sm:px-6 lg:px-10">
        <div className="flex h-full items-center gap-7">
          {/* Athletic red VIP logo emblem */}
          <a href={landingUrl} className="inline-flex items-center" aria-label="VIP Home">
            <span className="vip-logo-font inline-flex items-center justify-center rounded bg-red-600 px-3.5 py-1 text-xl leading-none text-white transition hover:bg-red-500">
              VIP
            </span>
          </a>

          {/* Desktop Navigation â€” flush bottom border */}
          <nav className="hidden h-full items-stretch gap-2 lg:flex">
            {!isAuthenticated && (
              <>
                <a href={isLanding ? '#hero' : landingUrl} className={navLinkClass(isLanding && activeSection === 'home')}>
                  Home
                </a>
                <a href={`${landingUrl}#about`} className={navLinkClass(isLanding && activeSection === 'about')}>
                  About
                </a>
                <a href={`${landingUrl}#services`} className={navLinkClass(isLanding && activeSection === 'services')}>
                  Services
                </a>
                <a href={`${landingUrl}#features`} className={navLinkClass(isLanding && activeSection === 'features')}>
                  Features
                </a>
                <a href={`${landingUrl}#faq`} className={navLinkClass(isLanding && activeSection === 'faq')}>
                  FAQ
                </a>
              </>
            )}
            {isAuthenticated && isMember && (
              <>
                <a href={urls.memberPortal || '/MemberPortal'} className={navLinkClass(currentController === 'MemberPortal')}>
                  My Portal
                </a>
                <a href={urls.productQna || '/ProductQna'} className={navLinkClass(currentController === 'ProductQna')}>
                  Product Q&amp;A
                </a>
              </>
            )}
            {isAuthenticated && !isMember && (
              <a href={urls.dashboard || '/Home'} className={navLinkClass(isDashboardActive)}>
                Dashboard
              </a>
            )}

            {isStaff && (
              <>
                <div className="relative flex h-full items-stretch">
                  <button
                    type="button"
                    onClick={() => setOpenDropdown(openDropdown === 'members' ? null : 'members')}
                    className={`${navLinkClass(isMembersActive)} gap-1`}
                  >
                    <span>Members &amp; Plans</span>
                    <ChevronDown className="h-4 w-4 opacity-70" />
                  </button>
                  {openDropdown === 'members' && (
                    <div className="absolute left-0 top-full mt-1.5 w-52 rounded-md border border-neutral-200 bg-white p-1.5 shadow-lg dark:border-neutral-700 dark:bg-neutral-900">
                      <a href={urls.members} className={dropdownItemClass(currentController === 'Members')}>Members</a>
                      <a href={urls.subscriptions} className={dropdownItemClass(currentController === 'Subscriptions')}>Subscriptions</a>
                      <a href={urls.plans} className={dropdownItemClass(currentController === 'MembershipPlans')}>Membership Plans</a>
                      <div className="my-1 border-t border-neutral-100 dark:border-neutral-800" />
                      <a href={urls.attendance} className={dropdownItemClass(currentController === 'Attendance')}>Attendance</a>
                    </div>
                  )}
                </div>

                <div className="relative flex h-full items-stretch">
                  <button
                    type="button"
                    onClick={() => setOpenDropdown(openDropdown === 'inventory' ? null : 'inventory')}
                    className={`${navLinkClass(isInventoryActive)} gap-1`}
                  >
                    <span>Store &amp; Inventory</span>
                    <ChevronDown className="h-4 w-4 opacity-70" />
                  </button>
                  {openDropdown === 'inventory' && (
                    <div className="absolute left-0 top-full mt-1.5 w-48 rounded-md border border-neutral-200 bg-white p-1.5 shadow-lg dark:border-neutral-700 dark:bg-neutral-900">
                      <a href={urls.products} className={dropdownItemClass(currentController === 'Management' && ['Products', 'CreateProduct', 'EditProduct'].includes(currentAction))}>Products</a>
                      <a href={urls.categories} className={dropdownItemClass(currentController === 'Management' && currentAction === 'Categories')}>Categories</a>
                      <a href={urls.inventory} className={dropdownItemClass(currentController === 'Management' && currentAction === 'Inventory')}>Inventory</a>
                      <a href={urls.productQna || '/ProductQna'} className={dropdownItemClass(currentController === 'ProductQna')}>Product Q&amp;A</a>
                    </div>
                  )}
                </div>

                <a href={urls.operations} className={navLinkClass(currentController === 'ManagerOperations')}>
                  Operations
                </a>
                <a href={urls.requests} className={navLinkClass(currentController === 'DeskRequests')}>
                  Requests
                </a>
              </>
            )}

            {isManager && (
              <div className="relative flex h-full items-stretch">
                <button
                  type="button"
                  onClick={() => setOpenDropdown(openDropdown === 'admin' ? null : 'admin')}
                  className={`${navLinkClass(isAdminActive)} gap-1`}
                >
                  <span>Administration</span>
                  <ChevronDown className="h-4 w-4 opacity-70" />
                </button>
                {openDropdown === 'admin' && (
                  <div className="absolute left-0 top-full mt-1.5 w-48 rounded-md border border-neutral-200 bg-white p-1.5 shadow-lg dark:border-neutral-700 dark:bg-neutral-900">
                    <a href={urls.trainers} className={dropdownItemClass(currentController === 'Trainers')}>Trainers</a>
                    <a href={urls.trainerNotes} className={dropdownItemClass(currentController === 'TrainerNotes')}>Trainer Notes</a>
                    <a href={urls.staffAccounts} className={dropdownItemClass(currentController === 'StaffAccounts')}>Staff Accounts</a>
                    <div className="my-1 border-t border-neutral-100 dark:border-neutral-800" />
                    <a href={urls.auditLogs} className={dropdownItemClass(currentController === 'AuditLogs')}>Audit Logs</a>
                  </div>
                )}
              </div>
            )}

            {!isManager && isTrainer && (
              <>
                <a href={urls.trainerNotes} className={navLinkClass(currentController === 'TrainerNotes')}>
                  Trainer Notes
                </a>
                <a href={urls.productQna || '/ProductQna'} className={navLinkClass(currentController === 'ProductQna')}>
                  Product Q&amp;A
                </a>
              </>
            )}
          </nav>
        </div>

        {/* Right Actions â€” uniform h-9 height */}
        <div className="flex items-center gap-2.5">
          <ThemeToggle />

          <div className="hidden items-center gap-2.5 lg:flex">
            {isAuthenticated ? (
              <>
                <span className="inline-flex h-9 items-center gap-1.5 rounded border border-neutral-200 bg-neutral-100 px-3 text-xs font-medium text-neutral-800 dark:border-neutral-800 dark:bg-neutral-900 dark:text-neutral-200">
                  <User className="h-3.5 w-3.5 text-red-600 dark:text-red-400" />
                  {userName}
                </span>
                <form action={logoutAction} method="post" className="m-0">
                  <input type="hidden" name="__RequestVerificationToken" value={antiForgeryToken} />
                  <button type="submit" className="vip-btn-sm vip-btn-outline h-9 px-3.5">
                    <LogOut className="h-3.5 w-3.5" />
                    <span>Logout</span>
                  </button>
                </form>
              </>
            ) : (
              <>
                <a href={urls.login || '/Account/Login'} className="vip-btn-sm vip-btn-outline h-9 px-3.5">
                  Login
                </a>
                <a href={urls.register || '/Account/Register'} className="vip-btn-sm vip-btn-primary h-9 px-3.5">
                  Join VIP
                </a>
              </>
            )}
          </div>

          <button
            type="button"
            onClick={() => setMobileOpen(!mobileOpen)}
            className="inline-flex h-9 w-9 items-center justify-center rounded border border-neutral-200 bg-white text-neutral-800 lg:hidden dark:border-neutral-700 dark:bg-neutral-900 dark:text-neutral-200"
            aria-label="Toggle navigation menu"
          >
            {mobileOpen ? <X className="h-5 w-5" /> : <Menu className="h-5 w-5" />}
          </button>
        </div>
      </div>

      {/* Mobile Menu */}
      {mobileOpen && (
        <div className="border-t border-neutral-200 bg-white px-4 py-4 lg:hidden dark:border-neutral-800 dark:bg-neutral-950">
          <div className="flex flex-col gap-1">
            {!isAuthenticated && (
              <>
                <a href={isLanding ? '#hero' : landingUrl} onClick={() => setMobileOpen(false)} className={mobileLinkClass(isLanding && activeSection === 'home')}>Home</a>
                <a href={`${landingUrl}#about`} onClick={() => setMobileOpen(false)} className={mobileLinkClass(isLanding && activeSection === 'about')}>About</a>
                <a href={`${landingUrl}#services`} onClick={() => setMobileOpen(false)} className={mobileLinkClass(isLanding && activeSection === 'services')}>Services</a>
                <a href={`${landingUrl}#features`} onClick={() => setMobileOpen(false)} className={mobileLinkClass(isLanding && activeSection === 'features')}>Features</a>
                <a href={`${landingUrl}#faq`} onClick={() => setMobileOpen(false)} className={mobileLinkClass(isLanding && activeSection === 'faq')}>FAQ</a>
              </>
            )}
            {isAuthenticated && isMember && (
              <a href={urls.memberPortal || '/MemberPortal'} className={mobileLinkClass(currentController === 'MemberPortal')}>My Portal</a>
            )}
            {isAuthenticated && !isMember && (
              <a href={urls.dashboard || '/Home'} className={mobileLinkClass(isDashboardActive)}>Dashboard</a>
            )}

            {isStaff && (
              <>
                <div className="mt-2 px-3 text-xs font-semibold uppercase tracking-wider text-neutral-400">Members &amp; Plans</div>
                <a href={urls.members} className={mobileLinkClass(currentController === 'Members')}>Members</a>
                <a href={urls.subscriptions} className={mobileLinkClass(currentController === 'Subscriptions')}>Subscriptions</a>
                <a href={urls.plans} className={mobileLinkClass(currentController === 'MembershipPlans')}>Membership Plans</a>
                <a href={urls.attendance} className={mobileLinkClass(currentController === 'Attendance')}>Attendance</a>

                <div className="mt-2 px-3 text-xs font-semibold uppercase tracking-wider text-neutral-400">Store &amp; Inventory</div>
                <a href={urls.products} className={mobileLinkClass(currentController === 'Management' && ['Products', 'CreateProduct', 'EditProduct'].includes(currentAction))}>Products</a>
                <a href={urls.categories} className={mobileLinkClass(currentController === 'Management' && currentAction === 'Categories')}>Categories</a>
                <a href={urls.inventory} className={mobileLinkClass(currentController === 'Management' && currentAction === 'Inventory')}>Inventory</a>
                <a href={urls.productQna || '/ProductQna'} className={mobileLinkClass(currentController === 'ProductQna')}>Product Q&amp;A</a>
                <a href={urls.operations} className={mobileLinkClass(currentController === 'ManagerOperations')}>Operations</a>
                <a href={urls.requests} className={mobileLinkClass(currentController === 'DeskRequests')}>Requests</a>
              </>
            )}

            {isManager && (
              <>
                <div className="mt-2 px-3 text-xs font-semibold uppercase tracking-wider text-neutral-400">Administration</div>
                <a href={urls.trainers} className={mobileLinkClass(currentController === 'Trainers')}>Trainers</a>
                <a href={urls.trainerNotes} className={mobileLinkClass(currentController === 'TrainerNotes')}>Trainer Notes</a>
                <a href={urls.staffAccounts} className={mobileLinkClass(currentController === 'StaffAccounts')}>Staff Accounts</a>
                <a href={urls.auditLogs} className={mobileLinkClass(currentController === 'AuditLogs')}>Audit Logs</a>
              </>
            )}

            {!isManager && isTrainer && (
              <>
                <a href={urls.trainerNotes} className={mobileLinkClass(currentController === 'TrainerNotes')}>Trainer Notes</a>
                <a href={urls.productQna || '/ProductQna'} className={mobileLinkClass(currentController === 'ProductQna')}>Product Q&amp;A</a>
              </>
            )}
          </div>

          <div className="mt-4 border-t border-neutral-200 pt-4 dark:border-neutral-800">
            {isAuthenticated ? (
              <div className="flex items-center justify-between gap-3">
                <span className="inline-flex items-center gap-1.5 text-sm font-medium text-neutral-700 dark:text-neutral-300">
                  <User className="h-4 w-4 text-red-600 dark:text-red-400" />
                  {userName}
                </span>
                <form action={logoutAction} method="post" className="m-0">
                  <input type="hidden" name="__RequestVerificationToken" value={antiForgeryToken} />
                  <button type="submit" className="vip-btn-sm vip-btn-outline h-9">
                    <LogOut className="h-3.5 w-3.5" />
                    <span>Logout</span>
                  </button>
                </form>
              </div>
            ) : (
              <div className="grid grid-cols-2 gap-2">
                <a href={urls.login || '/Account/Login'} className="vip-btn vip-btn-outline text-center">Login</a>
                <a href={urls.register || '/Account/Register'} className="vip-btn vip-btn-primary text-center">Join VIP</a>
              </div>
            )}
          </div>
        </div>
      )}
    </header>
  );
}



