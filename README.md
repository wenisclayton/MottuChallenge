# Desafio Backend Mottu - Implementação

Este repositório contém a implementação do desafio backend da Mottu, seguindo a arquitetura monolítica com separação de responsabilidades (Clean Architecture).

## Arquitetura

A solução está organizada nos seguintes projetos:

- **MottuChallenge.API:** Projeto ASP.NET Core Web API que expõe os endpoints RESTful.
- **MottuChallenge.Application:** Contém a lógica de aplicação, implementando o padrão CQRS com MediatR.
- **MottuChallenge.Domain:** Camada de domínio com as entidades, enums, exceções e interfaces de repositório.
- **MottuChallenge.Infrastructure:** Implementação da camada de persistência com Entity Framework Core, mensageria com RabbitMQ e serviços externos.
- **MottuChallenge.Worker:** Worker Service para processamento de eventos em background.
- **MottuChallenge.UnitTests:** Testes unitários para as camadas de domínio e aplicação.
- **MottuChallenge.IntegrationTests:** Testes de integração para a API.

## Como Executar

### Pré-requisitos

- .NET 8 SDK
- Docker e Docker Compose

### Executando com Docker

1. Clone o repositório:
   ```bash
   git clone <URL_DO_SEU_REPOSITORIO>
   cd MottuChallenge
   ```

2. Suba os contêineres com Docker Compose:
   ```bash
   docker-compose up --build
   ```

A aplicação estará disponível em `http://localhost:8080`.

### Executando Localmente

1. Inicie o PostgreSQL e o RabbitMQ (pode ser via Docker):
   ```bash
   docker-compose up -d postgres rabbitmq
   ```

2. Navegue para o diretório da API e execute:
   ```bash
   cd src/MottuChallenge.API
   dotnet run
   ```

3. Em outro terminal, navegue para o diretório do Worker e execute:
   ```bash
   cd src/MottuChallenge.Worker
   dotnet run
   ```

## Endpoints da API

A documentação completa da API está disponível via Swagger em `http://localhost:8080/swagger` quando a aplicação está em execução.

### Motos

- `POST /api/motorcycles`
- `GET /api/motorcycles`
- `GET /api/motorcycles/{id}`
- `PUT /api/motorcycles/{id}/placa`
- `DELETE /api/motorcycles/{id}`

### Entregadores

- `POST /api/deliverydrivers`
- `POST /api/deliverydrivers/{id}/cnh`

### Locações

- `POST /api/rentals`
- `GET /api/rentals/{id}`
- `PUT /api/rentals/{id}/devolucao`


