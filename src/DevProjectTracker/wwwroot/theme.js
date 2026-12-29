(function () {
    'use strict';

    const storageKey = 'dev-project-tracker-theme';
    const darkQuery = window.matchMedia('(prefers-color-scheme: dark)');

    function getStoredTheme() {
        try {
            const theme = window.localStorage.getItem(storageKey);
            return theme === 'light' || theme === 'dark' ? theme : null;
        } catch {
            return null;
        }
    }

    function storeTheme(theme) {
        try {
            window.localStorage.setItem(storageKey, theme);
        } catch {
            // The theme still applies for this page if storage is unavailable.
        }
    }

    function getPreferredTheme() {
        return getStoredTheme() ?? (darkQuery.matches ? 'dark' : 'light');
    }

    function applyTheme(theme) {
        document.documentElement.setAttribute('data-bs-theme', theme);
    }

    applyTheme(getPreferredTheme());

    document.addEventListener('click', function (event) {
        if (!(event.target instanceof Element)) {
            return;
        }

        const toggle = event.target.closest('[data-theme-toggle]');
        if (!toggle) {
            return;
        }

        const currentTheme = document.documentElement.getAttribute('data-bs-theme') === 'dark'
            ? 'dark'
            : 'light';
        const nextTheme = currentTheme === 'dark' ? 'light' : 'dark';
        storeTheme(nextTheme);
        applyTheme(nextTheme);
    });

    darkQuery.addEventListener('change', function (event) {
        if (getStoredTheme() === null) {
            applyTheme(event.matches ? 'dark' : 'light');
        }
    });
})();
