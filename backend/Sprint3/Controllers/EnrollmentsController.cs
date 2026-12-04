using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sprint3.DTOs;
using Sprint3.Security;
using Sprint3.Services;

namespace Sprint3.Controllers;

[ApiController]
[Authorize]
[Route("api/enrollments")]
public sealed class EnrollmentsController(IEnrollmentService enrollments) : ControllerBase
{
    [HttpGet]
    public Task<IReadOnlyList<EnrollmentResponse>> GetAll([FromQuery] int? schoolClassId, CancellationToken cancellationToken) =>
        enrollments.GetAllAsync(schoolClassId, UserScope.ProfessorId(User), cancellationToken);

    [HttpPost]
    [Authorize(Roles = UserRoles.Admin)]
    public async Task<ActionResult<EnrollmentResponse>> Create(SaveEnrollmentRequest request, CancellationToken cancellationToken)
    {
        var enrollment = await enrollments.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetAll), new { schoolClassId = enrollment.SchoolClassId }, enrollment);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = UserRoles.Admin)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await enrollments.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
