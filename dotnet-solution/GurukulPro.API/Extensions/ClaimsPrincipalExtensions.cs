using System.Security.Claims;

namespace GurukulPro.API.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static Guid GetSchoolId(this ClaimsPrincipal user)
    {
        var schoolIdClaim = user.FindFirst("school_id")?.Value;
        return Guid.TryParse(schoolIdClaim, out var id) ? id : Guid.Empty;
    }

    public static Guid GetUserId(this ClaimsPrincipal user)
    {
        var idClaim = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return Guid.TryParse(idClaim, out var id) ? id : Guid.Empty;
    }

    public static string GetEmail(this ClaimsPrincipal user)
    {
        return user.FindFirst(ClaimTypes.Email)?.Value ?? string.Empty;
    }

    public static string GetRole(this ClaimsPrincipal user)
    {
        return user.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;
    }
}
