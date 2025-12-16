# 🎯 GUIA DE APRESENTAÇÃO DO CÓDIGO - NourriFast

**Sistema de Pedidos Online para Lanchonete**

**Autores:**
- Gabriel de Assis (RA: 22451551)
- Alexandre Nogueira Araujo Lopes (RA: 22452709)

**Instituição:** CEUB - Taguatinga | Engenharia de Software

**Data:** Dezembro 2025

---

## 📋 ÍNDICE

1. [Visão Geral do Sistema](#1-visão-geral-do-sistema)
2. [Arquitetura do Projeto](#2-arquitetura-do-projeto)
3. [Fluxo de Inicialização](#3-fluxo-de-inicialização)
4. [Camadas do Sistema](#4-camadas-do-sistema)
5. [Fluxo de Dados Completo](#5-fluxo-de-dados-completo)
6. [Autenticação e Segurança](#6-autenticação-e-segurança)
7. [Regras de Negócio](#7-regras-de-negócio)
8. [Como Usar o Sistema](#8-como-usar-o-sistema)
9. [Estrutura de Arquivos](#9-estrutura-de-arquivos)
10. [Tecnologias Utilizadas](#10-tecnologias-utilizadas)

---

## 1️⃣ VISÃO GERAL DO SISTEMA

### O que é o NourriFast?

O **NourriFast** é um sistema web completo para gerenciamento de pedidos online de uma lanchonete. Foi desenvolvido seguindo as melhores práticas de engenharia de software, incluindo **Clean Architecture**, **Domain-Driven Design (DDD)**, e princípios **SOLID**.

### Principais Funcionalidades

- ✅ **Autenticação JWT** - Login seguro com tokens
- ✅ **Gestão de Usuários** - 3 tipos: Cliente, Atendente e Gerente
- ✅ **Catálogo de Produtos** - Produtos organizados por categorias
- ✅ **Pedidos Online** - Clientes fazem pedidos pelo site
- ✅ **Gestão de Pedidos** - Atendentes e gerentes controlam status
- ✅ **Regras de Negócio** - Validações automáticas (pendências, descontos, etc.)
- ✅ **Relatórios** - Relatórios de vendas e métricas

---

## 2️⃣ ARQUITETURA DO PROJETO

### Clean Architecture - 4 Camadas

O projeto segue o padrão **Clean Architecture** com separação clara de responsabilidades:

```
┌─────────────────────────────────────────────────────────┐
│                  APRESENTAÇÃO (API)                     │
│                                                         │
│  • Controllers (AuthController, PedidosController...)   │
│  • Middleware (ExceptionHandlingMiddleware)             │
│  • Configuração (Program.cs, Swagger, JWT)              │
└──────────────────────┬──────────────────────────────────┘
                       │
                       ▼
┌─────────────────────────────────────────────────────────┐
│                  APLICAÇÃO (SERVICES)                   │
│                                                         │
│  • DTOs (Data Transfer Objects)                         │
│  • Services (AuthService, PedidoService...)             │
│  • Lógica de Negócio (RN01, RN02, RN03)                │
│  • Interfaces de Serviços                               │
└──────────────────────┬──────────────────────────────────┘
                       │
                       ▼
┌─────────────────────────────────────────────────────────┐
│              INFRAESTRUTURA (PERSISTÊNCIA)              │
│                                                         │
│  • DbContext (Entity Framework Core)                    │
│  • Repositories (UsuarioRepository, PedidoRepository...) │
│  • Configurations (Fluent API)                          │
│  • Migrations (SQL Schema)                              │
│  • Unit of Work (Gerenciamento de Transações)           │
└──────────────────────┬──────────────────────────────────┘
                       │
                       ▼
┌─────────────────────────────────────────────────────────┐
│                  DOMÍNIO (NÚCLEO)                       │
│                                                         │
│  • Entidades (Usuario, Pedido, Produto, Categoria...)   │
│  • Enums (TipoUsuario, StatusPedido, FormaPagamento)    │
│  • Interfaces (IRepository, IUnitOfWork)                │
│  • Regras de Domínio                                    │
└─────────────────────────────────────────────────────────┘
```

### Princípios Aplicados

- **Inversão de Dependências**: Camadas superiores dependem de interfaces, não de implementações
- **Separação de Responsabilidades**: Cada camada tem um propósito específico
- **Baixo Acoplamento**: Mudanças em uma camada não afetam outras
- **Alta Coesão**: Código relacionado fica junto

---

## 3️⃣ FLUXO DE INICIALIZAÇÃO

### Passo a Passo: Como o Sistema Inicia

#### **1. Docker Compose Inicia os Containers**

Arquivo: `docker-compose.yml`

```yaml
# 1º - SQL Server inicia primeiro
sqlserver:
  - Container: nourrifast-sqlserver
  - Porta: 1433
  - Healthcheck: Verifica se está pronto para aceitar conexões

# 2º - API aguarda SQL Server ficar saudável
api:
  - Container: nourrifast-api
  - Porta: 5000 (HTTP)
  - Depende de: sqlserver (healthy)
```

**Comando:** `docker-compose up -d`

**Tempo:** ~30-60 segundos

---

#### **2. SQL Server Inicializa**

**Localização:** Container `nourrifast-sqlserver`

**O que acontece:**
1. SQL Server 2022 Express inicia
2. Cria volume persistente em `/var/opt/mssql`
3. Configura usuário `sa` com senha definida
4. Fica pronto para aceitar conexões na porta `1433`
5. Healthcheck confirma que está funcionando

**Log de Sucesso:**
```
SQL Server is now ready for client connections
```

---

#### **3. Aplicação .NET Inicia**

**Arquivo Principal:** `src/NourriFast.API/Program.cs`

**Sequência de Inicialização:**

##### **3.1 Configuração de Serviços (Linhas 14-63)**

```csharp
// A. DbContext - Conexão com banco de dados
builder.Services.AddDbContext<NourriFastDbContext>(options =>
    options.UseSqlServer(connectionString));
```
- Configura Entity Framework Core
- Connection String: `Server=sqlserver,1433;Database=NourriFastDb;...`

```csharp
// B. Injeção de Dependências
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IPedidoService, PedidoService>();
// ... outros services
```
- Registra todas as dependências no container de DI
- `Scoped` = Uma instância por requisição HTTP

```csharp
// C. Autenticação JWT
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options => {
        options.TokenValidationParameters = new TokenValidationParameters {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(key),
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidIssuer = "NourriFast",
            ValidAudience = "NourriFast",
            ClockSkew = TimeSpan.Zero
        };
    });
```
- Configura validação de tokens JWT
- Secret key de 64+ caracteres para segurança

```csharp
// D. Swagger para documentação
builder.Services.AddSwaggerGen(options => {
    options.SwaggerDoc("v1", new OpenApiInfo {
        Title = "NourriFast API",
        Version = "v1"
    });
    options.AddSecurityDefinition("Bearer", ...);
});
```
- Interface interativa para testar a API
- Suporte a autenticação JWT integrado

---

##### **3.2 Aplicação de Migrations (Linhas 155-167)**

```csharp
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<NourriFastDbContext>();
    db.Database.Migrate();  // ← Aplica migrations automaticamente
}
```

**O que acontece:**
1. Conecta ao SQL Server
2. Verifica se o banco `NourriFastDb` existe
   - Se NÃO: Cria o banco de dados
3. Verifica migrations pendentes
   - Se SIM: Aplica todas as migrations
4. Cria todas as tabelas:
   - `Usuarios`
   - `Categorias`
   - `Produtos`
   - `Pedidos`
   - `ItensPedido`
   - `__EFMigrationsHistory` (controle de versão)

**Migration Aplicada:** `20251125152141_InitialCreate`

**Resultado:** Banco de dados pronto para uso!

---

##### **3.3 Pipeline de Middleware (Linhas 129-152)**

```csharp
// 1. Tratamento Global de Exceções (PRIMEIRO)
app.UseMiddleware<ExceptionHandlingMiddleware>();

// 2. Swagger UI (apenas em Development)
app.UseSwagger();
app.UseSwaggerUI();

// 3. HTTPS Redirection
app.UseHttpsRedirection();

// 4. CORS
app.UseCors("AllowAll");

// 5. Autenticação (JWT)
app.UseAuthentication();

// 6. Autorização (Roles)
app.UseAuthorization();

// 7. Controllers (rotas)
app.MapControllers();

// 8. Iniciar Aplicação
app.Run();  // → "Now listening on: http://[::]:8080"
```

**Ordem Importa!** Cada requisição passa por esse pipeline na ordem definida.

---

#### **4. API Pronta para Uso**

**URLs Disponíveis:**
- **Swagger UI:** http://localhost:5000
- **API Base:** http://localhost:5000/api
- **Exemplo:** http://localhost:5000/api/Auth/login

**Log Final:**
```
Now listening on: http://[::]:8080
Application started. Press Ctrl+C to shut down.
Hosting environment: Development
```

---

## 4️⃣ CAMADAS DO SISTEMA

### Camada 1: DOMAIN (Núcleo de Negócio)

**Localização:** `src/NourriFast.Domain/`

**Responsabilidade:** Define as entidades de negócio e regras de domínio puras.

#### **Entidades:**

**Usuario.cs**
```csharp
public class Usuario
{
    public int Id { get; set; }
    public string Nome { get; set; }
    public string Email { get; set; }          // Único
    public string SenhaHash { get; set; }       // BCrypt
    public TipoUsuario TipoUsuario { get; set; } // 1=Cliente, 2=Atendente, 3=Gerente
    public bool PossuiPendenciaFinanceira { get; set; }
    public bool Ativo { get; set; } = true;
    public ICollection<Pedido> Pedidos { get; set; }
}
```

**Pedido.cs**
```csharp
public class Pedido
{
    public int Id { get; set; }
    public int UsuarioId { get; set; }
    public StatusPedido Status { get; set; }    // Pendente, Confirmado, etc.
    public FormaPagamento FormaPagamento { get; set; }
    public decimal ValorTotal { get; set; }
    public decimal? Desconto { get; set; }
    public decimal ValorFinal => ValorTotal - (Desconto ?? 0); // Propriedade calculada
    public ICollection<ItemPedido> Itens { get; set; }

    // Métodos de negócio
    public void CalcularValorTotal() {
        ValorTotal = Itens.Sum(i => i.SubTotal);
    }

    public void CalcularTempoPreparoEstimado() {
        TempoPreparoEstimadoMinutos = Itens.Max(i => i.Produto.TempoPreparoMinutos);
    }
}
```

**Por que essas entidades têm métodos?**
→ Lógica de negócio que pertence ao domínio fica na própria entidade (DDD).

---

### Camada 2: INFRASTRUCTURE (Acesso a Dados)

**Localização:** `src/NourriFast.Infrastructure/`

**Responsabilidade:** Implementa persistência de dados usando Entity Framework Core.

#### **DbContext:**

**NourriFastDbContext.cs**
```csharp
public class NourriFastDbContext : DbContext
{
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Pedido> Pedidos => Set<Pedido>();
    public DbSet<Produto> Produtos => Set<Produto>();
    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<ItemPedido> ItensPedido => Set<ItemPedido>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Aplica configurações Fluent API
        modelBuilder.ApplyConfiguration(new UsuarioConfiguration());
        modelBuilder.ApplyConfiguration(new PedidoConfiguration());
        // ... outras configurações
    }
}
```

#### **Exemplo de Configuration:**

**UsuarioConfiguration.cs**
```csharp
public class UsuarioConfiguration : IEntityTypeConfiguration<Usuario>
{
    public void Configure(EntityTypeBuilder<Usuario> builder)
    {
        builder.HasKey(u => u.Id);

        builder.Property(u => u.Nome)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(u => u.Email)
            .IsRequired()
            .HasMaxLength(200);

        builder.HasIndex(u => u.Email)
            .IsUnique();  // ← Garante email único no banco

        builder.HasMany(u => u.Pedidos)
            .WithOne(p => p.Usuario)
            .HasForeignKey(p => p.UsuarioId)
            .OnDelete(DeleteBehavior.Restrict); // Não permite deletar usuário com pedidos
    }
}
```

#### **Repository Pattern:**

**UsuarioRepository.cs**
```csharp
public class UsuarioRepository : Repository<Usuario>, IUsuarioRepository
{
    public UsuarioRepository(NourriFastDbContext context) : base(context) { }

    public async Task<Usuario?> GetByEmailAsync(string email)
    {
        return await _context.Usuarios
            .FirstOrDefaultAsync(u => u.Email == email);
    }

    public async Task<bool> EmailExistsAsync(string email)
    {
        return await _context.Usuarios
            .AnyAsync(u => u.Email == email);
    }
}
```

**Por que Repository?**
→ Abstrai o acesso a dados. Se mudarmos de EF Core para Dapper, só precisamos mudar os repositórios.

#### **Unit of Work:**

**UnitOfWork.cs**
```csharp
public class UnitOfWork : IUnitOfWork
{
    private readonly NourriFastDbContext _context;

    public IUsuarioRepository Usuarios { get; }
    public IPedidoRepository Pedidos { get; }
    public IProdutoRepository Produtos { get; }
    public ICategoriaRepository Categorias { get; }

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }

    public async Task BeginTransactionAsync() { ... }
    public async Task CommitTransactionAsync() { ... }
    public async Task RollbackTransactionAsync() { ... }
}
```

**Para que serve?**
→ Gerencia múltiplos repositórios e transações em uma única unidade de trabalho.

---

### Camada 3: APPLICATION (Lógica de Aplicação)

**Localização:** `src/NourriFast.Application/`

**Responsabilidade:** Contém a lógica de negócio e orquestra operações.

#### **DTOs (Data Transfer Objects):**

**CreatePedidoDto.cs**
```csharp
public class CreatePedidoDto
{
    public FormaPagamento FormaPagamento { get; set; }
    public string? Observacoes { get; set; }
    public List<CreateItemPedidoDto> Itens { get; set; } = new();
}

public class CreateItemPedidoDto
{
    public int ProdutoId { get; set; }
    public int Quantidade { get; set; }
    public string? Observacoes { get; set; }
}
```

**Por que DTOs?**
→ Separam o modelo de domínio do contrato da API. Podemos mudar a entidade sem quebrar a API.

#### **Services (Lógica de Negócio):**

**PedidoService.cs - Método CreateAsync**
```csharp
public async Task<PedidoDto> CreateAsync(int usuarioId, CreatePedidoDto createDto)
{
    // 1. Buscar usuário
    var usuario = await _unitOfWork.Usuarios.GetByIdAsync(usuarioId);
    if (usuario == null)
        throw new InvalidOperationException("Usuário não encontrado");

    // 2. REGRA DE NEGÓCIO RN01: Validar pendência financeira
    if (usuario.PossuiPendenciaFinanceira)
        throw new InvalidOperationException(
            "Cliente possui pendência financeira. Não é possível criar novo pedido (RN01)");

    // 3. Validar que há itens
    if (!createDto.Itens.Any())
        throw new InvalidOperationException("Pedido deve conter pelo menos um item");

    // 4. Iniciar transação (garante atomicidade)
    await _unitOfWork.BeginTransactionAsync();

    try
    {
        // 5. Criar pedido
        var pedido = new Pedido
        {
            UsuarioId = usuarioId,
            FormaPagamento = createDto.FormaPagamento,
            Observacoes = createDto.Observacoes,
            DataPedido = DateTime.UtcNow,
            Status = StatusPedido.Pendente
        };

        // 6. Adicionar itens ao pedido
        foreach (var itemDto in createDto.Itens)
        {
            var produto = await _unitOfWork.Produtos.GetByIdAsync(itemDto.ProdutoId);
            if (produto == null)
                throw new InvalidOperationException($"Produto {itemDto.ProdutoId} não encontrado");

            if (!produto.Disponivel)
                throw new InvalidOperationException($"Produto {produto.Nome} não está disponível");

            pedido.Itens.Add(new ItemPedido
            {
                ProdutoId = itemDto.ProdutoId,
                Produto = produto,
                Quantidade = itemDto.Quantidade,
                PrecoUnitario = produto.Preco,  // ← Congela preço no momento do pedido
                Observacoes = itemDto.Observacoes
            });
        }

        // 7. Calcular totais (chamada método de domínio)
        pedido.CalcularValorTotal();
        pedido.CalcularTempoPreparoEstimado();

        // 8. Salvar no banco
        await _unitOfWork.Pedidos.AddAsync(pedido);
        await _unitOfWork.SaveChangesAsync();
        await _unitOfWork.CommitTransactionAsync();

        // 9. Retornar DTO (não expõe entidade diretamente)
        return MapToDto(pedido);
    }
    catch
    {
        await _unitOfWork.RollbackTransactionAsync();
        throw;
    }
}
```

**Fluxo Detalhado:**
1. Validações de entrada
2. Aplicação de regras de negócio
3. Transação para garantir consistência
4. Cálculos necessários
5. Persistência
6. Retorno de DTO

---

### Camada 4: API (Apresentação)

**Localização:** `src/NourriFast.API/`

**Responsabilidade:** Expõe endpoints HTTP e gerencia requisições/respostas.

#### **Controller:**

**PedidosController.cs**
```csharp
[ApiController]
[Route("api/[controller]")]
[Authorize]  // ← Exige autenticação para todos os endpoints
public class PedidosController : ControllerBase
{
    private readonly IPedidoService _pedidoService;

    public PedidosController(IPedidoService pedidoService)
    {
        _pedidoService = pedidoService;  // Injeção de dependência
    }

    /// <summary>
    /// Cria um novo pedido
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Cliente")]  // ← Apenas clientes podem criar pedidos
    [ProducesResponseType(typeof(PedidoDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<PedidoDto>> Create([FromBody] CreatePedidoDto createDto)
    {
        // 1. Obter ID do usuário do token JWT
        var usuarioId = GetUsuarioId();

        // 2. Delegar para o service
        var pedido = await _pedidoService.CreateAsync(usuarioId, createDto);

        // 3. Retornar 201 Created com location header
        return CreatedAtAction(nameof(GetById), new { id = pedido.Id }, pedido);
    }

    private int GetUsuarioId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return int.Parse(userIdClaim ?? "0");
    }
}
```

**Controller Responsabilidades:**
- ✅ Routing (mapear URLs para métodos)
- ✅ Validação de modelo (via annotations)
- ✅ Autorização (via attributes)
- ✅ Extração de dados (body, query, route)
- ✅ Delegação para services
- ✅ Retorno de status HTTP correto
- ❌ **NÃO** contém lógica de negócio

#### **Middleware de Exceções:**

**ExceptionHandlingMiddleware.cs**
```csharp
public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);  // Passa para próximo middleware
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro não tratado");
            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception ex)
    {
        var statusCode = ex switch
        {
            UnauthorizedAccessException => StatusCodes.Status401Unauthorized,
            InvalidOperationException => StatusCodes.Status400BadRequest,
            KeyNotFoundException => StatusCodes.Status404NotFound,
            ArgumentException => StatusCodes.Status400BadRequest,
            _ => StatusCodes.Status500InternalServerError
        };

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = statusCode;

        var response = new
        {
            error = ex.Message,
            statusCode,
            timestamp = DateTime.UtcNow
        };

        await context.Response.WriteAsJsonAsync(response);
    }
}
```

**Resultado:**
- Erros retornam JSON padronizado
- Usuário nunca vê stack trace em produção
- Logs centralizados

---

## 5️⃣ FLUXO DE DADOS COMPLETO

### Exemplo: Cliente Fazendo um Pedido

#### **Requisição HTTP**

```http
POST http://localhost:5000/api/Pedidos
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
Content-Type: application/json

{
  "formaPagamento": 3,
  "observacoes": "Sem cebola",
  "itens": [
    {
      "produtoId": 1,
      "quantidade": 2,
      "observacoes": "Bem passado"
    },
    {
      "produtoId": 3,
      "quantidade": 1
    }
  ]
}
```

---

#### **Fluxo Passo a Passo**

```
┌─────────────┐
│   CLIENTE   │
│  (Frontend) │
└──────┬──────┘
       │ 1. HTTP POST /api/Pedidos + JWT Token
       ▼
┌──────────────────────────────────────────┐
│         PIPELINE DE MIDDLEWARE           │
├──────────────────────────────────────────┤
│  1. ExceptionHandlingMiddleware          │ ← Captura erros
│  2. AuthenticationMiddleware             │ ← Valida JWT
│  3. AuthorizationMiddleware              │ ← Verifica Role
│  4. Routing                              │ ← Mapeia URL
└──────┬───────────────────────────────────┘
       │ 2. Rota encontrada: PedidosController.Create
       ▼
┌──────────────────────────────────────────┐
│      PEDIDOS CONTROLLER (API)            │
├──────────────────────────────────────────┤
│  - Extrai usuarioId do token JWT         │
│  - Valida modelo (CreatePedidoDto)       │
│  - Chama PedidoService.CreateAsync()     │
└──────┬───────────────────────────────────┘
       │ 3. Delega para Service
       ▼
┌──────────────────────────────────────────┐
│      PEDIDO SERVICE (APPLICATION)        │
├──────────────────────────────────────────┤
│  1. Busca usuário no banco               │
│  2. Valida RN01 (pendência financeira)   │
│  3. Valida que há itens                  │
│  4. Inicia transação                     │
│  5. Busca produtos                       │
│  6. Valida disponibilidade               │
│  7. Cria entidade Pedido                 │
│  8. Adiciona ItemPedido para cada item   │
│  9. Calcula totais (método de domínio)   │
│ 10. Salva no banco                       │
│ 11. Commit da transação                  │
│ 12. Mapeia para DTO                      │
└──────┬───────────────────────────────────┘
       │ 4. Chama UnitOfWork e Repositories
       ▼
┌──────────────────────────────────────────┐
│   UNIT OF WORK (INFRASTRUCTURE)          │
├──────────────────────────────────────────┤
│  - Gerencia transação                    │
│  - Coordena repositórios                 │
│  - Chama SaveChangesAsync()              │
└──────┬───────────────────────────────────┘
       │ 5. Acessa banco via DbContext
       ▼
┌──────────────────────────────────────────┐
│   ENTITY FRAMEWORK CORE                  │
├──────────────────────────────────────────┤
│  - Traduz para SQL                       │
│  - Executa comandos                      │
│  - Gerencia conexões                     │
└──────┬───────────────────────────────────┘
       │ 6. SQL Commands
       ▼
┌──────────────────────────────────────────┐
│        SQL SERVER                        │
├──────────────────────────────────────────┤
│  BEGIN TRANSACTION                       │
│  INSERT INTO Pedidos (...)               │
│  INSERT INTO ItensPedido (...)           │
│  INSERT INTO ItensPedido (...)           │
│  COMMIT TRANSACTION                      │
└──────┬───────────────────────────────────┘
       │ 7. Dados persistidos
       │
       │ ← RETORNO ←
       │
┌──────▼───────────────────────────────────┐
│      RESPOSTA HTTP                       │
├──────────────────────────────────────────┤
│  Status: 201 Created                     │
│  Location: /api/Pedidos/123              │
│  Body:                                   │
│  {                                       │
│    "id": 123,                            │
│    "status": "Pendente",                 │
│    "valorTotal": 57.80,                  │
│    "valorFinal": 57.80,                  │
│    "itens": [...]                        │
│  }                                       │
└──────┬───────────────────────────────────┘
       │
       ▼
┌─────────────┐
│   CLIENTE   │
│  (Frontend) │
└─────────────┘
```

**Tempo Total:** ~200-500ms

---

## 6️⃣ AUTENTICAÇÃO E SEGURANÇA

### JWT (JSON Web Tokens)

#### **Processo de Login**

```
1. Cliente envia credenciais
   POST /api/Auth/login
   { "email": "cliente@example.com", "senha": "Senha123!" }

2. AuthService valida
   - Busca usuário por email
   - Verifica hash BCrypt da senha
   - Valida se usuário está ativo

3. Se válido, gera token JWT
   Token contém:
   - NameIdentifier (ID do usuário)
   - Email
   - Role (tipo de usuário)
   - Expiração (8 horas)

4. Retorna token
   {
     "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
     "usuario": { ... }
   }
```

#### **Estrutura do Token JWT**

```
eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.
eyJodHRwOi8vc2NoZW1hcy54bWxzb2FwLm9yZy93cy8yMDA1LzA1L2lkZW50aXR5L2NsYWltcy9uYW1laWRlbnRpZmllciI6IjEyMyIsImh0dHA6Ly9zY2hlbWFzLnhtbHNvYXAub3JnL3dzLzIwMDUvMDUvaWRlbnRpdHkvY2xhaW1zL2VtYWlsYWRkcmVzcyI6ImNsaWVudGVAZXhhbXBsZS5jb20iLCJodHRwOi8vc2NoZW1hcy5taWNyb3NvZnQuY29tL3dzLzIwMDgvMDYvaWRlbnRpdHkvY2xhaW1zL3JvbGUiOiJDbGllbnRlIiwiZXhwIjoxNzM0MzQxMjAwfQ.
signature
```

**Decodificado:**
```json
{
  "header": {
    "alg": "HS256",
    "typ": "JWT"
  },
  "payload": {
    "nameid": "123",
    "email": "cliente@example.com",
    "role": "Cliente",
    "exp": 1734341200,
    "iss": "NourriFast",
    "aud": "NourriFast"
  },
  "signature": "..."
}
```

#### **Uso do Token nas Requisições**

```http
GET /api/Pedidos/meus-pedidos
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

#### **Validação Automática**

```csharp
[Authorize]  // ← Valida token
public class PedidosController : ControllerBase
{
    [Authorize(Roles = "Cliente")]  // ← Valida role específica
    public async Task<ActionResult> Create(...) { }
}
```

### Hash de Senhas com BCrypt

```csharp
// Registro
var senhaHash = BCrypt.Net.BCrypt.HashPassword("Senha123!");
// Resultado: $2a$11$xGVHKJDG4sEZgPj.AYN4AOePPwEhF...

// Login
var senhaCorreta = BCrypt.Net.BCrypt.Verify("Senha123!", senhaHash);
// true se senha correta, false caso contrário
```

**Por que BCrypt?**
- ✅ Salt automático (cada hash é único)
- ✅ Custo configurável (resistente a brute force)
- ✅ Impossível reverter (one-way)

---

## 7️⃣ REGRAS DE NEGÓCIO

### RN01: Pendência Financeira

**Descrição:** Cliente com pendência financeira não pode criar novos pedidos.

**Implementação:**
```csharp
// PedidoService.cs:48
if (usuario.PossuiPendenciaFinanceira)
    throw new InvalidOperationException(
        "Cliente possui pendência financeira. Não é possível criar novo pedido (RN01)");
```

**Teste Automatizado:** ✅ `CreatePedido_ClienteComPendenciaFinanceira_DeveLancarExcecao()`

**Fluxo:**
1. Cliente tenta fazer pedido
2. Service busca dados do usuário
3. Verifica flag `PossuiPendenciaFinanceira`
4. Se `true` → lança exceção
5. Middleware converte para HTTP 400
6. Cliente recebe mensagem de erro

---

### RN02: Confirmação Antes de Entrega

**Descrição:** Pedido deve ser confirmado antes de ser marcado como entregue.

**Implementação:**
```csharp
// PedidoService.cs:112
if (updateDto.Status == StatusPedido.Entregue &&
    pedido.Status != StatusPedido.Confirmado)
{
    throw new InvalidOperationException(
        "Pedido deve ser confirmado antes de ser marcado como entregue (RN02)");
}
```

**Fluxo Correto:**
```
Pendente → Confirmado → Em Preparação → Pronto → Entregue
```

**Fluxo Inválido (bloqueado):**
```
Pendente → Entregue ❌
Em Preparação → Entregue ❌
```

**Teste Automatizado:** ✅ `UpdateStatus_PedidoNaoConfirmado_DeveLancarExcecao()`

---

### RN03: Autorização de Descontos

**Descrição:** Descontos acima de 10% só podem ser aplicados por gerentes.

**Implementação:**
```csharp
// PedidoService.cs:138-141
var percentualDesconto = (descontoDto.Desconto / pedido.ValorTotal) * 100;

if (percentualDesconto > 10 && usuario.TipoUsuario != TipoUsuario.Gerente)
{
    throw new UnauthorizedAccessException(
        "Descontos acima de 10% só podem ser aprovados por gerente (RN03)");
}
```

**Matriz de Permissões:**

| Desconto | Atendente | Gerente |
|----------|-----------|---------|
| ≤ 10%    | ✅ Pode   | ✅ Pode |
| > 10%    | ❌ Negado | ✅ Pode |

**Teste Automatizado:** ✅ `AplicarDesconto_MaisDe10PorcentoSemGerente_DeveLancarExcecao()`

---

## 8️⃣ COMO USAR O SISTEMA

### Passo 1: Iniciar o Sistema

```bash
# No diretório do projeto
docker-compose up -d

# Aguardar ~60 segundos
docker ps  # Verificar se estão rodando
```

### Passo 2: Acessar o Swagger

Abra no navegador: **http://localhost:5000**

### Passo 3: Registrar um Gerente

1. No Swagger, vá em `POST /api/Auth/register`
2. Clique em **Try it out**
3. Cole o JSON:

```json
{
  "nome": "Admin NourriFast",
  "email": "admin@nourrifast.com",
  "senha": "Admin@123",
  "telefone": "(61) 99999-9999",
  "tipoUsuario": 3
}
```

4. Clique em **Execute**
5. Sucesso: `201 Created`

### Passo 4: Fazer Login

1. Vá em `POST /api/Auth/login`
2. Clique em **Try it out**
3. Cole o JSON:

```json
{
  "email": "admin@nourrifast.com",
  "senha": "Admin@123"
}
```

4. Clique em **Execute**
5. **Copie o token** da resposta

### Passo 5: Autorizar no Swagger

1. Clique no botão **Authorize** (cadeado no topo)
2. Digite: `Bearer SEU_TOKEN_AQUI`
3. Clique em **Authorize**
4. Clique em **Close**

**Agora você está autenticado!**

### Passo 6: Criar uma Categoria

1. Vá em `POST /api/Categorias`
2. Clique em **Try it out**
3. Cole o JSON:

```json
{
  "nome": "Hambúrgueres",
  "descricao": "Deliciosos hambúrgueres artesanais"
}
```

4. Execute → Categoria criada (ID: 1)

### Passo 7: Criar um Produto

1. Vá em `POST /api/Produtos`
2. Cole o JSON:

```json
{
  "nome": "X-Bacon Especial",
  "descricao": "Hambúrguer 180g, bacon, queijo cheddar",
  "preco": 28.90,
  "categoriaId": 1,
  "tempoPreparoMinutos": 15
}
```

3. Execute → Produto criado (ID: 1)

### Passo 8: Registrar um Cliente

1. Faça logout (remova autorização)
2. Vá em `POST /api/Auth/register`
3. Cole:

```json
{
  "nome": "João Cliente",
  "email": "joao@cliente.com",
  "senha": "Cliente@123",
  "telefone": "(61) 98888-8888",
  "endereco": "Rua das Flores, 123",
  "tipoUsuario": 1
}
```

4. Execute

### Passo 9: Fazer Pedido como Cliente

1. Faça login com cliente (`joao@cliente.com`)
2. Copie o token e autorize novamente
3. Vá em `POST /api/Pedidos`
4. Cole:

```json
{
  "formaPagamento": 3,
  "observacoes": "Sem cebola",
  "itens": [
    {
      "produtoId": 1,
      "quantidade": 2
    }
  ]
}
```

5. Execute → Pedido criado!

### Passo 10: Ver Pedidos

1. Como cliente: `GET /api/Pedidos/meus-pedidos`
2. Como gerente/atendente: `GET /api/Pedidos`

---

## 9️⃣ ESTRUTURA DE ARQUIVOS

```
NourriFast/
│
├── src/
│   ├── NourriFast.Domain/              # CAMADA 1: DOMÍNIO
│   │   ├── Entities/
│   │   │   ├── Usuario.cs              # Entidade de usuário
│   │   │   ├── Pedido.cs               # Entidade de pedido
│   │   │   ├── Produto.cs              # Entidade de produto
│   │   │   ├── Categoria.cs            # Entidade de categoria
│   │   │   └── ItemPedido.cs           # Item do pedido (N:N)
│   │   ├── Enums/
│   │   │   ├── TipoUsuario.cs          # Cliente, Atendente, Gerente
│   │   │   ├── StatusPedido.cs         # Pendente, Confirmado, etc.
│   │   │   └── FormaPagamento.cs       # Dinheiro, Cartão, Pix
│   │   └── Interfaces/
│   │       ├── IRepository.cs          # Repository genérico
│   │       ├── IUnitOfWork.cs          # Unit of Work
│   │       ├── IUsuarioRepository.cs   # Repositório específico
│   │       ├── IPedidoRepository.cs
│   │       ├── IProdutoRepository.cs
│   │       └── ICategoriaRepository.cs
│   │
│   ├── NourriFast.Application/         # CAMADA 2: APLICAÇÃO
│   │   ├── DTOs/
│   │   │   ├── UsuarioDto.cs           # DTOs de usuário
│   │   │   ├── PedidoDto.cs            # DTOs de pedido
│   │   │   ├── ProdutoDto.cs           # DTOs de produto
│   │   │   ├── CategoriaDto.cs
│   │   │   ├── ItemPedidoDto.cs
│   │   │   ├── LoginDto.cs
│   │   │   └── RelatorioDto.cs
│   │   ├── Interfaces/
│   │   │   ├── IAuthService.cs
│   │   │   ├── IPedidoService.cs
│   │   │   ├── IProdutoService.cs
│   │   │   ├── ICategoriaService.cs
│   │   │   └── IUsuarioService.cs
│   │   └── Services/
│   │       ├── AuthService.cs          # Login, registro, JWT
│   │       ├── PedidoService.cs        # Lógica de pedidos (RN01, RN02)
│   │       ├── ProdutoService.cs
│   │       ├── CategoriaService.cs
│   │       └── UsuarioService.cs
│   │
│   ├── NourriFast.Infrastructure/      # CAMADA 3: INFRAESTRUTURA
│   │   ├── Data/
│   │   │   ├── NourriFastDbContext.cs  # DbContext EF Core
│   │   │   ├── Configurations/         # Fluent API
│   │   │   │   ├── UsuarioConfiguration.cs
│   │   │   │   ├── PedidoConfiguration.cs
│   │   │   │   ├── ProdutoConfiguration.cs
│   │   │   │   ├── CategoriaConfiguration.cs
│   │   │   │   └── ItemPedidoConfiguration.cs
│   │   │   └── Migrations/
│   │   │       └── 20251125152141_InitialCreate.cs
│   │   └── Repositories/
│   │       ├── Repository.cs           # Repository genérico
│   │       ├── UnitOfWork.cs           # Unit of Work
│   │       ├── UsuarioRepository.cs
│   │       ├── PedidoRepository.cs
│   │       ├── ProdutoRepository.cs
│   │       └── CategoriaRepository.cs
│   │
│   └── NourriFast.API/                 # CAMADA 4: API
│       ├── Controllers/
│       │   ├── AuthController.cs       # Login e registro
│       │   ├── PedidosController.cs    # CRUD de pedidos
│       │   ├── ProdutosController.cs   # CRUD de produtos
│       │   ├── CategoriasController.cs # CRUD de categorias
│       │   └── UsuariosController.cs   # Gestão de usuários
│       ├── Middleware/
│       │   └── ExceptionHandlingMiddleware.cs
│       ├── Program.cs                  # Configuração da aplicação
│       ├── appsettings.json            # Configurações
│       └── Dockerfile                  # Build da imagem Docker
│
├── tests/
│   └── NourriFast.Tests/
│       └── PedidoServiceTests.cs       # 5 testes unitários
│
├── frontend/                           # FRONTEND (BÔNUS)
│   ├── index.html                      # SPA
│   ├── css/
│   │   └── style.css
│   └── js/
│       ├── api.js                      # Integração com API
│       └── app.js                      # Lógica do frontend
│
├── docker-compose.yml                  # Orquestração de containers
├── README.md                           # Documentação principal
├── DOCUMENTO_EVIDENCIAS.md             # Evidências do projeto
├── CHECKLIST_CONFORMIDADE_REQUISITOS.md
├── GUIA_RAPIDO.md
├── INICIAR_SISTEMA.md
├── BRD.pdf                             # Business Requirements
└── ERS.pdf                             # Especificação de Requisitos
```

**Total:** 53 arquivos .cs (backend) + testes + frontend

---

## 🔟 TECNOLOGIAS UTILIZADAS

### Backend

| Tecnologia | Versão | Finalidade |
|------------|--------|------------|
| **.NET** | 9.0 | Framework principal |
| **ASP.NET Core Web API** | 9.0 | Construção da API REST |
| **Entity Framework Core** | 9.0 | ORM para acesso a dados |
| **SQL Server** | 2022 Express | Banco de dados relacional |
| **Docker & Docker Compose** | Latest | Containerização e orquestração |
| **JWT (System.IdentityModel.Tokens.Jwt)** | 9.0.0 | Autenticação por tokens |
| **BCrypt.Net** | Latest | Hash seguro de senhas |
| **Swagger/Swashbuckle** | 7.2.0 | Documentação interativa da API |
| **xUnit** | 2.9.2 | Framework de testes unitários |
| **Moq** | 4.20.72 | Mock de dependências |
| **FluentAssertions** | 8.8.0 | Asserções fluentes nos testes |

### Frontend

| Tecnologia | Versão | Finalidade |
|------------|--------|------------|
| **HTML5** | - | Estrutura das páginas |
| **CSS3** | - | Estilização e layout |
| **JavaScript (ES6+)** | - | Lógica da aplicação |
| **Fetch API** | - | Requisições HTTP |
| **Font Awesome** | 6.4.0 | Ícones |

### DevOps

| Tecnologia | Finalidade |
|------------|------------|
| **Docker** | Containerização da aplicação |
| **Docker Compose** | Orquestração multi-container |
| **Git** | Controle de versão |

---

## ✅ RESUMO

### O que o Sistema Faz?

1. **Gerencia usuários** com 3 níveis de permissão
2. **Organiza produtos** em categorias
3. **Processa pedidos** de clientes
4. **Controla status** dos pedidos
5. **Aplica regras de negócio** automaticamente
6. **Gera relatórios** de vendas

### Tecnologias Principais

- **Backend:** C# + .NET 9.0 + Entity Framework Core
- **Banco:** SQL Server 2022 em Docker
- **Segurança:** JWT + BCrypt
- **Arquitetura:** Clean Architecture (4 camadas)
- **Testes:** xUnit + Moq
- **Documentação:** Swagger UI

### Diferenciais

- ✅ **100% containerizado** (Docker)
- ✅ **Migrations automáticas** (banco sempre atualizado)
- ✅ **Tratamento global de erros** (middleware)
- ✅ **Testes automatizados** (5 testes cobrindo regras críticas)
- ✅ **Frontend completo** (bônus - não obrigatório)
- ✅ **Documentação extensa** (15+ documentos)

---

## 📞 CONTATO

- **Gabriel de Assis** - RA: 22451551
- **Alexandre Nogueira Araujo Lopes** - RA: 22452709

**Instituição:** CEUB - Centro Universitário de Brasília - Campus Taguatinga
**Curso:** Engenharia de Software
**Data:** Dezembro de 2025

---

**🎉 Sistema 100% Funcional e Pronto para Apresentação!**
