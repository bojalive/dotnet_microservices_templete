using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace AuthService.API.Filters;

/// <summary>
/// Auth filter for Keycloak realm_access roles. Use on controllers/actions
/// when Keycloak is the identity provider and roles live in realm_access claim.
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class RequireKeycloakRoleAttribute(params string[] roles) : Attribute, IAuthorizationFilter
{
    public void OnAuthorization(AuthorizationFilterContext context)
    {
        if (context.HttpContext.User.Identity?.IsAuthenticated != true)
        {
            context.Result = new UnauthorizedObjectResult(new { message = "Authentication required." });
            return;
        }

        var realmAccessClaim = context.HttpContext.User.FindFirst("realm_access")?.Value;
        if (string.IsNullOrEmpty(realmAccessClaim))
        {
            context.Result = new ForbidResult();
            return;
        }

        try
        {
            var realmAccess = JsonSerializer.Deserialize<RealmAccess>(realmAccessClaim);
            var hasRole = roles.Any(role => realmAccess?.Roles?.Contains(role) == true);
            if (!hasRole)
                context.Result = new ForbidResult();
        }
        catch
        {
            context.Result = new ForbidResult();
        }
    }

    private record RealmAccess(string[]? Roles);
}

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class RequireAuthenticatedUserAttribute : Attribute, IAuthorizationFilter
{
    public void OnAuthorization(AuthorizationFilterContext context)
    {
        if (context.HttpContext.User.Identity?.IsAuthenticated != true)
            context.Result = new UnauthorizedObjectResult(new { message = "Authentication required." });
    }
}
