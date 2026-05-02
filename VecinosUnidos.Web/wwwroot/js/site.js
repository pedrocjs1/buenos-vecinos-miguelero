// ============================================================
// site.js — helpers compartidos
// ============================================================

const TOKEN_KEY = 'vu_token';
const USER_KEY = 'vu_user';

const Estado = { 1: 'Pendiente', 2: 'Aceptada', 3: 'Atendida', 4: 'Cancelada' };
const EstadoBadge = { 1: 'bg-warning text-dark', 2: 'bg-info text-dark', 3: 'bg-success', 4: 'bg-secondary' };
const Rol = { 1: 'Voluntario', 2: 'Solicitante' };

// ---------- Auth state ----------
function getToken() { return localStorage.getItem(TOKEN_KEY); }
function getUser() {
    const raw = localStorage.getItem(USER_KEY);
    return raw ? JSON.parse(raw) : null;
}
function setAuth(authResponse) {
    localStorage.setItem(TOKEN_KEY, authResponse.token);
    localStorage.setItem(USER_KEY, JSON.stringify({
        usuarioId: authResponse.usuarioId,
        nombre: authResponse.nombre,
        email: authResponse.email,
        rol: authResponse.rol,
        expiraEn: authResponse.expiraEn
    }));
}
function clearAuth() {
    localStorage.removeItem(TOKEN_KEY);
    localStorage.removeItem(USER_KEY);
}
function isAuthenticated() {
    const token = getToken();
    const user = getUser();
    if (!token || !user) return false;
    if (user.expiraEn && new Date(user.expiraEn) < new Date()) {
        clearAuth();
        return false;
    }
    return true;
}

// ---------- Fetch helper ----------
async function api(path, options = {}) {
    const baseUrl = window.API_BASE_URL || 'http://localhost:5000/api';
    const url = path.startsWith('http') ? path : `${baseUrl}${path}`;
    const headers = { 'Content-Type': 'application/json', ...(options.headers || {}) };
    const token = getToken();
    if (token) headers['Authorization'] = `Bearer ${token}`;

    const resp = await fetch(url, { ...options, headers });

    if (resp.status === 401) {
        clearAuth();
        showAlert('Tu sesión expiró. Iniciá sesión de nuevo.', 'warning');
        setTimeout(() => window.location.href = '/Auth/Login', 1500);
        throw new Error('No autorizado');
    }

    if (resp.status === 204) return null;

    let payload = null;
    try { payload = await resp.json(); } catch (_) { /* ignore */ }

    if (!resp.ok) {
        const msg = (payload && (payload.detail || payload.title)) || `Error ${resp.status}`;
        throw new Error(msg);
    }
    return payload;
}

// ---------- UI helpers ----------
function showAlert(message, type = 'info') {
    const container = document.getElementById('alertContainer');
    if (!container) { alert(message); return; }
    const alert = document.createElement('div');
    alert.className = `alert alert-${type} alert-dismissible fade show`;
    alert.innerHTML = `${message}<button type="button" class="btn-close" data-bs-dismiss="alert"></button>`;
    container.prepend(alert);
    setTimeout(() => alert.remove(), 6000);
}

function requireAuth() {
    if (!isAuthenticated()) {
        window.location.href = '/Auth/Login';
        return false;
    }
    return true;
}

function applyAuthVisibility() {
    const authed = isAuthenticated();
    document.querySelectorAll('.auth-only').forEach(el => el.classList.toggle('d-none', !authed));
    document.querySelectorAll('.guest-only').forEach(el => el.classList.toggle('d-none', authed));
    if (authed) {
        const user = getUser();
        const nameEl = document.getElementById('navUserName');
        if (nameEl && user) nameEl.textContent = user.nombre;
    }
}

function logout() {
    clearAuth();
    window.location.href = '/Auth/Login';
}

document.addEventListener('DOMContentLoaded', () => {
    applyAuthVisibility();
    const btn = document.getElementById('btnLogout');
    if (btn) btn.addEventListener('click', logout);
});

// expose globally
window.VU = { api, getToken, getUser, setAuth, clearAuth, isAuthenticated, requireAuth, showAlert, logout, Estado, EstadoBadge, Rol };
