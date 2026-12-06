# AxynTara — Gestão Acadêmica

O AxynTara é um sistema web para organizar informações acadêmicas em um só lugar. Ele reúne cadastros de alunos e professores, disciplinas, turmas, matrículas e notas. A equipe administrativa acompanha os registros da instituição; cada professor acessa somente as turmas e avaliações ligadas ao seu trabalho.

O projeto foi construído como uma aplicação integrada: a interface consulta uma API própria, a API aplica as regras de acesso e grava os dados em MySQL. Assim, as telas usam os mesmos registros que as operações do servidor e os indicadores do painel são calculados a partir das informações disponíveis para a conta conectada.

## Para que serve

Em uma rotina acadêmica, dados importantes costumam ficar espalhados por planilhas, mensagens e sistemas diferentes. O AxynTara organiza os registros principais do período letivo e facilita tarefas como localizar um aluno, conferir a turma de um professor, registrar uma avaliação ou acompanhar médias. O painel inicial resume a situação acadêmica de acordo com o perfil de quem entrou.

O sistema tem dois perfis de acesso:

- **Administrador:** gerencia alunos, professores, disciplinas, turmas, matrículas e notas. Também cria contas de acesso para professores, pode redefinir senhas, bloquear ou reativar contas e consultar o histórico de alterações administrativas.
- **Professor:** consulta as turmas sob sua responsabilidade, vê os alunos matriculados nelas e registra, atualiza ou remove notas dentro desse mesmo escopo.

As permissões são verificadas pela API em cada operação. A interface também oculta ações que não pertencem ao perfil, mas essa decisão visual não substitui a autorização no servidor. Ao redefinir uma senha ou alterar o estado da conta, a API invalida os tokens anteriores; contas e cadastros de professores inativos não conseguem acessar rotas protegidas.

## O que é possível fazer

### Cadastros acadêmicos

O administrador pode incluir, consultar, editar e remover alunos, professores, disciplinas e turmas. Os registros têm campos próprios: alunos possuem número de matrícula; professores, código funcional; disciplinas, código; e turmas relacionam ano letivo, disciplina e professor responsável. A aplicação verifica dados obrigatórios, formatos, identificadores repetidos e vínculos antes de salvar.

As listas permitem localizar registros por texto, ordenar colunas e filtrar alunos e professores pela situação ativa ou inativa. Também é possível exportar para CSV o resultado filtrado que está sendo exibido.

### Matrículas e avaliações

O administrador pode matricular um aluno ativo em uma turma ativa. O sistema não permite criar duas matrículas do mesmo aluno na mesma turma. As matrículas podem ser consultadas e canceladas quando ainda não têm notas associadas; o registro acadêmico é protegido quando apagá-lo apagaria também o histórico.

As notas pertencem a uma matrícula e têm nome de avaliação e valor entre zero e dez. O sistema impede nomes repetidos de avaliação dentro da mesma matrícula. Professores só podem lançar ou alterar notas de alunos matriculados em suas próprias turmas, e a API confere novamente esse vínculo a cada solicitação.

A média é calculada com as avaliações registradas. O valor mínimo para aprovação é configurável; o padrão é 6,0. Se ainda não houver notas, o resultado informa “Sem notas” e não inventa uma média. Para um professor, a consulta considera apenas as turmas sob sua responsabilidade.

### Painel e acompanhamento

O painel mostra indicadores de alunos ativos, professores ativos, turmas ativas, matrículas e média das avaliações visíveis para a conta. Para professores, o total de docentes é restrito, e os demais indicadores respeitam o conjunto de turmas que lhes foi atribuído.

Gráficos resumem as matrículas por disciplina e distribuem as notas em faixas. A área de atividades reúne registros recentes de alunos, matrículas e avaliações; a seção de avaliações recentes facilita voltar à lista de notas. Quando a API não está acessível, a interface informa o problema e oferece uma nova tentativa de carregamento.

## Como a aplicação é organizada

O repositório contém uma interface React com TypeScript e uma API ASP.NET Core. A interface envia solicitações HTTP para a API; o servidor valida os dados, aplica as regras acadêmicas e consulta o banco MySQL por meio do Entity Framework Core.

O caminho de uma operação é, em linhas gerais:

    Navegador → React e TypeScript → API ASP.NET Core → serviços acadêmicos → repositórios e Entity Framework Core → MySQL

Os serviços concentram regras como impedir matrículas duplicadas, verificar o vínculo entre professor e turma, calcular médias e proteger registros que já possuem histórico. Os controladores expõem os recursos da API e a camada de persistência executa as consultas e alterações no banco.

Na rotina de desenvolvimento, o Vite serve a interface e encaminha solicitações em /api para a API local. Para gerar uma versão integrada, o comando de build da interface publica seus arquivos em backend/Sprint3/wwwroot. O ASP.NET Core pode então servir as páginas e os endpoints na mesma origem.

### Tecnologias

- **Interface:** React 19, TypeScript, Vite e Tailwind CSS.
- **API:** ASP.NET Core 10 e documentação interativa Swagger em desenvolvimento.
- **Persistência:** Entity Framework Core 10 e MySQL 8 ou superior.
- **Autenticação:** tokens JWT, senhas armazenadas com hash e autorização por perfil.
- **Ambiente local:** pnpm e, opcionalmente, Docker Compose para iniciar o MySQL.

## Dados e proteção de acesso

O modelo relaciona pessoas, alunos, professores, disciplinas, turmas, matrículas, notas e contas de usuário. Uma turma pertence a uma disciplina e tem um professor responsável; uma matrícula associa aluno e turma; e cada nota se refere a uma matrícula. Essas relações permitem consultar o histórico sem depender de dados duplicados em cada tela.

O login emite um token JWT com prazo de validade. No navegador, a sessão fica restrita à aba ou janela atual e é limpa ao sair, expirar ou quando a API informa que a autenticação deixou de ser válida. A API confere a situação da conta e a versão da sessão em cada solicitação; uma redefinição de senha ou mudança de estado revoga também tokens ainda dentro do prazo. A chave de assinatura precisa ser configurada no ambiente e ter ao menos 32 bytes; não há uma chave secreta padrão no repositório.

O servidor também limita tentativas de login por endereço de origem, aplica cabeçalhos de proteção e valida regras de acesso mesmo quando uma solicitação é feita diretamente à API. O registro de auditoria guarda autor, horário, operação e recurso das alterações autenticadas bem-sucedidas, sem salvar o conteúdo enviado nem senhas. Apenas administradores podem consultá-lo. CPF não é enviado nos contratos de leitura, e o e-mail do aluno não é exibido nas consultas de professor. Dados acadêmicos são protegidos por escopo: um professor não consegue consultar ou alterar informações de turmas de outro professor.

Essas medidas fazem parte da implementação do projeto; uma implantação para uso real ainda precisa de configuração, operação e revisão de segurança próprias para o ambiente de destino. O banco de desenvolvimento do Docker é destinado a uso local e não deve ser usado como banco de produção.

## Estrutura de pastas

- **src/** — páginas React, componentes, estilos, sessão e integração HTTP com a API.
- **backend/Sprint3/** — controladores, serviços, repositórios, modelos, validações, segurança, migrations e arquivos da interface publicada.
- **backend/database/** — script de criação do banco e migration SQL de referência.
- **backend/tests/** — verificações unitárias e executor de integração com MySQL.
- **backend/postman/** — coleção de solicitações para explorar os principais fluxos da API.
- **docs/arquitetura.md** — desenho das camadas e relacionamentos acadêmicos.
- **docs/banco-local.md** — instruções para iniciar o banco local com Docker Compose.
- **docs/criterios-da-atividade.md** — critérios, evidências e pendências da entrega original.

## Executar localmente

### Requisitos

- Node.js 24 e pnpm 11.
- .NET SDK 10.
- MySQL 8.0 ou superior, local ou em um ambiente de desenvolvimento.
- Docker Compose somente se quiser iniciar o banco pelo arquivo compose do projeto.

### Banco MySQL

Para usar o MySQL local com Docker, crie o arquivo de configuração e altere as senhas de exemplo antes de iniciar o serviço:

    Copy-Item .env.example .env
    # Edite .env e substitua os valores de exemplo por senhas locais.
    pnpm db:up

O Compose publica o banco apenas em loopback e mantém os dados em um volume local. Consulte docs/banco-local.md para conferir os detalhes. Também é possível preparar um banco MySQL de desenvolvimento por conta própria.

### Configurar a API

No PowerShell, defina a conexão com o banco, uma chave JWT exclusiva e as credenciais da conta administrativa inicial. Use valores locais fortes e não grave segredos em arquivos versionados.

    $env:ConnectionStrings__DefaultConnection = "Server=localhost;Port=3306;Database=academic_management;User ID=academic_app;Password=SUA_SENHA_LOCAL;"
    $env:Jwt__SigningKey = "SUBSTITUA_POR_UMA_CHAVE_ALEATORIA_EXCLUSIVA_COM_32_BYTES_OU_MAIS"
    $env:BootstrapAdmin__Email = "admin@instituicao.local"
    $env:BootstrapAdmin__Password = "DefinaUmaSenhaForteCom12+"

A conta administrativa inicial só é criada quando o e-mail e a senha estão configurados e esse e-mail ainda não existe. O processo não troca a senha de uma conta existente. Depois de definir as variáveis, restaure as ferramentas e os pacotes, aplique as migrations e inicie a API:

    dotnet tool restore --tool-manifest .\backend\dotnet-tools.json
    dotnet restore .\backend\Sprint3.slnx
    dotnet ef database update --project .\backend\Sprint3\Sprint3.csproj --startup-project .\backend\Sprint3\Sprint3.csproj
    pnpm api:dev

Durante o desenvolvimento, a API fica disponível em http://localhost:5168 e a documentação Swagger em /swagger. As migrations são aplicadas pelo comando acima; a aplicação não as executa automaticamente ao iniciar. Depois de atualizar uma instalação existente, aplique as migrations pendentes antes de iniciar a API. A primeira versão da migration de sessão exige um novo login para quem já estava autenticado.

### Iniciar a interface

Em outro terminal, na raiz do repositório, instale as dependências e inicie o Vite:

    pnpm install --frozen-lockfile
    pnpm dev

O Vite encaminha as solicitações de /api para http://localhost:5168. Se a API estiver em outro endereço, configure VITE_API_PROXY_TARGET. Para gerar a interface e servi-la junto com a API, use:

    pnpm build

Os arquivos serão gravados em backend/Sprint3/wwwroot. Para compilar apenas o backend, use pnpm build:api.

## API

As rotas principais são protegidas por autenticação JWT, exceto o login e os endpoints de disponibilidade que foram projetados para acesso público.

| Recurso | Operações principais |
| --- | --- |
| Autenticação | POST /api/auth/login; administração de contas docentes por POST e GET em /api/auth/professor-accounts e PUT em /api/auth/professor-accounts/{id}/password ou /status |
| Auditoria | Consulta das últimas alterações autenticadas em GET /api/audit, exclusiva para administradores |
| Alunos | Consulta, cadastro, edição, exclusão e consulta de média em /api/students |
| Professores | Consulta, cadastro, edição e exclusão em /api/professors |
| Disciplinas | Consulta, cadastro, edição e exclusão em /api/disciplines |
| Turmas | Consulta, cadastro, edição e exclusão em /api/classes |
| Matrículas | Consulta, criação e cancelamento em /api/enrollments |
| Notas | Consulta, criação, edição e exclusão em /api/grades |
| Painel | Resumo dos indicadores em /api/dashboard/summary |
| Disponibilidade | Estado da API e da conexão com o banco em /api/health |

Os filtros disponíveis dependem do recurso e do perfil autenticado. A coleção Postman em backend/postman registra exemplos de chamadas. A documentação Swagger aparece apenas quando a API está no ambiente de desenvolvimento.

## Testes e verificações

O repositório inclui um projeto de testes para regras e validações do backend. Para executá-lo:

    dotnet run --project .\backend\tests\Sprint3.Tests\Sprint3.Tests.csproj

Há também um executor separado de integração com MySQL. Ele exige um schema exclusivo descrito em backend/Sprint3/README.md e recusa alvos que não correspondam às proteções previstas. As operações de integração são feitas em transação e revertidas ao final; não aponte o executor para um banco com dados de produção.

    dotnet run --project .\backend\tests\Sprint3.MySql.IntegrationTests\Sprint3.MySql.IntegrationTests.csproj

Para verificar a interface localmente, depois de instalar as dependências, é possível executar o verificador de TypeScript e gerar o build:

    pnpm exec tsc --noEmit
    pnpm build

## Limites conhecidos

O sistema cobre os cadastros, vínculos, notas e indicadores descritos neste documento. Ainda não existe uma operação para editar uma matrícula: ela pode ser criada ou cancelada, desde que não tenha notas associadas. Recursos como frequência, calendário letivo, comunicação com estudantes e publicação de boletins não fazem parte da API descrita neste repositório.

Este ZIP contém o projeto e seu histórico Git local. Ele não configura, por si só, hospedagem pública, banco compartilhado ou endereço de demonstração. Para apresentar uma instância ao público, será necessário publicar a aplicação e o banco em uma infraestrutura apropriada e preparar credenciais de acesso adequadas.
