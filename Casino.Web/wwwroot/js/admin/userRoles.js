// Sdílené pro komponenty admin dashboardu: Bootstrap třída odznaku podle role uživatele.
window.userRoleBadge = role => ({
    Admin: 'text-bg-danger',
    Bookmaker: 'text-bg-warning',
    Customer: 'text-bg-secondary'
})[role] ?? 'text-bg-secondary';
