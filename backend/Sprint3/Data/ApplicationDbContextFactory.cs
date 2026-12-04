using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Sprint3.Data;

public sealed class ApplicationDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
{
    public ApplicationDbContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection")
            ?? "Server=localhost;Port=3306;Database=academic_management;User ID=academic_app;Password=CHANGE_ME;";

        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseMySQL(connectionString)
            .Options;

        return new ApplicationDbContext(options);
    }
}
