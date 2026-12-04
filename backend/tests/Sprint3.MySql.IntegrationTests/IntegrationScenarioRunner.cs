using Microsoft.AspNetCore.Http;
using Sprint3.DTOs;
using Sprint3.Security;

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

        var updateRequest = data.Student("update");
        var updated = await services.Students.UpdateAsync(created.Id, updateRequest, cancellationToken);
        IntegrationAssert.Equal(updateRequest.FullName, updated.FullName, "Student update must persist the new name.");
        IntegrationAssert.Equal(updateRequest.Email.ToLowerInvariant(), updated.Email, "Student update must persist the new email.");

        await services.Students.DeleteAsync(created.Id, cancellationToken);
        await IntegrationAssert.DomainErrorAsync(
            () => services.Students.GetAsync(created.Id, professorId: null, cancellationToken: cancellationToken),
            StatusCodes.Status404NotFound,
            "Deleted student lookup must return not found.");
        var remaining = await services.Students.GetAllAsync(professorId: null, cancellationToken: cancellationToken);
        IntegrationAssert.True(remaining.All(student => student.Id != created.Id), "Deleted student must disappear from the MySQL listing.");
        Console.WriteLine("PASS aluno atualizado, excluído e ausente das consultas MySQL.");

        var identityRequest = data.Student("identity-source");
        var identitySource = await services.Students.CreateAsync(identityRequest, cancellationToken);
        var duplicateEmail = data.Student("duplicate-email");
        duplicateEmail.Email = identitySource.Email!.ToUpperInvariant();
        await IntegrationAssert.DomainErrorAsync(
            () => services.Students.CreateAsync(duplicateEmail, cancellationToken),
            StatusCodes.Status409Conflict,
            "Duplicate student email must be rejected case-insensitively.");

        var duplicateCpf = data.Student("duplicate-cpf");
        duplicateCpf.Cpf = identityRequest.Cpf;
        await IntegrationAssert.DomainErrorAsync(
            () => services.Students.CreateAsync(duplicateCpf, cancellationToken),
            StatusCodes.Status409Conflict,
            "Duplicate student CPF must be rejected.");

        var duplicateEnrollment = data.Student("duplicate-enrollment");
        duplicateEnrollment.EnrollmentNumber = identityRequest.EnrollmentNumber;
        await IntegrationAssert.DomainErrorAsync(
            () => services.Students.CreateAsync(duplicateEnrollment, cancellationToken),
            StatusCodes.Status409Conflict,
            "Duplicate student enrollment number must be rejected.");

        await services.Students.DeleteAsync(identitySource.Id, cancellationToken);
        Console.WriteLine("PASS conflitos de e-mail, CPF e matrícula rejeitados no MySQL.");

        var professorRequest = data.Professor("crud");
        var professor = await services.Professors.CreateAsync(professorRequest, cancellationToken);
        IntegrationAssert.True(professor.Id > 0, "MySQL must generate a professor primary key.");
        var listedProfessors = await services.Professors.GetAllAsync(cancellationToken);
        IntegrationAssert.True(listedProfessors.Any(item => item.Id == professor.Id), "Professor listing must include the created row.");
        var updatedProfessorRequest = data.Professor("crud-updated");
        var updatedProfessor = await services.Professors.UpdateAsync(professor.Id, updatedProfessorRequest, cancellationToken);
        IntegrationAssert.Equal(updatedProfessorRequest.FullName, updatedProfessor.FullName, "Professor update must persist the new name.");
        await services.Professors.DeleteAsync(professor.Id, cancellationToken);
        await IntegrationAssert.DomainErrorAsync(
            () => services.Professors.GetAsync(professor.Id, cancellationToken),
            StatusCodes.Status404NotFound,
            "Deleted professor lookup must return not found.");
        Console.WriteLine("PASS CRUD completo de professor sem vínculos via MySQL.");

        var disciplineRequest = data.Discipline("crud");
        var discipline = await services.Disciplines.CreateAsync(disciplineRequest, cancellationToken);
        IntegrationAssert.True(discipline.Id > 0, "MySQL must generate a discipline primary key.");
        var listedDisciplines = await services.Disciplines.GetAllAsync(cancellationToken);
        IntegrationAssert.True(listedDisciplines.Any(item => item.Id == discipline.Id), "Discipline listing must include the created row.");
        var updatedDisciplineRequest = data.Discipline("crud-updated");
        var updatedDiscipline = await services.Disciplines.UpdateAsync(discipline.Id, updatedDisciplineRequest, cancellationToken);
        IntegrationAssert.Equal(updatedDisciplineRequest.Name, updatedDiscipline.Name, "Discipline update must persist the new name.");
        await services.Disciplines.DeleteAsync(discipline.Id, cancellationToken);
        await IntegrationAssert.DomainErrorAsync(
            () => services.Disciplines.GetAsync(discipline.Id, cancellationToken),
            StatusCodes.Status404NotFound,
            "Deleted discipline lookup must return not found.");
        Console.WriteLine("PASS CRUD completo de disciplina sem vínculos via MySQL.");

        var classProfessor = await services.Professors.CreateAsync(data.Professor("class-owner"), cancellationToken);
        var classDiscipline = await services.Disciplines.CreateAsync(data.Discipline("class-subject"), cancellationToken);
        var classRequest = data.SchoolClass(classDiscipline.Id, classProfessor.Id, "crud");
        var schoolClass = await services.Classes.CreateAsync(classRequest, cancellationToken);
        IntegrationAssert.True(schoolClass.Id > 0, "MySQL must generate a class primary key.");
        IntegrationAssert.Equal(classProfessor.Id, schoolClass.ProfessorId, "Class must persist its professor foreign key.");
        IntegrationAssert.Equal(classDiscipline.Id, schoolClass.DisciplineId, "Class must persist its discipline foreign key.");
        var listedClasses = await services.Classes.GetAllAsync(professorId: null, cancellationToken: cancellationToken);
        IntegrationAssert.True(listedClasses.Any(item => item.Id == schoolClass.Id), "Class listing must include the created row.");
        var updatedClassRequest = data.SchoolClass(classDiscipline.Id, classProfessor.Id, "crud-updated");
        var updatedClass = await services.Classes.UpdateAsync(schoolClass.Id, updatedClassRequest, cancellationToken);
        IntegrationAssert.Equal(updatedClassRequest.Name, updatedClass.Name, "Class update must persist the new name.");
        await services.Classes.DeleteAsync(schoolClass.Id, cancellationToken);
        await services.Professors.DeleteAsync(classProfessor.Id, cancellationToken);
        await services.Disciplines.DeleteAsync(classDiscipline.Id, cancellationToken);
        Console.WriteLine("PASS CRUD completo de turma com chaves estrangeiras MySQL.");

        var professorA = await services.Professors.CreateAsync(data.Professor("scope-a"), cancellationToken);
        var professorB = await services.Professors.CreateAsync(data.Professor("scope-b"), cancellationToken);
        var sharedDiscipline = await services.Disciplines.CreateAsync(data.Discipline("scope-subject"), cancellationToken);
        var classA = await services.Classes.CreateAsync(data.SchoolClass(sharedDiscipline.Id, professorA.Id, "scope-a"), cancellationToken);
        var classB = await services.Classes.CreateAsync(data.SchoolClass(sharedDiscipline.Id, professorB.Id, "scope-b"), cancellationToken);
        var sharedStudent = await services.Students.CreateAsync(data.Student("shared-roster"), cancellationToken);
        var studentOnlyB = await services.Students.CreateAsync(data.Student("roster-b"), cancellationToken);
        var enrollmentA = await services.Enrollments.CreateAsync(data.Enrollment(sharedStudent.Id, classA.Id), cancellationToken);
        var enrollmentB = await services.Enrollments.CreateAsync(data.Enrollment(sharedStudent.Id, classB.Id), cancellationToken);
        var enrollmentOnlyB = await services.Enrollments.CreateAsync(data.Enrollment(studentOnlyB.Id, classB.Id), cancellationToken);
        IntegrationAssert.Equal(sharedStudent.Id, enrollmentA.StudentId, "Enrollment must persist its student foreign key.");
        IntegrationAssert.Equal(classA.Id, enrollmentA.SchoolClassId, "Enrollment must persist its class foreign key.");
        var classAEnrollments = await services.Enrollments.GetAllAsync(classA.Id, professorId: null, cancellationToken);
        IntegrationAssert.True(classAEnrollments.Select(item => item.Id).SequenceEqual([enrollmentA.Id]), "Class enrollment filter must return only enrollments in that class.");
        await IntegrationAssert.DomainErrorAsync(
            () => services.Enrollments.CreateAsync(data.Enrollment(sharedStudent.Id, classA.Id), cancellationToken),
            StatusCodes.Status409Conflict,
            "A student cannot be enrolled twice in the same class.");
        Console.WriteLine("PASS criação, consulta filtrada e duplicidade de matrícula no MySQL.");

        var gradeRequest = data.Grade(enrollmentA.Id, "Integração inicial", 8.5m);
        var gradeA = await services.Grades.CreateAsync(gradeRequest, professorA.Id, cancellationToken);
        IntegrationAssert.Equal(enrollmentA.Id, gradeA.EnrollmentId, "Grade must persist its enrollment foreign key.");
        IntegrationAssert.Equal(professorA.Id, gradeA.ProfessorId, "Grade must persist the recording professor.");
        IntegrationAssert.Equal(8.5m, gradeA.Value, "Grade must persist its numeric value.");
        var gradesForStudent = await services.Grades.GetAllAsync(sharedStudent.Id, professorA.Id, cancellationToken);
        IntegrationAssert.True(gradesForStudent.Select(item => item.Id).SequenceEqual([gradeA.Id]), "Student grade filter must return the saved grade.");
        await IntegrationAssert.DomainErrorAsync(
            () => services.Grades.CreateAsync(gradeRequest, professorA.Id, cancellationToken),
            StatusCodes.Status409Conflict,
            "A student assessment name must be unique within an enrollment.");
        Console.WriteLine("PASS criação, listagem e unicidade de notas no MySQL.");

        var updatedGradeRequest = data.Grade(enrollmentA.Id, "Integração atualizada", 9.25m);
        var updatedGrade = await services.Grades.UpdateAsync(gradeA.Id, updatedGradeRequest, professorA.Id, cancellationToken);
        IntegrationAssert.Equal(updatedGradeRequest.AssessmentName, updatedGrade.AssessmentName, "Grade update must persist the renamed assessment.");
        IntegrationAssert.Equal(9.25m, updatedGrade.Value, "Grade update must persist the new value.");
        Console.WriteLine("PASS atualização de nota no MySQL.");

        var gradeB = await services.Grades.CreateAsync(data.Grade(enrollmentB.Id, "Avaliação professor B", 7m), professorB.Id, cancellationToken);
        var visibleGradesA = await services.Grades.GetAllAsync(studentId: null, professorA.Id, cancellationToken);
        var visibleGradesB = await services.Grades.GetAllAsync(studentId: null, professorB.Id, cancellationToken);
        IntegrationAssert.True(visibleGradesA.Select(item => item.Id).SequenceEqual([gradeA.Id]), "Professor A must see only grades from their classes.");
        IntegrationAssert.True(visibleGradesB.Select(item => item.Id).SequenceEqual([gradeB.Id]), "Professor B must see only grades from their classes.");
        await IntegrationAssert.DomainErrorAsync(
            () => services.Grades.CreateAsync(data.Grade(enrollmentB.Id, "Tentativa externa"), professorA.Id, cancellationToken),
            StatusCodes.Status403Forbidden,
            "A professor must not create a grade in another professor's class.");
        await IntegrationAssert.DomainErrorAsync(
            () => services.Grades.UpdateAsync(gradeB.Id, data.Grade(enrollmentB.Id, "Tentativa externa"), professorA.Id, cancellationToken),
            StatusCodes.Status403Forbidden,
            "A professor must not update a grade in another professor's class.");
        await IntegrationAssert.DomainErrorAsync(
            () => services.Grades.DeleteAsync(gradeB.Id, professorA.Id, cancellationToken),
            StatusCodes.Status403Forbidden,
            "A professor must not delete a grade in another professor's class.");
        Console.WriteLine("PASS isolamento de notas e bloqueio de escrita entre professores.");

        var averageA = await services.Averages.GetAsync(sharedStudent.Id, professorA.Id, cancellationToken);
        var averageB = await services.Averages.GetAsync(sharedStudent.Id, professorB.Id, cancellationToken);
        var averageAdmin = await services.Averages.GetAsync(sharedStudent.Id, professorId: null, cancellationToken);
        IntegrationAssert.Equal(1, averageA.AssessmentCount, "Professor A average must include only their class grades.");
        IntegrationAssert.Equal(9.25m, averageA.AverageScore, "Professor A average must use their grade values.");
        IntegrationAssert.Equal(1, averageB.AssessmentCount, "Professor B average must include only their class grades.");
        IntegrationAssert.Equal(7m, averageB.AverageScore, "Professor B average must use their grade values.");
        IntegrationAssert.Equal(2, averageAdmin.AssessmentCount, "Admin average must include grades across classes.");
        IntegrationAssert.Equal(8.13m, averageAdmin.AverageScore, "Admin average must round the overall grade mean to two decimals.");
        var emptyAverage = await services.Averages.GetAsync(studentOnlyB.Id, professorId: null, cancellationToken);
        IntegrationAssert.Equal(0, emptyAverage.AssessmentCount, "A student without grades must have zero assessments.");
        IntegrationAssert.Equal<decimal?>(null, emptyAverage.AverageScore, "A student without grades must have a null average.");
        IntegrationAssert.Equal("Sem notas", emptyAverage.Result, "A student without grades must receive the no-grades result.");
        Console.WriteLine("PASS médias gerais e limitadas por professor calculadas via MySQL.");

        await IntegrationAssert.DomainErrorAsync(
            () => services.Enrollments.DeleteAsync(enrollmentA.Id, cancellationToken),
            StatusCodes.Status409Conflict,
            "An enrollment with grades must not be deleted.");
        await services.Grades.DeleteAsync(gradeA.Id, professorA.Id, cancellationToken);
        var gradesAfterDelete = await services.Grades.GetAllAsync(sharedStudent.Id, professorA.Id, cancellationToken);
        IntegrationAssert.True(gradesAfterDelete.All(item => item.Id != gradeA.Id), "Deleted grade must disappear from the student query.");
        await IntegrationAssert.DomainErrorAsync(
            () => services.Grades.DeleteAsync(gradeA.Id, professorA.Id, cancellationToken),
            StatusCodes.Status404NotFound,
            "Deleting a missing grade must return not found.");
        Console.WriteLine("PASS exclusão de notas e proteção da matrícula relacionada.");

        const string professorPassword = "Integration-Professor-Secret-492!";
        var accountARequest = new CreateProfessorAccountRequest
        {
            Email = professorA.Email.ToUpperInvariant(),
            Password = professorPassword,
            ProfessorId = professorA.Id
        };
        var accountA = await services.Auth.CreateProfessorAccountAsync(accountARequest, cancellationToken);
        IntegrationAssert.Equal(professorA.Email, accountA.Email, "Professor account email must be normalized before persistence.");
        IntegrationAssert.Equal(professorA.Id, accountA.ProfessorId, "Professor account must retain its professor link.");
        await IntegrationAssert.DomainErrorAsync(
            () => services.Auth.CreateProfessorAccountAsync(accountARequest, cancellationToken),
            StatusCodes.Status409Conflict,
            "A professor cannot receive a second account.");
        await IntegrationAssert.DomainErrorAsync(
            () => services.Auth.CreateProfessorAccountAsync(new CreateProfessorAccountRequest
            {
                Email = professorA.Email,
                Password = professorPassword,
                ProfessorId = professorB.Id
            }, cancellationToken),
            StatusCodes.Status409Conflict,
            "Account email must be unique across professors.");
        var loginA = await services.Auth.LoginAsync(new LoginRequest
        {
            Email = professorA.Email.ToUpperInvariant(),
            Password = professorPassword
        }, cancellationToken);
        IntegrationAssert.Equal(UserRoles.Professor, loginA.Role, "Successful professor login must issue a professor token.");
        IntegrationAssert.True(!string.IsNullOrWhiteSpace(loginA.AccessToken), "Successful professor login must issue a JWT.");
        await IntegrationAssert.DomainErrorAsync(
            () => services.Auth.LoginAsync(new LoginRequest { Email = professorA.Email, Password = "wrong-password-456" }, cancellationToken),
            StatusCodes.Status401Unauthorized,
            "Invalid professor password must be rejected.");

        var accountB = await services.Auth.CreateProfessorAccountAsync(new CreateProfessorAccountRequest
        {
            Email = professorB.Email,
            Password = professorPassword,
            ProfessorId = professorB.Id
        }, cancellationToken);
        var loginB = await services.Auth.LoginAsync(new LoginRequest { Email = accountB.Email, Password = professorPassword }, cancellationToken);
        IntegrationAssert.Equal(UserRoles.Professor, loginB.Role, "Second professor account must authenticate independently.");
        var inactiveProfessorRequest = data.Professor("inactive-account-owner");
        inactiveProfessorRequest.IsActive = false;
        await services.Professors.UpdateAsync(professorB.Id, inactiveProfessorRequest, cancellationToken);
        await IntegrationAssert.DomainErrorAsync(
            () => services.Auth.LoginAsync(new LoginRequest { Email = accountB.Email, Password = professorPassword }, cancellationToken),
            StatusCodes.Status401Unauthorized,
            "An inactive professor must not authenticate even when the account password is valid.");
        Console.WriteLine("PASS criação de contas, login, unicidade e bloqueio de professor inativo via MySQL.");

        var classesA = await services.Classes.GetAllAsync(professorA.Id, cancellationToken);
        var classesB = await services.Classes.GetAllAsync(professorB.Id, cancellationToken);
        IntegrationAssert.True(classesA.Select(item => item.Id).SequenceEqual([classA.Id]), "Professor A must see only their class.");
        IntegrationAssert.True(classesB.Select(item => item.Id).SequenceEqual([classB.Id]), "Professor B must see only their class.");

        var enrollmentsA = await services.Enrollments.GetAllAsync(schoolClassId: null, professorA.Id, cancellationToken);
        var enrollmentsB = await services.Enrollments.GetAllAsync(schoolClassId: null, professorB.Id, cancellationToken);
        IntegrationAssert.True(enrollmentsA.Select(item => item.Id).SequenceEqual([enrollmentA.Id]), "Professor A must see only their enrollment.");
        var expectedEnrollmentsB = new[] { enrollmentB.Id, enrollmentOnlyB.Id }.Order();
        IntegrationAssert.True(enrollmentsB.Select(item => item.Id).Order().SequenceEqual(expectedEnrollmentsB), "Professor B must see only their enrollments.");

        var studentsA = await services.Students.GetAllAsync(professorA.Id, cancellationToken);
        IntegrationAssert.True(studentsA.Select(item => item.Id).SequenceEqual([sharedStudent.Id]), "Professor A roster must exclude students outside their classes.");
        IntegrationAssert.Equal<string?>(null, studentsA.Single().Email, "Professor roster must omit student email.");
        await IntegrationAssert.DomainErrorAsync(
            () => services.Students.GetAsync(studentOnlyB.Id, professorA.Id, cancellationToken),
            StatusCodes.Status404NotFound,
            "Professor A must not read a student outside their roster.");
        Console.WriteLine("PASS matrículas e consultas limitadas às turmas de cada professor.");

        await services.Enrollments.DeleteAsync(enrollmentOnlyB.Id, cancellationToken);
        var enrollmentsAfterDelete = await services.Enrollments.GetAllAsync(classB.Id, professorId: null, cancellationToken);
        IntegrationAssert.True(enrollmentsAfterDelete.All(item => item.Id != enrollmentOnlyB.Id), "Deleted enrollment must disappear from the class listing.");
        await IntegrationAssert.DomainErrorAsync(
            () => services.Enrollments.DeleteAsync(enrollmentOnlyB.Id, cancellationToken),
            StatusCodes.Status404NotFound,
            "Deleting a missing enrollment must return not found.");
        Console.WriteLine("PASS exclusão e consulta de ausência da matrícula no MySQL.");
        return 0;
    }
}
