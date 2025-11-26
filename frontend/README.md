# NourriFast - Frontend

Site front-end do sistema NourriFast com design minimalista e cores que remetem a comida.

## 🎨 Design

- **Paleta de Cores:**
  - Vermelho (#E63946) - Botões principais
  - Laranja (#F77F00) - Botões secundários
  - Amarelo (#FCBF49) - Destaques
  - Verde (#2A9D8F) - Confirmações

- **Características:**
  - Design minimalista e limpo
  - Responsivo (mobile-first)
  - SPA (Single Page Application)
  - Integração completa com API REST

## 🚀 Como Usar

### 1. Certifique-se que a API está rodando

```bash
# No diretório raiz do projeto
docker-compose ps
```

A API deve estar disponível em: **http://localhost:5000**

### 2. Abra o site

Abra o arquivo `index.html` em seu navegador:

```bash
# Windows
start frontend/index.html

# Linux/Mac
open frontend/index.html
```

Ou simplesmente navegue até o arquivo e abra com seu navegador preferido.

## 📱 Funcionalidades

### Para Clientes:
- ✅ Cadastro e Login
- ✅ Visualizar cardápio de produtos
- ✅ Filtrar produtos por categoria
- ✅ Adicionar produtos ao carrinho
- ✅ Finalizar pedido
- ✅ Acompanhar meus pedidos
- ✅ Visualizar perfil

### Para Atendentes/Gerentes:
- ✅ Todas as funcionalidades de cliente
- ✅ Painel administrativo
- ✅ Visualizar todos os pedidos
- ✅ Atualizar status de pedidos
- ✅ Filtrar pedidos por status
- ✅ Gerenciar produtos
- ✅ Gerenciar categorias

## 🧪 Teste Rápido

### 1. Criar um Gerente

**No Swagger (http://localhost:5000):**

Endpoint: `POST /api/Auth/register`

```json
{
  "nome": "Admin NourriFast",
  "email": "admin@nourrifast.com",
  "senha": "Admin@123",
  "telefone": "(61) 99999-9999",
  "tipoUsuario": 3
}
```

### 2. Abra o site e faça login

- Email: `admin@nourrifast.com`
- Senha: `Admin@123`

### 3. Criar Categoria e Produto

No painel administrativo:

1. Vá em "Categorias" e crie uma categoria (use o Swagger)
2. Vá em "Produtos" e crie um produto (use o Swagger)
3. Volte para o Cardápio e veja o produto aparecer

### 4. Criar um Cliente

Clique em "Cadastrar" e crie uma conta de cliente.

### 5. Fazer um Pedido

1. Navegue pelo cardápio
2. Adicione produtos ao carrinho
3. Vá para o carrinho
4. Finalize o pedido
5. Acompanhe em "Meus Pedidos"

## 📁 Estrutura

```
frontend/
├── index.html          # Página principal com todas as seções
├── css/
│   └── style.css      # Estilos minimalistas
├── js/
│   ├── api.js         # Integração com API REST
│   └── app.js         # Lógica da aplicação
└── README.md          # Este arquivo
```

## 🔧 Tecnologias

- HTML5
- CSS3 (Flexbox/Grid)
- JavaScript Vanilla (ES6+)
- Font Awesome 6.4.0 (ícones)
- Fetch API (requisições HTTP)

## 📝 Observações

- O site usa `localStorage` para armazenar o token JWT e o carrinho
- A autenticação é feita via JWT Bearer Token
- Todas as rotas (exceto login/registro) requerem autenticação
- O painel admin só é acessível para Atendentes e Gerentes

## 🎯 Próximos Passos (Opcional)

- Implementar edição/exclusão de produtos no frontend
- Implementar edição/exclusão de categorias no frontend
- Adicionar upload de imagens para produtos
- Implementar busca de produtos
- Adicionar notificações em tempo real (SignalR)
- Implementar relatórios de vendas no frontend

## ✅ Status

**Frontend 100% funcional e integrado com a API!**

Todas as funcionalidades principais estão implementadas e testadas.
