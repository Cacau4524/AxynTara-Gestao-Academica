# AxynTara — Sistema de Gestão Acadêmica

Aplicação integrada com interface React/TypeScript, API ASP.NET Core 10, Entity
Framework Core e MySQL. A interface usa a marca e a paleta da AxynTara. A API
aplica autenticação JWT e autorização por perfil no servidor.

## Requisitos

- Node.js 24 e pnpm 11.
- .NET SDK 10.
- MySQL 8.0 ou superior.

## Configuração do banco e da API

Para subir um MySQL local com Docker, siga [Banco local](docs/banco-local.md).
Também é possível criar o banco descrito em `backend/database/000_create_database.sql`.
Configure as variáveis no PowerShell, sem gravar senhas ou chaves em arquivos versionados:

```powershell
$env:ConnectionStrings__DefaultConnection = "Server=localhost;Port=3306;Database=academic_management;User ID=academic_app;Password=SUA_SENHA_MYSQL;"
$env:Jwt__SigningKey = "USE_UMA_CHAVE_ALEATORIA_EXCLUSIVA_COM_32_BYTES_OU_MAIS"
$env:BootstrapAdmin__Email = "admin@instituicao.local"
$env:BootstrapAdmin__Password = "DefinaUmaSenhaForteCom12+"
```

Na raiz do repositório, restaure os pacotes e aplique as migrations antes de
iniciar a API:

```powershell
dotnet tool restore --tool-manifest .\backend\dotnet-tools.json
dotnet restore .\backend\Sprint3.slnx
dotnet ef database update --project .\backend\Sprint3\Sprint3.csproj --startup-project .\backend\Sprint3\Sprint3.csproj
dotnet run --project .\backend\Sprint3\Sprint3.csproj
```

A API escuta em `http://localhost:5168` durante o desenvolvimento. Swagger fica
disponível em `/swagger`. A API não cria migrations automaticamente na partida.

## Interface

Para desenvolver com atualização automática, suba a API com `pnpm api:dev` e,
em outro terminal, execute:

```powershell
pnpm install --frozen-lockfile
pnpm dev
```

Opcionalmente inicie o banco local com `pnpm db:up`. O Vite encaminha `/api` para `http://localhost:5168`. Para outro endereço, defina
`VITE_API_PROXY_TARGET`. Para publicar a interface junto com a API:

```powershell
pnpm build
```

O build gera os arquivos em `backend/Sprint3/wwwroot`, que o ASP.NET Core serve
na mesma origem da API.

Para compilar somente o backend, use `pnpm build:api`.

## Acesso e recursos

Entre com a conta administrativa configurada por `BootstrapAdmin__Email` e
`BootstrapAdmin__Password`. O token JWT fica na sessão atual do navegador e é
removido ao sair, expirar ou receber HTTP 401.

- Administradores podem manter alunos, professores, disciplinas, turmas,
  matrículas e notas.
- Professores consultam registros autorizados nas próprias turmas e podem
  gerenciar notas somente conforme as permissões da API.
- A API valida novamente cada permissão, vínculo, campo e nota; esconder ações
  na interface não substitui o controle do servidor.

## Testes automatizados

O backend possui verificações unitárias e um executor separado de integração
com MySQL. Os passos e os limites do banco de integração estão em
`backend/Sprint3/README.md`. A [coleção Postman](backend/postman/AxynTara.postman_collection.json)
documenta os principais fluxos da API. Nenhuma suíte de testes foi executada
nesta etapa.

Com as variáveis de ambiente configuradas, execute as verificações unitárias:

```powershell
dotnet run --project .\backend\tests\Sprint3.Tests\Sprint3.Tests.csproj
```

O executor de integração MySQL está em `backend/tests/Sprint3.MySql.IntegrationTests`.

## Estrutura

- `src/`: interface React, sessão, contratos e integração HTTP.
- `backend/Sprint3/`: API, serviços, repositórios, entidades, migrations e
  arquivos estáticos publicados pela aplicação.
- `backend/database/`: script do banco e migration SQL de referência.
- `backend/tests/`: verificações automatizadas da API e da integração MySQL.
- `docs/criterios-da-atividade.md`: estado dos critérios e pendências conhecidas.

Não há remoto GitHub configurado. O histórico local está na branch `main`.
