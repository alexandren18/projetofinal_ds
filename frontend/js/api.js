// API Configuration
const API_BASE_URL = 'http://localhost:5000/api';

// Token management
const getToken = () => localStorage.getItem('token');
const setToken = (token) => localStorage.setItem('token', token);
const removeToken = () => localStorage.removeItem('token');

// Get current user from token
const getCurrentUser = () => {
    const token = getToken();
    if (!token) return null;

    try {
        const payload = JSON.parse(atob(token.split('.')[1]));

        // Map role name to number
        const roleMap = {
            'Cliente': 1,
            'Atendente': 2,
            'Gerente': 3
        };

        return {
            id: payload.nameid,
            nome: payload.unique_name || payload.email.split('@')[0],
            email: payload.email,
            tipoUsuario: roleMap[payload.role] || parseInt(payload.role) || 1
        };
    } catch (e) {
        return null;
    }
};

// Generic HTTP request function
async function apiRequest(endpoint, options = {}) {
    const token = getToken();

    const headers = {
        'Content-Type': 'application/json',
        ...options.headers
    };

    if (token) {
        headers['Authorization'] = `Bearer ${token}`;
    }

    const config = {
        ...options,
        headers
    };

    try {
        const response = await fetch(`${API_BASE_URL}${endpoint}`, config);

        if (!response.ok) {
            const error = await response.json().catch(() => ({ message: 'Erro desconhecido' }));
            throw new Error(error.message || `Erro: ${response.status}`);
        }

        // Handle empty responses (204 No Content)
        if (response.status === 204) {
            return null;
        }

        return await response.json();
    } catch (error) {
        console.error('API Error:', error);
        throw error;
    }
}

// Auth API
const AuthAPI = {
    async login(email, senha) {
        const response = await apiRequest('/Auth/login', {
            method: 'POST',
            body: JSON.stringify({ email, senha })
        });

        if (response.token) {
            setToken(response.token);
        }

        return response;
    },

    async register(data) {
        const response = await apiRequest('/Auth/register', {
            method: 'POST',
            body: JSON.stringify(data)
        });
        return response;
    },

    logout() {
        removeToken();
        localStorage.removeItem('cart');
    }
};

// Produtos API
const ProdutosAPI = {
    async getAll() {
        return await apiRequest('/Produtos');
    },

    async getById(id) {
        return await apiRequest(`/Produtos/${id}`);
    },

    async getByCategoria(categoriaId) {
        return await apiRequest(`/Produtos/categoria/${categoriaId}`);
    },

    async create(data) {
        return await apiRequest('/Produtos', {
            method: 'POST',
            body: JSON.stringify(data)
        });
    },

    async update(id, data) {
        return await apiRequest(`/Produtos/${id}`, {
            method: 'PUT',
            body: JSON.stringify(data)
        });
    },

    async delete(id) {
        return await apiRequest(`/Produtos/${id}`, {
            method: 'DELETE'
        });
    }
};

// Categorias API
const CategoriasAPI = {
    async getAll() {
        return await apiRequest('/Categorias');
    },

    async getById(id) {
        return await apiRequest(`/Categorias/${id}`);
    },

    async create(data) {
        return await apiRequest('/Categorias', {
            method: 'POST',
            body: JSON.stringify(data)
        });
    },

    async update(id, data) {
        return await apiRequest(`/Categorias/${id}`, {
            method: 'PUT',
            body: JSON.stringify(data)
        });
    },

    async delete(id) {
        return await apiRequest(`/Categorias/${id}`, {
            method: 'DELETE'
        });
    }
};

// Pedidos API
const PedidosAPI = {
    async getAll() {
        return await apiRequest('/Pedidos');
    },

    async getById(id) {
        return await apiRequest(`/Pedidos/${id}`);
    },

    async getMeusPedidos() {
        return await apiRequest('/Pedidos/meus-pedidos');
    },

    async create(data) {
        return await apiRequest('/Pedidos', {
            method: 'POST',
            body: JSON.stringify(data)
        });
    },

    async updateStatus(id, status) {
        return await apiRequest(`/Pedidos/${id}/status`, {
            method: 'PATCH',
            body: JSON.stringify({ status })
        });
    },

    async aplicarDesconto(id, desconto) {
        return await apiRequest(`/Pedidos/${id}/desconto`, {
            method: 'PATCH',
            body: JSON.stringify({ desconto })
        });
    },

    async cancelar(id) {
        return await apiRequest(`/Pedidos/${id}/cancelar`, {
            method: 'PATCH'
        });
    }
};

// Usuarios API
const UsuariosAPI = {
    async getAll() {
        return await apiRequest('/Usuarios');
    },

    async getById(id) {
        return await apiRequest(`/Usuarios/${id}`);
    },

    async update(id, data) {
        return await apiRequest(`/Usuarios/${id}`, {
            method: 'PUT',
            body: JSON.stringify(data)
        });
    },

    async delete(id) {
        return await apiRequest(`/Usuarios/${id}`, {
            method: 'DELETE'
        });
    }
};

// Make helper functions globally accessible
window.getCurrentUser = getCurrentUser;
window.getToken = getToken;
