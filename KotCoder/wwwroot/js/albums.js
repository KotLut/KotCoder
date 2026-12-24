(() => {
    "use strict";

    const resize = new ResizeObserver(entries => {
        for (const { target, contentRect } of entries) {
            const pre = target.querySelector("pre");
            const scale = Math.min(3, .88 * contentRect.width / Math.max(1, pre.offsetWidth),
                .84 * contentRect.height / Math.max(1, pre.offsetHeight));
            pre.style.setProperty("--fit", scale);
        }
    });
    document.querySelectorAll(".print .portrait").forEach(box => resize.observe(box));

    for (const volume of document.querySelectorAll(".volume")) {
        const stage = volume.querySelector(".book-stage");
        const count = Number(volume.dataset.count);
        // У тяжёлых альбомов толще блок страниц, меньше наклон и медленнее подъём.
        const weight = count / (count + 10);
        const swing = 1 - .72 * weight;
        volume.style.setProperty("--depth", Math.round(5 + 13 * weight) + "px");
        volume.style.setProperty("--lift", -(4 + 11 * swing) + "px");
        volume.style.setProperty("--speed", (.28 + .42 * weight) + "s");

        stage.addEventListener("pointermove", event => {
            if (event.pointerType === "touch") return;
            const rect = stage.getBoundingClientRect();
            const x = (event.clientX - rect.left) / rect.width * 2 - 1;
            const y = (event.clientY - rect.top) / rect.height * 2 - 1;
            stage.style.setProperty("--pitch", 3 + (2 - y * 7) * swing + "deg");
            stage.style.setProperty("--yaw", -7 + (x * 10 - 4) * swing + "deg");
        });
        stage.addEventListener("pointerleave", () => {
            stage.style.removeProperty("--pitch");
            stage.style.removeProperty("--yaw");
        });
    }
})();
