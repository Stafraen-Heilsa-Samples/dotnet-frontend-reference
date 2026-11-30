/**
 * Global error handling for HTMX.
 */

function truncate(str, n){
    return (str.length > n) ? str.slice(0, n-1) + '&hellip;' : str;
};

document.body.addEventListener("htmx:responseError", function(e) {
    let error={message: ''};
    try {
        error = JSON.parse(e.detail.xhr.response);
    } catch (_) {
        error = {
            message: e.detail.xhr.response // Just handle as a normal string
        };
    }
    console.log(error, e);
    showError(error.message);
});

document.body.addEventListener("htmx:sendError", function(e) {
    error = e.detail.xhr.response;
    console.log(error, e);
    showWarning("Unable to send request, please try again or refresh the page: "+truncate(error, 200));
});

document.body.addEventListener("htmx:swapError", function(e) {
    error = e.detail.xhr.response;
    console.log(error, e);
    showWarning("Unable to display results of action, please refresh the page: "+truncate(error, 200));
});

document.body.addEventListener("htmx:targetError", function(e) {
    error = e.detail.xhr.response;
    console.log(error, e);
    showError("Unhandled development error occurred, cannot display results: "+truncate(error, 200));
});

document.body.addEventListener("htmx:timeout", function(e) {
    error = e.detail.xhr.response;
    console.log(error, e);
    showWarning("The operation timed out, please try again or refresh the page: "+truncate(error, 200));
});
