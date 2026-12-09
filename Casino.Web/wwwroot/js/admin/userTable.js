// Komponenta UserTable admin dashboardu (Views/Home/Dashboard/Admin/_UserTable.cshtml).
// Použití: userTable.onSelect(user => ...) – user jsou data řádku ({ name, email, login, role, roleBadge }),
// nebo null, když uživatel klikne znovu na už vybraný řádek. userTable.clearSelection() zruší výběr.
window.userTable = (() => {
    const table = document.getElementById('users-table');
    if (!table) return null;

    const selectListeners = [];
    let selected = null;

    function setSelected(row) {
        selected?.classList.remove('table-active');
        row?.classList.add('table-active');
        selected = row;
    }

    function toggle(row) {
        setSelected(row === selected ? null : row);
        const user = selected ? { ...selected.dataset } : null;
        selectListeners.forEach(fn => fn(user));
    }

    table.querySelectorAll('tbody tr').forEach(row => {
        row.addEventListener('click', () => toggle(row));
        row.addEventListener('keydown', e => {
            if (e.key === 'Enter' || e.key === ' ') {
                e.preventDefault();
                toggle(row);
            }
        });
    });

    return {
        onSelect: fn => selectListeners.push(fn),
        clearSelection: () => setSelected(null)
    };
})();
