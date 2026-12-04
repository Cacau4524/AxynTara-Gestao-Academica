# Arquitetura AxynTara

## Visão de execução

```mermaid
flowchart LR
  Browser[ navegador ] --> React[ React + TypeScript ]
  React -->|HTTPS, JWT Bearer| Controllers[ ASP.NET Core Controllers ]
  Controllers --> Services[ Services e regras acadêmicas ]
  Services --> Repositories[ Repositories ]
  Repositories --> EF[ Entity Framework Core ]
  EF --> MySQL[(MySQL)]
  React -. build estático .-> Wwwroot[ ASP.NET Core wwwroot ]
```

Em desenvolvimento, o Vite encaminha `/api` para a API local. `pnpm build`
publica os arquivos do React em `backend/Sprint3/wwwroot`, permitindo que a API
sirva a interface e os endpoints na mesma origem.

## Responsabilidades

- `src/`: interface, estado da sessão e cliente HTTP tipado. O token é mantido
  em `sessionStorage` e enviado no cabeçalho `Authorization`.
- `backend/Sprint3/Controllers`: contratos REST, validação de entrada e políticas
  de autorização.
- `backend/Sprint3/Services`: regras de domínio e operações acadêmicas.
- `backend/Sprint3/Repositories`: persistência por EF Core.
- `backend/Sprint3/Data`: `ApplicationDbContext` e criação de design-time.
- `backend/Sprint3/Models` e `DTOs`: entidades e contratos HTTP.
- `backend/Sprint3/Migrations`: evolução do schema MySQL.
- `backend/Sprint3/Middleware`: cabeçalhos de segurança e tradução de exceções.

As permissões são aplicadas na API. Administradores mantêm os cadastros; docentes
recebem dados de suas turmas e só alteram notas que estão no seu escopo. A
interface esconde ações indisponíveis para facilitar o uso, sem substituir a
validação do servidor.

## Modelo de dados

```mermaid
erDiagram
  PEOPLE {
    int id PK
    string person_type
    string full_name
    string email UK
    string cpf UK
    boolean is_active
  }
  STUDENTS {
    int id PK,FK
    string enrollment_number UK
  }
  PROFESSORS {
    int id PK,FK
    string staff_number UK
  }
  DISCIPLINES {
    int id PK
    string code UK
    string name
  }
  CLASSES {
    int id PK
    int discipline_id FK
    int professor_id FK
    int academic_year
  }
  ENROLLMENTS {
    int id PK
    int student_id FK
    int school_class_id FK
  }
  GRADES {
    int id PK
    int enrollment_id FK
    int professor_id FK
    string assessment_name
    decimal value
  }
  USER_ACCOUNTS {
    int id PK
    string email UK
    string password_hash
    string role
    int professor_id FK,UK
  }
  PEOPLE ||--o| STUDENTS : "tipo student"
  PEOPLE ||--o| PROFESSORS : "tipo professor"
  DISCIPLINES ||--o{ CLASSES : compoe
  PROFESSORS ||--o{ CLASSES : ministra
  STUDENTS ||--o{ ENROLLMENTS : possui
  CLASSES ||--o{ ENROLLMENTS : recebe
  ENROLLMENTS ||--o{ GRADES : avaliada
  PROFESSORS o|--o{ GRADES : registra
  PROFESSORS o|--o| USER_ACCOUNTS : autentica
```

`Student` e `Professor` usam herança TPH do EF Core: seus campos comuns ficam na
tabela `people` com discriminador `person_type`; as propriedades específicas
ficam nas tabelas `students` e `professors`. Consulte as migrations para o schema
efetivamente aplicado.

## Execução e verificação

Os comandos de configuração estão no [README](../README.md). A API inclui testes
unitários e um executor de integração que exige um schema MySQL dedicado e
protegido. O checklist descreve o que foi verificado nesta entrega e o que
continua pendente.
