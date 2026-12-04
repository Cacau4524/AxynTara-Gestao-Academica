using System.Net;
using MySql.Data.MySqlClient;

internal sealed record IntegrationTarget(string ConnectionString, string Server, uint Port, string Database)
{
    public const string ConnectionStringVariable = "ConnectionStrings__IntegrationTest";
    public const string ExpectedDatabase = "academic_management_integration";
    public const string ExpectedUser = "academic_integration";

    public static bool TryCreate(string? connectionString, out IntegrationTarget target, out string error)
    {
        target = null!;
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            error = $"Configure a variável de usuário {ConnectionStringVariable} para executar os testes MySQL.";
            return false;
        }

        MySqlConnectionStringBuilder settings;
        try
        {
            settings = new MySqlConnectionStringBuilder(connectionString);
        }
        catch (Exception exception) when (exception is ArgumentException or MySqlException)
        {
            error = $"A variável {ConnectionStringVariable} não contém uma connection string MySQL válida.";
            return false;
        }

        if (!string.Equals(settings.Database, ExpectedDatabase, StringComparison.OrdinalIgnoreCase))
        {
            error = $"Os testes aceitam apenas o schema isolado '{ExpectedDatabase}'. Nenhum banco foi acessado.";
            return false;
        }

        if (!IsLoopback(settings.Server))
        {
            error = "Os testes MySQL aceitam conexões somente para localhost ou um endereço de loopback. Nenhum banco foi acessado.";
            return false;
        }

        if (!string.Equals(settings.UserID, ExpectedUser, StringComparison.Ordinal))
        {
            error = $"Os testes exigem o usuário MySQL restrito '{ExpectedUser}'. Nenhum banco foi acessado.";
            return false;
        }

        if (string.IsNullOrWhiteSpace(settings.Password))
        {
            error = "A connection string de integração precisa conter a senha do usuário de teste.";
            return false;
        }

        target = new IntegrationTarget(settings.ConnectionString, settings.Server, settings.Port, settings.Database);
        error = string.Empty;
        return true;
    }

    private static bool IsLoopback(string host) =>
        string.Equals(host, "localhost", StringComparison.OrdinalIgnoreCase)
        || IPAddress.TryParse(host, out var address) && IPAddress.IsLoopback(address);
}
