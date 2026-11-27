internal static class IntegrationScenarioRunner
{
    public static async Task<int> RunAsync(IntegrationSession session, CancellationToken cancellationToken = default)
    {
        var services = IntegrationServices.Create(session.Db);
        var students = await services.Students.GetAllAsync(professorId: null, cancellationToken);
        if (students.Count != 0)
        {
            Console.Error.WriteLine("FAIL banco de teste deveria iniciar sem alunos.");
            return 5;
        }

        if (session.Db.Database.CurrentTransaction is null)
        {
            Console.Error.WriteLine("FAIL a sessão de integração precisa manter a transação de rollback aberta.");
            return 5;
        }

        Console.WriteLine("PASS serviço de alunos consulta o MySQL vazio dentro da transação de rollback.");
        return 0;
    }
}
