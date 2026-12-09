// Komponenta UserOverview admin dashboardu (Views/Home/Dashboard/Admin/_UserOverview.cshtml).
// Boční panel s detailem uživatele; tlačítkem „Upravit“ se přepne do režimu úprav.
//
// Použití:
//   userOverview.show(user)   – user je položka z API /users/page ({ id, firstName, lastName, email, role, isBlocked })
//   userOverview.hide()
//   userOverview.onHide(() => …)            – panel se zavřel (křížek, Esc)
//   userOverview.onSave((user, changes) => …) – odeslán formulář úprav; changes = { firstName, lastName, email,
//                                               isBlocked, password } (password jen když se mění, jinak null)
//   userOverview.onDelete(user => …)          – potvrzené smazání účtu
//   userOverview.showView()                   – vrátí panel z úprav do zobrazení (např. po úspěšném uložení)
//
// Komponenta sama nic neukládá – jen hlásí události, co s nimi udělat, rozhoduje stránka.
// Vyžaduje ~/js/admin/userRoles.js.
window.userOverview = (() => {
    const panel = document.getElementById('user-overview');
    if (!panel) return null;

    const $ = selector => panel.querySelector(selector);
    const field = name => $(`[data-field="${name}"]`);

    const viewMode = $('[data-mode="view"]');
    const editMode = $('[data-mode="edit"]');
    const title = $('[data-overview-title]');
    const editButton = $('[data-overview-edit]');
    const editActions = $('[data-overview-edit-actions]'); // Uložit / Zrušit v hlavičce
    const form = $('#user-edit-form');
    const inputs = {
        firstName: $('#user-edit-first-name'),
        lastName: $('#user-edit-last-name'),
        email: $('#user-edit-email'),
        password: $('#user-edit-password'),
        passwordConfirm: $('#user-edit-password-confirm'),
        isBlocked: $('#user-edit-blocked')
    };
    const adminHint = $('[data-admin-hint]');
    const deleteStart = $('[data-delete-start]');
    const deleteConfirm = $('[data-delete-confirm]');

    const listeners = { hide: [], save: [], delete: [] };
    const emit = (event, ...args) => listeners[event].forEach(fn => fn(...args));

    let user = null;

    // ---------- Zobrazení ----------

    function show(selectedUser) {
        user = selectedUser;
        field('name').textContent = `${user.firstName} ${user.lastName}`;
        field('initials').textContent = `${user.firstName[0] ?? ''}${user.lastName[0] ?? ''}`.toUpperCase();
        field('email').textContent = user.email;
        field('role').textContent = user.role;
        field('role').className = `badge ${userRoleBadge(user.role)}`;
        field('status').textContent = user.isBlocked ? 'Blokován' : 'Aktivní';
        field('status').className = `badge ${user.isBlocked ? 'text-bg-dark' : 'text-bg-success'}`;

        showView(); // jiný uživatel → vždy začínáme v režimu zobrazení
        panel.classList.remove('d-none');
    }

    function hide() {
        if (panel.classList.contains('d-none')) return;
        panel.classList.add('d-none');
        emit('hide');
    }

    // ---------- Přepínání režimů ----------

    function showView() {
        editMode.classList.add('d-none');
        viewMode.classList.remove('d-none');
        // Admin účet (v systému je jen jeden – ten přihlášený) nejde upravovat, smazat ani zablokovat.
        const isAdmin = user?.role === 'Admin';
        editButton.classList.toggle('d-none', isAdmin);
        adminHint.hidden = !isAdmin;
        editActions.classList.add('d-none');
        title.textContent = 'Detail uživatele';
    }

    function showEdit() {
        if (user.role === 'Admin') return; // pojistka – tlačítko Upravit je u admina skryté
        fillForm();
        viewMode.classList.add('d-none');
        editMode.classList.remove('d-none');
        editButton.classList.add('d-none');
        editActions.classList.remove('d-none');
        title.textContent = 'Úprava uživatele';
        inputs.firstName.focus();
    }

    const isEditing = () => !editMode.classList.contains('d-none');

    function fillForm() {
        form.reset();
        form.classList.remove('was-validated');
        inputs.firstName.value = user.firstName;
        inputs.lastName.value = user.lastName;
        inputs.email.value = user.email;
        inputs.isBlocked.checked = user.isBlocked;

        field('delete-name').textContent = `${user.firstName} ${user.lastName}`;
        setDeleteConfirm(false);
    }

    // ---------- Formulář úprav ----------

    function validate() {
        const password = inputs.password.value;
        inputs.passwordConfirm.setCustomValidity(
            password && password !== inputs.passwordConfirm.value ? 'Hesla se neshodují.' : '');
        form.classList.add('was-validated'); // Bootstrap zobrazí invalid-feedback u chybných polí
        return form.checkValidity();
    }

    form.addEventListener('submit', e => {
        e.preventDefault();
        if (!validate()) {
            form.querySelector(':invalid')?.focus();
            return;
        }

        emit('save', user, {
            firstName: inputs.firstName.value.trim(),
            lastName: inputs.lastName.value.trim(),
            email: inputs.email.value.trim(),
            isBlocked: inputs.isBlocked.checked,
            password: inputs.password.value || null
        });
    });

    // Po první chybě kontrolujeme shodu hesel průběžně při psaní.
    [inputs.password, inputs.passwordConfirm].forEach(input =>
        input.addEventListener('input', () => {
            if (form.classList.contains('was-validated')) validate();
        }));

    // ---------- Smazání (dvoukrokové) ----------

    function setDeleteConfirm(visible) {
        deleteConfirm.classList.toggle('d-none', !visible);
        deleteStart.classList.toggle('d-none', visible);
        if (visible) $('[data-delete-no]').focus();
    }

    deleteStart.addEventListener('click', () => setDeleteConfirm(true));
    $('[data-delete-no]').addEventListener('click', () => setDeleteConfirm(false));
    $('[data-delete-yes]').addEventListener('click', () => {
        setDeleteConfirm(false);
        emit('delete', user);
    });

    // ---------- Ovládání ----------

    editButton.addEventListener('click', showEdit);
    $('[data-overview-cancel]').addEventListener('click', showView);
    $('[data-user-overview-close]').addEventListener('click', hide);

    // Esc v úpravách = zrušit úpravy, jinak zavřít panel.
    document.addEventListener('keydown', e => {
        if (e.key !== 'Escape' || panel.classList.contains('d-none')) return;
        isEditing() ? showView() : hide();
    });

    return {
        show,
        hide,
        showView,
        isOpen: () => !panel.classList.contains('d-none'),
        onHide: fn => listeners.hide.push(fn),
        onSave: fn => listeners.save.push(fn),
        onDelete: fn => listeners.delete.push(fn)
    };
})();
