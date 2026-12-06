using Microsoft.AspNetCore.Identity;
using Sprint3.DTOs;
using Sprint3.Models;
using Sprint3.Repositories;
using Sprint3.Security;

namespace Sprint3.Services;

public interface IAuthService
{
    Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken);
    Task<AccountResponse> CreateProfessorAccountAsync(CreateProfessorAccountRequest request, CancellationToken cancellationToken);
    Task<IReadOnlyList<ProfessorAccountResponse>> GetProfessorAccountsAsync(CancellationToken cancellationToken);
    Task<ProfessorAccountResponse> ResetProfessorPasswordAsync(int accountId, ResetProfessorPasswordRequest request, CancellationToken cancellationToken);
    Task<ProfessorAccountResponse> SetProfessorAccountStatusAsync(int accountId, SetProfessorAccountStatusRequest request, CancellationToken cancellationToken);
}

public sealed class AuthService(
    IUserAccountRepository accounts,
    IRepository<Professor> professors,
    IPasswordHasher<UserAccount> passwordHasher,
    IJwtTokenService tokens) : IAuthService
{
    public async Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken)
    {
        var email = ValueNormalization.Email(request.Email);
        var account = await accounts.GetByEmailAsync(email, cancellationToken);
        if (account is null || !account.IsActive)
            throw new DomainException(StatusCodes.Status401Unauthorized, "E-mail ou senha inválidos.");

        var verification = passwordHasher.VerifyHashedPassword(account, account.PasswordHash, request.Password);
        if (verification == PasswordVerificationResult.Failed)
            throw new DomainException(StatusCodes.Status401Unauthorized, "E-mail ou senha inválidos.");

        if (verification == PasswordVerificationResult.SuccessRehashNeeded)
        {
            account.PasswordHash = passwordHasher.HashPassword(account, request.Password);
            await accounts.SaveChangesAsync(cancellationToken);
        }

        if (account.Role == UserRoles.Professor)
        {
            var professor = account.ProfessorId.HasValue
                ? await professors.GetByIdAsync(account.ProfessorId.Value, cancellationToken)
                : null;
            if (professor is null || !professor.IsActive)
                throw new DomainException(StatusCodes.Status401Unauthorized, "Conta de professor sem vínculo ativo.");
        }

        return tokens.CreateToken(account);
    }

    public async Task<AccountResponse> CreateProfessorAccountAsync(CreateProfessorAccountRequest request, CancellationToken cancellationToken)
    {
        var email = ValueNormalization.Email(request.Email);
        if (await accounts.EmailExistsAsync(email, cancellationToken))
            throw DomainException.Conflict("Já existe uma conta com este e-mail.");
        if (await accounts.ProfessorHasAccountAsync(request.ProfessorId, cancellationToken))
            throw DomainException.Conflict("O professor já possui uma conta vinculada.");

        var professor = await professors.GetByIdAsync(request.ProfessorId, cancellationToken)
            ?? throw DomainException.NotFound($"Professor {request.ProfessorId} não encontrado.");
        if (!professor.IsActive)
            throw DomainException.Conflict("Não é possível criar uma conta para um professor inativo.");

        var account = new UserAccount
        {
            Email = email,
            Role = UserRoles.Professor,
            ProfessorId = professor.Id,
            IsActive = true,
            PasswordHash = string.Empty
        };
        account.PasswordHash = passwordHasher.HashPassword(account, request.Password);
        await accounts.AddAsync(account, cancellationToken);
        await accounts.SaveChangesAsync(cancellationToken);
        return new AccountResponse(account.Id, account.Email, account.Role, account.ProfessorId);
    }

    public async Task<IReadOnlyList<ProfessorAccountResponse>> GetProfessorAccountsAsync(CancellationToken cancellationToken) =>
        (await accounts.GetProfessorAccountsAsync(cancellationToken)).Select(MapProfessorAccount).ToArray();

    public async Task<ProfessorAccountResponse> ResetProfessorPasswordAsync(
        int accountId,
        ResetProfessorPasswordRequest request,
        CancellationToken cancellationToken)
    {
        var account = await FindProfessorAccountAsync(accountId, cancellationToken);
        account.PasswordHash = passwordHasher.HashPassword(account, request.NewPassword);
        account.SessionVersion++;
        await accounts.SaveChangesAsync(cancellationToken);
        return MapProfessorAccount(account);
    }

    public async Task<ProfessorAccountResponse> SetProfessorAccountStatusAsync(
        int accountId,
        SetProfessorAccountStatusRequest request,
        CancellationToken cancellationToken)
    {
        var account = await FindProfessorAccountAsync(accountId, cancellationToken);
        var isActive = request.IsActive
            ?? throw new DomainException(StatusCodes.Status400BadRequest, "Informe se a conta deve ficar ativa.");
        if (isActive && account.Professor is { IsActive: false })
            throw DomainException.Conflict("Não é possível liberar o acesso de um professor inativo.");

        if (account.IsActive != isActive)
        {
            account.IsActive = isActive;
            account.SessionVersion++;
        }
        await accounts.SaveChangesAsync(cancellationToken);
        return MapProfessorAccount(account);
    }

    private async Task<UserAccount> FindProfessorAccountAsync(int accountId, CancellationToken cancellationToken) =>
        await accounts.GetProfessorAccountByIdAsync(accountId, cancellationToken)
        ?? throw DomainException.NotFound($"Conta docente {accountId} não encontrada.");

    private static ProfessorAccountResponse MapProfessorAccount(UserAccount account) => new(
        account.Id,
        account.ProfessorId ?? 0,
        account.Professor?.FullName ?? string.Empty,
        account.Email,
        account.IsActive);
}
