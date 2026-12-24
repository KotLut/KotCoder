(() => {
    "use strict";

    const byId = id => document.getElementById(id);
    const slides = JSON.parse(byId("slides").textContent);
    const book = byId("book");
    const viewer = byId("viewer");
    const automatic = byId("automatic");
    const status = byId("playback-status");
    const reduced = matchMedia("(prefers-reduced-motion: reduce)");
    const narrow = matchMedia("(max-width: 720px)");
    const perPage = 4;
    const perSpread = 2 * perPage;
    const total = Math.ceil(slides.length / perSpread);
    const groupDelay = 5;
    let page = 0;
    let frame = 0;
    let timer = 0;
    let complete = false;
    let instant = false;
    let photos = [];

    function stop() {
        cancelAnimationFrame(frame);
        clearTimeout(timer);
        book.querySelector(".leaf")?.remove();
        book.querySelector(".underneath")?.remove();
    }

    function schedule() {
        if (!complete) return;
        clearTimeout(timer);
        if (viewer.open) return;
        if (page === total - 1) {
            automatic.checked = false;
            status.textContent = "Конец альбома.";
        } else if (automatic.checked && !document.hidden) {
            status.textContent = "Следующий разворот через 3 секунды.";
            timer = setTimeout(() => show(page + 1), 3000);
        } else {
            status.textContent = "Листай стрелками или включи автопоказ.";
        }
    }

    function fit(box) {
        const lines = box.querySelector(".lines");
        const scale = Math.min(4, .9 * box.clientWidth / Math.max(1, lines.offsetWidth),
            .86 * box.clientHeight / Math.max(1, lines.offsetHeight));
        lines.style.transform = "scale(" + scale + ")";
    }

    const resize = new ResizeObserver(entries => entries.forEach(entry => fit(entry.target)));

    function enlarge(photo) {
        if (complete) clearTimeout(timer);
        const { slide, text, box } = photo;
        byId("picture-title").textContent = slide.title;
        byId("caption").textContent = slide.caption ?? "";
        const pre = viewer.querySelector("pre");
        const code = pre.querySelector("code");
        code.textContent = text;
        pre.style.color = box.style.color;
        pre.style.backgroundColor = box.style.backgroundColor;
        viewer.showModal();
        code.style.fontSize = "16px";
        const scale = Math.min(5, (pre.clientWidth - 48) / Math.max(1, code.offsetWidth),
            (innerHeight * .56 - 48) / Math.max(1, code.offsetHeight));
        code.style.fontSize = Math.max(16, Math.floor(16 * scale)) + "px";
        pre.scrollTo(0, 0);
    }

    function makePhoto(slide, index) {
        const node = byId("photo").content.firstElementChild.cloneNode(true);
        const box = node.querySelector(".art");
        const drawing = node.querySelector(".drawing");
        const text = slide.groups.length ? slide.groups.join("") : "Ошибка чтения рисунка";
        box.querySelector(".measure").textContent = text;
        const [r, g, b] = slide.color.slice(1).match(/../g).map(hex => parseInt(hex, 16));
        box.style.backgroundColor = .299 * r + .587 * g + .114 * b < 120 ? "#e5ebf1" : "#101621";
        box.style.color = slide.color;

        // Угол зависит от альбома и позиции, поэтому при повторном показе он тот же.
        const seed = Number(book.dataset.album) % 997 + (index + 1) * 137;
        const angle = Math.round(10 * Math.sin(seed * 1.71));
        node.style.setProperty("--angle", angle + "deg");
        node.style.setProperty("--tape", Math.round(9 * Math.cos(seed)) + "deg");
        node.querySelector(".caption").textContent = slide.caption || slide.title;
        node.querySelector("figcaption").title = slide.caption || slide.title;
        const photo = { node, slide, box, drawing, text };
        for (const button of node.querySelectorAll(".snapshot, .expand")) {
            button.setAttribute("aria-label", "Увеличить — " + slide.title);
            button.addEventListener("click", () => enlarge(photo));
        }
        const again = node.querySelector(".again");
        again.setAttribute("aria-label", "Повторить — " + slide.title);
        again.addEventListener("click", () => {
            stop();
            const remaining = photos.filter(item => item !== photo && !item.node.classList.contains("ready"));
            complete = false;
            byId("finish").disabled = false;
            animate([photo, ...remaining]);
        });
        resize.observe(box);
        return photo;
    }

    function reveal(photo) {
        photo.node.classList.add("visible", "ready");
        photo.drawing.textContent = photo.text;
    }

    function done() {
        complete = true;
        byId("finish").disabled = instant || reduced.matches || page === total - 1;
        schedule();
    }

    function animate(queue) {
        if (reduced.matches || !queue.length) {
            queue.forEach(reveal);
            done();
            return;
        }
        const [photo, ...rest] = queue;
        const { node, slide, drawing } = photo;
        const replaying = node.classList.contains("ready");
        node.classList.remove("ready");
        node.classList.add("visible");
        drawing.textContent = "";
        const text = document.createTextNode("");
        drawing.append(text);
        const start = performance.now() + (replaying ? 0 : 320);
        let drawn = 0;
        status.textContent = "Рисуем «" + slide.title + "»…";
        function draw(time) {
            const target = Math.min(slide.groups.length, Math.max(0, 1 + Math.floor((time - start) / groupDelay)));
            if (target > drawn) {
                text.appendData(slide.groups.slice(drawn, target).join(""));
                drawn = target;
            }
            if (drawn === slide.groups.length && time >= start + 310) {
                reveal(photo);
                if (rest.length) timer = setTimeout(() => animate(rest), 480);
                else done();
            } else {
                frame = requestAnimationFrame(draw);
            }
        }
        frame = requestAnimationFrame(draw);
    }

    function skip() {
        stop();
        instant = true;
        book.classList.add("instant");
        photos.forEach(reveal);
        done();
    }

    function turn(old, backwards) {
        const leaf = document.createElement("div");
        leaf.className = "leaf" + (backwards ? " reverse" : "");
        leaf.inert = true;
        const landing = backwards ? ".right-page" : ".left-page";
        const underside = book.querySelector(landing).cloneNode(true);
        underside.classList.add("underside");
        leaf.append(underside);
        if (old) {
            const stationary = old.querySelector(landing);
            stationary.classList.add("underneath");
            stationary.inert = true;
            book.append(stationary);
            leaf.append(old.querySelector(backwards ? ".left-page" : ".right-page"));
        } else {
            const cover = document.createElement("div");
            cover.className = "front";
            cover.textContent = document.querySelector(".album-heading h1").textContent;
            leaf.append(cover);
        }
        book.append(leaf);
        const sign = backwards ? 1 : -1;
        const motion = leaf.animate([
            { transform: "rotateY(0deg)", opacity: 1 },
            { transform: "rotateY(" + sign * 90 + "deg)", opacity: 1, offset: .5 },
            { transform: "rotateY(" + sign * 180 + "deg)", opacity: 1 }
        ], { duration: 950, easing: "ease-in-out" });
        status.textContent = "Листаем альбом…";
        motion.onfinish = () => {
            if (!leaf.isConnected) return;
            book.querySelector(".underneath")?.remove();
            leaf.remove();
            animate(photos);
        };
    }

    function show(index, replay = false) {
        if (index < 0 || index >= total) return;
        stop();
        resize.disconnect();
        const backwards = index < page;
        page = index;
        complete = false;
        const old = book.querySelector(".spread");
        const spread = byId("spread").content.firstElementChild.cloneNode(true);
        const first = index * perSpread;
        photos = slides.slice(first, first + perSpread).map((slide, i) => makePhoto(slide, first + i));
        const left = spread.querySelector(".left-page");
        const right = spread.querySelector(".right-page");
        photos.forEach((photo, i) => {
            const side = i < perPage ? left : right;
            side.append(photo.node);
        });
        if (photos.length <= perPage) {
            const note = document.createElement("p");
            note.className = "end-note";
            note.textContent = "^._.^\n\nКонец альбома";
            right.append(note);
        }
        book.replaceChildren(spread);
        byId("counter").textContent = "Разворот " + (page + 1) + " / " + total;
        byId("previous").disabled = page === 0;
        byId("next").disabled = page === total - 1;
        byId("finish").disabled = false;
        if (instant || reduced.matches) {
            book.classList.add("instant");
            photos.forEach(reveal);
            done();
        } else {
            book.classList.remove("instant");
            if (replay || narrow.matches) animate(photos);
            else turn(old, backwards);
        }
    }

    byId("previous").onclick = () => show(page - 1);
    byId("next").onclick = () => show(page + 1);
    byId("finish").onclick = skip;
    byId("replay").onclick = () => {
        instant = false;
        show(page, true);
    };
    automatic.disabled = total === 1;
    automatic.onchange = () => {
        if (automatic.checked && page === total - 1) show(0);
        else schedule();
    };
    viewer.addEventListener("close", schedule);
    document.addEventListener("visibilitychange", () => {
        if (complete) schedule();
    });
    document.addEventListener("keydown", event => {
        if (viewer.open || event.altKey || event.ctrlKey || event.metaKey) return;
        if (event.key === "ArrowRight") show(page + 1);
        if (event.key === "ArrowLeft") show(page - 1);
    });
    reduced.addEventListener("change", () => {
        if (reduced.matches) skip();
        else instant = false;
    });
    byId("player").hidden = false;
    show(0);
})();
