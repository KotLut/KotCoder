(() => {
    "use strict";

    const observer = new ResizeObserver(entries => {
        for (const entry of entries) {
            const box = entry.target;
            const pre = box.querySelector("pre");
            const room = box.closest(".avatar, .portrait-options") ? .69 : .84;
            const scale = Math.min(4, room * box.clientWidth / Math.max(1, pre.offsetWidth),
                room * box.clientHeight / Math.max(1, pre.offsetHeight));
            pre.style.transform = "scale(" + scale + ")";
        }
    });
    document.querySelectorAll(".portrait").forEach(box => observer.observe(box));
    const selected = document.querySelector(".portrait-options input:checked");
    if (selected) {
        const list = selected.closest(".portrait-options");
        list.scrollTop = selected.parentElement.offsetTop;
    }
})();
