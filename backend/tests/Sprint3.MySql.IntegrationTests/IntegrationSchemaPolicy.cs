internal enum IntegrationSchemaState
{
    Fresh,
    ExistingProjectSchema,
    Unsafe
}

internal static class IntegrationSchemaPolicy
{
    public const string ExpectedMigration = "20261126191732_InitialAcademicSchema";

    private static readonly HashSet<string> ExpectedTables = new(StringComparer.OrdinalIgnoreCase)
    {
        "people",
        "disciplines",
        "school_classes",
        "enrollments",
        "grades",
        "user_accounts",
        "__EFMigrationsHistory"
    };

    public static IntegrationSchemaState Assess(IEnumerable<string> tableNames)
    {
        var tables = tableNames.ToArray();
        var names = tables.ToHashSet(StringComparer.OrdinalIgnoreCase);
        if (names.Count != tables.Length)
            return IntegrationSchemaState.Unsafe;

        if (names.Count == 0)
            return IntegrationSchemaState.Fresh;

        return names.SetEquals(ExpectedTables)
            ? IntegrationSchemaState.ExistingProjectSchema
            : IntegrationSchemaState.Unsafe;
    }
}
