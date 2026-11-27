using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sprint3.DTOs;
using Sprint3.Security;
using Sprint3.Services;

namespace Sprint3.Controllers;

[ApiController]
[Authorize]
[Route("api/grades")]
public sealed class GradesController(IGradeService grades) : ControllerBase
{
    [HttpGet]
    public Task<IReadOnlyList<GradeResponse>> GetAll([FromQuery] int? studentId, CancellationToken cancellationToken) =>
        grades.GetAllAsync(studentId, cancellationToken);

    [HttpPost]
    [Authorize(Roles = UserRoles.Admin + "," + UserRoles.Professor)]
    public async Task<ActionResult<GradeResponse>> Create(SaveGradeRequest request, CancellationToken cancellationToken)
    {
        var grade = await grades.CreateAsync(request, GetProfessorScope(), cancellationToken);
        return CreatedAtAction(nameof(GetAll), new { studentId = grade.StudentId }, grade);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = UserRoles.Admin + "," + UserRoles.Professor)]
    public Task<GradeResponse> Update(int id, SaveGradeRequest request, CancellationToken cancellationToken) =>
        grades.UpdateAsync(id, request, GetProfessorScope(), cancellationToken);

    [HttpDelete("{id:int}")]
    [Authorize(Roles = UserRoles.Admin + "," + UserRoles.Professor)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await grades.DeleteAsync(id, GetProfessorScope(), cancellationToken);
        return NoContent();
    }

    private int? GetProfessorScope()
    {
        if (User.IsInRole(UserRoles.Admin))
            return null;

        return int.TryParse(User.FindFirst(UserClaims.ProfessorId)?.Value, out var id)
            ? id
            : throw new DomainException(StatusCodes.Status403Forbidden, "A conta de professor não possui vínculo acadêmico válido.");
    }
}
