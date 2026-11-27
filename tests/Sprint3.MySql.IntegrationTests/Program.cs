using MySql.Data.MySqlClient;

if (args.Contains("--self-test", StringComparer.Ordinal))
    return IntegrationTargetTests.Run();

const string connectionStringVariable = IntegrationTarget.ConnectionStringVariable;
var connectionString = Environment.GetEnvironmentVariable(connectionStringVariable)
    ?? Environment.GetEnvironmentVariable(connectionStringVariable, EnvironmentVariableTarget.User);

if (!IntegrationTarget.TryCreate(connectionString, out var target, out var error))
{
    Console.Error.WriteLine(error);
    return 2;
}

Console.WriteLine($"Destino MySQL autorizado para testes: {target.Server}:{target.Port}/{target.Database}.");
try
{
    await using var connection = new MySqlConnection(target.ConnectionString);
    await connection.OpenAsync();
    if (!string.Equals(connection.Database, IntegrationTarget.ExpectedDatabase, StringComparison.OrdinalIgnoreCase))
    {
        Console.Error.WriteLine("FAIL a sessão MySQL abriu um schema diferente do schema de teste autorizado.");
        return 1;
    }

    Console.WriteLine($"PASS conexão autenticada no MySQL {connection.ServerVersion}, schema {connection.Database}.");
    var tables = await IntegrationSchemaInspector.ReadTableNamesAsync(connection);
    var schemaState = IntegrationSchemaPolicy.Assess(tables);
    if (schemaState == IntegrationSchemaState.Unsafe)
    {
        Console.Error.WriteLine($"FAIL schema contém {tables.Count} tabelas inesperadas; nenhuma migration foi executada.");
        return 3;
    }

    var unsafeState = await IntegrationSchemaInspector.FindUnsafeSchemaStateAsync(connection, tables);
    if (unsafeState is not null)
    {
        Console.Error.WriteLine($"FAIL {unsafeState} Nenhuma migration ou operação CRUD foi executada.");
        return 3;
    }

    Console.WriteLine($"PASS inspeção somente leitura: estado {schemaState}, {tables.Count} tabelas.");
    return 0;
}
catch (MySqlException exception)
{
    Console.Error.WriteLine($"FAIL conexão MySQL recusada (código {exception.Number}). Verifique serviço, usuário e senha; nenhum dado foi alterado.");
    return 1;
}
