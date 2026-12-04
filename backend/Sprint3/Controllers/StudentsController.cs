using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sprint3.DTOs;
using Sprint3.Security;
using Sprint3.Services;

namespace Sprint3.Controllers;

[ApiController]
[Authorize]
[Route("api/students")]
public sealed class StudentsController(IStudentService students, IStudentAverageService averages) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<StudentResponse>), StatusCodes.Status200OK)]
    public Task<IReadOnlyList<StudentResponse>> GetAll(CancellationToken cancellationToken) =>
        students.GetAllAsync(UserScope.ProfessorId(User), cancellationToken);

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(StudentResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public Task<StudentResponse> GetById(int id, CancellationToken cancellationToken) =>
        students.GetAsync(id, UserScope.ProfessorId(User), cancellationToken);

    [HttpGet("{id:int}/average")]
    [ProducesResponseType(typeof(StudentAverageResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public Task<StudentAverageResponse> GetAverage(int id, CancellationToken cancellationToken) =>
        averages.GetAsync(id, UserScope.ProfessorId(User), cancellationToken);

    [HttpPost]
    [Authorize(Roles = UserRoles.Admin)]
    [ProducesResponseType(typeof(StudentResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<StudentResponse>> Create(SaveStudentRequest request, CancellationToken cancellationToken)
    {
        var student = await students.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = student.Id }, student);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = UserRoles.Admin)]
    [ProducesResponseType(typeof(StudentResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public Task<StudentResponse> Update(int id, SaveStudentRequest request, CancellationToken cancellationToken) =>
        students.UpdateAsync(id, request, cancellationToken);

    [HttpDelete("{id:int}")]
    [Authorize(Roles = UserRoles.Admin)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await students.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
