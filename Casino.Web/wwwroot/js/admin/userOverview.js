// Komponenta UserOverview admin dashboardu (Views/Home/Dashboard/Admin/_UserOverview.cshtml).
// Použití: userOverview.show(user) – user je položka z API /users/page ({ firstName, lastName, email,
// role, isBlocked }), userOverview.hide(), userOverview.onHide(callback) – zavolá se při zavření panelu.
// Vyžaduje ~/js/admin/userRoles.js.
window.userOverview = (() => {
    const panel = document.getElementById('user-overview');
    if (!panel) return null;

    const field = name => panel.querySelector(`[data-field="${name}"]`);
    const hideListeners = [];

    function show(user) {
        field('name').textContent = `${user.firstName} ${user.lastName}`;
        field('initials').textContent = `${user.firstName[0] ?? ''}${user.lastName[0] ?? ''}`.toUpperCase();
        field('email').textContent = user.email;
        field('role').textContent = user.role;
        field('role').className = `badge ${userRoleBadge(user.role)}`;
        field('status').textContent = user.isBlocked ? 'Blokován' : 'Aktivní';
        field('status').className = `badge ${user.isBlocked ? 'text-bg-dark' : 'text-bg-success'}`;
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
