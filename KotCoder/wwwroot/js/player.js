(() => {
    "use strict";

    const groupDelay = 5;
    const readingTime = 3000;
    const slides = JSON.parse(document.getElementById("slides").textContent);
    const screen = document.getElementById("screen");
    const drawing = document.getElementById("drawing");
    const measure = document.getElementById("measure");
    const caption = document.getElementById("caption");
    const status = document.getElementById("playback-status");
    const automatic = document.getElementById("automatic");
    const previous = document.getElementById("previous");
    const next = document.getElementById("next");
    const replay = document.getElementById("replay");
    const finish = document.getElementById("finish");
    const reducedMotion = window.matchMedia("(prefers-reduced-motion: reduce)");

    let current = 0;
    let frameId = 0;
    let timerId = 0;
    let complete = false;

    function scheduleNext() {
        clearTimeout(timerId);
        if (!complete) {
            return;
        }

        if (current === slides.length - 1) {
            automatic.checked = false;
            status.textContent = "Конец альбома.";
        } else if (automatic.checked) {
            status.textContent = "Следующий рисунок через 3 секунды.";
            timerId = setTimeout(() => show(current + 1), readingTime);
        } else {
            status.textContent = "Для перехода нажмите «Далее».";
        }
    }

    function reveal() {
        cancelAnimationFrame(frameId);
        complete = true;
        finish.disabled = true;
        drawing.textContent = measure.textContent;
        caption.textContent = slides[current].caption ?? "";
        caption.classList.add("shown");
        scheduleNext();
    }

    function show(index) {
        if (index < 0 || index >= slides.length) {
            return;
        }

        cancelAnimationFrame(frameId);
        clearTimeout(timerId);
        current = index;
        complete = false;
        const slide = slides[index];
        const groups = slide.groups;
        previous.disabled = index === 0;
        next.disabled = index === slides.length - 1;
        finish.disabled = false;
        document.getElementById("counter").textContent = (index + 1) + " / " + slides.length;
        document.getElementById("picture-title").textContent = slide.title;
        caption.classList.remove("shown");
        caption.textContent = "";
        drawing.textContent = "";
        drawing.style.color = groups.length ? slide.color : "";
        measure.textContent = groups.length ? groups.join("") : "Не удалось прочитать рисунок.";
        screen.scrollTop = 0;
        screen.scrollLeft = 0;
        if (!groups.length || reducedMotion.matches) {
            reveal();
            return;
        }

        status.textContent = "Рисунок появляется…";
        const text = document.createTextNode("");
        drawing.append(text);
        let start = null;
        let drawn = 0;

        function draw(time) {
            start ??= time;
            const target = Math.min(groups.length, 1 + Math.floor((time - start) / groupDelay));
            if (target === groups.length) {
                reveal();
                return;
            }

            if (target > drawn) {
                text.appendData(groups.slice(drawn, target).join(""));
                drawn = target;
            }
            frameId = requestAnimationFrame(draw);
        }

        frameId = requestAnimationFrame(draw);
    }

    previous.addEventListener("click", () => show(current - 1));
    next.addEventListener("click", () => show(current + 1));
    replay.addEventListener("click", () => show(current));
    finish.addEventListener("click", reveal);
    automatic.addEventListener("change", () => {
        if (automatic.checked && current === slides.length - 1) {
            show(0);
        } else {
            scheduleNext();
        }
    });

    document.getElementById("player").hidden = false;
    show(0);
})();
