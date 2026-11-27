using Microsoft.AspNetCore.Identity;
using Sprint3.Models;
using Sprint3.Repositories;
using Sprint3.Security;

namespace Sprint3.Services;

public sealed class AdminBootstrapper(
    IConfiguration configuration,
    IUserAccountRepository accounts,
    IPasswordHasher<UserAccount> passwordHasher,
    ILogger<AdminBootstrapper> logger)
{
    public async Task EnsureAdminAsync(CancellationToken cancellationToken = default)
    {
        var email = configuration["BootstrapAdmin:Email"];
        var password = configuration["BootstrapAdmin:Password"];
        if (string.IsNullOrWhiteSpace(email) && string.IsNullOrWhiteSpace(password))
            return;
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            throw new InvalidOperationException("Configure BootstrapAdmin:Email e BootstrapAdmin:Password em conjunto.");
        if (password.Length < 12)
            throw new InvalidOperationException("A senha inicial do administrador deve ter ao menos 12 caracteres.");

        var normalizedEmail = ValueNormalization.Email(email);
        if (await accounts.EmailExistsAsync(normalizedEmail, cancellationToken))
            return;

        var account = new UserAccount
        {
            Email = normalizedEmail,
            Role = UserRoles.Admin,
            PasswordHash = string.Empty,
            IsActive = true
        };
        account.PasswordHash = passwordHasher.HashPassword(account, password);
        await accounts.AddAsync(account, cancellationToken);
        await accounts.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Bootstrap administrator account created for {Email}.", normalizedEmail);
    }
}
