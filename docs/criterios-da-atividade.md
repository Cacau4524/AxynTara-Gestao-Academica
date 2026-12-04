# Critérios da missão AXYNTARA

Esta revisão considera o repositório unificado com o React/Vite, a API ASP.NET
Core e o histórico anterior do projeto acadêmico. “Atende” identifica código ou
documento presente; não significa que o critério foi executado em produção.

## Implementado no repositório

| Critério | Estado | Evidência |
| --- | --- | --- |
| Identidade AxynTara | Atende | Nome, logo fornecido, favicon e paleta azul/ciano/violeta. |
| Interface React integrada | Atende | Login JWT; painéis usam rotas `/api` para consultar e manter dados. |
| API ASP.NET Core em camadas | Atende | Controllers, DTOs, Services, Repositories, Models e Data em `backend/Sprint3`. |
| Banco MySQL, EF Core e migrations | Atende | `ApplicationDbContext`, migrations e scripts em `backend/database`. |
| CRUD de alunos, professores, disciplinas, turmas e notas | Atende | Rotas GET/POST/PUT/DELETE no backend e operações de interface. |
| Matrículas | Parcial | API e interface suportam listar, matricular e cancelar; atualização de vínculo não existe na API. |
| Validação, regras de domínio e status HTTP | Atende no código | DTOs, regras de serviço e middleware centralizado existentes. |
| JWT e autorização por perfil | Atende no código | API aplica autorização por administrador/docente e escopo de turmas. |
| Swagger | Atende no código | Configurado em desenvolvimento em `/swagger`. |
| Dashboard | Atende no código | Indicadores, matrículas e notas derivam de endpoints autenticados; escopo respeita o perfil. |
| TypeScript da interface | Verificado | `pnpm exec tsc --noEmit` passou após a integração da interface. |
| Histórico Git | Atende parcialmente | A branch local `main` supera 100 commits reais, preservando o histórico anterior da API e registrando mudanças do projeto integrado. |

## Pendências e limites

| Critério | Estado | O que falta |
| --- | --- | --- |
| Bootstrap | Não atende | Interface usa Tailwind CSS e CSS próprio. |
| Testes automatizados | Presentes, execução pendente | Há projetos de teste no backend; eles não foram executados nesta etapa. |
| Postman | Presente, execução pendente | Coleção e ambiente local sem credenciais em `backend/postman`; não foram executados contra a API. |
| Testes reais com MySQL | Pendente de ambiente | Exigem MySQL local e schema exclusivo descritos em `backend/README.md`. |
| Build e tipagem da interface | Verificado | `pnpm exec tsc --noEmit` e `pnpm build` passaram; os arquivos publicados em `backend/Sprint3/wwwroot` foram atualizados. |
| Build do backend | Pendente de verificação | `dotnet build` não concluiu porque a restauração de pacotes NuGet ficou pendente neste ambiente. |
| Interface em dispositivo móvel real | Pendente | Há breakpoints e prévia em larguras diferentes; falta validar aparelho físico. |
| Evidências de entrega | Pendente | Capturar screenshots/vídeo após executar a versão integrada com banco. |
| GitHub | Não configurado | Repositório é local; não há remoto GitHub. |
| 200 commits | Ainda não atingido | A meta intermediária de 100 foi alcançada; faltam commits funcionais e coerentes para chegar a 200. |

Não foram declarados testes aprovados sem execução, nem commits artificiais. As
instruções para executar o conjunto estão no [README](../README.md), e o desenho
das camadas e relações está em [arquitetura](./arquitetura.md).
