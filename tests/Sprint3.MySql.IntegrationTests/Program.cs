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
Console.WriteLine("A conexão e as migrations serão testadas nas próximas etapas do verificador.");
return 0;
