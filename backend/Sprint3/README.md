# Sistema de Gestão Acadêmica

API REST e interface web para gerir alunos, professores, disciplinas, turmas, matrículas e notas. A aplicação usa ASP.NET Core 10, Entity Framework Core 10 e MySQL. O painel é servido pela própria aplicação.

## Requisitos

- .NET SDK 10
- MySQL 8.0+
- Git
- Um cliente HTTP, como Swagger ou o arquivo Sprint3.http

## Configuração local

1. Crie o banco vazio:

<pre><code>CREATE DATABASE academic_management
  CHARACTER SET utf8mb4
  COLLATE utf8mb4_0900_ai_ci;</code></pre>

   O mesmo comando está em database/000_create_database.sql. Configure um usuário MySQL da aplicação com acesso a esse banco.

2. Configure as variáveis de ambiente antes de iniciar. No PowerShell:

<pre><code>$env:ConnectionStrings__DefaultConnection = "Server=localhost;Port=3306;Database=academic_management;User ID=academic_app;Password=SUA_SENHA_MYSQL;"
$env:Jwt__SigningKey = "SUBSTITUA_POR_UMA_CHAVE_ALEATORIA_COM_32_BYTES_OU_MAIS"
$env:BootstrapAdmin__Email = "admin@instituicao.local"
$env:BootstrapAdmin__Password = "DefinaUmaSenhaForteCom12+"</code></pre>

   Configure uma chave JWT exclusiva com pelo menos 32 bytes em cada ambiente; não há chave padrão no repositório e a API não inicia sem ela. Não grave chaves ou senhas no repositório. O administrador inicial só é criado se e-mail e senha estiverem configurados e o e-mail ainda não existir. A inicialização não altera contas existentes.

3. Na pasta `backend`, restaure ferramentas e pacotes, aplique as migrations e inicie a aplicação:

<pre><code>dotnet tool restore --tool-manifest .\dotnet-tools.json
dotnet restore .\Sprint3.slnx
dotnet ef database update --project .\Sprint3\Sprint3.csproj --startup-project .\Sprint3\Sprint3.csproj
dotnet run --project .\Sprint3\Sprint3.csproj</code></pre>

   As migrations também estão registradas como SQL: database/migrations/001_initial_academic_schema.sql, database/migrations/002_controle_versao_sessao.sql e database/migrations/003_registro_auditoria.sql. O projeto não aplica migrations automaticamente ao iniciar.

4. Acesse a interface no endereço informado pelo dotnet run. Em desenvolvimento, a documentação interativa fica em /swagger.

## Autenticação e autorização

Faça login em POST /api/auth/login com e-mail e senha. Envie o token retornado como Authorization: Bearer <token> nas rotas protegidas.
O endpoint de login limita cada endereço IP a 10 tentativas por minuto e responde HTTP 429 durante o bloqueio temporário.

- Administradores mantêm cadastros, turmas e matrículas, consultam todos os registros e podem registrar notas.
- Professores consultam apenas suas turmas, matrículas, alunos matriculados e notas dessas turmas. Podem registrar, atualizar ou excluir notas somente nas próprias turmas.
- A média consultada por um professor considera apenas as notas das turmas sob sua responsabilidade; administradores consultam a média geral do aluno.
- CPF não é retornado nos contratos de leitura. O e-mail do aluno também é omitido nas consultas feitas por professores.
- Um administrador cria o cadastro do professor e, depois, a conta vinculada em POST /api/auth/professor-accounts. Na tela de professores, também consulta as contas, redefine senhas e bloqueia ou reativa o acesso.
- A versão da sessão é atualizada quando a senha, o estado da conta ou o estado do cadastro do professor muda. Os tokens anteriores deixam de ser aceitos em chamadas seguintes; depois de aplicar a migration, usuários que já estavam autenticados precisam entrar de novo.
- Alterações autenticadas concluídas com sucesso são registradas com a conta responsável, o horário, a operação, o recurso e o identificador do registro quando disponível. O log não guarda corpo de requisição ou senhas; somente administradores consultam as últimas 200 entradas em GET /api/audit.

## Rotas principais

| Recurso | Rotas |
| --- | --- |
| Alunos | GET/POST /api/students, GET/PUT/DELETE /api/students/{id}, GET /api/students/{id}/average |
| Professores | GET/POST /api/professors, GET/PUT/DELETE /api/professors/{id} |
| Disciplinas | GET/POST /api/disciplines, GET/PUT/DELETE /api/disciplines/{id} |
| Turmas | GET/POST /api/classes, GET/PUT/DELETE /api/classes/{id} |
| Matrículas | GET/POST /api/enrollments, GET/DELETE /api/enrollments/{id} |
| Notas | GET/POST /api/grades, GET/PUT/DELETE /api/grades/{id} |
| Autenticação | POST /api/auth/login; POST/GET /api/auth/professor-accounts; PUT /api/auth/professor-accounts/{id}/password; PUT /api/auth/professor-accounts/{id}/status |
| Auditoria | GET /api/audit?take=100 (administrador) |

A nota aceita valores de 0 a 10. A média considera as avaliações registradas para o aluno; a nota mínima para aprovação é configurável em Academic:PassingScore (padrão 6,0). Sem notas, a API retorna Sem notas e média nula.

CPF, e-mail, matrícula, código de disciplina e vínculos recebem validação. Restrições de relacionamento impedem apagar dados com histórico dependente; nesses casos, inative o registro quando houver essa opção. A API retorna detalhes de validação e conflito sem expor informações internas do banco.

## Testes

<pre><code>dotnet run --project .\tests\Sprint3.Tests\Sprint3.Tests.csproj</code></pre>

### Integração com MySQL

Os testes de integração usam uma base exclusiva, separada da base da aplicação. No MySQL Workbench, crie o schema e um usuário de teste com acesso somente a ele:

<pre><code>CREATE DATABASE academic_management_integration
  CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci;
CREATE USER 'academic_integration'@'127.0.0.1' IDENTIFIED BY 'ESCOLHA_UMA_SENHA_FORTE';
GRANT ALL PRIVILEGES ON academic_management_integration.*
  TO 'academic_integration'@'127.0.0.1';</code></pre>

No Windows, abra **Variáveis de Ambiente** nas configurações avançadas do sistema e adicione, nas variáveis do usuário:

- Nome: `ConnectionStrings__IntegrationTest`
- Valor: `Server=127.0.0.1;Port=3306;Database=academic_management_integration;User ID=academic_integration;Password=SUA_SENHA;`

Feche e reabra o terminal para carregar a variável. Também é possível defini-la apenas no terminal atual do PowerShell com `$env:ConnectionStrings__IntegrationTest = "Server=127.0.0.1;Port=3306;Database=academic_management_integration;User ID=academic_integration;Password=SUA_SENHA;"`. Não inclua a senha em arquivos versionados nem a compartilhe no chat.

Na pasta `backend`, execute:

<pre><code>dotnet run --project .\tests\Sprint3.MySql.IntegrationTests\Sprint3.MySql.IntegrationTests.csproj</code></pre>

O executor aceita apenas o schema exato `academic_management_integration`, em loopback e com o usuário `academic_integration`. Antes de migrar, verifica se o banco está vazio ou corresponde ao schema do projeto e recusa tabelas ou registros inesperados. As migrations criam o schema; os cenários de CRUD rodam em uma transação revertida ao final. Não use o banco de produção ou o schema da aplicação.

Para executar somente as verificações das regras de segurança do destino, sem conectar ao banco, use:

<pre><code>dotnet run --project .\tests\Sprint3.MySql.IntegrationTests\Sprint3.MySql.IntegrationTests.csproj -- --self-test</code></pre>

Essas verificações locais não substituem a execução contra MySQL real. O resultado da revisão de segurança e das verificações, incluindo os limites de integração com MySQL, está em [docs/revisao-e-verificacao.md](docs/revisao-e-verificacao.md).

## Organização

- Sprint3/Controllers: endpoints REST
- Sprint3/Services: regras acadêmicas e de autenticação
- Sprint3/Repositories: acesso a dados
- Sprint3/Models e Sprint3/DTOs: entidades e contratos HTTP
- Sprint3/Migrations: migrations do EF Core
- Sprint3/wwwroot: interface web
- database: SQL de criação do banco e migration inicial
- tests: testes automatizados das regras e validações
