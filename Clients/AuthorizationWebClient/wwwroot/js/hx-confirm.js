/**
 * Custom hx-confirm handler using SweetAlert2.
 * Intercepts the htmx:confirm event and shows a SweetAlert2 dialog
 * instead of the default browser confirm() dialog.
 * https://htmx.org/examples/confirm/
 */

document.addEventListener("htmx:confirm", function(e) {
    if (!e.detail.question) return;

    e.preventDefault();

    Swal.fire({
        title: "Confirmation needed",
        text: e.detail.question,
        icon: "warning",
        showCancelButton: true,
        confirmButtonColor: "#3085d6",
        cancelButtonColor: "#d33",
        confirmButtonText: "Yes",
        cancelButtonText: "No"
    }).then(function(result) {
        if (result.isConfirmed) {
            e.detail.issueRequest(true);
        }
    });
});
