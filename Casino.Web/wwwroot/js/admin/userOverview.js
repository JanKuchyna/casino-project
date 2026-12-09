// Komponenta UserOverview admin dashboardu (Views/Home/Dashboard/Admin/_UserOverview.cshtml).
// Použití: userOverview.show({ name, email, login, role, roleBadge }), userOverview.hide(),
// userOverview.onHide(callback) – zavolá se při zavření panelu (křížek, Esc).
window.userOverview = (() => {
    const panel = document.getElementById('user-overview');
    if (!panel) return null;

    const field = name => panel.querySelector(`[data-field="${name}"]`);
    const hideListeners = [];

    function initials(name) {
        return name.split(' ').filter(Boolean).map(p => p[0]).join('').slice(0, 2).toUpperCase();
    }

    function show(user) {
        field('name').textContent = user.name;
        field('email').textContent = user.email;
        field('login').textContent = user.login;
        field('role').textContent = user.role;
        field('role').className = 'badge ' + (user.roleBadge ?? 'text-bg-secondary');
        field('initials').textContent = initials(user.name);
        panel.classList.remove('d-none');
    }

    function hide() {
        if (panel.classList.contains('d-none')) return;
        panel.classList.add('d-none');
        hideListeners.forEach(fn => fn());
    }

    panel.querySelector('[data-user-overview-close]').addEventListener('click', hide);
    document.addEventListener('keydown', e => { if (e.key === 'Escape') hide(); });

    return {
        show,
        hide,
        isOpen: () => !panel.classList.contains('d-none'),
        onHide: fn => hideListeners.push(fn)
    };
})();
