using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Sprint3.Services;

namespace Sprint3.Security;

public static class UserScope
{
    public static int? ProfessorId(ClaimsPrincipal user)
    {
        if (user.IsInRole(UserRoles.Admin))
            return null;

        return user.IsInRole(UserRoles.Professor)
            && int.TryParse(user.FindFirst(UserClaims.ProfessorId)?.Value, out var professorId)
            && professorId > 0
                ? professorId
                : throw new DomainException(StatusCodes.Status403Forbidden, "A conta de professor não possui vínculo acadêmico válido.");
    }
}
