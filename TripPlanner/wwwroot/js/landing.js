// Interacțiunile paginii de prezentare (landing page) – JavaScript simplu, fără biblioteci.
(function () {
    const reduceMotion = window.matchMedia("(prefers-reduced-motion: reduce)").matches;

    document.documentElement.classList.add("lp-js");

    const reveals = document.querySelectorAll(".lp-reveal");
    if (reduceMotion || !("IntersectionObserver" in window)) {
        reveals.forEach(el => el.classList.add("is-visible"));
    } else {
        const revealObserver = new IntersectionObserver(entries => {
            entries.forEach(entry => {
                if (entry.isIntersecting) {
                    entry.target.classList.add("is-visible");
                    revealObserver.unobserve(entry.target); // apare o singură dată
                }
            });
        }, { threshold: 0.15 });
        reveals.forEach(el => revealObserver.observe(el));
    }

    const dots = document.querySelectorAll(".lp-dots a");
    const sections = document.querySelectorAll("[data-lp-section]");
    if ("IntersectionObserver" in window) {
        const sectionObserver = new IntersectionObserver(entries => {
            entries.forEach(entry => {
                if (entry.isIntersecting) {
                    dots.forEach(dot => {
                        const isActive = dot.getAttribute("href") === "#" + entry.target.id;
                        dot.classList.toggle("active", isActive);
                        if (isActive) {
                            dot.setAttribute("aria-current", "true");
                        } else {
                            dot.removeAttribute("aria-current");
                        }
                    });
                }
            });
        }, { rootMargin: "-45% 0px -45% 0px" }); // „mijlocul” ecranului
        sections.forEach(section => sectionObserver.observe(section));
    }

    if (reduceMotion) {
        return; 
    }

    const hero = document.querySelector(".lp-hero");
    const stage = document.querySelector(".lp-stage-inner");
    if (hero && stage) {
        hero.addEventListener("mousemove", e => {
            const rect = hero.getBoundingClientRect();
            const x = (e.clientX - rect.left) / rect.width - 0.5;   // între -0.5 și 0.5
            const y = (e.clientY - rect.top) / rect.height - 0.5;
            stage.style.setProperty("--ry", (-16 + x * 20) + "deg");
            stage.style.setProperty("--rx", (10 - y * 14) + "deg");
        });
        hero.addEventListener("mouseleave", () => {
            stage.style.removeProperty("--rx");
            stage.style.removeProperty("--ry");
        });
    }

    document.querySelectorAll(".lp-trip").forEach(card => {
        card.addEventListener("mousemove", e => {
            const rect = card.getBoundingClientRect();
            const x = (e.clientX - rect.left) / rect.width - 0.5;
            const y = (e.clientY - rect.top) / rect.height - 0.5;
            card.style.setProperty("--ry", (x * 12) + "deg");
            card.style.setProperty("--rx", (-y * 12) + "deg");
        });
        card.addEventListener("mouseleave", () => {
            card.style.removeProperty("--rx");
            card.style.removeProperty("--ry");
        });
    });
})();