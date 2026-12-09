// Komponenta UserOverview admin dashboardu (Views/Home/Dashboard/Admin/_UserOverview.cshtml).
// Boční panel s detailem uživatele; tlačítkem „Upravit“ se přepne do režimu úprav.
// Stejný formulář slouží i k vytvoření nového uživatele (showCreate).
//
// Použití:
//   userOverview.show(user)   – user je položka z API /users/page ({ id, firstName, lastName, email, role, isBlocked })
//   userOverview.showCreate() – prázdný formulář pro nového uživatele (Customer / Bookmaker / Admin)
//   userOverview.hide()
//   userOverview.onHide(() => …)            – panel se zavřel (křížek, Esc, Zrušit při vytváření)
//   userOverview.onSave((user, changes) => …) – odeslán formulář úprav; changes = { firstName, lastName, email,
//                                               isBlocked, password } (password jen když se mění, jinak null)
//   userOverview.onCreate(newUser => …)       – odeslán formulář nového uživatele; newUser = { firstName, lastName,
//                                               email, password, dateOfBirth ('YYYY-MM-DD'), role }
//   userOverview.onDelete(user => …)          – potvrzené smazání účtu
//   userOverview.showView()                   – vrátí panel z úprav do zobrazení (např. po úspěšném uložení)
//   userOverview.setBusy(true/false)          – zamkne tlačítka během požadavku na server (proti dvojímu odeslání)
//
// Komponenta sama nic neukládá – jen hlásí události, co s nimi udělat, rozhoduje stránka.
// Vyžaduje ~/js/admin/userRoles.js.
window.userOverview = (() => {
    const panel = document.getElementById('user-overview');
    if (!panel) return null;

    const MINIMUM_AGE = 18; // stejná hranice jako AgePolicy na serveru

    const $ = selector => panel.querySelector(selector);
    const field = name => $(`[data-field="${name}"]`);

    const viewMode = $('[data-mode="view"]');
    const editMode = $('[data-mode="edit"]');
    const title = $('[data-overview-title]');
    const editButton = $('[data-overview-edit]');
    const editActions = $('[data-overview-edit-actions]'); // Uložit / Zrušit v hlavičce
    const saveButton = $('[data-overview-edit-actions] [type="submit"]');
    const form = $('#user-edit-form');
    const inputs = {
        role: $('#user-edit-role'),
        firstName: $('#user-edit-first-name'),
        lastName: $('#user-edit-last-name'),
        email: $('#user-edit-email'),
        dateOfBirth: $('#user-edit-date-of-birth'),
        password: $('#user-edit-password'),
        passwordConfirm: $('#user-edit-password-confirm'),
        isBlocked: $('#user-edit-blocked')
    };
    const adminHint = $('[data-admin-hint]');
    const deleteStart = $('[data-delete-start]');
    const deleteConfirm = $('[data-delete-confirm]');

    const listeners = { hide: [], save: [], create: [], delete: [] };
    const emit = (event, ...args) => listeners[event].forEach(fn => fn(...args));

    let user = null;
    let mode = 'view'; // 'view' | 'edit' | 'create'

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
        mode = 'view';
        editMode.classList.add('d-none');
        viewMode.classList.remove('d-none');
        // Admin účty nejde z panelu upravovat, smazat ani zablokovat.
        const isAdmin = user?.role === 'Admin';
        editButton.classList.toggle('d-none', isAdmin);
        adminHint.hidden = !isAdmin;
        editActions.classList.add('d-none');
        title.textContent = 'Detail uživatele';
    }

    function showEdit() {
        if (user.role === 'Admin') return; // pojistka – tlačítko Upravit je u admina skryté
        openForm('edit');
    }

    function showCreate() {
        user = null;
        openForm('create');
    }

    // Zrušit: u úprav zpět na detail, u nového uživatele není kam se vrátit → zavřít panel.
    function cancel() {
        mode === 'create' ? hide() : showView();
    }

    // Společný formulář pro úpravu i vytvoření.
    function openForm(formMode) {
        mode = formMode;
        const isCreate = formMode === 'create';

        form.reset();
        form.classList.remove('was-validated');

        // Prvky jen pro jeden z režimů. Skrytý fieldset se zároveň zakáže,
        // aby jeho povinná pole neblokovala validaci formuláře.
        panel.querySelectorAll('[data-only]').forEach(el => {
            const visible = el.dataset.only === formMode;
            el.hidden = !visible;
            if (el.tagName === 'FIELDSET') el.disabled = !visible;
        });
        inputs.password.required = isCreate; // u úprav je heslo nepovinné (prázdné = nemění se)

        if (isCreate) {
            inputs.dateOfBirth.max = latestAdultBirthDate();
        } else {
            inputs.firstName.value = user.firstName;
            inputs.lastName.value = user.lastName;
            inputs.email.value = user.email;
            inputs.isBlocked.checked = user.isBlocked;
            field('delete-name').textContent = `${user.firstName} ${user.lastName}`;
            setDeleteConfirm(false);
        }

        viewMode.classList.add('d-none');
        editMode.classList.remove('d-none');
        editButton.classList.add('d-none');
        adminHint.hidden = true;
        editActions.classList.remove('d-none');
        title.textContent = isCreate ? 'Nový uživatel' : 'Úprava uživatele';
        saveButton.textContent = saveLabel();
        panel.classList.remove('d-none');

        // preventScroll: fokus nemá posouvat stránku (panel je vedle tabulky, ne pod ní).
        (isCreate ? inputs.role : inputs.firstName).focus({ preventScroll: true });
    }

    const saveLabel = () => (mode === 'create' ? 'Vytvořit' : 'Uložit');

    // Nejpozdější datum narození, se kterým je člověk dnes plnoletý (YYYY-MM-DD v místním čase).
    function latestAdultBirthDate() {
        const date = new Date();
        date.setFullYear(date.getFullYear() - MINIMUM_AGE);
        const pad = n => String(n).padStart(2, '0');
        return `${date.getFullYear()}-${pad(date.getMonth() + 1)}-${pad(date.getDate())}`;
    }

    // ---------- Formulář ----------

    function validate() {
        const password = inputs.password.value;
        inputs.passwordConfirm.setCustomValidity(
            password && password !== inputs.passwordConfirm.value ? 'Hesla se neshodují.' : '');
        form.classList.add('was-validated'); // Bootstrap zobrazí invalid-feedback u chybných polí
        return form.checkValidity();
    }

    form.addEventListener('submit', e => {
        e.preventDefault();
        if (busy) return;
        if (!validate()) {
            form.querySelector(':invalid')?.focus();
            return;
        }

        const common = {
            firstName: inputs.firstName.value.trim(),
            lastName: inputs.lastName.value.trim(),
            email: inputs.email.value.trim()
        };

        if (mode === 'create') {
            emit('create', {
                ...common,
                password: inputs.password.value,
                dateOfBirth: inputs.dateOfBirth.value,
                role: inputs.role.value
            });
        } else {
            emit('save', user, {
                ...common,
                isBlocked: inputs.isBlocked.checked,
                password: inputs.password.value || null
            });
        }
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

    // ---------- Zámek během požadavku ----------

    let busy = false;

    function setBusy(value) {
        busy = value;
        panel.querySelectorAll('[data-overview-edit-actions] button, [data-delete-zone] button')
            .forEach(button => { button.disabled = value; });
        saveButton.textContent = value ? (mode === 'create' ? 'Vytvářím…' : 'Ukládám…') : saveLabel();
    }

    // ---------- Ovládání ----------

    editButton.addEventListener('click', showEdit);
    $('[data-overview-cancel]').addEventListener('click', cancel);
    $('[data-user-overview-close]').addEventListener('click', hide);

    // Esc ve formuláři = Zrušit, jinak zavřít panel.
    document.addEventListener('keydown', e => {
        if (e.key !== 'Escape' || panel.classList.contains('d-none') || busy) return;
        mode === 'view' ? hide() : cancel();
    });

    return {
        show,
        showCreate,
        hide,
        showView,
        setBusy,
        isOpen: () => !panel.classList.contains('d-none'),
        onHide: fn => listeners.hide.push(fn),
        onSave: fn => listeners.save.push(fn),
        onCreate: fn => listeners.create.push(fn),
        onDelete: fn => listeners.delete.push(fn)
    };
})();
