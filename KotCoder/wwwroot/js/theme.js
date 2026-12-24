(() => {
    "use strict";

    const key = "kotcoder.theme";
    const root = document.documentElement;
    let button;

    function apply(theme) {
        const light = theme === "light";
        root.dataset.theme = light ? "light" : "dark";
        if (button) {
            button.title = light ? "Включить тёмную тему" : "Включить светлую тему";
            button.setAttribute("aria-label", button.title);
        }
    }

    function restore() {
        try {
            apply(localStorage.getItem(key));
        } catch {
            apply(root.dataset.theme);
        }
    }

    // Читаем выбор до загрузки стилей, чтобы при переходе не мигала тёмная тема.
    restore();
    document.addEventListener("DOMContentLoaded", () => {
        button = document.getElementById("theme-toggle");
        apply(root.dataset.theme);
        button.hidden = false;
        button.addEventListener("click", () => {
            const theme = root.dataset.theme === "light" ? "dark" : "light";
            if (document.startViewTransition && !matchMedia("(prefers-reduced-motion: reduce)").matches) {
                document.startViewTransition(() => apply(theme));
            } else {
                apply(theme);
            }
            try {
                localStorage.setItem(key, theme);
            } catch {
                // Если хранилище недоступно, тема действует до ухода со страницы.
            }
        });

        // Подбираем фон под цвет рисунка, сам цвет не меняем.
        for (const pre of document.querySelectorAll("pre[data-ink]")) {
            const [r, g, b] = pre.dataset.ink.slice(1).match(/../g).map(hex => parseInt(hex, 16));
            pre.classList.toggle("dark-ink", .299 * r + .587 * g + .114 * b < 120);
        }
    });

    window.addEventListener("storage", event => {
        if (event.key === key || event.key === null) restore();
    });
    window.addEventListener("pageshow", event => {
        if (event.persisted) restore();
    });
})();
