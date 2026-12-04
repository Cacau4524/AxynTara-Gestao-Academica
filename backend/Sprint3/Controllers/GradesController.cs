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
        grades.GetAllAsync(studentId, UserScope.ProfessorId(User), cancellationToken);

    [HttpPost]
    [Authorize(Roles = UserRoles.Admin + "," + UserRoles.Professor)]
    public async Task<ActionResult<GradeResponse>> Create(SaveGradeRequest request, CancellationToken cancellationToken)
    {
        var grade = await grades.CreateAsync(request, UserScope.ProfessorId(User), cancellationToken);
        return CreatedAtAction(nameof(GetAll), new { studentId = grade.StudentId }, grade);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = UserRoles.Admin + "," + UserRoles.Professor)]
    public Task<GradeResponse> Update(int id, SaveGradeRequest request, CancellationToken cancellationToken) =>
        grades.UpdateAsync(id, request, UserScope.ProfessorId(User), cancellationToken);

    [HttpDelete("{id:int}")]
    [Authorize(Roles = UserRoles.Admin + "," + UserRoles.Professor)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await grades.DeleteAsync(id, UserScope.ProfessorId(User), cancellationToken);
        return NoContent();
    }
}
