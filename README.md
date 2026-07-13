# TaskFlow API

API REST para gerenciamento de projetos e tarefas, com autenticação JWT, construída em ASP.NET Core seguindo princípios de Clean Architecture.

<p>
  <img src="https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp&logoColor=white" alt="C#" />
  <img src="https://img.shields.io/badge/.NET%209-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" alt=".NET 9" />
  <img src="https://img.shields.io/badge/SQLite-07405E?style=for-the-badge&logo=sqlite&logoColor=white" alt="SQLite" />
  <img src="https://img.shields.io/badge/JWT-000000?style=for-the-badge&logo=jsonwebtokens&logoColor=white" alt="JWT" />
  <img src="https://img.shields.io/badge/xUnit-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" alt="xUnit" />
</p>

## Sobre

O TaskFlow API resolve o problema de organizar o trabalho de um time em projetos e tarefas, no estilo de ferramentas como Trello ou Jira, porém de forma simplificada e focada nos fundamentos de uma API bem construída: autenticação segura, regras de negócio isoladas do framework, e um contrato HTTP claro e documentado.

Cada usuário autenticado pode criar seus próprios projetos e, dentro deles, gerenciar tarefas com prioridade, prazo e um fluxo de status controlado (`Todo -> InProgress -> Done`), evitando que o estado de uma tarefa "pule etapas" indevidamente.

## Arquitetura

O projeto segue uma separação em camadas inspirada em Clean Architecture / Onion Architecture, organizada como uma solution com múltiplos projetos:

```
TaskFlow.Domain          Entidades (User, Project, TaskItem), enums e regras de negócio puras.
                          Não depende de nenhuma outra camada nem de frameworks externos.

TaskFlow.Application      Casos de uso (AuthService, ProjectService, TaskItemService), DTOs,
                          interfaces de repositório/serviços e validação (FluentValidation).
                          Depende apenas de TaskFlow.Domain.

TaskFlow.Infrastructure    Implementação de acesso a dados (EF Core + SQLite), repositórios,
                          hashing de senha (BCrypt) e geração de tokens JWT.
                          Depende de TaskFlow.Domain e TaskFlow.Application.

TaskFlow.Api               Controllers, middlewares, filtros de validação, configuração de
                          autenticação/Swagger e o ponto de entrada (Program.cs).
                          Depende de TaskFlow.Application e TaskFlow.Infrastructure.

TaskFlow.Tests             Testes xUnit: regras de domínio, serviços de aplicação (com Moq)
                          e testes de integração via WebApplicationFactory.
```

A regra de dependência é sempre "de fora para dentro": o Domain não conhece nada além de si mesmo, e a Api conhece todas as demais camadas através de injeção de dependência.

## Como rodar

Pré-requisitos: [.NET 9 SDK](https://dotnet.microsoft.com/download).

```bash
# 1. Restaurar dependências
dotnet restore

# 2. Aplicar as migrations e criar o banco SQLite local (taskflow.db)
dotnet tool install --global dotnet-ef   # se ainda não tiver a ferramenta instalada
dotnet ef database update --project src/TaskFlow.Infrastructure --startup-project src/TaskFlow.Api

# 3. Rodar a API
dotnet run --project src/TaskFlow.Api
```

A API também aplica migrations pendentes automaticamente ao iniciar, então o passo 2 é opcional em um ambiente já configurado.

Com a aplicação rodando, acesse a documentação interativa em `/swagger` (ex.: `http://localhost:5232/swagger`).

```bash
# Rodar a suíte de testes (unitários + integração)
dotnet test
```

## Endpoints principais

| Método | Rota                              | Descrição                                                          | Autenticado |
|--------|------------------------------------|----------------------------------------------------------------------|:-----------:|
| POST   | `/api/auth/register`               | Registra um novo usuário e retorna um token JWT                      |      Não     |
| POST   | `/api/auth/login`                  | Autentica um usuário existente e retorna um token JWT                 |      Não     |
| GET    | `/api/projects`                    | Lista os projetos do usuário autenticado (paginado)                   |      Sim     |
| POST   | `/api/projects`                    | Cria um novo projeto                                                  |      Sim     |
| GET    | `/api/projects/{id}`               | Obtém os detalhes de um projeto                                       |      Sim     |
| PUT    | `/api/projects/{id}`               | Atualiza nome/descrição de um projeto                                 |      Sim     |
| DELETE | `/api/projects/{id}`               | Remove um projeto e suas tarefas                                      |      Sim     |
| GET    | `/api/projects/{projectId}/tasks`  | Lista as tarefas de um projeto (filtro por status/prioridade, paginado)|      Sim     |
| POST   | `/api/projects/{projectId}/tasks`  | Cria uma nova tarefa no projeto                                       |      Sim     |
| GET    | `/api/tasks/{id}`                  | Obtém os detalhes de uma tarefa                                       |      Sim     |
| PUT    | `/api/tasks/{id}`                  | Atualiza título, descrição, prioridade e prazo de uma tarefa          |      Sim     |
| PATCH  | `/api/tasks/{id}/status`           | Altera o status da tarefa, respeitando as transições permitidas       |      Sim     |
| DELETE | `/api/tasks/{id}`                  | Remove uma tarefa                                                     |      Sim     |

Endpoints autenticados esperam o header `Authorization: Bearer {token}`, obtido em `/api/auth/register` ou `/api/auth/login`.

## Tecnologias

- ASP.NET Core 9 (Web API)
- Entity Framework Core 9 + SQLite
- Autenticação JWT (`Microsoft.AspNetCore.Authentication.JwtBearer`)
- BCrypt.Net-Next para hashing de senha
- FluentValidation para validação de entrada
- Swashbuckle (Swagger / OpenAPI)
- xUnit + Moq para testes unitários e de integração (`Microsoft.AspNetCore.Mvc.Testing` + EF Core InMemory)
