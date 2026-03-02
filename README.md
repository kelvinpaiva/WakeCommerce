# WakeCommerce API

API REST para gerenciamento de produtos (CRUD), desenvolvida com .NET 8, Entity Framework Core e PostgreSQL, seguindo os princípios de Clean Architecture.

## Sobre o Projeto

Esta aplicação é uma API REST completa para realizar operações de criação, leitura, atualização e exclusão (CRUD) de produtos. A API oferece funcionalidades como busca por nome, ordenação dinâmica por diferentes campos e paginação, simulando um cenário real de produção.

## Projetos da Solution

```
WakeCommerce.sln
├── src/
│   ├── WakeCommerce.API              → Camada de apresentação (Controllers, Middleware, Swagger, Health Check)
│   ├── WakeCommerce.Application      → Casos de uso, DTOs, Validators (FluentValidation), Interfaces de serviço
│   ├── WakeCommerce.Domain           → Entidades ricas, exceções de domínio, Result Pattern, interfaces de repositório
│   └── WakeCommerce.Infrastructure   → Implementação EF Core, Repositórios, UnitOfWork, Migrations, Seed
├── tests/
│   ├── WakeCommerce.UnitTests        → Testes unitários (entidade Product + ProductService)
│   └── WakeCommerce.IntegrationTests → Testes de integração (endpoints completos via WebApplicationFactory)
├── Dockerfile
├── docker-compose.yml
└── .github/workflows/dotnet.yml      → Pipeline CI (build + testes)
```

## Arquitetura

Optei por **Clean Architecture** (leve) para separar responsabilidades de forma clara, mesmo em um projeto de escopo reduzido. A estrutura em camadas facilita a manutenção, testabilidade e evolução do código.

```
┌─────────────────────────────┐
│        WakeCommerce.API     │  ← Controllers, Middleware, Config
├─────────────────────────────┤
│    WakeCommerce.Application │  ← Serviços, DTOs, Validators
├─────────────────────────────┤
│      WakeCommerce.Domain    │  ← Entidades, Regras de Negócio, Interfaces
├─────────────────────────────┤
│  WakeCommerce.Infrastructure│  ← EF Core, Repositórios, Banco de Dados
└─────────────────────────────┘
```

**Fluxo de dependências:** API → Application → Domain ← Infrastructure

A camada **Domain** não possui nenhuma dependência externa, garantindo que as regras de negócio sejam independentes de frameworks e infraestrutura.

## Decisões Técnicas

### Entity Framework Code-First

Utilizei **Code-First** com migrations. Ao iniciar a aplicação, as migrations são aplicadas automaticamente (`db.Database.Migrate()`), e a base é populada com 5 produtos via `HasData` no `OnModelCreating`.

### Entidade Rica (DDD Light)

A entidade `Product` possui setters privados e métodos de domínio (`SetValue`, `SetStock`, `SetName`, `MarkAsDeleted`) que encapsulam as regras de negócio. A validação de valor negativo, por exemplo, acontece dentro da entidade — não no controller.

### Result Pattern

Utilizei o padrão `Result<T>` para retornar resultados das operações de serviço sem depender de exceptions como fluxo de controle. Exceptions são reservadas para situações verdadeiramente excepcionais (como violações de invariantes de domínio).

### Soft Delete

Ao invés de remover registros fisicamente, a entidade possui a propriedade `IsDeleted`. Um **Global Query Filter** no EF Core garante que produtos excluídos não apareçam em nenhuma consulta automaticamente.

### Repository Pattern + Unit of Work

Mesmo utilizando EF Core, optei por abstrair o acesso a dados via `IProductRepository` e `IUnitOfWork` para:
- Facilitar testes unitários com mocks
- Manter o serviço de aplicação desacoplado da infraestrutura
- Centralizar a lógica de queries (busca, ordenação, paginação)

### FluentValidation

Validações de entrada (DTOs) são feitas com FluentValidation, separando a lógica de validação dos controllers e mantendo o código limpo e testável.

### Tratamento Global de Erros

Um `ExceptionMiddleware` centraliza o tratamento de exceções, retornando respostas padronizadas:
- `DomainException` → 400 Bad Request
- `ValidationException` → 422 Unprocessable Entity
- Exceções inesperadas → 500 Internal Server Error

### Versionamento de API

A API utiliza versionamento via URL (`/api/v1/products`) com o pacote `Asp.Versioning.Mvc`, preparando a aplicação para evoluções sem quebrar contratos existentes.

### Trade-offs

- **Optei por não utilizar CQRS** para manter a simplicidade, dado o escopo do desafio. Em um cenário com operações de leitura mais complexas ou eventos de domínio, seria uma boa evolução.
- **Não utilizei AutoMapper**, preferindo extension methods explícitos para mapeamento entre entidades e DTOs, o que mantém o controle total e evita mapeamentos "mágicos" que podem dificultar debugging.
- **Não implementei cache** pois o escopo do projeto não demanda, mas seria uma adição natural para o endpoint de listagem em produção.

## Tecnologias Utilizadas

| Tecnologia | Versão |
|---|---|
| .NET | 8.0 |
| Entity Framework Core | 8.0 |
| PostgreSQL | 16 |
| FluentValidation | 12.x |
| Serilog | 4.x |
| Swashbuckle (Swagger) | 6.x |
| xUnit | 2.x |
| Moq | 4.x |
| FluentAssertions | 8.x |
| Docker | Multi-stage build |

## Endpoints da API

| Método | Rota | Descrição |
|---|---|---|
| `GET` | `/api/v1/products` | Listar produtos (com busca, ordenação e paginação) |
| `GET` | `/api/v1/products/{id}` | Buscar produto por ID |
| `POST` | `/api/v1/products` | Criar novo produto |
| `PUT` | `/api/v1/products/{id}` | Atualizar produto existente |
| `DELETE` | `/api/v1/products/{id}` | Soft delete de um produto |
| `GET` | `/health` | Health check (verifica conectividade com o banco) |

### Parâmetros de Query (GET /api/v1/products)

| Parâmetro | Tipo | Descrição |
|---|---|---|
| `search` | string | Busca por nome do produto |
| `sortBy` | string | Campo de ordenação: `name`, `value`, `stock`, `createdat` |
| `order` | string | Direção: `asc` ou `desc` |
| `page` | int | Página (padrão: 1) |
| `pageSize` | int | Itens por página (padrão: 10) |

**Exemplo:**
```
GET /api/v1/products?search=notebook&sortBy=value&order=desc&page=1&pageSize=10
```

### Resposta Padronizada

Todas as respostas seguem o formato:

```json
{
  "success": true,
  "data": { ... },
  "message": null,
  "errors": null
}
```

Em caso de erro:

```json
{
  "success": false,
  "message": "Product value cannot be negative.",
  "errors": null
}
```

## Dados Iniciais (Seed)

A base de dados é populada automaticamente com 5 produtos ao iniciar:

| Nome | Estoque | Valor |
|---|---|---|
| Notebook Gamer | 15 | R$ 4.599,90 |
| Mouse Wireless | 50 | R$ 149,90 |
| Teclado Mecanico | 30 | R$ 349,90 |
| Monitor 27 4K | 10 | R$ 2.199,90 |
| Headset Bluetooth | 40 | R$ 299,90 |

## Como Rodar

### Com Docker (recomendado)

```bash
docker-compose up --build
```

A API estará disponível em `http://localhost:5000` com Swagger na raiz (`/`).

### Com Visual Studio

**Pré-requisitos:** Visual Studio 2022 (17.8+), .NET 8 SDK e PostgreSQL rodando localmente (ou via Docker).

1. Abra o arquivo `WakeCommerce.sln` no Visual Studio
2. Certifique-se de que o PostgreSQL está acessível. Se necessário, suba apenas o banco via Docker:

```bash
docker-compose up db -d
```

3. Se estiver usando um PostgreSQL local, ajuste a connection string em `src/WakeCommerce.API/appsettings.Development.json` com suas credenciais
4. Defina o projeto **WakeCommerce.API** como projeto de inicialização (clique com botão direito → "Definir como Projeto de Inicialização")
5. Pressione **F5** (ou Ctrl+F5 para rodar sem debug)
6. O navegador abrirá automaticamente no Swagger com todos os endpoints disponíveis para teste

> As migrations são aplicadas automaticamente ao iniciar a aplicação.

### Via CLI (dotnet run)

**Pré-requisitos:** .NET 8 SDK e PostgreSQL rodando localmente.

1. Configure a connection string no `appsettings.json`
2. Execute:

```bash
cd src/WakeCommerce.API
dotnet run
```

As migrations serão aplicadas automaticamente ao iniciar.

## Como Rodar os Testes

```bash
# Todos os testes
dotnet test

# Apenas testes unitários
dotnet test tests/WakeCommerce.UnitTests

# Apenas testes de integração
dotnet test tests/WakeCommerce.IntegrationTests
```

## CI/CD

O projeto inclui uma pipeline do GitHub Actions (`.github/workflows/dotnet.yml`) que roda automaticamente em push/PR para a branch `main`:

1. Restauração de dependências
2. Build em modo Release
3. Execução dos testes unitários
4. Execução dos testes de integração

A pipeline falha se qualquer teste quebrar.

## Swagger

A documentação interativa da API está disponível na raiz da aplicação (`/`) ao rodar o projeto, com todos os endpoints documentados, exemplos de request/response e status codes.
