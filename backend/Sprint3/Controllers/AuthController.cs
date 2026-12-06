using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Sprint3.DTOs;
using Sprint3.Security;
using Sprint3.Services;

namespace Sprint3.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController(IAuthService auth) : ControllerBase
{
    [HttpPost("login")]
    [AllowAnonymous]
    [EnableRateLimiting("login")]
    [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public Task<LoginResponse> Login(LoginRequest request, CancellationToken cancellationToken) =>
        auth.LoginAsync(request, cancellationToken);

    [HttpPost("professor-accounts")]
    [Authorize(Roles = UserRoles.Admin)]
    [ProducesResponseType(typeof(AccountResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public Task<AccountResponse> CreateProfessorAccount(CreateProfessorAccountRequest request, CancellationToken cancellationToken) =>
        auth.CreateProfessorAccountAsync(request, cancellationToken);

    [HttpGet("professor-accounts")]
    [Authorize(Roles = UserRoles.Admin)]
    [ProducesResponseType(typeof(IReadOnlyList<ProfessorAccountResponse>), StatusCodes.Status200OK)]
    public Task<IReadOnlyList<ProfessorAccountResponse>> GetProfessorAccounts(CancellationToken cancellationToken) =>
        auth.GetProfessorAccountsAsync(cancellationToken);

    [HttpPut("professor-accounts/{id:int}/password")]
    [Authorize(Roles = UserRoles.Admin)]
    [ProducesResponseType(typeof(ProfessorAccountResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public Task<ProfessorAccountResponse> ResetProfessorPassword(
        int id,
        ResetProfessorPasswordRequest request,
        CancellationToken cancellationToken) =>
        auth.ResetProfessorPasswordAsync(id, request, cancellationToken);

    [HttpPut("professor-accounts/{id:int}/status")]
    [Authorize(Roles = UserRoles.Admin)]
    [ProducesResponseType(typeof(ProfessorAccountResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public Task<ProfessorAccountResponse> SetProfessorAccountStatus(
        int id,
        SetProfessorAccountStatusRequest request,
        CancellationToken cancellationToken) =>
        auth.SetProfessorAccountStatusAsync(id, request, cancellationToken);
}
