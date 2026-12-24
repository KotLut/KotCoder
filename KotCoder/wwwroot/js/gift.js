(() => {
    "use strict";

    const form = document.querySelector("#gift");
    const zone = form.querySelector(".gift-drop");
    const input = form.elements.file;
    const submit = form.querySelector("button");
    const status = form.querySelector("#gift-status");
    const preview = form.querySelector(".gift-preview");
    const art = preview.querySelector("pre");
    let pending;

    function fit() {
        const box = art.parentElement;
        if (preview.hidden) return;
        const scale = Math.min(1.6, box.clientWidth / Math.max(1, art.offsetWidth),
            box.clientHeight / Math.max(1, art.offsetHeight));
        art.style.transform = "scale(" + scale * .88 + ")";
    }

    function reset(message = "") {
        pending?.abort();
        preview.hidden = true;
        submit.disabled = true;
        form.querySelector('[role="alert"]').hidden = true;
        status.classList.toggle("danger", Boolean(message));
        status.textContent = message;
        if (message) input.value = "";
    }

    async function check() {
        reset();
        const file = input.files[0];
        if (!file) return;
        if (!/\.kot$/i.test(file.name)) return reset("Выбери файл с расширением .kot.");
        if (!file.size) return reset("Файл пуст. Выбери другой подарок.");
        if (file.size > Number(form.dataset.limit)) return reset("Файл больше 5 МиБ.");

        const request = new AbortController();
        pending = request;
        status.textContent = "Проверяем подарок…";
        try {
            const response = await fetch(form.dataset.preview, {
                method: "POST", body: new FormData(form), signal: request.signal
            });
            const album = await response.json();
            if (request.signal.aborted) return;
            if (!response.ok) return reset(album.error || "Проверь файл.");
            preview.querySelector("h2").textContent = album.title;
            preview.querySelector("#gift-author").textContent = "Автор — " + album.author;
            preview.querySelector("#gift-count").textContent = "Рисунков — " + album.count;
            art.textContent = album.art ?? "^._.^";
            art.style.color = album.color ?? "var(--accent)";
            art.parentElement.style.backgroundColor = "#0e131b";
            if (album.color) {
                const [r, g, b] = album.color.slice(1).match(/../g).map(hex => parseInt(hex, 16));
                if (.299 * r + .587 * g + .114 * b < 120) art.parentElement.style.backgroundColor = "#edf2fa";
            }
            const size = file.size < 1024 ? file.size + " Б" : Math.ceil(file.size / 1024) + " КиБ";
            status.textContent = file.name + " · " + size;
            preview.hidden = false;
            fit();
            submit.disabled = false;
        } catch {
            if (!request.signal.aborted) reset("Не удалось проверить подарок. Выбери файл ещё раз.");
        }
    }

    zone.addEventListener("dragover", event => {
        event.preventDefault();
        zone.classList.add("dragging");
    });
    zone.addEventListener("dragleave", () => zone.classList.remove("dragging"));
    zone.addEventListener("drop", event => {
        event.preventDefault();
        zone.classList.remove("dragging");
        const files = event.dataTransfer.files;
        if (files.length !== 1) return reset("Перетащи один файл .kot.");
        input.files = files;
        check();
    });
    input.addEventListener("change", check);
    window.addEventListener("resize", fit);
    window.addEventListener("pageshow", () => {
        if (input.files.length) check();
        else submit.disabled = true;
    });
})();
