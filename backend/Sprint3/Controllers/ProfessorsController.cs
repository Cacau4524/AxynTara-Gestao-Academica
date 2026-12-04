using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sprint3.DTOs;
using Sprint3.Security;
using Sprint3.Services;

namespace Sprint3.Controllers;

[ApiController]
[Authorize(Roles = UserRoles.Admin)]
[Route("api/professors")]
public sealed class ProfessorsController(IProfessorService professors) : ControllerBase
{
    [HttpGet]
    public Task<IReadOnlyList<ProfessorResponse>> GetAll(CancellationToken cancellationToken) =>
        professors.GetAllAsync(cancellationToken);

    [HttpGet("{id:int}")]
    public Task<ProfessorResponse> GetById(int id, CancellationToken cancellationToken) =>
        professors.GetAsync(id, cancellationToken);

    [HttpPost]
    [Authorize(Roles = UserRoles.Admin)]
    public async Task<ActionResult<ProfessorResponse>> Create(SaveProfessorRequest request, CancellationToken cancellationToken)
    {
        var professor = await professors.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = professor.Id }, professor);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = UserRoles.Admin)]
    public Task<ProfessorResponse> Update(int id, SaveProfessorRequest request, CancellationToken cancellationToken) =>
        professors.UpdateAsync(id, request, cancellationToken);

    [HttpDelete("{id:int}")]
    [Authorize(Roles = UserRoles.Admin)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await professors.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
