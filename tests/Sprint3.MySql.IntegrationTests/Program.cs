using MySql.Data.MySqlClient;
using Microsoft.EntityFrameworkCore;
using Sprint3.Data;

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
    await connection.CloseAsync();

    var options = new DbContextOptionsBuilder<ApplicationDbContext>()
        .UseMySQL(target.ConnectionString)
        .Options;
    await using (var db = new ApplicationDbContext(options))
        await db.Database.MigrateAsync();

    await connection.OpenAsync();
    var migratedTables = await IntegrationSchemaInspector.ReadTableNamesAsync(connection);
    if (IntegrationSchemaPolicy.Assess(migratedTables) != IntegrationSchemaState.ExistingProjectSchema)
    {
        Console.Error.WriteLine("FAIL o schema pós-migration não contém exatamente as tabelas esperadas.");
        return 4;
    }

    var postMigrationUnsafeState = await IntegrationSchemaInspector.FindUnsafeSchemaStateAsync(connection, migratedTables);
    if (postMigrationUnsafeState is not null)
    {
        Console.Error.WriteLine($"FAIL validação pós-migration: {postMigrationUnsafeState}");
        return 4;
    }

    Console.WriteLine($"PASS migration aplicada/verificada; {migratedTables.Count} tabelas esperadas no schema de teste.");
    await using (var session = await IntegrationSession.BeginAsync(target))
        Console.WriteLine("PASS transação MySQL de cenário aberta; será revertida ao terminar o runner.");

    return 0;
}
catch (MySqlException exception)
{
    Console.Error.WriteLine($"FAIL etapa MySQL recusada (código {exception.Number}). CRUD não foi iniciado; confira o schema isolado antes de repetir, pois DDL pode ter sido aplicado parcialmente.");
    return 1;
}
catch (Exception exception) when (exception is not OperationCanceledException)
{
    Console.Error.WriteLine($"FAIL preparação MySQL ({exception.GetType().Name}). CRUD não foi iniciado; confira o schema isolado antes de repetir.");
    return 4;
}
