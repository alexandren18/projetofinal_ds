# 👥 USUÁRIOS DE TESTE - NourriFast

## 🚀 Como Criar os Usuários

Execute o script:
```bash
criar-usuarios-teste.bat
```

Ou manualmente via Swagger: http://localhost:5000

---

## 🔐 CREDENCIAIS DE ACESSO

### 1️⃣ Gerente (Administrador)
```
Nome: Admin NourriFast
Email: admin@nourrifast.com
Senha: Admin@123
Tipo: Gerente (3)
Telefone: (61) 99999-9999
```

**Permissões:**
- ✅ Visualizar cardápio
- ✅ Fazer pedidos
- ✅ Ver todos os pedidos
- ✅ Atualizar status de pedidos
- ✅ Aplicar descontos acima de 10%
- ✅ Gerenciar produtos
- ✅ Gerenciar categorias
- ✅ Acesso ao painel administrativo

---

### 2️⃣ Atendente
```
Nome: Maria Atendente
Email: atendente@nourrifast.com
Senha: Atendente@123
Tipo: Atendente (2)
Telefone: (61) 98888-8888
```

**Permissões:**
- ✅ Visualizar cardápio
- ✅ Fazer pedidos
- ✅ Ver todos os pedidos
- ✅ Atualizar status de pedidos
- ✅ Aplicar descontos até 10%
- ✅ Acesso ao painel administrativo
- ❌ Descontos acima de 10% (requer gerente)

---

### 3️⃣ Cliente 1
```
Nome: João Silva
Email: joao@cliente.com
Senha: Cliente@123
Tipo: Cliente (1)
Telefone: (61) 97777-7777
Endereço: Rua das Flores, 123 - Taguatinga
```

**Permissões:**
- ✅ Visualizar cardápio
- ✅ Adicionar produtos ao carrinho
- ✅ Fazer pedidos
- ✅ Ver meus pedidos
- ❌ Não tem acesso ao painel admin

---

### 4️⃣ Cliente 2
```
Nome: Ana Costa
Email: ana@cliente.com
Senha: Cliente@123
Tipo: Cliente (1)
Telefone: (61) 96666-6666
Endereço: Av. Central, 456 - Águas Claras
```

**Permissões:**
- ✅ Visualizar cardápio
- ✅ Adicionar produtos ao carrinho
- ✅ Fazer pedidos
- ✅ Ver meus pedidos
- ❌ Não tem acesso ao painel admin

---

## 📦 DADOS DE TESTE CRIADOS

### Categorias:
1. **Hambúrgueres** - Deliciosos hambúrgueres artesanais
2. **Bebidas** - Bebidas geladas e refrescantes
3. **Porções** - Porções para compartilhar
4. **Sobremesas** - Doces e sobremesas

### Produtos:

#### Hambúrgueres
- **X-Bacon Especial** - R$ 28,90
  - Hambúrguer 180g, bacon, queijo cheddar, alface, tomate
  - Tempo de preparo: 15 min

- **X-Tudo** - R$ 32,90
  - Hambúrguer 180g, bacon, queijo, presunto, ovo, salada
  - Tempo de preparo: 20 min

- **X-Salada** - R$ 24,90
  - Hambúrguer 180g, queijo, alface, tomate, milho
  - Tempo de preparo: 12 min

#### Bebidas
- **Coca-Cola 350ml** - R$ 5,00
  - Refrigerante gelado
  - Tempo de preparo: 1 min

- **Suco Natural** - R$ 8,00
  - Suco de laranja natural 500ml
  - Tempo de preparo: 3 min

#### Porções
- **Batata Frita** - R$ 18,00
  - Porção grande de batata frita crocante
  - Tempo de preparo: 10 min

- **Onion Rings** - R$ 16,00
  - Anéis de cebola empanados
  - Tempo de preparo: 8 min

#### Sobremesas
- **Milk Shake** - R$ 12,00
  - Milk shake cremoso (chocolate, morango ou baunilha)
  - Tempo de preparo: 5 min

---

## 🧪 FLUXO DE TESTE COMPLETO

### Cenário 1: Cliente faz pedido

1. **Login como Cliente** (joao@cliente.com)
2. Navegar pelo cardápio
3. Adicionar produtos ao carrinho:
   - 1x X-Bacon Especial
   - 1x Coca-Cola
   - 1x Batata Frita
4. Finalizar pedido
5. Ver em "Meus Pedidos"

### Cenário 2: Atendente gerencia pedido

1. **Login como Atendente** (atendente@nourrifast.com)
2. Ver pedido do João no painel admin
3. Atualizar status: Pendente → Confirmado
4. Atualizar status: Confirmado → Em Preparação
5. Atualizar status: Em Preparação → Pronto

### Cenário 3: Gerente finaliza entrega

1. **Login como Gerente** (admin@nourrifast.com)
2. Ver pedido no painel admin
3. Atualizar status: Pronto → Entregue
4. Aplicar desconto de 15% em outro pedido

### Cenário 4: Testar Regra de Negócio RN03

1. **Login como Atendente**
2. Tentar aplicar desconto de 15% em um pedido
3. ❌ Deve dar erro: "Descontos acima de 10% só podem ser aprovados por gerente"
4. **Login como Gerente**
5. Aplicar mesmo desconto de 15%
6. ✅ Deve funcionar

---

## 📊 TIPOS DE USUÁRIO

| Tipo | Valor | Descrição |
|------|-------|-----------|
| Cliente | 1 | Usuário comum que faz pedidos |
| Atendente | 2 | Funcionário que gerencia pedidos |
| Gerente | 3 | Administrador com todas as permissões |

---

## 🎯 ACESSO RÁPIDO

### Frontend
Abra: `frontend/index.html`

### Swagger (API)
Abra: http://localhost:5000

### Testar Login
```javascript
// No console do navegador (F12)
// Login como admin
fetch('http://localhost:5000/api/Auth/login', {
  method: 'POST',
  headers: {'Content-Type': 'application/json'},
  body: JSON.stringify({
    email: 'admin@nourrifast.com',
    senha: 'Admin@123'
  })
}).then(r => r.json()).then(console.log)
```

---

## ⚠️ NOTAS IMPORTANTES

1. **Primeira vez:** Execute `criar-usuarios-teste.bat` apenas UMA vez
2. **Já executou?** Não precisa executar novamente, os usuários já existem
3. **Erro de duplicação:** Se executar duas vezes, dará erro de email duplicado (normal)
4. **Resetar tudo:** Para recriar do zero:
   ```bash
   docker-compose down -v
   docker-compose up -d
   # Aguarde 60 segundos
   criar-usuarios-teste.bat
   ```

---

## 📝 SENHA PADRÃO

Todos os usuários de teste usam o mesmo padrão de senha para facilitar:

- Gerente: `Admin@123`
- Atendente: `Atendente@123`
- Clientes: `Cliente@123`

**⚠️ ATENÇÃO:** Essas senhas são apenas para TESTE. Em produção, use senhas fortes e únicas!

---

## ✅ CHECKLIST DE TESTE

- [ ] Executar `criar-usuarios-teste.bat`
- [ ] Fazer login como admin no frontend
- [ ] Verificar que produtos aparecem no cardápio
- [ ] Fazer login como cliente
- [ ] Adicionar produtos ao carrinho
- [ ] Finalizar pedido
- [ ] Fazer login como gerente
- [ ] Ver pedido no painel admin
- [ ] Atualizar status do pedido
- [ ] Testar descontos (atendente vs gerente)

---

**Desenvolvido por:**
- Gabriel de Assis (RA: 22451551)
- Alexandre Nogueira Araujo Lopes (RA: 22452709)

**CEUB - Taguatinga | Novembro 2025**
