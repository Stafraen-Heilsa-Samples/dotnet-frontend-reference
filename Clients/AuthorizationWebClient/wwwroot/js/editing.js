/**
 * When editing a table row inline, this function provides functionality to remove the table row
 * that is being edited from the DOM
 * @param sender
 */
function removeUnsavedTableRow(sender){
    sender.parentNode.parentNode.remove();
}
