using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sprint3.DTOs;
using Sprint3.Security;
using Sprint3.Services;

namespace Sprint3.Controllers;

[ApiController]
[Authorize]
[Route("api/disciplines")]
public sealed class DisciplinesController(IDisciplineService disciplines) : ControllerBase
{
    [HttpGet]
    public Task<IReadOnlyList<DisciplineResponse>> GetAll(CancellationToken cancellationToken) =>
        disciplines.GetAllAsync(cancellationToken);

    [HttpGet("{id:int}")]
    public Task<DisciplineResponse> GetById(int id, CancellationToken cancellationToken) =>
        disciplines.GetAsync(id, cancellationToken);

    [HttpPost]
    [Authorize(Roles = UserRoles.Admin)]
    public async Task<ActionResult<DisciplineResponse>> Create(SaveDisciplineRequest request, CancellationToken cancellationToken)
    {
        var discipline = await disciplines.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = discipline.Id }, discipline);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = UserRoles.Admin)]
    public Task<DisciplineResponse> Update(int id, SaveDisciplineRequest request, CancellationToken cancellationToken) =>
        disciplines.UpdateAsync(id, request, cancellationToken);

    [HttpDelete("{id:int}")]
    [Authorize(Roles = UserRoles.Admin)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await disciplines.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
