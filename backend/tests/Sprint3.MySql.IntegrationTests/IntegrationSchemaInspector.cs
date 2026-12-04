using MySql.Data.MySqlClient;

internal static class IntegrationSchemaInspector
{
    private static readonly string[] DataTables = ["people", "disciplines", "school_classes", "enrollments", "grades", "user_accounts"];

    public static async Task<IReadOnlyList<string>> ReadTableNamesAsync(
        MySqlConnection connection,
        CancellationToken cancellationToken = default)
    {
        const string sql = "SELECT TABLE_NAME FROM information_schema.tables WHERE TABLE_SCHEMA = @schema ORDER BY TABLE_NAME";
        await using var command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@schema", connection.Database);

        var tableNames = new List<string>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
            tableNames.Add(reader.GetString(0));

        return tableNames;
    }

    public static async Task<string?> FindUnsafeSchemaStateAsync(
        MySqlConnection connection,
        IReadOnlyCollection<string> tableNames,
        CancellationToken cancellationToken = default)
    {
        var schemaState = IntegrationSchemaPolicy.Assess(tableNames);
        if (schemaState == IntegrationSchemaState.Fresh)
            return null;
        if (schemaState == IntegrationSchemaState.Unsafe)
            return "O schema contém tabelas que não pertencem ao projeto.";

        const string migrationSql = "SELECT MigrationId FROM `__EFMigrationsHistory` ORDER BY MigrationId";
        await using (var migrationCommand = new MySqlCommand(migrationSql, connection))
        {
            var migrationIds = new List<string>();
            await using var reader = await migrationCommand.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
                migrationIds.Add(reader.GetString(0));

            if (migrationIds.Count != 1 || migrationIds[0] != IntegrationSchemaPolicy.ExpectedMigration)
                return "O histórico de migrations não corresponde à migration inicial esperada.";
        }

        foreach (var tableName in DataTables)
        {
            var sql = $"SELECT COUNT(*) FROM `{tableName}`";
            await using var countCommand = new MySqlCommand(sql, connection);
            var rowCount = Convert.ToInt64(await countCommand.ExecuteScalarAsync(cancellationToken));
            if (rowCount != 0)
                return $"A tabela '{tableName}' já contém dados; nenhum teste será executado.";
        }

        return null;
    }
}
