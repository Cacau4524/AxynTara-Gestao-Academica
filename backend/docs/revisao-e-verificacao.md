# Revisão técnica e verificação

Revisão realizada em 27/11/2026 para o Sprint 3 de Gestão Acadêmica.

## Correções aplicadas

- A lista de professores e os dados individuais de professores exigem perfil administrador.
- Professores consultam apenas as próprias turmas, matrículas, alunos vinculados e notas dessas turmas.
- O cálculo de média por professor considera somente as notas das turmas sob sua responsabilidade.
- A alteração de uma nota verifica a autorização sobre a matrícula atual e sobre a matrícula de destino.
- CPF não aparece nas respostas da API; o e-mail dos alunos é omitido para professores.
- A configuração da nota mínima para aprovação é validada ao iniciar a aplicação.
- Não há chave JWT fixa no repositório; a aplicação exige uma chave exclusiva de pelo menos 32 bytes.
- O login aceita até 10 tentativas por minuto por endereço IP e informa o bloqueio temporário com HTTP 429.
- A aplicação define CSP, `X-Content-Type-Options`, `X-Frame-Options`, `Referrer-Policy` e `Permissions-Policy`; respostas da API recebem `Cache-Control: no-store`. HSTS é aplicado fora do ambiente de desenvolvimento.

## Verificações executadas

- Build da API: sucesso, zero avisos e zero erros.
- Build e execução do conjunto automatizado: 31 de 31 verificações passaram, cobrindo cálculo de média, CPF, limites e validações dos DTOs, assinatura/emissor/audience/claims JWT, escopo de administrador/professor e tamanho mínimo da chave JWT.
- JavaScript: `node --check Sprint3/wwwroot/app.js` passou.
- Smoke test HTTP em desenvolvimento: página inicial, JavaScript e Swagger responderam 200; consulta anônima de alunos respondeu 401.
- Cabeçalhos: CSP, `nosniff`, `DENY` e `no-store` conferidos; Swagger permanece sem a CSP da interface.
- Limite de login: as dez primeiras requisições de validação chegaram ao endpoint e a décima primeira respondeu 429 com mensagem explicativa.
- Não houve mudança de entidades ou esquema nesta revisão; nenhum dado ou migration foi aplicado ao MySQL.

## Limites pendentes

O serviço MySQL local está acessível, mas a configuração disponível ainda usa credenciais de exemplo (`academic_app` / `CHANGE_ME`). Portanto, não foi possível autenticar no banco e executar testes reais de CRUD, migrations ou login. Depois de configurar credenciais válidas, ainda é necessário testar os fluxos de persistência com contas de administrador e professor e confirmar a implantação das migrations no banco de destino.

Os testes automatizados atuais são um verificador executável próprio, sem banco em memória; eles não substituem os testes de integração MySQL. O repositório também não tem remoto Git configurado, então não foi feito push.
