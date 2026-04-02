# TaskManager

Projeto de estudo para praticar conceitos de desenvolvimento de APIs com .NET, com foco em organizacao de codigo, arquitetura em camadas e boas praticas basicas de backend.

O projeto consiste em uma API para gerenciamento de tarefas, permitindo cadastrar, atualizar, listar, buscar por id e excluir tarefas. Em vez de usar um banco relacional, a persistencia foi simplificada com um arquivo JSON, o que reduz a complexidade e permite concentrar o estudo na estrutura da aplicacao.

## Banco em JSON

Os dados sao armazenados no arquivo:

`TaskManager.Infrastructure/Data/tasks.json`

Esse arquivo funciona como uma base de dados simples para o projeto. A API le e grava diretamente nesse JSON por meio do `TaskRepository`.

## Tecnicas Utilizadas

- Arquitetura em camadas
- Injecao de dependencia
- Separacao de responsabilidades
- Use cases para organizar regras da aplicacao
- Repository pattern para abstrair a persistencia
- DTOs de request e response para comunicacao entre API e aplicacao

## Arquitetura em Camadas

O projeto esta dividido em camadas com responsabilidades diferentes:

- `TaskManager.Domain`: entidades, enums e contratos, como `Task` e `ITaskRepository`
- `TaskManager.Application`: casos de uso da aplicacao, como registrar, atualizar, listar, buscar e excluir tarefas
- `TaskManager.Communication`: objetos de entrada e saida, como requests e responses
- `TaskManager.Infrastructure`: implementacao de persistencia em arquivo JSON
- `TaskManager.API`: controllers, configuracao da aplicacao e endpoints HTTP

## Tecnologias

- .NET 10
- ASP.NET Core Web API
- Swagger / OpenAPI
- JSON como persistencia local

## Objetivo

O objetivo principal deste projeto e estudar:

- organizacao de uma API em camadas
- fluxo entre controller, use case, repository e entidade
- validacoes de dominio
- injecao de dependencia
- separacao entre regras de negocio e infraestrutura

## Como Rodar

1. Clone o repositorio.
2. Abra a solucao no Visual Studio ou no editor de sua preferencia.
3. Execute a API pelo projeto `TaskManager.API`.

Ou pelo terminal na raiz do projeto:

```powershell
dotnet run --project TaskManager.API
```

Depois disso:

- a API sera iniciada localmente
- o Swagger estara disponivel no ambiente de desenvolvimento
- o arquivo `TaskManager.Infrastructure/Data/tasks.json` sera usado para armazenar os dados

## Endpoints Disponiveis

- `POST /api/tasks`
- `PUT /api/tasks/{id}`
- `GET /api/tasks`
- `GET /api/tasks/{id}`
- `DELETE /api/tasks/{id}`
