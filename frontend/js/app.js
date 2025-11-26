// Application State
const state = {
    user: null,
    cart: JSON.parse(localStorage.getItem('cart')) || [],
    products: [],
    categories: [],
    orders: []
};

// Status mappings
const STATUS_LABELS = {
    1: 'Pendente',
    2: 'Confirmado',
    3: 'Em Preparação',
    4: 'Pronto',
    5: 'Entregue',
    6: 'Cancelado'
};

const STATUS_COLORS = {
    1: '#F77F00',
    2: '#2A9D8F',
    3: '#E63946',
    4: '#FCBF49',
    5: '#2A9D8F',
    6: '#6c757d'
};

const TIPO_USUARIO_LABELS = {
    1: 'Cliente',
    2: 'Atendente',
    3: 'Gerente'
};

const FORMA_PAGAMENTO_LABELS = {
    1: 'Dinheiro',
    2: 'Cartão de Crédito',
    3: 'Cartão de Débito',
    4: 'Pix'
};

// Utility Functions
function formatCurrency(value) {
    return new Intl.NumberFormat('pt-BR', {
        style: 'currency',
        currency: 'BRL'
    }).format(value);
}

function formatDate(dateString) {
    return new Date(dateString).toLocaleString('pt-BR', {
        day: '2-digit',
        month: '2-digit',
        year: 'numeric',
        hour: '2-digit',
        minute: '2-digit'
    });
}

function showToast(message, type = 'success') {
    const toast = document.getElementById('toast');
    toast.textContent = message;
    toast.className = `toast ${type} show`;

    setTimeout(() => {
        toast.classList.remove('show');
    }, 3000);
}

function showLoading(show = true) {
    const loading = document.getElementById('loading');
    loading.style.display = show ? 'flex' : 'none';
}

// Router
function navigate(page) {
    // Hide all pages
    document.querySelectorAll('.page').forEach(p => p.classList.remove('active'));

    // Show requested page
    const pageElement = document.getElementById(`page-${page}`);
    if (pageElement) {
        pageElement.classList.add('active');
    }

    // Update hash
    window.location.hash = page;

    // Check authentication
    if (page !== 'login' && !state.user) {
        navigate('login');
        return;
    }

    // Load page content
    switch (page) {
        case 'cardapio':
            loadCardapio();
            break;
        case 'carrinho':
            loadCarrinho();
            break;
        case 'meus-pedidos':
            loadMeusPedidos();
            break;
        case 'admin':
            loadAdmin();
            break;
        case 'perfil':
            loadPerfil();
            break;
    }
}

// Auth Functions
async function handleLogin(e) {
    e.preventDefault();

    const email = document.getElementById('loginEmail').value;
    const senha = document.getElementById('loginPassword').value;

    try {
        showLoading(true);
        const response = await AuthAPI.login(email, senha);
        state.user = getCurrentUser();

        showToast('Login realizado com sucesso!');
        updateHeader();

        // Redirect based on user type
        if (state.user.tipoUsuario >= 2) {
            navigate('admin');
        } else {
            navigate('cardapio');
        }
    } catch (error) {
        showToast(error.message, 'error');
    } finally {
        showLoading(false);
    }
}

async function handleRegister(e) {
    e.preventDefault();

    const data = {
        nome: document.getElementById('registerName').value,
        email: document.getElementById('registerEmail').value,
        senha: document.getElementById('registerPassword').value,
        telefone: document.getElementById('registerPhone').value || null,
        endereco: document.getElementById('registerAddress').value || null,
        tipoUsuario: 1 // Cliente
    };

    try {
        showLoading(true);
        await AuthAPI.register(data);
        showToast('Cadastro realizado! Faça login para continuar.');

        // Switch to login tab
        document.querySelector('[data-tab="login"]').click();
        document.getElementById('registerForm').reset();
    } catch (error) {
        showToast(error.message, 'error');
    } finally {
        showLoading(false);
    }
}

function handleLogout() {
    AuthAPI.logout();
    state.user = null;
    state.cart = [];
    localStorage.removeItem('cart');
    updateHeader();
    navigate('login');
    showToast('Logout realizado com sucesso!');
}

// Header Functions
function updateHeader() {
    const header = document.getElementById('header');
    const btnLogout = document.getElementById('btnLogout');

    if (state.user) {
        header.style.display = 'block';
        btnLogout.style.display = 'block';
        updateCartBadge();
    } else {
        header.style.display = 'none';
    }
}

function updateCartBadge() {
    const badge = document.getElementById('cartBadge');
    const totalItems = state.cart.reduce((sum, item) => sum + item.quantidade, 0);
    badge.textContent = totalItems;
}

// Cardápio Functions
async function loadCardapio() {
    try {
        showLoading(true);

        // Load categories and products
        const [categories, products] = await Promise.all([
            CategoriasAPI.getAll(),
            ProdutosAPI.getAll()
        ]);

        state.categories = categories;
        state.products = products;

        renderCategoryFilter(categories);
        renderProducts(products);
    } catch (error) {
        showToast(error.message, 'error');
    } finally {
        showLoading(false);
    }
}

function renderCategoryFilter(categories) {
    const filter = document.getElementById('categoryFilter');
    filter.innerHTML = '<button class="filter-btn active" data-category="all">Todos</button>';

    categories.forEach(cat => {
        const btn = document.createElement('button');
        btn.className = 'filter-btn';
        btn.dataset.category = cat.id;
        btn.textContent = cat.nome;
        filter.appendChild(btn);
    });

    // Add event listeners
    filter.querySelectorAll('.filter-btn').forEach(btn => {
        btn.addEventListener('click', (e) => {
            filter.querySelectorAll('.filter-btn').forEach(b => b.classList.remove('active'));
            e.target.classList.add('active');

            const categoryId = e.target.dataset.category;
            if (categoryId === 'all') {
                renderProducts(state.products);
            } else {
                const filtered = state.products.filter(p => p.categoriaId == categoryId);
                renderProducts(filtered);
            }
        });
    });
}

function renderProducts(products) {
    const grid = document.getElementById('productsGrid');
    grid.innerHTML = '';

    if (products.length === 0) {
        grid.innerHTML = '<p class="text-center">Nenhum produto encontrado.</p>';
        return;
    }

    products.forEach(product => {
        const card = document.createElement('div');
        card.className = 'product-card';
        card.innerHTML = `
            <div class="product-image">
                <i class="fas fa-burger"></i>
            </div>
            <div class="product-info">
                <h3 class="product-name">${product.nome}</h3>
                <p class="product-description">${product.descricao || ''}</p>
                <div class="product-footer">
                    <span class="product-price">${formatCurrency(product.preco)}</span>
                    <button class="btn btn-primary btn-sm" onclick="addToCart(${product.id})">
                        <i class="fas fa-plus"></i> Adicionar
                    </button>
                </div>
            </div>
        `;
        grid.appendChild(card);
    });
}

function addToCart(productId) {
    const product = state.products.find(p => p.id === productId);
    if (!product) return;

    const existingItem = state.cart.find(item => item.produtoId === productId);

    if (existingItem) {
        existingItem.quantidade++;
    } else {
        state.cart.push({
            produtoId: product.id,
            nome: product.nome,
            preco: product.preco,
            quantidade: 1,
            observacoes: ''
        });
    }

    localStorage.setItem('cart', JSON.stringify(state.cart));
    updateCartBadge();
    showToast(`${product.nome} adicionado ao carrinho!`);
}

// Cart Functions
function loadCarrinho() {
    const cartItems = document.getElementById('cartItems');
    cartItems.innerHTML = '';

    if (state.cart.length === 0) {
        cartItems.innerHTML = '<p class="text-center">Carrinho vazio.</p>';
        updateCartSummary();
        return;
    }

    state.cart.forEach((item, index) => {
        const itemEl = document.createElement('div');
        itemEl.className = 'cart-item';
        itemEl.innerHTML = `
            <div class="cart-item-info">
                <h4>${item.nome}</h4>
                <p>${formatCurrency(item.preco)} cada</p>
            </div>
            <div class="cart-item-actions">
                <div class="quantity-control">
                    <button onclick="updateCartQuantity(${index}, -1)">-</button>
                    <span>${item.quantidade}</span>
                    <button onclick="updateCartQuantity(${index}, 1)">+</button>
                </div>
                <span class="cart-item-total">${formatCurrency(item.preco * item.quantidade)}</span>
                <button class="btn-remove" onclick="removeFromCart(${index})">
                    <i class="fas fa-trash"></i>
                </button>
            </div>
        `;
        cartItems.appendChild(itemEl);
    });

    updateCartSummary();
}

function updateCartQuantity(index, change) {
    state.cart[index].quantidade += change;

    if (state.cart[index].quantidade <= 0) {
        removeFromCart(index);
    } else {
        localStorage.setItem('cart', JSON.stringify(state.cart));
        loadCarrinho();
        updateCartBadge();
    }
}

function removeFromCart(index) {
    state.cart.splice(index, 1);
    localStorage.setItem('cart', JSON.stringify(state.cart));
    loadCarrinho();
    updateCartBadge();
}

function updateCartSummary() {
    const subtotal = state.cart.reduce((sum, item) => sum + (item.preco * item.quantidade), 0);

    document.getElementById('cartSubtotal').textContent = formatCurrency(subtotal);
    document.getElementById('cartTotal').textContent = formatCurrency(subtotal);
}

async function handleFinalizarPedido() {
    if (state.cart.length === 0) {
        showToast('Carrinho vazio!', 'error');
        return;
    }

    const formaPagamento = parseInt(document.getElementById('paymentMethod').value);
    const observacoes = document.getElementById('orderNotes').value;

    const pedidoData = {
        formaPagamento,
        observacoes: observacoes || null,
        itens: state.cart.map(item => ({
            produtoId: item.produtoId,
            quantidade: item.quantidade,
            observacoes: item.observacoes || null
        }))
    };

    try {
        showLoading(true);
        const pedido = await PedidosAPI.create(pedidoData);

        // Clear cart
        state.cart = [];
        localStorage.removeItem('cart');
        updateCartBadge();

        showToast('Pedido realizado com sucesso!');
        navigate('meus-pedidos');
    } catch (error) {
        showToast(error.message, 'error');
    } finally {
        showLoading(false);
    }
}

// Meus Pedidos Functions
async function loadMeusPedidos() {
    try {
        showLoading(true);
        const pedidos = await PedidosAPI.getMeusPedidos();
        state.orders = pedidos;

        renderOrders(pedidos, 'ordersList');
    } catch (error) {
        showToast(error.message, 'error');
    } finally {
        showLoading(false);
    }
}

function renderOrders(orders, containerId) {
    const container = document.getElementById(containerId);
    container.innerHTML = '';

    if (orders.length === 0) {
        container.innerHTML = '<p class="text-center">Nenhum pedido encontrado.</p>';
        return;
    }

    orders.forEach(order => {
        const orderEl = document.createElement('div');
        orderEl.className = 'order-card';
        orderEl.innerHTML = `
            <div class="order-header">
                <div>
                    <h4>Pedido #${order.id}</h4>
                    <p class="order-date">${formatDate(order.dataPedido)}</p>
                </div>
                <span class="order-status" style="background-color: ${STATUS_COLORS[order.status]}">
                    ${STATUS_LABELS[order.status]}
                </span>
            </div>
            <div class="order-body">
                <div class="order-items">
                    ${order.itens.map(item => `
                        <div class="order-item">
                            <span>${item.quantidade}x ${item.nomeProduto}</span>
                            <span>${formatCurrency(item.precoUnitario)}</span>
                        </div>
                    `).join('')}
                </div>
                <div class="order-total">
                    <strong>Total:</strong>
                    <strong>${formatCurrency(order.valorTotal)}</strong>
                </div>
                ${order.observacoes ? `<p class="order-notes"><i class="fas fa-comment"></i> ${order.observacoes}</p>` : ''}
            </div>
        `;
        container.appendChild(orderEl);
    });
}

// Admin Functions
async function loadAdmin() {
    if (state.user.tipoUsuario < 2) {
        navigate('cardapio');
        showToast('Acesso negado!', 'error');
        return;
    }

    // Load admin pedidos by default
    loadAdminPedidos();
}

async function loadAdminPedidos() {
    try {
        showLoading(true);
        const pedidos = await PedidosAPI.getAll();

        renderAdminOrders(pedidos);
    } catch (error) {
        showToast(error.message, 'error');
    } finally {
        showLoading(false);
    }
}

function renderAdminOrders(orders) {
    const container = document.getElementById('adminOrdersList');
    container.innerHTML = '';

    if (orders.length === 0) {
        container.innerHTML = '<p class="text-center">Nenhum pedido encontrado.</p>';
        return;
    }

    orders.forEach(order => {
        const orderEl = document.createElement('div');
        orderEl.className = 'order-card';
        orderEl.innerHTML = `
            <div class="order-header">
                <div>
                    <h4>Pedido #${order.id}</h4>
                    <p class="order-date">${formatDate(order.dataPedido)}</p>
                    <p class="order-customer">Cliente: ${order.nomeCliente}</p>
                </div>
                <div>
                    <span class="order-status" style="background-color: ${STATUS_COLORS[order.status]}">
                        ${STATUS_LABELS[order.status]}
                    </span>
                    ${order.status !== 6 && order.status !== 5 ? `
                        <select onchange="updateOrderStatus(${order.id}, this.value)" class="status-select">
                            <option value="">Alterar Status</option>
                            ${order.status === 1 ? '<option value="2">Confirmar</option>' : ''}
                            ${order.status === 2 ? '<option value="3">Em Preparação</option>' : ''}
                            ${order.status === 3 ? '<option value="4">Marcar Pronto</option>' : ''}
                            ${order.status === 4 ? '<option value="5">Marcar Entregue</option>' : ''}
                            <option value="6">Cancelar</option>
                        </select>
                    ` : ''}
                </div>
            </div>
            <div class="order-body">
                <div class="order-items">
                    ${order.itens.map(item => `
                        <div class="order-item">
                            <span>${item.quantidade}x ${item.nomeProduto}</span>
                            <span>${formatCurrency(item.precoUnitario)}</span>
                        </div>
                    `).join('')}
                </div>
                <div class="order-total">
                    <strong>Total:</strong>
                    <strong>${formatCurrency(order.valorTotal)}</strong>
                </div>
                <p class="order-payment">Pagamento: ${FORMA_PAGAMENTO_LABELS[order.formaPagamento]}</p>
                ${order.observacoes ? `<p class="order-notes"><i class="fas fa-comment"></i> ${order.observacoes}</p>` : ''}
            </div>
        `;
        container.appendChild(orderEl);
    });
}

async function updateOrderStatus(orderId, newStatus) {
    if (!newStatus) return;

    try {
        showLoading(true);
        await PedidosAPI.updateStatus(orderId, parseInt(newStatus));
        showToast('Status atualizado com sucesso!');
        loadAdminPedidos();
    } catch (error) {
        showToast(error.message, 'error');
    } finally {
        showLoading(false);
    }
}

async function loadAdminProdutos() {
    try {
        showLoading(true);
        const products = await ProdutosAPI.getAll();
        renderAdminProducts(products);
    } catch (error) {
        showToast(error.message, 'error');
    } finally {
        showLoading(false);
    }
}

function renderAdminProducts(products) {
    const container = document.getElementById('adminProductsTable');
    container.innerHTML = `
        <table class="admin-table">
            <thead>
                <tr>
                    <th>ID</th>
                    <th>Nome</th>
                    <th>Preço</th>
                    <th>Categoria</th>
                    <th>Ações</th>
                </tr>
            </thead>
            <tbody>
                ${products.map(p => `
                    <tr>
                        <td>${p.id}</td>
                        <td>${p.nome}</td>
                        <td>${formatCurrency(p.preco)}</td>
                        <td>${p.nomeCategoria || '-'}</td>
                        <td>
                            <button class="btn btn-sm btn-secondary" onclick="editProduct(${p.id})">
                                <i class="fas fa-edit"></i>
                            </button>
                            <button class="btn btn-sm btn-danger" onclick="deleteProduct(${p.id})">
                                <i class="fas fa-trash"></i>
                            </button>
                        </td>
                    </tr>
                `).join('')}
            </tbody>
        </table>
    `;
}

async function loadAdminCategorias() {
    try {
        showLoading(true);
        const categories = await CategoriasAPI.getAll();
        renderAdminCategories(categories);
    } catch (error) {
        showToast(error.message, 'error');
    } finally {
        showLoading(false);
    }
}

function renderAdminCategories(categories) {
    const container = document.getElementById('adminCategoriesTable');
    container.innerHTML = `
        <table class="admin-table">
            <thead>
                <tr>
                    <th>ID</th>
                    <th>Nome</th>
                    <th>Descrição</th>
                    <th>Ações</th>
                </tr>
            </thead>
            <tbody>
                ${categories.map(c => `
                    <tr>
                        <td>${c.id}</td>
                        <td>${c.nome}</td>
                        <td>${c.descricao || '-'}</td>
                        <td>
                            <button class="btn btn-sm btn-secondary" onclick="editCategory(${c.id})">
                                <i class="fas fa-edit"></i>
                            </button>
                            <button class="btn btn-sm btn-danger" onclick="deleteCategory(${c.id})">
                                <i class="fas fa-trash"></i>
                            </button>
                        </td>
                    </tr>
                `).join('')}
            </tbody>
        </table>
    `;
}

// Perfil Function
async function loadPerfil() {
    const container = document.getElementById('profileInfo');
    container.innerHTML = `
        <div class="profile-field">
            <label>Nome:</label>
            <span>${state.user.nome}</span>
        </div>
        <div class="profile-field">
            <label>Email:</label>
            <span>${state.user.email}</span>
        </div>
        <div class="profile-field">
            <label>Tipo de Usuário:</label>
            <span>${TIPO_USUARIO_LABELS[state.user.tipoUsuario]}</span>
        </div>
    `;
}

// Modal Functions
function showModal(title, content) {
    const modal = document.getElementById('modal');
    const modalBody = document.getElementById('modalBody');

    modalBody.innerHTML = `<h3>${title}</h3>${content}`;
    modal.style.display = 'flex';
}

function closeModal() {
    document.getElementById('modal').style.display = 'none';
}

// Initialize App
document.addEventListener('DOMContentLoaded', () => {
    // Check if user is logged in
    state.user = getCurrentUser();

    // Setup auth form handlers
    document.getElementById('loginForm').addEventListener('submit', handleLogin);
    document.getElementById('registerForm').addEventListener('submit', handleRegister);
    document.getElementById('btnLogout').addEventListener('click', handleLogout);

    // Setup auth tabs
    document.querySelectorAll('.tab-btn').forEach(btn => {
        btn.addEventListener('click', (e) => {
            const tab = e.target.dataset.tab;

            document.querySelectorAll('.tab-btn').forEach(b => b.classList.remove('active'));
            e.target.classList.add('active');

            document.getElementById('loginForm').style.display = tab === 'login' ? 'block' : 'none';
            document.getElementById('registerForm').style.display = tab === 'register' ? 'block' : 'none';
        });
    });

    // Setup admin tabs
    document.querySelectorAll('.admin-tab-btn').forEach(btn => {
        btn.addEventListener('click', (e) => {
            const tab = e.target.dataset.tab;

            document.querySelectorAll('.admin-tab-btn').forEach(b => b.classList.remove('active'));
            e.target.classList.add('active');

            document.querySelectorAll('.admin-tab-content').forEach(c => c.classList.remove('active'));
            document.getElementById(tab).classList.add('active');

            // Load content based on tab
            if (tab === 'admin-pedidos') loadAdminPedidos();
            if (tab === 'admin-produtos') loadAdminProdutos();
            if (tab === 'admin-categorias') loadAdminCategorias();
        });
    });

    // Setup admin action buttons
    const btnNovoProduto = document.getElementById('btnNovoProduto');
    if (btnNovoProduto) {
        btnNovoProduto.addEventListener('click', () => {
            showToast('Funcionalidade em desenvolvimento', 'info');
        });
    }

    const btnNovaCategoria = document.getElementById('btnNovaCategoria');
    if (btnNovaCategoria) {
        btnNovaCategoria.addEventListener('click', () => {
            showToast('Funcionalidade em desenvolvimento', 'info');
        });
    }

    // Setup finalizar pedido button
    document.getElementById('btnFinalizarPedido').addEventListener('click', handleFinalizarPedido);

    // Setup modal close
    document.querySelector('.modal-close').addEventListener('click', closeModal);
    document.getElementById('modal').addEventListener('click', (e) => {
        if (e.target.id === 'modal') closeModal();
    });

    // Setup filter status
    const filterStatus = document.getElementById('filterStatus');
    if (filterStatus) {
        filterStatus.addEventListener('change', async (e) => {
            try {
                showLoading(true);
                const allOrders = await PedidosAPI.getAll();
                const filtered = e.target.value
                    ? allOrders.filter(o => o.status == e.target.value)
                    : allOrders;
                renderAdminOrders(filtered);
            } catch (error) {
                showToast(error.message, 'error');
            } finally {
                showLoading(false);
            }
        });
    }

    // Setup navigation
    document.querySelectorAll('.nav-link').forEach(link => {
        link.addEventListener('click', (e) => {
            e.preventDefault();
            const page = e.currentTarget.getAttribute('href').substring(1);
            navigate(page);
        });
    });

    // Update header
    updateHeader();

    // Handle initial route
    const initialPage = window.location.hash.substring(1) || (state.user ? 'cardapio' : 'login');
    navigate(initialPage);
});

// ============================================================================
// Global Functions (accessible via onclick in dynamically generated HTML)
// ============================================================================

// Make functions globally accessible
window.addToCart = addToCart;
window.updateCartQuantity = updateCartQuantity;
window.removeFromCart = removeFromCart;
window.updateOrderStatus = updateOrderStatus;

// Placeholder functions for product/category management
window.editProduct = async function(id) {
    showToast('Funcionalidade em desenvolvimento', 'info');
    // TODO: Implement product editing
};

window.deleteProduct = async function(id) {
    if (!confirm('Tem certeza que deseja excluir este produto?')) return;

    try {
        showLoading(true);
        await ProdutosAPI.delete(id);
        showToast('Produto excluído com sucesso!');
        loadAdminProdutos();
    } catch (error) {
        showToast(error.message, 'error');
    } finally {
        showLoading(false);
    }
};

window.editCategory = async function(id) {
    showToast('Funcionalidade em desenvolvimento', 'info');
    // TODO: Implement category editing
};

window.deleteCategory = async function(id) {
    if (!confirm('Tem certeza que deseja excluir esta categoria?')) return;

    try {
        showLoading(true);
        await CategoriasAPI.delete(id);
        showToast('Categoria excluída com sucesso!');
        loadAdminCategorias();
    } catch (error) {
        showToast(error.message, 'error');
    } finally {
        showLoading(false);
    }
};
