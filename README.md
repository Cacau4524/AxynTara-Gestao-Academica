# AxynTara — Gestão Acadêmica

Interface demonstrativa para gestão acadêmica, criada com React, TypeScript,
Vite e Tailwind CSS. A marca usa a logo enviada e a paleta azul, ciano e violeta
da identidade AxynTara.

## Executar a demonstração

Requisitos: Node.js e pnpm.

```bash
pnpm install --frozen-lockfile
pnpm dev
```

Para gerar os arquivos estáticos:

```bash
pnpm build
```

## Estado atual

Este ZIP contém somente a interface demonstrativa. Os indicadores, listas,
agenda e atividades usam dados de exemplo em `src/academic-data.ts`. O formulário
de aluno salva localmente no navegador; ele não grava no backend ou em um banco.

O checklist em `docs/criterios-da-atividade.md` descreve o que o código deste
ZIP comprova e o que ainda falta para a entrega acadêmica completa.
