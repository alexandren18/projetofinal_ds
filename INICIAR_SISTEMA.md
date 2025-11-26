# 🚀 GUIA DE INICIALIZAÇÃO COMPLETA - NourriFast

## Sistema Completo: Backend + Frontend

---

## ⚡ INÍCIO RÁPIDO (3 passos)

### 1️⃣ Iniciar Backend (API + Banco de Dados)

```bash
docker-compose up -d
```

Aguarde 30-60 segundos para inicialização completa.

**Verificar se está rodando:**
```bash
docker-compose ps
```

Ambos os containers devem estar "Up":
- `nourrifast-api` - API rodando na porta 5000
- `nourrifast-sqlserver` - SQL Server na porta 1433

---

### 2️⃣ Acessar Swagger UI

Abra no navegador: **http://localhost:5000**

Aqui você pode:
- Testar todos os endpoints da API
- Ver a documentação completa
- Executar requisições diretamente

---

### 3️⃣ Abrir Frontend (Site)

**Opção A - Windows:**
```bash
cd frontend
start index.html
```

**Opção B - Manual:**
1. Navegue até a pasta `frontend`
2. Clique duas vezes em `index.html`
3. O site abrirá no seu navegador padrão

---

### 4️⃣ Criar Usuários de Teste (RECOMENDADO)

Execute o script para criar usuários, categorias e produtos de teste:

```bash
criar-usuarios-teste.bat
```

**Isso criará:**
- 1 Gerente (admin@nourrifast.com)
- 1 Atendente (atendente@nourrifast.com)
- 2 Clientes (joao@cliente.com, ana@cliente.com)
- 4 Categorias (Hambúrgueres, Bebidas, Porções, Sobremesas)
- 8 Produtos (X-Bacon, X-Tudo, Coca-Cola, etc)

**Senha padrão para todos:** Veja em `USUARIOS_TESTE.md`

---

## 📊 URLS DO SISTEMA

| Serviço | URL | Descrição |
|---------|-----|-----------|
| **Frontend** | `file:///frontend/index.html` | Site principal |
| **API** | http://localhost:5000/api | Endpoints REST |
| **Swagger** | http://localhost:5000 | Documentação interativa |
| **SQL Server** | localhost:1433 | Banco de dados |

---

## 👤 PRIMEIRO ACESSO

### Criar um Gerente (Usar Swagger)

1. Abra http://localhost:5000
2. Vá em `POST /api/Auth/register`
3. Clique em "Try it out"
4. Cole este JSON:

```json
{
  "nome": "Admin NourriFast",
  "email": "admin@nourrifast.com",
  "senha": "Admin@123",
  "telefone": "(61) 99999-9999",
  "tipoUsuario": 3
}
```

5. Clique em "Execute"

### Login no Frontend

1. Abra o frontend (`frontend/index.html`)
2. Faça login com:
   - **Email:** admin@nourrifast.com
   - **Senha:** Admin@123

Você será redirecionado para o **Painel Administrativo**.

---

## 🎯 FLUXO COMPLETO DE TESTE

### Passo 1: Criar Categoria (Swagger)

**Endpoint:** `POST /api/Categorias`

Primeiro, autorize no Swagger:
1. Faça login em `POST /api/Auth/login` com as credenciais do gerente
2. Copie o **token** da resposta
3. Clique em "Authorize" (cadeado no topo)
4. Digite: `Bearer SEU_TOKEN_AQUI`
5. Clique em "Authorize"

Agora crie a categoria:
```json
{
  "nome": "Hambúrgueres",
  "descricao": "Deliciosos hambúrgueres artesanais"
}
```

### Passo 2: Criar Produto (Swagger)

**Endpoint:** `POST /api/Produtos`

```json
{
  "nome": "X-Bacon Especial",
  "descricao": "Hambúrguer 180g, bacon, queijo cheddar, alface, tomate",
  "preco": 28.90,
  "categoriaId": 1,
  "tempoPreparoMinutos": 15
}
```

### Passo 3: Cadastrar Cliente (Frontend)

1. No frontend, clique em "Cadastrar"
2. Preencha:
   - Nome: João Cliente
   - Email: joao@cliente.com
   - Senha: Cliente@123
   - Telefone: (61) 98888-8888
   - Endereço: Rua das Flores, 123
3. Clique em "Cadastrar"

### Passo 4: Fazer Pedido (Frontend)

1. Faça login como cliente:
   - Email: joao@cliente.com
   - Senha: Cliente@123
2. Vá em "Cardápio"
3. Clique em "Adicionar" no X-Bacon
4. Vá para o "Carrinho"
5. Selecione forma de pagamento
6. Adicione observações (opcional)
7. Clique em "Finalizar Pedido"

### Passo 5: Gerenciar Pedido (Frontend)

1. Faça logout (botão "Sair")
2. Faça login como gerente (admin@nourrifast.com)
3. Você verá o painel administrativo automaticamente
4. Em "Pedidos", veja o pedido do cliente
5. Use o dropdown para alterar o status:
   - Pendente → Confirmado → Em Preparação → Pronto → Entregue

---

## 🎨 FUNCIONALIDADES DO FRONTEND

### Para Clientes:
- ✅ Login e Cadastro
- ✅ Visualizar cardápio
- ✅ Filtrar por categoria
- ✅ Adicionar ao carrinho
- ✅ Ajustar quantidades
- ✅ Finalizar pedido
- ✅ Acompanhar meus pedidos
- ✅ Ver perfil

### Para Gerentes/Atendentes:
- ✅ Todas as funções de cliente
- ✅ Painel administrativo
- ✅ Ver todos os pedidos
- ✅ Atualizar status dos pedidos
- ✅ Filtrar pedidos por status
- ✅ Ver produtos
- ✅ Ver categorias

---

## 🛑 COMANDOS ÚTEIS

### Ver logs em tempo real:
```bash
docker-compose logs -f
```

### Parar sistema:
```bash
docker-compose down
```

### Reiniciar sistema:
```bash
docker-compose restart
```

### Recriar tudo do zero:
```bash
docker-compose down -v
docker-compose up -d --build
```

### Ver status dos containers:
```bash
docker-compose ps
```

### Executar testes:
```bash
dotnet test
```

---

## ⚠️ TROUBLESHOOTING

### API não responde
```bash
docker-compose restart api
docker-compose logs api
```

### Erro de autenticação no frontend
1. Abra o console do navegador (F12)
2. Verifique se há erros de CORS
3. Confirme que a API está rodando em http://localhost:5000
4. Tente fazer logout e login novamente

### Frontend não carrega produtos
1. Verifique se você criou categorias e produtos
2. Abra o console do navegador (F12) e veja os erros
3. Confirme que está autenticado

### Banco de dados não inicializa
```bash
docker-compose down -v
docker-compose up -d sqlserver
# Aguarde 30 segundos
docker-compose up -d api
```

---

## 📁 DOCUMENTAÇÃO ADICIONAL

- **README.md** - Documentação técnica completa
- **GUIA_RAPIDO.md** - Guia de teste da API
- **frontend/README.md** - Documentação do frontend
- **DOCUMENTO_EVIDENCIAS.md** - Evidências do projeto
- **INSTRUCOES_EXECUCAO.md** - Instruções detalhadas

---

## ✅ CHECKLIST DE DEMONSTRAÇÃO

- [ ] Sistema rodando (API + SQL Server)
- [ ] Swagger acessível
- [ ] Frontend aberto
- [ ] Gerente cadastrado
- [ ] Login funcionando
- [ ] Categoria criada
- [ ] Produto criado
- [ ] Cliente cadastrado
- [ ] Pedido realizado pelo cliente
- [ ] Pedido gerenciado pelo gerente
- [ ] Status atualizado corretamente
- [ ] Todas as regras de negócio testadas

---

## 🎉 SISTEMA COMPLETO E FUNCIONAL!

**Backend:** API REST + JWT + Clean Architecture + Docker + Testes
**Frontend:** SPA + Design Minimalista + Integração Completa

**Desenvolvido por:**
- Gabriel de Assis (RA: 22451551)
- Alexandre Nogueira Araujo Lopes (RA: 22452709)

**CEUB - Taguatinga | Novembro 2025**
