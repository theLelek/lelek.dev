// the initial theme is applied by an inline script in _Layout.cshtml (before first paint)

function toggleTheme() {
    const current = document.documentElement.getAttribute("data-theme");
    const next = current === "light" ? "dark" : "light";

    document.documentElement.setAttribute("data-theme", next);
    localStorage.setItem("theme", next);
}

document.getElementById("theme-toggle")?.addEventListener("click", toggleTheme);

if (window.lucide) {
    lucide.createIcons();
}
