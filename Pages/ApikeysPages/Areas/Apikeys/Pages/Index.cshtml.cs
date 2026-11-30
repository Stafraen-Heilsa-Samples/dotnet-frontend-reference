using Directorate.Health.Authorization.Contracts.Apikeys;
using Directorate.Health.AuthorizationUI.Managers.ApikeyManager.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;

namespace Directorate.Health.AuthorizationUI.Pages.Apikeys.Areas.Apikeys.Pages;

/// <inheritdoc />
public class Index : PageModel
{
    private readonly ILogger<Index> logger;
    private readonly IApikeySearchManager apikeySearchManager;
    private readonly IApikeyEditorManager apikeyEditorManager;

    /// <summary>
    /// Initializes a new instance of the <see cref="Index"/> class.
    /// </summary>
    /// <param name="logger"></param>
    /// <param name="apikeySearchManager"></param>
    /// <param name="apikeyEditorManager"></param>
    public Index(
        ILogger<Index> logger,
        IApikeySearchManager apikeySearchManager,
        IApikeyEditorManager apikeyEditorManager)
    {
        this.logger = logger;
        this.apikeySearchManager = apikeySearchManager;
        this.apikeyEditorManager = apikeyEditorManager;
    }

    /// <summary>
    /// Gets all apikeys to render in the table
    /// </summary>
    public Apikey[] TableApikeys { get; private set; } = [];

    /// <summary>
    /// Gets or sets optional search parameter, query, that will be applied to the apikeys that are returned
    /// </summary>
    [BindProperty(Name = "query")]
    public string SearchQuery { get; set; } = string.Empty;

    /// <summary>
    /// Gets the main page and populates the APikeys from the service
    /// </summary>
    /// <returns>page</returns>
    public async Task<IActionResult> OnGetAsync()
    {
        TableApikeys = await apikeySearchManager.GetApikeysAsync();
        logger.LogInformation("Loading page {PageName} with {ApikeyCount} apikeys", "ApikeysIndex", TableApikeys.Length);
        return Page();
    }

    /// <summary>
    /// Executes a search and returns the search results and the partial for the results table
    /// </summary>
    /// <returns></returns>
    public async Task<IActionResult> OnPostSearchAsync()
    {
        TableApikeys = await apikeySearchManager.SearchApikeysAsync(SearchQuery);
        logger.LogInformation("Loading {PageName} search results for Query '{SearchQuery}' with {ApikeyCount} apikey results", "ApikeysIndex", SearchQuery, TableApikeys.Length);
        return Partial(Partials.Apikeys.Index.ApikeysList, this);
    }

    /// <summary>
    /// Action handler for the revoke link next to every apikey in the table. Marks the Apikey as invalid
    /// </summary>
    /// <param name="apikeyId"></param>
    /// <returns>Ok if successful, notfound if apikey id is not set</returns>
    [HttpPatch]
    public async Task<IActionResult> OnPatchDisableApikey([FromForm(Name = "ApiKeyId")] long? apikeyId)
    {
        if (apikeyId is null or <= 0)
        {
            return NotFound();
        }

        var updatedApikey = await apikeyEditorManager.SetApikeyEnabledStateAsync(apikeyId.Value, enabledState: false);
        return Partial(Partials.Apikeys.Index.ApikeysListRow, updatedApikey);
    }

    /// <summary>
    /// Action handler for the re-enable link next to every apikey in the table. Marks the Apikey as enabled and valid
    /// </summary>
    /// <param name="apikeyId"></param>
    /// <returns>Ok if successful, notfound if apikey id is not set</returns>
    [HttpPatch]
    public async Task<IActionResult> OnPatchReEnableApikey([FromForm(Name = "ApiKeyId")] long? apikeyId)
    {
        if (apikeyId is null or <= 0)
        {
            return NotFound();
        }

        var updatedApikey = await apikeyEditorManager.SetApikeyEnabledStateAsync(apikeyId.Value, enabledState: true);
        return Partial(Partials.Apikeys.Index.ApikeysListRow, updatedApikey);
    }
}
