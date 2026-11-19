const navToggle = document.querySelector('.nav-toggle');
const siteNav = document.getElementById('site-nav');

if (navToggle && siteNav) {
    navToggle.addEventListener('click', () => {
        const isOpen = siteNav.classList.toggle('open');
        navToggle.classList.toggle('open', isOpen);
        navToggle.setAttribute('aria-expanded', isOpen);
        navToggle.setAttribute('aria-label', isOpen ? navToggle.dataset.closeLabel : navToggle.dataset.openLabel);
    });
}

// ===== Cookie consent =====
const CONSENT_COOKIE = 'cookie_consent';
const cookieBanner = document.getElementById('cookie-banner');

function getConsent() {
    const match = document.cookie.match(/(?:^|; )cookie_consent=([^;]*)/);
    return match ? decodeURIComponent(match[1]) : null;
}

function setConsent(value) {
    const oneYear = 60 * 60 * 24 * 365;
    document.cookie = `${CONSENT_COOKIE}=${value}; max-age=${oneYear}; path=/; SameSite=Lax`;
}

function loadMaps() {
    document.querySelectorAll('.map[data-map-src]').forEach(map => {
        const iframe = document.createElement('iframe');
        iframe.src = map.dataset.mapSrc;
        iframe.title = map.dataset.mapTitle || 'Karta';
        iframe.loading = 'lazy';
        iframe.referrerPolicy = 'no-referrer-when-downgrade';
        iframe.allowFullscreen = true;

        map.innerHTML = '';
        map.appendChild(iframe);
        map.removeAttribute('data-map-src');
    });
}

function applyConsent() {
    if (getConsent() === 'all') {
        loadMaps();
    }
}

// Visa bannern om besökaren inte har valt än
if (cookieBanner && !getConsent()) {
    cookieBanner.hidden = false;
}

document.addEventListener('click', event => {
    // Knapparna "Endast nödvändiga" / "Godkänn alla" (även knappen på kartan)
    const consentButton = event.target.closest('[data-consent]');
    if (consentButton) {
        setConsent(consentButton.dataset.consent);
        if (cookieBanner) cookieBanner.hidden = true;
        applyConsent();
    }

    // Länken "Cookie-inställningar" i footern
    if (event.target.closest('[data-open-cookie-settings]') && cookieBanner) {
        cookieBanner.hidden = false;
    }
});

applyConsent();