(() => {
    "use strict";

    const codec = document.querySelector(".codec");
    const art = document.getElementById("Art");
    const status = codec.querySelector(".codec-status");
    const example = codec.querySelector(".try");
    const result = codec.querySelector(".result textarea");
    const error = codec.querySelector(".input-validation-error");

    function update() {
        codec.querySelector(".result")?.classList.remove("result");
        status.textContent = "Библиотека не меняется.";
        example.hidden = art.value.length !== 0;
    }

    for (const editor of codec.querySelectorAll(".editor")) {
        const input = editor.querySelector("textarea");
        const copy = editor.querySelector(".copy");
        copy.hidden = false;
        copy.disabled = !input.value;
        input.addEventListener("input", () => {
            update();
            copy.disabled = !input.value;
            input.classList.remove("input-validation-error");
            input.removeAttribute("aria-invalid");
            editor.querySelector('[role="alert"]').textContent = "";
        });
        copy.addEventListener("click", async () => {
            try {
                await navigator.clipboard.writeText(input.value);
                status.textContent = input === art ? "Рисунок скопирован." : "Код RLE скопирован.";
            } catch {
                input.select();
                status.textContent = "Текст выделен. Нажми Ctrl+C, чтобы скопировать.";
            }
        });
    }

    example.hidden = art.value.length !== 0;
    example.addEventListener("click", () => {
        art.value = codec.querySelector(".sample code").textContent;
        art.dispatchEvent(new Event("input"));
        art.focus();
        status.textContent = "Пример вставлен. Нажми «Кодировать».";
    });

    const target = error || result;
    if (target) {
        target.focus({ preventScroll: true });
        target.closest(".editor").scrollIntoView({ block: "nearest" });
    }
})();
