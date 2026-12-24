(() => {
    "use strict";

    const gallery = document.querySelector(".gallery");
    const viewer = document.querySelector(".picture-viewer");
    const pins = Array.from(gallery.children);
    const row = 4;
    const gap = 20;

    function paper(ink) {
        const [r, g, b] = ink.slice(1).match(/../g).map(hex => parseInt(hex, 16));
        return .299 * r + .587 * g + .114 * b < 120 ? "#edf2fa" : "#0b111a";
    }

    function prepare(pin) {
        const box = pin.querySelector(".pin-art");
        if (!box) return;
        const ink = box.style.getPropertyValue("--ink").trim();
        const background = paper(ink);
        box.style.setProperty("--paper", background);
        const button = box.querySelector("button");
        button.hidden = false;
        button.addEventListener("click", () => {
            viewer.querySelector("h2").textContent = pin.querySelector("h2").textContent;
            viewer.style.setProperty("--ink", ink);
            viewer.style.setProperty("--paper", background);
            viewer.querySelector("code").textContent = box.querySelector("code").textContent;
            viewer.showModal();
            resizeViewer();
            viewer.querySelector("pre").scrollTo(0, 0);
        });
    }

    function resizeViewer() {
        if (!viewer.open) return;
        const code = viewer.querySelector("code");
        code.style.fontSize = "16px";
        const scale = Math.min(5, (viewer.clientWidth - 68) / Math.max(1, code.offsetWidth),
            (window.innerHeight * .68 - 68) / Math.max(1, code.offsetHeight));
        code.style.fontSize = Math.max(16, Math.floor(16 * scale)) + "px";
    }

    window.addEventListener("resize", resizeViewer);

    function layout() {
        // Сначала измеряем все рисунки, затем меняем высоту карточек.
        const sizes = pins.map(pin => {
            const box = pin.querySelector(".pin-art");
            if (!box) return null;
            const pre = box.querySelector("pre");
            const width = box.clientWidth;
            const ratio = pre.offsetHeight / Math.max(1, pre.offsetWidth);
            const height = Math.round(Math.min(420, Math.max(160, width * ratio)));
            const scale = Math.min(3.2, .82 * width / Math.max(1, pre.offsetWidth),
                .8 * height / Math.max(1, pre.offsetHeight));
            return { box, height, scale };
        });
        for (const size of sizes) {
            if (!size) continue;
            size.box.style.height = size.height + "px";
            size.box.style.setProperty("--fit", size.scale);
        }
        const spans = pins.map(pin => Math.ceil((pin.offsetHeight + gap) / row));
        pins.forEach((pin, index) => pin.style.gridRowEnd = "span " + spans[index]);
    }

    pins.forEach(prepare);
    gallery.classList.add("packed");
    let lastWidth = 0;
    const observer = new ResizeObserver(([entry]) => {
        if (entry.contentRect.width === lastWidth) return;
        lastWidth = entry.contentRect.width;
        layout();
    });
    observer.observe(gallery);
    document.fonts.ready.then(layout);
})();
