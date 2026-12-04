using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sprint3.Data;
using Sprint3.DTOs;
using Sprint3.Security;

namespace Sprint3.Controllers;

[ApiController]
[Authorize]
[Route("api/dashboard")]
public sealed class DashboardController(ApplicationDbContext database) : ControllerBase
{
    [HttpGet("summary")]
    [ProducesResponseType(typeof(DashboardSummaryResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<DashboardSummaryResponse>> GetSummary(CancellationToken cancellationToken)
    {
        var professorId = UserScope.ProfessorId(User);
        var visibleClasses = database.Classes.AsNoTracking();
        if (professorId.HasValue)
            visibleClasses = visibleClasses.Where(schoolClass => schoolClass.ProfessorId == professorId.Value);

        var visibleClassIds = visibleClasses.Select(schoolClass => schoolClass.Id);
        var activeStudents = database.Students.AsNoTracking().Where(student => student.IsActive);
        if (professorId.HasValue)
            activeStudents = activeStudents.Where(student => database.Enrollments.AsNoTracking()
                .Any(enrollment => enrollment.StudentId == student.Id && visibleClassIds.Contains(enrollment.SchoolClassId)));

        var gradeQuery = database.Grades.AsNoTracking()
            .Where(grade => visibleClassIds.Contains(grade.Enrollment!.SchoolClassId));
        var assessmentCount = await gradeQuery.CountAsync(cancellationToken);
        decimal? average = assessmentCount == 0
            ? null
            : Math.Round(await gradeQuery.AverageAsync(grade => grade.Value, cancellationToken), 2);

        int? professorCount = professorId.HasValue
            ? null
            : await database.Professors.AsNoTracking().CountAsync(professor => professor.IsActive, cancellationToken);

        var response = new DashboardSummaryResponse(
            await activeStudents.CountAsync(cancellationToken),
            professorCount,
            await visibleClasses.CountAsync(schoolClass => schoolClass.IsActive, cancellationToken),
            await database.Enrollments.AsNoTracking().CountAsync(enrollment => visibleClassIds.Contains(enrollment.SchoolClassId), cancellationToken),
            assessmentCount,
            average);
        return Ok(response);
    }
}
