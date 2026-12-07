import React from 'react';

export default function VipFooter({ config = {}, privacyUrl = '/Home/Privacy' }) {
  const { isAuthenticated, roles = [], urls = {} } = config || {};
  const landingUrl = urls.landing || '/';
  const isMember = roles.includes('Member');
  const resolvedPrivacy = urls.privacy || privacyUrl;

  return (
    <footer className="mt-auto border-t border-neutral-200 bg-white text-neutral-600 dark:border-neutral-800 dark:bg-neutral-950 dark:text-neutral-400">
      <div className="mx-auto max-w-[1600px] px-4 py-12 sm:px-6 lg:px-10">
        <div className="grid gap-10 md:grid-cols-4">
          {/* Brand summary */}
          <div className="md:col-span-2">
            <a href={landingUrl} className="inline-flex items-center" aria-label="VIP Home">
              <span className="vip-logo-font inline-flex items-center justify-center rounded bg-red-600 px-3.5 py-1 text-xl leading-none text-white">
                VIP
              </span>
            </a>
            <p className="mt-4 max-w-md text-sm leading-relaxed text-neutral-600 dark:text-neutral-400">
              Focused strength training, personal coaching, barcode check-ins, InBody progress tracking, and a transparent member experience—built for calm, clutter-free daily training.
            </p>
          </div>

          {/* Explore Links */}
          <div>
            <h3 className="text-xs font-bold uppercase tracking-wider text-neutral-950 dark:text-white">
              Explore
            </h3>
            <ul className="mt-4 space-y-2.5 text-sm">
              <li>
                <a href={`${landingUrl}#about`} className="transition hover:text-neutral-950 dark:hover:text-white">
                  About VIP
                </a>
              </li>
              <li>
                <a href={`${landingUrl}#services`} className="transition hover:text-neutral-950 dark:hover:text-white">
                  Services
                </a>
              </li>
              <li>
                <a href={`${landingUrl}#features`} className="transition hover:text-neutral-950 dark:hover:text-white">
                  Features &amp; Why VIP
                </a>
              </li>
              <li>
                <a href={`${landingUrl}#faq`} className="transition hover:text-neutral-950 dark:hover:text-white">
                  FAQ
                </a>
              </li>
            </ul>
          </div>

          {/* Access & Policy */}
          <div>
            <h3 className="text-xs font-bold uppercase tracking-wider text-neutral-950 dark:text-white">
              Account &amp; Info
            </h3>
            <ul className="mt-4 space-y-2.5 text-sm">
              {isAuthenticated ? (
                <li>
                  <a
                    href={isMember ? (urls.memberPortal || '/MemberPortal') : (urls.dashboard || '/Home')}
                    className="transition hover:text-neutral-950 dark:hover:text-white"
                  >
                    {isMember ? 'My Member Portal' : 'Dashboard'}
                  </a>
                </li>
              ) : (
                <>
                  <li>
                    <a href={urls.register || '/Account/Register'} className="transition hover:text-neutral-950 dark:hover:text-white">
                      Join VIP
                    </a>
                  </li>
                  <li>
                    <a href={urls.login || '/Account/Login'} className="transition hover:text-neutral-950 dark:hover:text-white">
                      Member Login
                    </a>
                  </li>
                </>
              )}
              <li>
                <a href={resolvedPrivacy} className="transition hover:text-neutral-950 dark:hover:text-white">
                  Privacy Policy
                </a>
              </li>
            </ul>
          </div>
        </div>

        <div className="mt-10 flex flex-wrap items-center justify-between gap-4 border-t border-neutral-200 pt-6 text-xs text-neutral-500 dark:border-neutral-800 dark:text-neutral-500">
          <p>&copy; 2026 <strong className="font-semibold text-neutral-800 dark:text-neutral-200">VIP Gym</strong>. All rights reserved.</p>
          <p>Cash-only desk payments &bull; Barcode check-in &bull; Daily data backups</p>
        </div>
      </div>
    </footer>
  );
}
