(() => {
    "use strict";

    const deck = document.querySelector(".deck");
    const sheets = Array.from(deck.querySelectorAll(".sheet"));
    const dots = Array.from(document.querySelectorAll(".dot"));
    const pause = document.querySelector(".pause");
    const motion = window.matchMedia("(prefers-reduced-motion: reduce)");
    const delay = 5000;
    const duration = 2000;
    const back = "translate(6%, -6%) scale(.93)";
    const middle = "translate(3%, -3%) scale(.97)";
    let current = 0;
    let timer = 0;
    let hovered = false;
    let paused = motion.matches;
    let turning = false;
    let animations = [];

    function fit(pre) {
        const box = pre.parentElement;
        const full = box.classList.contains("art-box");
        const room = full ? 1 : .82;
        const scale = Math.min(full ? 3.2 : .95,
            room * box.clientWidth / Math.max(1, pre.offsetWidth),
            room * box.clientHeight / Math.max(1, pre.offsetHeight));
        pre.style.setProperty("--fit", scale);
    }

    const resize = new ResizeObserver(entries => {
        for (const entry of entries) {
            fit(entry.target.querySelector("pre"));
        }
    });
    for (const pre of document.querySelectorAll("main pre")) {
        fit(pre);
        resize.observe(pre.parentElement);
    }

    function schedule() {
        clearTimeout(timer);
        if (sheets.length > 1 && !paused && !hovered && !document.hidden && !turning) {
            timer = setTimeout(turn, delay);
        }
    }

    function display(index) {
        for (const animation of animations) {
            animation.cancel();
        }
        animations = [];
        turning = false;
        current = index;
        sheets.forEach((sheet, i) => {
            sheet.dataset.slot = (i - current + sheets.length) % sheets.length;
            sheet.setAttribute("aria-hidden", i !== current);
            dots[i]?.setAttribute("aria-pressed", i === current);
        });
        deck.classList.toggle("tilt", hovered && !motion.matches);
        schedule();
    }

    function arc() {
        const path = [];
        const steps = 40;
        const two = sheets.length === 2;
        for (let step = 0; step <= steps; step++) {
            const t = step / steps;
            const wave = Math.sin(Math.PI * t);
            const intensity = wave * wave;
            const blur = intensity * (t < .5 ? 2 + 2 * intensity : 4);
            const brightness = 1 - .16 * intensity;
            const scale = 1 - (two ? .03 : .07) * t - .09 * wave;
            const x = (two ? 3 : 6) * t + 104 * wave;
            const y = -(two ? 3 : 6) * t - 9 * Math.sin(2 * Math.PI * t);
            path.push({
                transform: `translate(${x}%, ${y}%) scale(${scale})`,
                filter: `blur(${blur.toFixed(2)}px) brightness(${brightness.toFixed(3)})`,
                zIndex: t < .5 ? 4 : 0
            });
        }
        return path;
    }

    function turn() {
        const next = (current + 1) % sheets.length;
        if (motion.matches) {
            display(next);
            return;
        }

        turning = true;
        const travel = sheets[current].animate(arc(), { duration, easing: "ease-in-out", fill: "both" });
        animations.push(travel);
        const rise = [middle, "none"];
        const shift = [back, middle];
        for (let slot = 1; slot < Math.min(4, sheets.length); slot++) {
            const sheet = sheets[(current + slot) % sheets.length];
            const frames = slot === 3 ? { opacity: [0, 1] } : { transform: slot === 1 ? rise : shift };
            animations.push(sheet.animate(frames, {
                delay: duration * .2, duration: duration * .8, easing: "ease-in-out", fill: "both"
            }));
        }
        travel.onfinish = () => {
            if (animations.includes(travel)) {
                display(next);
            }
        };
    }

    function tilt(event) {
        if (event.pointerType === "touch") {
            return;
        }
        hovered = true;
        clearTimeout(timer);
        if (motion.matches) {
            return;
        }

        const rect = deck.getBoundingClientRect();
        const x = (event.clientX - rect.left) / rect.width * 2 - 1;
        const y = (event.clientY - rect.top) / rect.height * 2 - 1;
        const style = sheets[turning ? (current + 1) % sheets.length : current].querySelector(".terminal").style;
        style.setProperty("--rx", -y * 8 + "deg");
        style.setProperty("--ry", x * 8 + "deg");
        style.setProperty("--x", (x + 1) * 50 + "%");
        style.setProperty("--y", (y + 1) * 50 + "%");
        style.setProperty("--dx", -x * 14 + "px");
        style.setProperty("--dy", 18 - y * 10 + "px");
        deck.classList.toggle("tilt", !turning);
    }

    deck.addEventListener("pointerenter", tilt);
    deck.addEventListener("pointermove", tilt);
    deck.addEventListener("pointerleave", () => {
        hovered = false;
        deck.classList.remove("tilt");
        for (const sheet of sheets) {
            sheet.querySelector(".terminal").removeAttribute("style");
        }
        schedule();
    });

    function setPaused(value) {
        paused = value;
        pause?.setAttribute("aria-pressed", paused);
        pause?.setAttribute("aria-label", paused ? "Возобновить смену рисунков" : "Приостановить смену рисунков");
        schedule();
    }

    dots.forEach((dot, i) => dot.addEventListener("click", () => display(i)));
    pause?.addEventListener("click", () => setPaused(!paused));
    motion.addEventListener("change", () => {
        deck.classList.remove("tilt");
        setPaused(motion.matches);
        display(current);
    });
    document.addEventListener("visibilitychange", schedule);
    setPaused(paused);
})();
