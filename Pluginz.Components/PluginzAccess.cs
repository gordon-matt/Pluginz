using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components.Authorization;

namespace Pluginz.Components;

/// <summary>
/// Plugins are code that runs inside the host, so the admin fails closed: when authentication or a policy is
/// required and the host has no auth services, nobody gets in.
/// </summary>
public static class PluginzAccess
{
    /// <summary>Whether the current circuit's user may view plugins.</summary>
    /// <param name="options">The authentication and policy settings.</param>
    /// <param name="services">Used to read the circuit user and, when a policy is set, the authorization service.</param>
    /// <returns>
    /// <see langword="true"/> when <see cref="PluginzOptions.RequireAuthentication"/> is off and <see cref="PluginzOptions.ReadPolicy"/> is blank.
    /// Otherwise the circuit user must be authenticated, or must satisfy that policy.
    /// No user, no authentication state, or a missing authorization service is denied.
    /// </returns>
    public static Task<bool> CanReadAsync(PluginzOptions options, IServiceProvider services) =>
        AllowAsync(options, services, options.ReadPolicy, user: null);

    /// <summary>Whether the current circuit's user may install, remove, enable, disable and upload plugins.</summary>
    /// <param name="options">The authentication and policy settings.</param>
    /// <param name="services">Used to read the circuit user and, when a policy is set, the authorization service.</param>
    /// <returns>
    /// The same rules as <see cref="CanReadAsync"/>, using <see cref="PluginzOptions.ManagePolicy"/> when it is set and
    /// <see cref="PluginzOptions.ReadPolicy"/> otherwise.
    /// </returns>
    public static Task<bool> CanManageAsync(PluginzOptions options, IServiceProvider services) =>
        AllowAsync(options, services, options.ManagePolicy ?? options.ReadPolicy, user: null);

    /// <summary>
    /// Whether <paramref name="user"/> may change plugins. Pass the HTTP user from an endpoint. The Blazor
    /// authentication-state provider throws when it is resolved outside a component.
    /// </summary>
    /// <param name="options">The authentication and policy settings.</param>
    /// <param name="services">Used for authorization, and for the circuit user when <paramref name="user"/> is <see langword="null"/>.</param>
    /// <param name="user">The caller. <see langword="null"/> reads the circuit user instead.</param>
    /// <returns>The same result as <see cref="CanManageAsync(PluginzOptions, IServiceProvider)"/> for that caller.</returns>
    public static Task<bool> CanManageAsync(PluginzOptions options, IServiceProvider services, ClaimsPrincipal? user) =>
        AllowAsync(options, services, options.ManagePolicy ?? options.ReadPolicy, user);

    private static async Task<bool> AllowAsync(PluginzOptions options, IServiceProvider services, string? policy, ClaimsPrincipal? user)
    {
        if (!options.RequireAuthentication && string.IsNullOrWhiteSpace(policy))
        {
            return true;
        }

        user ??= await UserFromCircuitAsync(services);
        if (user is null)
        {
            return false;
        }

        if (!string.IsNullOrWhiteSpace(policy))
        {
            var authorization = services.GetService<IAuthorizationService>();
            return authorization is not null && (await authorization.AuthorizeAsync(user, policy)).Succeeded;
        }

        return user.Identity?.IsAuthenticated == true;
    }

    private static async Task<ClaimsPrincipal?> UserFromCircuitAsync(IServiceProvider services)
    {
        var authState = services.GetService<AuthenticationStateProvider>();
        if (authState is null)
        {
            return null;
        }

        var state = await authState.GetAuthenticationStateAsync();
        return state.User;
    }
}