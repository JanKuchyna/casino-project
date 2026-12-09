// Sdílené popup notifikace (Bootstrap toast v pravém dolním rohu). Načítá se v _Layout.cshtml
// za bootstrap.bundle.js, takže je dostupná na každé stránce.
//
// Použití:
//   notify.error('Uživatele se nepodařilo načíst.');
//   notify.success('Uživatel byl zablokován.');
//   notify.info('…');  notify.warning('…');
//
// Typicky s request():
//   const result = await request(url);
//   if (!result.ok && !result.aborted) notify.error(result.error.message);
window.notify = (() => {
    const variants = {
        success: { className: 'text-bg-success', delay: 4000 },
        info:    { className: 'text-bg-primary', delay: 4000 },
        warning: { className: 'text-bg-warning', delay: 6000 },
        error:   { className: 'text-bg-danger',  delay: 8000 } // chyby zůstanou déle, ať je stihne přečíst
    };

    let container = null;

    function getContainer() {
        if (!container) {
            container = document.createElement('div');
            container.className = 'toast-container position-fixed bottom-0 end-0 p-3';
            document.body.append(container);
        }
        return container;
    }

    function show(message, variant = 'info') {
        const { className, delay } = variants[variant] ?? variants.info;
        const isError = variant === 'error';

        const toast = document.createElement('div');
        toast.className = `toast align-items-center border-0 ${className}`;
        // Čtečky obrazovky: chyby se ohlásí hned, ostatní až po dočtení aktuálního textu.
        toast.setAttribute('role', isError ? 'alert' : 'status');
        toast.setAttribute('aria-live', isError ? 'assertive' : 'polite');
        toast.setAttribute('aria-atomic', 'true');

        const body = document.createElement('div');
        body.className = 'toast-body';
        body.textContent = message; // textContent, ne innerHTML – zpráva může pocházet ze serveru

        const close = document.createElement('button');
        close.type = 'button';
        close.className = `btn-close me-2 m-auto${variant === 'warning' ? '' : ' btn-close-white'}`;
        close.setAttribute('data-bs-dismiss', 'toast');
        close.setAttribute('aria-label', 'Zavřít');

        const wrapper = document.createElement('div');
        wrapper.className = 'd-flex';
        wrapper.append(body, close);
        toast.append(wrapper);

        getContainer().append(toast);
        toast.addEventListener('hidden.bs.toast', () => toast.remove());
        bootstrap.Toast.getOrCreateInstance(toast, { delay }).show();
    }

    return {
        show,
        success: message => show(message, 'success'),
        info: message => show(message, 'info'),
        warning: message => show(message, 'warning'),
        error: message => show(message, 'error')
    };
})();
