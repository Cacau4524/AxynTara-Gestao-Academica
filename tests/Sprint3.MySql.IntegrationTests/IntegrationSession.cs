using System.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Sprint3.Data;

internal sealed class IntegrationSession : IAsyncDisposable
{
    private readonly IDbContextTransaction transaction;

    private IntegrationSession(ApplicationDbContext db, IDbContextTransaction transaction)
    {
        Db = db;
        this.transaction = transaction;
    }

    public ApplicationDbContext Db { get; }

    public static async Task<IntegrationSession> BeginAsync(IntegrationTarget target, CancellationToken cancellationToken = default)
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseMySQL(target.ConnectionString)
            .Options;
        var db = new ApplicationDbContext(options);
        try
        {
            var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.ReadCommitted, cancellationToken);
            return new IntegrationSession(db, transaction);
        }
        catch
        {
            await db.DisposeAsync();
            throw;
        }
    }

    public async ValueTask DisposeAsync()
    {
        await transaction.RollbackAsync();
        await transaction.DisposeAsync();
        await Db.DisposeAsync();
    }
}
