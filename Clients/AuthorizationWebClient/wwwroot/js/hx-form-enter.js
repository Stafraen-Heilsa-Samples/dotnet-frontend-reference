/**
 * Prevents the Enter key from submitting forms when pressed inside text inputs.
 * Textarea elements are excluded so that Enter still inserts newlines.
 *
 * This script automatically applies to all forms on initial page load and to
 * any new forms loaded dynamically via HTMX partial swaps.
 *
 * Opt-out: add data-allow-enter-submit to a form to allow Enter to submit it.
 * Example: <form data-allow-enter-submit ...>
 */
(function () {
    function attachPreventEnter(form) {
        // Skip forms that opt out of Enter prevention
        if (form.hasAttribute('data-allow-enter-submit')) return;

        // Avoid attaching duplicate listeners
        if (form.dataset.enterPrevented) return;
        form.dataset.enterPrevented = 'true';

        form.addEventListener('keydown', function (event) {
            if (event.key === 'Enter' && event.target.tagName !== 'TEXTAREA') {
                event.preventDefault();
            }
        });
    }

    function preventEnterFormSubmit(rootElement) {
        // When HTMX swaps with hx-swap="outerHTML", the target element itself
        // may be a <form>. querySelectorAll only searches descendants, so we
        // must also check the root element.
        if (rootElement.tagName === 'FORM') {
            attachPreventEnter(rootElement);
        }
        rootElement.querySelectorAll('form').forEach(attachPreventEnter);
    }

    // Apply on initial page load
    document.addEventListener('DOMContentLoaded', function () {
        preventEnterFormSubmit(document);
    });

    // Re-apply when HTMX swaps in new content containing forms
    document.addEventListener('htmx:afterSettle', function (event) {
        preventEnterFormSubmit(event.detail.target);
    });
})();
