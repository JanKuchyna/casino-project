// Komponenta UserTable admin dashboardu (Views/Home/Dashboard/Admin/_UserTable.cshtml).
// Načítá uživatele z GET /users/page/{pageSize}/{pageNumber}?globalFilter=&name=&email=&role=
// a vykresluje tabulku + stránkování. Filtry a stránka se ukládají do URL (jde je sdílet / obnovit stránku).
//
// Použití: userTable.onSelect(user => ...) – user je položka z API ({ id, firstName, lastName, email,
// role, isBlocked }), nebo null, když uživatel klikne znovu na vybraný řádek.
// userTable.clearSelection() zruší výběr, userTable.select(id) označí řádek (bez události onSelect),
// userTable.reload() znovu načte aktuální stránku, userTable.onAdd(() => …) = klik na „Přidat uživatele“.
// Vyžaduje ~/js/admin/userRoles.js, ~/js/shared/request.js a ~/js/shared/notify.js (oba načtené v _Layout).
window.userTable = (() => {
    const root = document.getElementById('user-table');
    if (!root) return null;

    const endpoint = root.dataset.endpoint;
    const form = document.getElementById('users-filter');
    const tbody = root.querySelector('#users-table tbody');
    const pagination = root.querySelector('[data-users-pagination]');
    const summary = root.querySelector('[data-users-summary]');
    const totalBadge = root.querySelector('[data-users-total]');
    const pageSizeSelect = root.querySelector('#users-page-size');

    const selectListeners = [];
    const addListeners = [];
    let selectedId = null;
    let page = Math.max(1, parseInt(new URLSearchParams(location.search).get('page')) || 1);
    let pendingRequest = null; // AbortController běžícího požadavku
    let debounceTimer = null;

    // ---------- Data ----------

    // Vyplněné filtry z formuláře (včetně polí v hlavičce tabulky, která jsou k němu připojená přes form="").
    function filterParams() {
        const params = new URLSearchParams();
        for (const [key, value] of new FormData(form)) {
            if (key !== 'pageSize' && value.trim() !== '') params.set(key, value.trim());
        }
        return params;
    }

    async function load() {
        const pageSize = pageSizeSelect.value;
        const params = filterParams();

        pendingRequest?.abort(); // starší odpověď (např. při rychlém psaní) se zahodí
        pendingRequest = new AbortController();
        showMessage('Načítám…');

        const result = await request(`${endpoint}/${pageSize}/${page}?${params}`, { signal: pendingRequest.signal });
        if (!result.ok) {
            if (!result.aborted) {
                notify.error(`Uživatele se nepodařilo načíst. ${result.error.message}`); // popup s důvodem
                showMessage('Uživatele se nepodařilo načíst.', 'text-danger');           // a stav v tabulce
            }
            return;
        }
        const data = result.data;

        // Stránka mimo rozsah (např. stará URL): API vrátí prázdná data + počet stránek → skočíme na poslední.
        if (data.items.length === 0 && data.totalPages > 0 && page > data.totalPages) {
            page = data.totalPages;
            return load();
        }

        render(data);

        params.set('pageSize', pageSize);
        params.set('page', page);
        history.replaceState(null, '', `${location.pathname}?${params}`);
    }

    function goTo(pageNumber) {
        page = pageNumber;
        load();
    }

    function reloadFromFirstPage() {
        clearTimeout(debounceTimer);
        goTo(1);
    }

    // ---------- Vykreslení ----------

    function showMessage(text, className = 'text-muted') {
        const td = document.createElement('td');
        td.colSpan = 3;
        td.className = `text-center py-4 ${className}`;
        td.textContent = text;
        const tr = document.createElement('tr');
        tr.append(td);
        tbody.replaceChildren(tr);
    }

    function render(data) {
        totalBadge.textContent = data.totalCount;

        if (data.items.length === 0) {
            showMessage('Žádní uživatelé neodpovídají filtru.');
        } else {
            tbody.replaceChildren(...data.items.map(createRow));
        }

        const from = data.items.length ? (data.pageNumber - 1) * data.pageSize + 1 : 0;
        const to = data.items.length ? from + data.items.length - 1 : 0;
        summary.textContent = `Zobrazeno ${from}–${to} z ${data.totalCount}`;

        renderPagination(data.pageNumber, data.totalPages);
    }

    function createRow(user) {
        const tr = document.createElement('tr');
        tr.tabIndex = 0;
        tr.setAttribute('role', 'button');
        tr.dataset.id = user.id;
        tr.classList.toggle('table-active', user.id === selectedId);

        const nameCell = document.createElement('td');
        nameCell.textContent = `${user.firstName} ${user.lastName}`;
        if (user.isBlocked) {
            const blocked = document.createElement('span');
            blocked.className = 'badge text-bg-dark ms-2';
            blocked.textContent = 'Blokován';
            nameCell.append(blocked);
        }

        const emailCell = document.createElement('td');
        emailCell.textContent = user.email;

        const roleCell = document.createElement('td');
        const badge = document.createElement('span');
        badge.className = `badge ${userRoleBadge(user.role)}`;
        badge.textContent = user.role;
        roleCell.append(badge);

        tr.append(nameCell, emailCell, roleCell);

        tr.addEventListener('click', () => toggle(user, tr));
        tr.addEventListener('keydown', e => {
            if (e.key === 'Enter' || e.key === ' ') {
                e.preventDefault(); // mezerník by jinak posunul stránku
                toggle(user, tr);
            }
        });
        return tr;
    }

    // « 1 … 4 5 [6] 7 8 … 20 »
    function renderPagination(current, total) {
        pagination.replaceChildren();
        if (total <= 1) return;

        const addItem = (label, { target, disabled = false, active = false, ariaLabel } = {}) => {
            const li = document.createElement('li');
            li.className = 'page-item' + (disabled ? ' disabled' : '') + (active ? ' active' : '');

            const button = document.createElement(target ? 'button' : 'span');
            button.className = 'page-link';
            button.textContent = label;
            if (ariaLabel) button.setAttribute('aria-label', ariaLabel);
            if (active) button.setAttribute('aria-current', 'page');
            if (target) {
                button.type = 'button';
                button.disabled = disabled;
                if (!disabled && !active) button.addEventListener('click', () => goTo(target));
            }

            li.append(button);
            pagination.append(li);
        };

        addItem('«', { target: Math.max(1, current - 1), disabled: current === 1, ariaLabel: 'Předchozí stránka' });

        const pages = new Set([1, total]);
        for (let p = current - 2; p <= current + 2; p++) {
            if (p >= 1 && p <= total) pages.add(p);
        }

        let previous = 0;
        for (const p of [...pages].sort((a, b) => a - b)) {
            if (p - previous > 1) addItem('…', { disabled: true });
            addItem(String(p), { target: p, active: p === current, ariaLabel: `Stránka ${p}` });
            previous = p;
        }

        addItem('»', { target: Math.min(total, current + 1), disabled: current === total, ariaLabel: 'Další stránka' });
    }

    // ---------- Výběr řádku ----------

    function setActiveRow(row) {
        tbody.querySelector('tr.table-active')?.classList.remove('table-active');
        row?.classList.add('table-active');
    }

    function toggle(user, row) {
        const deselect = user.id === selectedId;
        selectedId = deselect ? null : user.id;
        setActiveRow(deselect ? null : row);
        selectListeners.forEach(fn => fn(deselect ? null : user));
    }

    // ---------- Události filtrů ----------

    form.addEventListener('submit', e => {
        e.preventDefault();
        reloadFromFirstPage();
    });

    // Pole v hlavičce tabulky nejsou uvnitř <form> (jsou k němu připojená atributem form=""),
    // proto posloucháme na celé komponentě a kontrolujeme e.target.form.
    root.addEventListener('input', e => {
        if (e.target.form !== form || e.target.type !== 'search') return;
        clearTimeout(debounceTimer);
        debounceTimer = setTimeout(reloadFromFirstPage, 300); // filtruje se až po pauze v psaní
    });

    root.addEventListener('change', e => {
        if (e.target.form === form && e.target.tagName === 'SELECT') reloadFromFirstPage();
    });

    root.querySelector('[data-users-add]').addEventListener('click', () => addListeners.forEach(fn => fn()));

    load();

    return {
        onSelect: fn => selectListeners.push(fn),
        onAdd: fn => addListeners.push(fn),
        // Označí řádek podle id (např. nově vytvořeného uživatele); projeví se při dalším vykreslení.
        select: id => {
            selectedId = id;
            setActiveRow(tbody.querySelector(`tr[data-id="${CSS.escape(id)}"]`));
        },
        clearSelection: () => {
            selectedId = null;
            setActiveRow(null);
        },
        reload: load
    };
})();
