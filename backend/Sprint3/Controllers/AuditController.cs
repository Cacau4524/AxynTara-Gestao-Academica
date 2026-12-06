using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sprint3.DTOs;
using Sprint3.Security;
using Sprint3.Services;

namespace Sprint3.Controllers;

[ApiController]
[Authorize(Roles = UserRoles.Admin)]
[Route("api/audit")]
public sealed class AuditController(IAuditTrailService auditTrail) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<AuditEntryResponse>), StatusCodes.Status200OK)]
    public Task<IReadOnlyList<AuditEntryResponse>> GetRecent([FromQuery] int take = 100, CancellationToken cancellationToken = default) =>
        auditTrail.GetRecentAsync(take, cancellationToken);
}
