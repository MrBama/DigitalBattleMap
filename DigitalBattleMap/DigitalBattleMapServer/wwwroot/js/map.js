"use strict";

const backgroundUrl = "/Map/Get?layer=Background";
const gridAndStrokesUrl = "/Map/Get?layer=GridAndStrokes";
const tokensUrl = "/Map/Get?layer=Tokens";
const defaultMapSizeX = 1920;
const defaultMapSizeY = 1080;

let mousePressTimer = null;

const connectionMap = new signalR.HubConnectionBuilder()
    .withUrl("/MapHub")
    .withAutomaticReconnect()
    .build();

function openFullscreen() {
    var elem = document.getElementById("mapContainer");
    if (elem.requestFullscreen) {
        elem.requestFullscreen();
    }
    else if (elem.webkitRequestFullscreen) /* Safari */ {
        elem.webkitRequestFullscreen();
    }
    else if (elem.msRequestFullscreen) /* IE11 */ {
        elem.msRequestFullscreen();
    }
}

function closeFullscreen() {
    if (document.exitFullscreen) {
        document.exitFullscreen();
    }
    else if (document.webkitExitFullscreen) /* Safari */ {
        document.webkitExitFullscreen();
    }
    else if (document.msExitFullscreen) /* IE11 */ {
        document.msExitFullscreen();
    }
}

function updatePauseStatus(isPaused) {
    if (isPaused) {
        $('#pauseImage').show()
    }
    else {
        $('#pauseImage').hide()
    }
}

function map(input, inMin, inMax, outMin, outMax) {
    return (input - inMin) * (outMax - outMin) / (inMax - inMin) + outMin;
}

connectionMap.on("UpdateMap", function (drawLayer) {
    var time = new Date().getTime();
    switch (drawLayer) {
        case 0:
            $('#tokenImage').attr('src', tokensUrl + '&t=' + time);
            $('#gridAndStrokesImage').attr('src', gridAndStrokesUrl + '&t=' + time);
            $('#backgroundImage').attr('src', backgroundUrl + '&t=' + time);
            break;
        case 1:
            $('#backgroundImage').attr('src', backgroundUrl + '&t=' + time);
            break;
        case 2:
            $('#gridAndStrokesImage').attr('src', gridAndStrokesUrl + '&t=' + time);
            break;
        case 3:
            $('#tokenImage').attr('src', tokensUrl + '&t=' + time);
            break;
    }
});

connectionMap.on("UpdatePauseStatus", function (isPaused) {
    updatePauseStatus(isPaused);
});

connectionMap.on("EnablePing", function (x, y) {
    var rectBackground = document.getElementById("backgroundImage").getBoundingClientRect();
    if (rectBackground.top == rectBackground.bottom || document.getElementById("backgroundImage").style.visibility === "hidden") {
        console.log('There is no map yet');
        return;
    }

    // Position in % of the map, so the ping stays put when the window resizes.
    // The ping centers itself on that point (see .map-ping in site.css).
    var ping = document.getElementById("pingAnimation");
    ping.style.left = map(x, 0, defaultMapSizeX, 0, 100) + "%";
    ping.style.top = map(y, 0, defaultMapSizeY, 0, 100) + "%";

    // Restart the pop-in animation, also when a new ping replaces a visible one
    ping.classList.remove("is-active");
    $('#pingAnimation').show();
    void ping.offsetWidth;
    ping.classList.add("is-active");
});

connectionMap.on("DisablePing", function () {
    $('#pingAnimation').hide();
});

async function start() {
    try {
        await connectionMap.start();

        $.ajax({
            url: "Map/GetPauseStatus",
            type: "GET",
            success: function (isPaused) {
                let paused = isPaused.toLowerCase() === "true";
                updatePauseStatus(paused);
            }
        })

    } catch (error) {
        console.log(error);
    }
};

$(document).on('fullscreenchange', function () {
    var isFullscreen = document.fullscreenElement != null;
    $('#btnFullscreen i').toggleClass('fa-expand', !isFullscreen).toggleClass('fa-compress', isFullscreen);
    $('#btnFullscreen .btn-label').text(isFullscreen ? 'Exit fullscreen' : 'Fullscreen');

    if (!isFullscreen) {
        $('#btnContainer').appendTo('#mapView');
        $('#controlsOverlay').appendTo('#mapView');
    }

    // The overlay's parent changed size: keep it on screen
    ControlsLayout.restore();
});

$(window).on('resize', function () {
    ControlsLayout.restore();
});

/*
 * Draggable + resizable controls overlay. Position and size are kept per device in localStorage.
 */
const ControlsLayout = (() => {
    const storageKey = "dbm.controlsLayout";
    const margin = 8;
    const minWidth = 280;
    const minHeight = 220;

    let overlay;
    let layout = null; // { left, top, width?, height? } in px, relative to the overlay's parent

    const load = () => {
        try { return JSON.parse(localStorage.getItem(storageKey)); } catch (e) { return null; }
    };

    const save = () => {
        try { localStorage.setItem(storageKey, JSON.stringify(layout)); } catch (e) { /* private mode */ }
    };

    const parentSize = () => {
        const parent = overlay.parentElement;
        return { width: parent.clientWidth, height: parent.clientHeight };
    };

    // Position relative to the parent, as currently rendered
    const currentRect = () => {
        const parentRect = overlay.parentElement.getBoundingClientRect();
        const rect = overlay.getBoundingClientRect();
        return { left: rect.left - parentRect.left, top: rect.top - parentRect.top, width: rect.width, height: rect.height };
    };

    const apply = () => {
        if (!layout || !overlay.classList.contains("is-open")) return;

        const parent = parentSize();
        const maxWidth = Math.max(minWidth, parent.width - margin * 2);
        const maxHeight = Math.max(minHeight, parent.height - margin * 2);

        if (layout.width) {
            layout.width = Math.min(Math.max(layout.width, minWidth), maxWidth);
            overlay.style.width = layout.width + "px";
        }
        if (layout.height) {
            layout.height = Math.min(Math.max(layout.height, minHeight), maxHeight);
            overlay.style.height = layout.height + "px";
            overlay.style.maxHeight = "none";
        }

        const width = overlay.offsetWidth;
        const height = overlay.offsetHeight;
        layout.left = Math.min(Math.max(layout.left, margin), Math.max(margin, parent.width - width - margin));
        layout.top = Math.min(Math.max(layout.top, margin), Math.max(margin, parent.height - height - margin));

        overlay.style.left = layout.left + "px";
        overlay.style.top = layout.top + "px";
        overlay.style.right = "auto";
    };

    // Overlay height needed to show the main controls (.nav-primary) without scrolling
    const primaryHeight = () => {
        const body = document.getElementById("controlsBody");
        const primary = body.querySelector(".nav-primary");
        if (!primary) return 0;

        const panelPadding = parseFloat(getComputedStyle(primary.parentElement).paddingBottom) || 0;
        const overlayBorder = parseFloat(getComputedStyle(overlay).borderBottomWidth) || 0;
        return primary.getBoundingClientRect().bottom - overlay.getBoundingClientRect().top
            + body.scrollTop + panelPadding + overlayBorder;
    };

    // Grow the overlay (and move it up if needed) so the main controls are all visible.
    // Not saved: it is re-evaluated each time the panel is opened or reset.
    const fitPrimary = () => {
        if (!overlay || !overlay.classList.contains("is-open")) return;

        const needed = Math.ceil(primaryHeight());
        if (needed <= overlay.offsetHeight) return;

        const rect = currentRect();
        layout = Object.assign({ left: rect.left, top: rect.top }, layout, { height: needed });
        apply();
    };

    const reset = () => {
        layout = null;
        try { localStorage.removeItem(storageKey); } catch (e) { /* ignore */ }
        ["left", "top", "right", "width", "height", "maxHeight"].forEach(p => overlay.style[p] = "");
        fitPrimary();
    };

    // Shared pointer-drag plumbing for the handle and the resize grip
    const onDrag = (element, start, move) => {
        element.addEventListener("pointerdown", (e) => {
            if (e.button !== 0 || e.target.closest("button")) return;
            e.preventDefault();

            const origin = { x: e.clientX, y: e.clientY, ...currentRect() };
            layout = layout || {};
            start(origin);
            try { element.setPointerCapture(e.pointerId); } catch (err) { /* pointer already gone */ }
            overlay.classList.add("is-dragging");

            const handleMove = (ev) => {
                move(origin, ev.clientX - origin.x, ev.clientY - origin.y);
                apply();
            };
            const handleUp = () => {
                element.removeEventListener("pointermove", handleMove);
                element.removeEventListener("pointerup", handleUp);
                element.removeEventListener("pointercancel", handleUp);
                overlay.classList.remove("is-dragging");
                save();
                syncConditionPanelPosition();
            };

            element.addEventListener("pointermove", handleMove);
            element.addEventListener("pointerup", handleUp);
            element.addEventListener("pointercancel", handleUp);
        });
    };

    const init = () => {
        overlay = document.getElementById("controlsOverlay");
        layout = load();

        onDrag(document.getElementById("controlsHandle"),
            (origin) => { layout.left = origin.left; layout.top = origin.top; },
            (origin, dx, dy) => { layout.left = origin.left + dx; layout.top = origin.top + dy; });

        onDrag(document.getElementById("controlsResize"),
            (origin) => { layout.left = origin.left; layout.top = origin.top; },
            (origin, dx, dy) => { layout.width = origin.width + dx; layout.height = origin.height + dy; });
    };

    return {
        init,
        reset,
        restore: () => { if (overlay) apply(); },
        fitPrimary,
        isOnRightHalf: () => {
            const rect = currentRect();
            return rect.left + rect.width / 2 > parentSize().width / 2;
        }
    };
})();

start();

$(document).ready(function () {
    $.ajax({
        url: "Map/GetCharacterNavigationViewComponent",
        type: "GET",
        success: function (result) {
            $("#controlsBody").html(result);
            ControlsLayout.fitPrimary();

            // After controls are loaded, check their initial position and sync the condition panel
            syncConditionPanelPosition();
        },
    })

    $("#btnFullscreen").click(function () {
        if (document.fullscreenElement == null) {
            openFullscreen();
            $('#btnContainer').appendTo('#mapContainer');
            $('#controlsOverlay').appendTo('#mapContainer');
        }
        else {
            closeFullscreen();
        }        
    });

    $("#btnControls").click(function () {
        $('#controlsOverlay').toggleClass('is-open');
        $('#btnControls').toggleClass('is-active', $('#controlsOverlay').hasClass('is-open'));
        ControlsLayout.restore();
        ControlsLayout.fitPrimary();

        // Sync condition panel position when controls are shown
        if ($('#controlsOverlay').is(':visible')) {
            syncConditionPanelPosition();
        }
    });

    $("#btnCloseControls").click(function () {
        $('#btnControls').click();
    });

    $("#btnResetControls").click(function () {
        ControlsLayout.reset();
        syncConditionPanelPosition();
    });

    // Clicks on the controls must never start a ping (in fullscreen the overlay lives inside the map container)
    $('#controlsOverlay').on('mousedown', function (e) {
        e.stopPropagation();
    });

    ControlsLayout.init();

    $(document).on("keypress", function (e) {
        if (document.fullscreenElement != null && e.which == 104) {
            $('#btnControls').toggle();
            $('#btnFullscreen').toggle();
        }
    });


    $('#mapContainer').on('mousedown', function (e) {
        e.preventDefault();

        var rectBackground = document.getElementById("backgroundImage").getBoundingClientRect();
        var rectControls = document.getElementById("controlsBody").getBoundingClientRect();

        if (rectBackground.top == rectBackground.bottom || document.getElementById("backgroundImage").style.visibility === "hidden") {
            console.log('There is no map yet');
            return;
        }

        // Don't ping when the click was on top of controls overlay
        if (e.pageX >= rectControls.left && e.pageX <= rectControls.right && e.pageY >= rectControls.top && e.pageY <= rectControls.bottom) {
            return;
        }

        // Ping when the click is on top of the map
        if (e.pageX >= rectBackground.left && e.pageX <= rectBackground.right && e.pageY >= rectBackground.top && e.pageY <= rectBackground.bottom) {
            var relativePosX = e.pageX - rectBackground.left;
            var relativePosY = e.pageY - rectBackground.top;
            var mappedPosX = map(relativePosX, 0, rectBackground.right - rectBackground.left, 0, defaultMapSizeX);
            var mappedPosY = map(relativePosY, 0, rectBackground.bottom - rectBackground.top, 0, defaultMapSizeY);

            mousePressTimer = setTimeout(() => {
                $.ajax({
                    url: "Map/EnablePingFromClient",
                    type: "POST",
                    contentType: "application/json; charset=utf-8",
                    data: JSON.stringify({
                        x: Number(mappedPosX),
                        y: Number(mappedPosY)
                    }),
                });
            }, 1000);
        }
    });

    $('#mapContainer').on('mouseup', function (e) {
        clearTimeout(mousePressTimer);
    });
})

function syncConditionPanelPosition() {
    // Check if controls overlay is visible and positioned on the right
    var controlsOverlay = $('.controls-overlay');
    var isVisible = controlsOverlay.is(':visible');
    var isPositionedRight = isVisible && ControlsLayout.isOnRightHalf();
    
    if (isVisible && isPositionedRight) {
        // Controls are on the right, move condition panel to left
        $('#conditionInfoPanel').addClass('shift-left');
    } else {
        // Controls are on the left or hidden, condition panel should be on the right
        $('#conditionInfoPanel').removeClass('shift-left');
    }
}