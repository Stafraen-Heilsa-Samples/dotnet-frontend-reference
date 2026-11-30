namespace Directorate.Health.AuthorizationUI.Pages.PagesShared.Constants;

/// <summary>
/// Provides constant values for query string parameter names used throughout the application.
/// These constants ensure consistent naming when building URLs and reading query parameters.
/// </summary>
/// <remarks>
/// Using constants for query string parameter names helps prevent typos and makes it easier
/// to refactor parameter names across the codebase. These are particularly important for
/// HTMX requests where query parameters control page handler routing.
/// </remarks>
public static class QueryString
{
    /// <summary>
    /// The query string parameter name used by ASP.NET Core Razor Pages to specify
    /// which page handler method should process the request.
    /// </summary>
    /// <value>The string literal "handler".</value>
    /// <remarks>
    /// In Razor Pages, the handler parameter is used to route requests to specific
    /// handler methods (e.g., OnGetEditUser, OnPostCreateUser). When building URLs
    /// for HTMX requests, this parameter specifies which handler to invoke.
    /// For example, <c>?handler=EditUser</c> routes to <c>OnGetEditUser</c> or
    /// <c>OnPostEditUser</c> depending on the HTTP method.
    /// </remarks>
    public static readonly string Handler = "handler";
}
