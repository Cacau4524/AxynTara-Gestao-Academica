using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sprint3.DTOs;
using Sprint3.Security;
using Sprint3.Services;

namespace Sprint3.Controllers;

[ApiController]
[Authorize]
[Route("api/classes")]
public sealed class ClassesController(ISchoolClassService classes) : ControllerBase
{
    [HttpGet]
    public Task<IReadOnlyList<SchoolClassResponse>> GetAll(CancellationToken cancellationToken) =>
        classes.GetAllAsync(UserScope.ProfessorId(User), cancellationToken);

    [HttpGet("{id:int}")]
    public Task<SchoolClassResponse> GetById(int id, CancellationToken cancellationToken) =>
        classes.GetAsync(id, UserScope.ProfessorId(User), cancellationToken);

    [HttpPost]
    [Authorize(Roles = UserRoles.Admin)]
    public async Task<ActionResult<SchoolClassResponse>> Create(SaveSchoolClassRequest request, CancellationToken cancellationToken)
    {
        var schoolClass = await classes.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = schoolClass.Id }, schoolClass);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = UserRoles.Admin)]
    public Task<SchoolClassResponse> Update(int id, SaveSchoolClassRequest request, CancellationToken cancellationToken) =>
        classes.UpdateAsync(id, request, cancellationToken);

    [HttpDelete("{id:int}")]
    [Authorize(Roles = UserRoles.Admin)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await classes.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
