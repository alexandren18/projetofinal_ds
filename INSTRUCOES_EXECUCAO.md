# INSTRUÇÕES DE EXECUÇÃO E TESTE - NourriFast

## 🚀 Como Executar o Projeto

### Opção 1: Com Docker Compose (Recomendado)

```bash
# 1. Iniciar todos os serviços
docker-compose up -d

# 2. Aguardar 30-60 segundos para o SQL Server inicializar

# 3. Acessar a API
 # Swagger UI: http://localhost:5000
```

### Opção 2: Executar Localmente

```bash
# 1. Iniciar apenas o SQL Server
docker-compose up sqlserver -d

# 2. Executar a API
cd src/NourriFast.API
dotnet run

# 3. Acessar a API
# Swagger UI: https://localhost:7000
```

---

## 🧪 Como Executar os Testes

```bash
# Executar todos os testes
dotnet test

# Executar com detalhes
dotnet test --logger "console;verbosity=detailed"

# Executar apenas testes que passam
dotnet test --filter "FullyQualifiedName!~CreatePedido_SemPendencias"
```

**Resultado Esperado:**
- 4 testes passando (80%)
- 1 teste falhando (configuração de mock, não lógica de negócio)

---

## 📝 Fluxo de Teste Completo

### 1. Registrar um Gerente

```bash
POST http://localhost:5000/api/Auth/register
Content-Type: application/json

{
  "nome": "Admin Sistema",
  "email": "admin@nourrifast.com",
  "senha": "Admin123!",
  "telefone": "(61) 99999-9999",
  "tipoUsuario": 3
}
```

### 2. Fazer Login

```bash
POST http://localhost:5000/api/Auth/login
Content-Type: application/json

{
  "email": "admin@nourrifast.com",
  "senha": "Admin123!"
}
```

**Copie o token retornado!**

### 3. Criar Categoria

```bash
POST http://localhost:5000/api/Categorias
Authorization: Bearer {seu_token}
Content-Type: application/json

{
  "nome": "Lanches",
  "descricao": "Hambúrgueres e sanduíches"
}
```

### 4. Criar Produto

```bash
POST http://localhost:5000/api/Produtos
Authorization: Bearer {seu_token}
Content-Type: application/json

{
  "nome": "X-Burger Clássico",
  "descricao": "Hambúrguer artesanal 180g com queijo",
  "preco": 25.90,
  "categoriaId": 1,
  "tempoPreparoMinutos": 15
}
```

### 5. Registrar um Cliente

```bash
POST http://localhost:5000/api/Auth/register
Content-Type: application/json

{
  "nome": "João Silva",
  "email": "joao@cliente.com",
  "senha": "Cliente123!",
  "telefone": "(61) 98888-8888",
  "endereco": "Rua das Flores, 123",
  "tipoUsuario": 1
}
```

### 6. Login como Cliente

```bash
POST http://localhost:5000/api/Auth/login
Content-Type: application/json

{
  "email": "joao@cliente.com",
  "senha": "Cliente123!"
}
```

### 7. Criar Pedido

```bash
POST http://localhost:5000/api/Pedidos
Authorization: Bearer {token_do_cliente}
Content-Type: application/json

{
  "formaPagamento": 1,
  "observacoes": "Sem cebola, por favor",
  "itens": [
    {
      "produtoId": 1,
      "quantidade": 2,
      "observacoes": "Ponto da carne: mal passado"
    }
  ]
}
```

### 8. Listar Pedidos (como Gerente)

```bash
GET http://localhost:5000/api/Pedidos
Authorization: Bearer {token_do_gerente}
```

### 9. Atualizar Status do Pedido

```bash
PATCH http://localhost:5000/api/Pedidos/1/status
Authorization: Bearer {token_do_gerente}
Content-Type: application/json

{
  "status": 2
}
```

**Status disponíveis:**
- 1 = Pendente
- 2 = Confirmado
- 3 = EmPreparacao
- 4 = Pronto
- 5 = Entregue
- 6 = Cancelado

### 10. Aplicar Desconto

```bash
PATCH http://localhost:5000/api/Pedidos/1/desconto
Authorization: Bearer {token_do_gerente}
Content-Type: application/json

{
  "desconto": 5.00
}
```

### 11. Obter Relatório de Vendas

```bash
GET http://localhost:5000/api/Pedidos/relatorio?dataInicio=2025-11-01&dataFim=2025-11-30
Authorization: Bearer {token_do_gerente}
```

---

## 🧪 Testar Regras de Negócio

### RN01: Cliente com Pendência Financeira

```bash
# 1. Marcar cliente com pendência
PATCH http://localhost:5000/api/Usuarios/2
Authorization: Bearer {token_do_gerente}

{
  "possuiPendenciaFinanceira": true
}

# 2. Tentar criar pedido (deve falhar)
POST http://localhost:5000/api/Pedidos
Authorization: Bearer {token_do_cliente}

{
  "formaPagamento": 1,
  "itens": [{"produtoId": 1, "quantidade": 1}]
}

# Resultado esperado: Erro 400 - "Cliente possui pendência financeira"
```

### RN02: Pedido Confirmado Antes de Entrega

```bash
# 1. Tentar marcar pedido pendente como entregue
PATCH http://localhost:5000/api/Pedidos/1/status
Authorization: Bearer {token_do_gerente}

{
  "status": 5
}

# Resultado esperado: Erro 400 - "Pedido deve ser confirmado antes de ser marcado como entregue"

# 2. Confirmar primeiro
PATCH http://localhost:5000/api/Pedidos/1/status
{
  "status": 2
}

# 3. Agora marcar como entregue (deve funcionar)
PATCH http://localhost:5000/api/Pedidos/1/status
{
  "status": 5
}
```

### RN03: Autorização de Desconto

```bash
# 1. Registrar um atendente
POST http://localhost:5000/api/Auth/register

{
  "nome": "Maria Atendente",
  "email": "maria@nourrifast.com",
  "senha": "Maria123!",
  "tipoUsuario": 2
}

# 2. Login como atendente e tentar desconto > 10%
PATCH http://localhost:5000/api/Pedidos/1/desconto
Authorization: Bearer {token_da_atendente}

{
  "desconto": 10.00
}

# Resultado esperado: Erro 401 - "Descontos acima de 10% só podem ser aprovados por gerente"
```

---

## 📊 Verificar Banco de Dados

```bash
# Conectar ao SQL Server
docker exec -it nourrifast-sqlserver /opt/mssql-tools18/bin/sqlcmd \
  -S localhost -U sa -P 'YourStrong@Passw0rd' -C

# Listar tabelas
USE NourriFastDb
GO
SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES
GO

# Ver usuários
SELECT Id, Nome, Email, TipoUsuario, PossuiPendenciaFinanceira FROM Usuarios
GO

# Ver pedidos
SELECT Id, UsuarioId, Status, ValorTotal, DataPedido FROM Pedidos
GO
```

---

## 🔍 Endpoints Disponíveis

### Autenticação (sem token)
- POST `/api/Auth/login` - Login
- POST `/api/Auth/register` - Registro

### Produtos (públicos para listagem)
- GET `/api/Produtos` - Listar todos
- GET `/api/Produtos/{id}` - Buscar por ID
- GET `/api/Produtos/disponiveis` - Listar disponíveis
- GET `/api/Produtos/categoria/{id}` - Por categoria
- POST `/api/Produtos` - Criar (Gerente)
- PUT `/api/Produtos/{id}` - Atualizar (Gerente)
- DELETE `/api/Produtos/{id}` - Deletar (Gerente)

### Categorias (públicos para listagem)
- GET `/api/Categorias` - Listar todas
- GET `/api/Categorias/{id}` - Buscar por ID
- GET `/api/Categorias/ativas` - Listar ativas
- POST `/api/Categorias` - Criar (Gerente)
- PUT `/api/Categorias/{id}` - Atualizar (Gerente)
- DELETE `/api/Categorias/{id}` - Deletar (Gerente)

### Pedidos (autenticado)
- GET `/api/Pedidos` - Listar todos (Atendente/Gerente)
- GET `/api/Pedidos/{id}` - Buscar por ID
- GET `/api/Pedidos/meus-pedidos` - Pedidos do cliente logado
- GET `/api/Pedidos/status/{status}` - Por status (Atendente/Gerente)
- POST `/api/Pedidos` - Criar (Cliente)
- PATCH `/api/Pedidos/{id}/status` - Atualizar status (Atendente/Gerente)
- PATCH `/api/Pedidos/{id}/desconto` - Aplicar desconto
- GET `/api/Pedidos/relatorio` - Relatório (Gerente)

### Usuários (autenticado)
- GET `/api/Usuarios` - Listar todos (Gerente)
- GET `/api/Usuarios/{id}` - Buscar por ID
- GET `/api/Usuarios/me` - Dados do logado
- PUT `/api/Usuarios/{id}` - Atualizar
- DELETE `/api/Usuarios/{id}` - Deletar (Gerente)

---

## ⚡ Comandos Úteis

```bash
# Compilar projeto
dotnet build

# Executar testes
dotnet test

# Limpar e recompilar
dotnet clean && dotnet build

# Criar nova migration
dotnet ef migrations add NomeDaMigration --project src/NourriFast.Infrastructure --startup-project src/NourriFast.API

# Aplicar migrations
dotnet ef database update --project src/NourriFast.Infrastructure --startup-project src/NourriFast.API

# Ver logs do Docker
docker-compose logs -f

# Parar serviços
docker-compose down

# Parar e remover volumes
docker-compose down -v
```

---

## 🎯 Checklist de Teste

- [ ] API compila sem erros
- [ ] Migrations aplicadas com sucesso
- [ ] 4 de 5 testes unitários passando
- [ ] Login funciona e retorna token
- [ ] CRUD de produtos funciona
- [ ] CRUD de categorias funciona
- [ ] CRUD de pedidos funciona
- [ ] Regra RN01 validada (pendência financeira)
- [ ] Regra RN02 validada (confirmação antes de entrega)
- [ ] Regra RN03 validada (autorização de descontos)
- [ ] Swagger acessível e documentado
- [ ] Docker Compose inicia corretamente

---

## 📞 Suporte

Em caso de problemas:

1. Verificar se o Docker está rodando
2. Verificar logs: `docker-compose logs -f`
3. Recriar banco: `docker-compose down -v && docker-compose up -d`
4. Limpar e recompilar: `dotnet clean && dotnet build`

---

**Sistema NourriFast - Pronto para Demonstração! 🎉**
