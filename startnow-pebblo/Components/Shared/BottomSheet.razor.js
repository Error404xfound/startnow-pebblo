let observer = null;
export function openSheet(sheet, handle, dotNetRef) {
    var startY = 0;
    var distanceTravelled = 0;
    var dragging = false;

    document.body.style.overflow = "hidden"; //lock page behind

    function focusAutoInput() { 
        const input = sheet.querySelector("[autofocus]"); // gets the autofous attribute
        if (input) input.focus(); // focuses on that input field
    };

    requestAnimationFrame(focusAutoInput); // waits until sheet is drawn

    observer?.disconnect() // ensures that any left over observer is disconnected
    observer = new MutationObserver(focusAutoInput); //triggers focusAutoInput whenever changes occur
    observer.observe(sheet, { childList: true, subtree: true });
    // ^ makes the changes specifically on the html elements of sheets while also the nested elements in it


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
            sheet.classList.add("closing");  // starts the slide down on the phone immediately instead of waiting for C#
            sheet.previousElementSibling.classList.add("closing");// fades the backdrop at the same time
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
    observer?.disconnect();
    observer = null;
}
