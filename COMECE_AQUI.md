# 🚀 COMECE AQUI - NourriFast

## Passos para Iniciar (3 minutos)

---

## ⚡ PASSO 1: Iniciar o Sistema

Abra o terminal/prompt e execute:

```bash
docker-compose up -d
```

⏱️ Aguarde **60 segundos** (SQL Server precisa inicializar)

---

## 👥 PASSO 2: Criar Usuários de Teste

Execute:

```bash
criar-usuarios-teste.bat
```

Isso vai criar:
- ✅ 1 Admin
- ✅ 1 Atendente
- ✅ 2 Clientes
- ✅ 4 Categorias
- ✅ 8 Produtos

---

## 🌐 PASSO 3: Abrir o Site

Clique duas vezes em:

```
frontend/index.html
```

Ou pelo terminal:

```bash
cd frontend
start index.html
```

---

## 🔑 PASSO 4: Fazer Login

### Opção 1 - Como CLIENTE
```
Email: joao@cliente.com
Senha: Cliente@123
```

**Você poderá:**
- Ver o cardápio
- Adicionar produtos ao carrinho
- Fazer pedidos
- Acompanhar seus pedidos

### Opção 2 - Como ADMIN
```
Email: admin@nourrifast.com
Senha: Admin@123
```

**Você poderá:**
- Tudo que o cliente faz +
- Ver TODOS os pedidos
- Atualizar status dos pedidos
- Gerenciar produtos e categorias
- Aplicar descontos

---

## 🧪 TESTE RÁPIDO

### Como Cliente:
1. Login: `joao@cliente.com` / `Cliente@123`
2. Vá em **Cardápio**
3. Clique em **Adicionar** em alguns produtos
4. Vá em **Carrinho**
5. Clique em **Finalizar Pedido**
6. Veja em **Meus Pedidos**

### Como Admin:
1. Faça **Sair** (logout)
2. Login: `admin@nourrifast.com` / `Admin@123`
3. Você verá o **Painel Administrativo**
4. Veja o pedido que você criou
5. Mude o status para **Confirmado**
6. Depois para **Em Preparação**
7. Depois para **Pronto**
8. Por fim **Entregue**

---

## 🎯 TUDO PRONTO!

Agora você pode:

✅ **Usar o sistema normalmente**
✅ **Criar mais pedidos**
✅ **Testar todas as funcionalidades**
✅ **Gerenciar produtos (Admin)**

---

## 📚 QUER SABER MAIS?

- **Todas as credenciais:** `LOGINS_RAPIDOS.txt`
- **Guia completo:** `INICIAR_SISTEMA.md`
- **Documentação técnica:** `README.md`
- **Resumo do projeto:** `RESUMO_FINAL.md`

---

## ❓ PROBLEMAS?

### Sistema não iniciou?
```bash
docker-compose ps
```
(Deve mostrar 2 containers "Up")

### Erro ao criar usuários?
Pode ser que já existam. Não tem problema!

### Frontend não carrega produtos?
Execute: `criar-usuarios-teste.bat`

### Resetar tudo?
```bash
docker-compose down -v
docker-compose up -d
# Aguardar 60 segundos
criar-usuarios-teste.bat
```

---

## 🎉 Aproveite o NourriFast!

**Desenvolvido por:**
- Gabriel de Assis (RA: 22451551)
- Alexandre Nogueira Araujo Lopes (RA: 22452709)

**CEUB - Novembro 2025** 🍔
