export function openSheet(sheet, handle, dotNetRef) {
    var startY = 0;
    var distanceTravelled = 0;
    var dragging = false;

    document.body.style.overflow = "hidden";

    function startDrag(e) {
        dragging = true;
        startY = e.clientY;
        distanceTravelled = 0;
        handle.setPointerCapture(e.pointerId);
        sheet.style.transition = "none";
    }

    function moveDrag(e) {
        if (!dragging) return;

        distanceTravelled = e.clientY - startY;
        if (distanceTravelled < 0) {
            distanceTravelled = 0;
        }

        sheet.style.transform = "translateY(" + distanceTravelled + "px)";
    }

    function endDrag(e) {
        if (!dragging) return;

        dragging = false;

        if (distanceTravelled > 100) {
            dotNetRef.invokeMethodAsync("Close");
        }
        else {
            sheet.style.transition = "transform 0.2s ease-in-out";
            sheet.style.transform = ""; // clears inline transform that drag was setting so it returns to its original position
        }
    }

    handle.addEventListener("pointerdown", startDrag);
    handle.addEventListener("pointermove", moveDrag);
    handle.addEventListener("pointerup", endDrag);
    handle.addEventListener("pointercancel", endDrag);
}   

export function closeSheet() {
    document.body.style.overflow = "";
}
