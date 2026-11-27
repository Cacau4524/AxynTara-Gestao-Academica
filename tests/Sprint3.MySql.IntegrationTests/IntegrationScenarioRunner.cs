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

        var data = new IntegrationDataFactory();
        var request = data.Student("create-read");
        var created = await services.Students.CreateAsync(request, cancellationToken);
        IntegrationAssert.True(created.Id > 0, "MySQL must generate a student primary key.");
        IntegrationAssert.Equal(request.Email.ToLowerInvariant(), created.Email, "Student create must persist and normalize email.");

        var found = await services.Students.GetAsync(created.Id, professorId: null, cancellationToken: cancellationToken);
        IntegrationAssert.Equal(created.Id, found.Id, "Student lookup must return the saved row.");
        IntegrationAssert.Equal(request.EnrollmentNumber.ToUpperInvariant(), found.EnrollmentNumber, "Student lookup must return the saved enrollment number.");

        var listed = await services.Students.GetAllAsync(professorId: null, cancellationToken: cancellationToken);
        IntegrationAssert.True(listed.Any(student => student.Id == created.Id), "Admin student listing must include the created row.");
        Console.WriteLine("PASS aluno cadastrado e consultado por ID e listagem via MySQL.");
        return 0;
    }
}
