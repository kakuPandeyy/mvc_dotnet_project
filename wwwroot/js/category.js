// Category page behaviour: inline delete confirmation + dismissing the success message.
// Runs only on pages that load it (Category/Index, via @section Scripts).

document.addEventListener("DOMContentLoaded", function () {
    // Delete -> show "Delete this category?  Yes / No" in that row only
    document.querySelectorAll("[data-delete-ask]").forEach(function (btn) {
        btn.addEventListener("click", function () {
            closeAllConfirms();
            var cell = btn.closest(".cat-actions");
            cell.querySelector("[data-idle]").hidden = true;
            cell.querySelector("[data-confirm]").hidden = false;
        });
    });

    // "No" -> go back to Edit / Delete buttons
    document.querySelectorAll("[data-delete-cancel]").forEach(function (btn) {
        btn.addEventListener("click", closeAllConfirms);
    });

    // x on the green message
    document.querySelectorAll("[data-flash-close]").forEach(function (btn) {
        btn.addEventListener("click", function () {
            btn.closest("[data-flash]").remove();
        });
    });

    function closeAllConfirms() {
        document.querySelectorAll("[data-confirm]").forEach(function (f) { f.hidden = true; });
        document.querySelectorAll("[data-idle]").forEach(function (d) { d.hidden = false; });
    }
});
