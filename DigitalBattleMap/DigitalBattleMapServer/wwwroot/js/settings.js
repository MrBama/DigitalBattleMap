// Live preview of appearance choices on the settings page. Nothing is stored until "Save settings".
(function () {
    const root = document.documentElement;
    const customOption = document.getElementById("accentCustomOption");
    const customPreview = document.getElementById("accentCustomPreview");
    const customPanel = document.getElementById("customAccentPanel");
    const pickerHost = document.getElementById("customAccentPicker");

    const pickerThemeMode = () => root.getAttribute("data-theme") === "light" ? "light" : "dark";

    const setCustomColor = (hex) => {
        customOption.value = hex;
        customPreview.style.setProperty("--swatch", hex);
        customPreview.classList.add("has-color");
        window.Appearance.setAccent(hex);
    };

    // Inline Coloris picker, shown while "Custom" is selected
    Coloris.init();
    Coloris({
        parent: pickerHost,
        inline: true,
        defaultColor: pickerHost.dataset.initial,
        alpha: false,
        format: "hex",
        theme: "default",
        themeMode: pickerThemeMode(),
        swatches: []
    });

    // Coloris focuses the marker on every drag step with a plain focus(), which makes the browser
    // scroll the page to it ("jerks"). Force preventScroll on that element, and re-measure the
    // color area when a drag starts so the marker always lands under the pointer.
    const onReady = (fn) => document.readyState !== "loading" ? fn() : document.addEventListener("DOMContentLoaded", fn);
    onReady(() => {
        const marker = pickerHost.querySelector(".clr-marker");
        const area = pickerHost.querySelector(".clr-gradient");
        if (marker) {
            const nativeFocus = HTMLElement.prototype.focus;
            marker.focus = function (options) {
                nativeFocus.call(this, Object.assign({}, options, { preventScroll: true }));
            };
        }
        if (area) {
            area.addEventListener("pointerdown", () => Coloris.updatePosition(), true);
        }
    });

    document.addEventListener("coloris:pick", (event) => {
        const hex = (event.detail.color || "").toLowerCase();
        if (/^#[0-9a-f]{6}$/.test(hex) && customOption.checked) {
            setCustomColor(hex);
        }
    });

    document.querySelectorAll("[data-theme-option]").forEach(input => {
        input.addEventListener("change", () => {
            window.Appearance.setTheme(input.value);
            Coloris({ themeMode: pickerThemeMode() });
        });
    });

    document.querySelectorAll("[data-accent-option]").forEach(input => {
        input.addEventListener("change", () => {
            const isCustom = input === customOption;
            customPanel.hidden = !isCustom;

            if (isCustom) {
                // Start the picker from the current accent so the switch is seamless
                const current = getComputedStyle(root).getPropertyValue("--accent").trim();
                const start = customPreview.classList.contains("has-color") ? customOption.value : current;
                Coloris({ inline: true, defaultColor: start });
                setCustomColor(start);
            } else {
                window.Appearance.setAccent(input.value);
            }
        });
    });
})();
