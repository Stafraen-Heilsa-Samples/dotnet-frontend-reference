/**
 * Retrieves the secure value of a given apikey and copies it straight to the clipboard
 * Intended to be used to avoid having apikey values presented on screen.
 * @param apikeyId
 * @returns {Promise<void>}
 */
async function fetchApikeyValueToClipboard(apikeyId) {
    try {
        const response = await fetch('/Apikeys/ViewApikey?handler=ApikeyValue&apikeyid='+apikeyId);
        if (!response.ok) {
            console.error(`Could not copy value to clipboard: ${response.statusText}`);
            showWarning('Unable to retrieve Apikey ('+apikeyId+') value');
            return;
        }
        const data = await response.text();
        await navigator.clipboard.writeText(data);
        showMessage('Apikey ('+apikeyId+') copied to clipboard');
    } catch (error) {
        showWarning('An error prevented the apikey being copied to clipboard');
        console.error('Could not retrieve Apikey ('+apikeyId+') value:', error);
        throw error;
    }
}

/**
 * Copies the given value to the users clipboard and gives a visual toast notification
 * @param valueToCopy
 * @returns {Promise<void>}
 */
async function copyValueToClipboard(valueToCopy) {
    try {
        await navigator.clipboard.writeText(valueToCopy);
        showMessage(`'${valueToCopy}' copied to clipboard`);
    } catch (error) {
        showWarning('Unable to copy to clipboard');
        console.error('Unable to copy to clipboard', error);
        throw error;
    }
}
