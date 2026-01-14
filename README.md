# WebApiTarefasJuridicas

API REST em ASP.NET Core para gerenciamento de tarefas jurídicas.

## Visão geral

Este projeto expõe endpoints para criar, consultar e atualizar tarefas. A solução segue uma separação em camadas (Controller/Service/Repository), com o modelo de dados em `Data/Tarefas.cs`. No momento, as camadas de serviço e repositório possuem métodos ainda não implementados (lançam `NotImplementedException`).

## Tecnologias

- .NET 8 / ASP.NET Core
- Swagger / OpenAPI (Swashbuckle)
- Docker (opcional)

## Estrutura do projeto

- `Controllers/`: endpoints HTTP
- `Services/`: regras de negócio (interfaces e implementação)
- `Repositories/`: acesso a dados (interfaces e implementação)
- `Data/`: modelos de domínio
- `Program.cs`: configuração da aplicação

## Como executar

Pré-requisitos:
- .NET SDK 8.0+

Executar localmente:
1. Abra o terminal na pasta do projeto.
2. Rode:

```bash
dotnet restore
dotnet run
```

Por padrão:
- HTTP: `http://localhost:5003`
- HTTPS: `https://localhost:7076`
- Swagger: `http://localhost:5003/swagger` (ou `https://localhost:7076/swagger`)

## Docker

Build e execução básica:

```bash
docker build -t webapi-tarefas-juridicas .
docker run --rm -p 8080:8080 -p 8081:8081 webapi-tarefas-juridicas
```

- HTTP: `http://localhost:8080`
- HTTPS: `https://localhost:8081`

## Endpoints

Base: `/api/tarefas`

- `GET /api/tarefas/tarefas`  
  Retorna todas as tarefas.
- `GET /api/tarefas/tarefas/{id}`  
  Retorna a tarefa por id.
- `POST /api/tarefas/tarefas/{id}`  
  Cria uma tarefa.
- `PUT /api/tarefas/tarefas/{id}`  
  Atualiza uma tarefa.

### Exemplo de payload

```json
{
  "id": 1,
  "titulo": "Revisar contrato",
  "descricao": "Revisar cláusulas de confidencialidade",
  "status": "Em andamento",
  "responsavel": "Maria Silva",
  "criadaEm": "2026-01-14T10:00:00Z",
  "atualizadaEm": "2026-01-14T10:00:00Z",
  "concluidaEm": null,
  "deletadaEm": null
}
```

## Notas

- As operações de serviço e repositório ainda não estão implementadas.
- A aplicação usa redirecionamento HTTPS por padrão.
