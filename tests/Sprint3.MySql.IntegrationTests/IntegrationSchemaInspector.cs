using MySql.Data.MySqlClient;

internal static class IntegrationSchemaInspector
{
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
}
