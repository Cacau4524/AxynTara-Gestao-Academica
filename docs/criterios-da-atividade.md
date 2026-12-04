# Critérios da missão AXYNTARA

Avaliação do arquivo `Gestão Acadêmica Inovadora.zip`, que contém uma interface
React/Vite de demonstração. Os estados abaixo descrevem o que está neste pacote;
eles não presumem que uma API separada esteja conectada.

## Implementado ou verificado

| Critério | Estado | Evidência |
| --- | --- | --- |
| Identidade AxynTara | Atende | Nome, logo fornecido, favicon e paleta azul/ciano/violeta. |
| Interface acadêmica | Parcial | Dashboard, navegação, indicadores e tabelas de demonstração. |
| Responsividade | Parcial | Breakpoints no CSS; prévia conferida em desktop e largura reduzida. Falta validar aparelho/tela móvel real. |
| Compilação da interface | Atende | `pnpm build` e `pnpm exec tsc --noEmit` concluíram sem erros. |
| Instruções básicas | Parcial | README explica requisitos e como instalar/executar a interface. |

## Critérios pendentes neste pacote

| Critério | Estado | Evidência / trabalho necessário |
| --- | --- | --- |
| ASP.NET Core Web API | Não incluído | Este ZIP contém React/Vite, sem projeto .NET. |
| Arquitetura em camadas; Controllers, Models, DTOs, Services e Repositories | Não incluído | Não há backend no pacote. |
| Banco relacional, entidades e relacionamentos | Não incluído | A interface usa dados de demonstração. |
| Entity Framework Core e migrations | Não incluído | Não há EF Core nem migrations. |
| CRUD completo com GET, POST, PUT e DELETE | Não atende | Cadastro de aluno é apenas local; não há chamadas HTTP nem edição/exclusão. |
| Validações personalizadas, regras de negócio e integridade | Não comprovado | Sem API integrada para aplicar essas regras. |
| Tratamento centralizado de erros e status HTTP | Não incluído | Sem camada HTTP/backend. |
| Autenticação JWT, autorização por perfil e proteção de endpoints | Não incluído | Sem login ou autenticação conectada. |
| Swagger | Não incluído | Sem API neste pacote. |
| Postman e testes completos | Não incluído | Não há coleção Postman nem suíte de testes; somente compilação e checagem TypeScript foram verificadas. |
| Integração do formulário e tabelas à API | Não atende | Dados são estáticos/de demonstração; inclusão de aluno persiste apenas no `localStorage`. |
| Atualização e exclusão pela interface | Não atende | Esses fluxos não estão implementados. |
| Bootstrap | Não atende | Estilização usa Tailwind CSS e CSS próprio. |
| Documentação de arquitetura, banco, variáveis, API e testes | Parcial | README e este checklist cobrem apenas a interface e o estado atual. |
| Script SQL ou migrations | Não incluído | Não há banco neste pacote. |
| Repositório GitHub e histórico de 200 commits reais | Não verificável | O ZIP não contém `.git` nem remoto. Nenhum commit foi criado nesta entrega. A missão exige mudanças legítimas; não se deve simular o histórico. |
| Evidências de funcionamento para entrega | Pendente | A prévia foi conferida localmente, mas não foram incluídos screenshots/vídeo como evidência. |

## Escopo desta entrega

Esta alteração rebatiza e aplica a identidade visual AxynTara à interface
existente. Não afirma que os critérios de backend ou integração estão atendidos.
Para completar a missão, falta integrar a interface a uma API, banco e autenticação
funcionais, implementar os fluxos e testes ausentes, documentar a solução completa
e trabalhar no repositório Git real. O número de commits deve acompanhar alterações
reais e coerentes, sem commits vazios ou fragmentação artificial.
