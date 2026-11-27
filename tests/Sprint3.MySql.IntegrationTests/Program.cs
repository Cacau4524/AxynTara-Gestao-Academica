using MySql.Data.MySqlClient;

const string connectionStringVariable = "ConnectionStrings__IntegrationTest";
const string expectedDatabase = "academic_management_integration";

var connectionString = Environment.GetEnvironmentVariable(connectionStringVariable)
    ?? Environment.GetEnvironmentVariable(connectionStringVariable, EnvironmentVariableTarget.User);

if (string.IsNullOrWhiteSpace(connectionString))
{
    Console.Error.WriteLine($"Configure a variável de usuário {connectionStringVariable} para executar os testes MySQL.");
    return 2;
}

MySqlConnectionStringBuilder settings;
try
{
    settings = new MySqlConnectionStringBuilder(connectionString);
}
catch (ArgumentException)
{
    Console.Error.WriteLine("A variável ConnectionStrings__IntegrationTest não contém uma connection string MySQL válida.");
    return 2;
}

if (!string.Equals(settings.Database, expectedDatabase, StringComparison.OrdinalIgnoreCase))
{
    Console.Error.WriteLine($"Os testes aceitam apenas o schema isolado '{expectedDatabase}'. Nenhum banco foi acessado.");
    return 2;
}

Console.WriteLine($"Destino MySQL autorizado para testes: {settings.Server}:{settings.Port}/{settings.Database}.");
Console.WriteLine("A conexão e as migrations serão testadas nas próximas etapas do verificador.");
return 0;
