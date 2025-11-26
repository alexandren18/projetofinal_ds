# NourriFast - Sistema de Pedidos Online

Sistema de pedidos online para a lanchonete Nourri Fast, desenvolvido com .NET 9.0, seguindo princípios de Clean Architecture e Domain-Driven Design (DDD).

## Autores

- Gabriel de Assis (RA: 22451551)
- Alexandre Nogueira Araujo Lopes (RA: 22452709)

## Tecnologias Utilizadas

### Backend
- **.NET 9.0** - Framework principal
- **ASP.NET Core Web API** - Construção da API REST
- **Entity Framework Core 9.0** - ORM para acesso a dados
- **SQL Server 2022** - Banco de dados relacional
- **Docker & Docker Compose** - Containerização
- **JWT (JSON Web Tokens)** - Autenticação e autorização
- **Swagger/OpenAPI** - Documentação interativa da API
- **xUnit** - Framework de testes unitários
- **Moq** - Mock de dependências nos testes
- **FluentAssertions** - Asserções fluentes nos testes
- **BCrypt.Net** - Hash de senhas
- **AutoMapper** - Mapeamento de objetos

### Frontend
- **HTML5** - Estrutura do site
- **CSS3** - Estilos e design responsivo
- **JavaScript (ES6+)** - Lógica da aplicação
- **Font Awesome 6.4.0** - Biblioteca de ícones
- **Fetch API** - Requisições HTTP para a API

## Arquitetura

O projeto segue os princípios de **Clean Architecture** com separação em camadas:

```
NourriFast/
├── src/
│   ├── NourriFast.Domain/          # Entidades, Interfaces, Enums
│   ├── NourriFast.Application/     # DTOs, Services, Regras de Negócio
│   ├── NourriFast.Infrastructure/  # EF Core, Repositórios, DbContext
│   └── NourriFast.API/            # Controllers, Middleware, Configurações
├── tests/
│   └── NourriFast.Tests/          # Testes Unitários
├── frontend/                       # Site Frontend (SPA)
│   ├── css/                       # Estilos CSS
│   ├── js/                        # JavaScript (API + App)
│   ├── index.html                 # Página principal
│   └── README.md                  # Documentação do frontend
├── docker-compose.yml
├── Dockerfile
└── README.md
```

### Camadas

1. **Domain**: Entidades de domínio, interfaces de repositórios, enums
2. **Application**: Lógica de aplicação, DTOs, interfaces de serviços, serviços
3. **Infrastructure**: Implementação de repositórios, DbContext, migrations
4. **API**: Controllers, middleware, configuração de autenticação e Swagger

## Funcionalidades Principais

### Gestão de Usuários
- Cadastro de usuários (Clientes, Atendentes, Gerentes)
- Login com JWT
- Perfis de acesso diferenciados

### Gestão de Produtos
- CRUD completo de produtos
- Categorização de produtos
- Controle de disponibilidade
- Tempo estimado de preparo

### Gestão de Pedidos
- Criação de pedidos por clientes
- Controle de status (Pendente → Confirmado → Em Preparação → Pronto → Entregue)
- Aplicação de descontos (com regras de autorização)
- Observações por pedido e item
- Cálculo automático de valores

### Relatórios
- Relatório de vendas por período
- Produtos mais vendidos
- Métricas de desempenho (tempo médio de preparo, valor médio)

### Interface Web (Frontend)
- Design minimalista com paleta de cores food-friendly (vermelho, laranja, amarelo)
- Single Page Application (SPA) totalmente responsiva
- Autenticação JWT integrada com a API
- Carrinho de compras com localStorage
- Painel administrativo para gerentes e atendentes
- Visualização de pedidos em tempo real
- Filtros de produtos por categoria
- Interface amigável e intuitiva

## Regras de Negócio Implementadas

### RN01: Pendência Financeira
Um cliente não pode fazer mais de um pedido por vez se houver pendências financeiras.
- **Implementação**: `PedidoService.CreateAsync()` - Validação antes de criar pedido
- **Teste**: `CreatePedido_ClienteComPendenciaFinanceira_DeveLancarExcecao()`

### RN02: Confirmação de Pedidos
Todos os pedidos devem ser confirmados antes de serem marcados como entregues.
- **Implementação**: `PedidoService.UpdateStatusAsync()` - Validação de transição de status
- **Teste**: `UpdateStatus_PedidoNaoConfirmado_DeveLancarExcecao()`

### RN03: Autorização de Descontos
Descontos acima de 10% só podem ser aprovados por gerente.
- **Implementação**: `PedidoService.AplicarDescontoAsync()` - Verificação de tipo de usuário
- **Teste**: `AplicarDesconto_MaisDe10PorcentoSemGerente_DeveLancarExcecao()`

## Requisitos Atendidos

### Requisitos Funcionais
- [x] RF001: Clientes podem realizar pedidos online
- [x] RF002: Gerar relatórios semanais de vendas
- [x] RF003: Notificações de status (estrutura preparada)
- [x] RF004: Cadastro de produtos no catálogo
- [x] RF005: Atualização de status pelos atendentes

### Requisitos Não Funcionais
- [x] **Desempenho**: API otimizada com EF Core e consultas eficientes
- [x] **Segurança**: JWT, BCrypt para senhas, validação de entrada
- [x] **Usabilidade**: API RESTful bem documentada com Swagger
- [x] **Disponibilidade**: Docker Compose para deploy fácil
- [x] **Escalabilidade**: Arquitetura preparada para crescimento

## Pré-requisitos

- .NET SDK 9.0 ou superior
- Docker Desktop
- SQL Server (via Docker) ou instância local

## Como Executar

### Opção 1: Com Docker Compose (Recomendado)

```bash
# 1. Clonar o repositório
git clone https://github.com/seu-usuario/nourrifast.git
cd NourriFast

# 2. Executar com Docker Compose
docker-compose up -d

# 3. Aguardar inicialização (30-60 segundos)
# A API estará disponível em: http://localhost:5000
# Swagger UI: http://localhost:5000

# 4. Abrir o Frontend
# Abra o arquivo frontend/index.html em seu navegador
# Ou execute (Windows):
cd frontend
start index.html
```

### Opção 2: Executar Localmente

```bash
# 1. Iniciar SQL Server
docker-compose up sqlserver -d

# 2. Restaurar dependências
dotnet restore

# 3. Criar banco de dados
dotnet ef database update --project src/NourriFast.Infrastructure --startup-project src/NourriFast.API

# 4. Executar API
cd src/NourriFast.API
dotnet run

# A API estará disponível em: https://localhost:7000
# Swagger UI: https://localhost:7000
```

## Executar Testes

```bash
# Executar todos os testes
dotnet test

# Executar testes com relatório detalhado
dotnet test --logger "console;verbosity=detailed"
```

## Endpoints Principais

### Autenticação
- `POST /api/Auth/login` - Realizar login
- `POST /api/Auth/register` - Registrar novo usuário

### Produtos
- `GET /api/Produtos` - Listar todos os produtos
- `GET /api/Produtos/{id}` - Obter produto por ID
- `GET /api/Produtos/disponiveis` - Listar produtos disponíveis
- `POST /api/Produtos` - Criar produto (Gerente)
- `PUT /api/Produtos/{id}` - Atualizar produto (Gerente)
- `DELETE /api/Produtos/{id}` - Deletar produto (Gerente)

### Categorias
- `GET /api/Categorias` - Listar todas as categorias
- `GET /api/Categorias/ativas` - Listar categorias ativas
- `POST /api/Categorias` - Criar categoria (Gerente)
- `PUT /api/Categorias/{id}` - Atualizar categoria (Gerente)

### Pedidos
- `GET /api/Pedidos` - Listar pedidos (Atendente/Gerente)
- `GET /api/Pedidos/meus-pedidos` - Pedidos do cliente logado
- `GET /api/Pedidos/{id}` - Obter pedido por ID
- `POST /api/Pedidos` - Criar pedido (Cliente)
- `PATCH /api/Pedidos/{id}/status` - Atualizar status (Atendente/Gerente)
- `PATCH /api/Pedidos/{id}/desconto` - Aplicar desconto
- `GET /api/Pedidos/relatorio` - Relatório de vendas (Gerente)

### Usuários
- `GET /api/Usuarios` - Listar usuários (Gerente)
- `GET /api/Usuarios/me` - Dados do usuário logado
- `PUT /api/Usuarios/{id}` - Atualizar usuário

## Autenticação

A API utiliza JWT (JSON Web Tokens) para autenticação. Para acessar endpoints protegidos:

1. Faça login em `/api/Auth/login` com credenciais válidas
2. Copie o token retornado
3. No Swagger, clique em "Authorize" e insira: `Bearer {seu_token}`
4. Ou adicione o header: `Authorization: Bearer {seu_token}`

### Perfis de Usuário

- **Cliente**: Pode criar pedidos e visualizar seus próprios pedidos
- **Atendente**: Gerencia pedidos, atualiza status, aplica descontos até 10%
- **Gerente**: Acesso total, incluindo gestão de produtos, categorias e descontos ilimitados

## Dados de Teste

Após executar a aplicação, você pode criar usuários através do endpoint `/api/Auth/register`:

```json
{
  "nome": "Gerente Teste",
  "email": "gerente@nourrifast.com",
  "senha": "Senha123!",
  "tipoUsuario": 3
}
```

Tipos de Usuário:
- 1 = Cliente
- 2 = Atendente
- 3 = Gerente

## Estrutura do Banco de Dados

### Tabelas Principais
- **Usuarios**: Dados de usuários do sistema
- **Categorias**: Categorias de produtos
- **Produtos**: Produtos do cardápio
- **Pedidos**: Pedidos realizados
- **ItensPedido**: Itens de cada pedido

## Tratamento de Erros

A API implementa middleware global de tratamento de exceções que retorna respostas padronizadas:

```json
{
  "error": "Mensagem de erro",
  "statusCode": 400,
  "timestamp": "2025-11-25T10:30:00Z"
}
```

Códigos de status HTTP:
- **200**: Sucesso
- **201**: Criado
- **400**: Requisição inválida
- **401**: Não autenticado
- **403**: Não autorizado
- **404**: Não encontrado
- **500**: Erro interno do servidor

## Boas Práticas Implementadas

- **Clean Code**: Código limpo, legível e bem organizado
- **SOLID**: Princípios de design orientado a objetos
- **DRY**: Don't Repeat Yourself
- **Repository Pattern**: Abstração do acesso a dados
- **Unit of Work**: Gerenciamento de transações
- **Dependency Injection**: Inversão de controle
- **DTOs**: Separação entre entidades de domínio e contratos da API

## Documentação da API

A documentação completa da API está disponível via Swagger UI quando a aplicação está rodando:
- Desenvolvimento: `https://localhost:7000`
- Docker: `http://localhost:5000`

O Swagger inclui:
- Descrição detalhada de todos os endpoints
- Exemplos de requisições e respostas
- Esquemas de dados
- Teste interativo de endpoints

## Contribuindo

1. Fork o projeto
2. Crie uma branch para sua feature (`git checkout -b feature/MinhaFeature`)
3. Commit suas mudanças (`git commit -m 'Adiciona MinhaFeature'`)
4. Push para a branch (`git push origin feature/MinhaFeature`)
5. Abra um Pull Request

## Licença

Este projeto foi desenvolvido para fins acadêmicos como parte do curso de Engenharia de Software do CEUB - Taguatinga.

## Contato

- Gabriel de Assis - gabriel@example.com
- Alexandre Nogueira - alexandre@example.com

## Agradecimentos

- Professores do CEUB - Taguatinga
- Comunidade .NET
- Documentação oficial da Microsoft
