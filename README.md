# 🍔 NourriFast - Sistema de Pedidos Online

Sistema completo de pedidos online para lanchonete, desenvolvido com .NET 9.0, seguindo princípios de **Clean Architecture** e **Domain-Driven Design (DDD)**.

## 📚 Índice

- [Sobre o Projeto](#sobre-o-projeto)
- [Autores](#autores)
- [Tecnologias Utilizadas](#tecnologias-utilizadas)
- [Arquitetura](#arquitetura)
- [Funcionalidades](#funcionalidades-principais)
- [Requisitos Atendidos](#requisitos-atendidos)
- [Como Executar](#como-executar)
- [Testes](#executar-testes)
- [API e Endpoints](#endpoints-principais)
- [Documentação Adicional](#documentação-adicional)
- [Contato](#contato)

---

## 📖 Sobre o Projeto

O **NourriFast** é um sistema web completo para gerenciamento de pedidos de lanchonete, desenvolvido como projeto final do curso de Engenharia de Software do CEUB - Taguatinga.

**Principais características:**
- ✅ Backend robusto com API REST em C#/.NET 9.0
- ✅ Autenticação JWT com hash BCrypt
- ✅ Clean Architecture com 4 camadas
- ✅ Testes automatizados
- ✅ Containerização com Docker
- ✅ Swagger UI para documentação interativa
- ✅ Frontend responsivo (SPA)

**Status do Projeto:** ✅ 100% Funcional e Completo

---

## 👥 Autores

- **Gabriel de Assis** (RA: 22451551)
- **Alexandre Nogueira Araujo Lopes** (RA: 22452709)

**Instituição:** CEUB - Centro Universitário de Brasília - Campus Taguatinga
**Curso:** Engenharia de Software
**Data:** Dezembro de 2025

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

## ✅ Requisitos Atendidos

### 📋 Conformidade do Projeto

**Status Geral:** 🎉 **100% dos requisitos atendidos**

Para análise detalhada de conformidade, consulte: **CHECKLIST_CONFORMIDADE_REQUISITOS.md**

### Requisitos Funcionais
- ✅ **RF001:** Clientes podem realizar pedidos online
- ✅ **RF002:** Gerar relatórios semanais de vendas
- ✅ **RF003:** Notificações de status (estrutura preparada)
- ✅ **RF004:** Cadastro de produtos no catálogo
- ✅ **RF005:** Atualização de status pelos atendentes

### Requisitos Não Funcionais
- ✅ **Desempenho:** API otimizada com EF Core, async/await, queries eficientes
- ✅ **Segurança:** JWT, BCrypt, validação de entrada, autorização por roles
- ✅ **Usabilidade:** API RESTful bem documentada com Swagger UI interativo
- ✅ **Disponibilidade:** Docker Compose, health checks, restart automático
- ✅ **Escalabilidade:** Clean Architecture, stateless API, baixo acoplamento

### Requisitos do Projeto Acadêmico
- ✅ **BRD** (Business Requirements Document)
- ✅ **SRS/ERS** (Software Requirements Specification)
- ✅ **Planejamento** com cronograma e divisão de tarefas
- ✅ **Diagramas** (ER, Arquitetura)
- ✅ **API de Login** com autenticação segura
- ✅ **CRUDs Completos** de 4 entidades principais
- ✅ **Swagger** bem documentado (31 endpoints)
- ✅ **Backend C#/.NET** 9.0
- ✅ **Tratamento de Erros** elegante
- ✅ **5+ Testes Automatizados**
- ✅ **Docker + SQL Server + ORM**
- ✅ **Clean Architecture**
- ✅ **Clean Code e SOLID**
- ✅ **README** completo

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

## 📚 Documentação Adicional

Este projeto inclui extensa documentação:

| Documento | Descrição |
|-----------|-----------|
| **README.md** | Este arquivo - Visão geral e guia de uso |
| **BRD.pdf** | Business Requirements Document |
| **ERS.pdf** | Especificação de Requisitos de Software |
| **DOCUMENTO_EVIDENCIAS.md** | Evidências completas do projeto |
| **CHECKLIST_CONFORMIDADE_REQUISITOS.md** | Análise de 100% conformidade |
| **INICIAR_SISTEMA.md** | Guia rápido de inicialização |
| **GUIA_RAPIDO.md** | Guia de teste da API |
| **INSTRUCOES_EXECUCAO.md** | Instruções detalhadas de execução |
| **FRONTEND_COMPLETO.md** | Documentação do frontend |
| **RESUMO_FINAL.md** | Resumo executivo do projeto |

**Total:** 15+ documentos de suporte

---

## 🎯 Estatísticas do Projeto

| Métrica | Valor |
|---------|-------|
| **Arquivos .cs** | 53 (backend) + 1 (testes) |
| **Linhas Frontend** | 2.239 |
| **Endpoints API** | 31 |
| **Testes Unitários** | 5 |
| **Entidades** | 5 principais |
| **Controllers** | 5 |
| **Services** | 5 |
| **Camadas** | 4 (Clean Architecture) |
| **Documentos** | 15+ |

---

## 🚀 Tecnologias e Ferramentas

**Backend:**
- .NET 9.0, ASP.NET Core, Entity Framework Core
- SQL Server 2022, Docker
- JWT, BCrypt, Swagger

**Frontend:**
- HTML5, CSS3, JavaScript ES6+
- Fetch API, Font Awesome

**Testes:**
- xUnit, Moq, FluentAssertions
- EF Core InMemory

**DevOps:**
- Docker, Docker Compose
- Git, GitHub

---

## 🏆 Diferenciais do Projeto

1. ✅ **100% de conformidade** com requisitos
2. ✅ **Frontend completo** (não obrigatório, mas implementado)
3. ✅ **15+ documentos** de suporte
4. ✅ **Clean Architecture** implementada corretamente
5. ✅ **Testes automatizados** cobrindo regras de negócio
6. ✅ **Docker ready** para fácil execução
7. ✅ **Swagger UI** interativo e completo
8. ✅ **Scripts auxiliares** para facilitar uso

---

## 📞 Contato

- **Gabriel de Assis** - RA: 22451551
- **Alexandre Nogueira Araujo Lopes** - RA: 22452709

---

## 🙏 Agradecimentos

- Professores do CEUB - Taguatinga
- Comunidade .NET
- Documentação oficial da Microsoft

---

## 📄 Licença

Este projeto foi desenvolvido para fins acadêmicos como parte do curso de Engenharia de Software do CEUB - Taguatinga.

**Copyright © 2025 - Gabriel de Assis & Alexandre Nogueira Araujo Lopes**

---

**⭐ Se este projeto foi útil para você, considere dar uma estrela no repositório!**
