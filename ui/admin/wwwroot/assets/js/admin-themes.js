!function (factory) {
    "function" == typeof define && define.amd ? define(factory) : factory();
}(function () {
    "use strict";

    const defaults = {
        theme: "light",
        "theme-base": "gray",
        "theme-font": "sans-serif",
        "theme-primary": "blue",
        "theme-radius": "1"
    };

    const query = new Proxy(new URLSearchParams(window.location.search), {
        get: (searchParams, key) => searchParams.get(key)
    });

    function applySetting(key, value) {
        localStorage.setItem("mctadmin-" + key, value);
        if (value !== defaults[key]) {
            document.documentElement.setAttribute("data-bs-" + key, value);
        } else {
            document.documentElement.removeAttribute("data-bs-" + key);
        }
    }

    function getSetting(key) {
        return query[key] || localStorage.getItem("mctadmin-" + key) || defaults[key];
    }

    function updateThemeToggleVisibility() {
        const activeTheme = localStorage.getItem("mctadmin-theme") || defaults.theme;

        document.querySelectorAll(".hide-theme-dark").forEach((element) => {
            element.classList.toggle("d-none", activeTheme === "dark");
        });

        document.querySelectorAll(".hide-theme-light").forEach((element) => {
            element.classList.toggle("d-none", activeTheme !== "dark");
        });
    }

    for (const key in defaults) {
        applySetting(key, getSetting(key));
    }

    document.querySelectorAll(".hide-theme-dark").forEach((element) => {
        element.addEventListener("click", (event) => {
            event.preventDefault();
            applySetting("theme", "dark");
            updateThemeToggleVisibility();
        });
    });

    document.querySelectorAll(".hide-theme-light").forEach((element) => {
        element.addEventListener("click", (event) => {
            event.preventDefault();
            applySetting("theme", "light");
            updateThemeToggleVisibility();
        });
    });

    updateThemeToggleVisibility();
});

