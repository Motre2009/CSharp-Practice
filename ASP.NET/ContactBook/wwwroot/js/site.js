document.addEventListener("htmx:afterSwap", function () {
    if (window.jQuery && jQuery.validator && jQuery.validator.unobtrusive) {
        jQuery.validator.unobtrusive.parse(document);
    }
});
