// Sdílená funkce pro volání API. Načítá se v _Layout.cshtml, takže je dostupná na každé stránce.
//
// Nikdy nevyhazuje výjimku – vždy vrátí objekt:
//   { ok: true,  status, data }                         – úspěch (data = JSON, text, nebo null u 204)
//   { ok: false, status, error: { message, errors } }   – chyba (HTTP chyba, výpadek sítě, …)
//   { ok: false, aborted: true, error: { message } }    – požadavek byl zrušen přes AbortController
//
// error.message je text pro uživatele (česky). error.errors jsou validační chyby po polích
// z ASP.NET ProblemDetails, např. { pageSize: ["Velikost stránky musí být 1–100."] }, jinak {}.
//
// Příklady:
//   const result = await request('/users/page/20/1?role=Admin');
//   if (!result.ok) { if (!result.aborted) showError(result.error.message); return; }
//   use(result.data);
//
//   await request('/users/123', { method: 'PUT', body: { isBlocked: true } });   // body se pošle jako JSON
//   (u jiných metod než GET se automaticky přidá antiforgery token z <meta name="csrf-token">)
window.request = async (url, { method = 'GET', body, headers = {}, signal } = {}) => {
    const defaultMessages = {
        400: 'Neplatný požadavek.',
        401: 'Nejste přihlášen.',
        403: 'K této akci nemáte oprávnění.',
        404: 'Požadovaný záznam nebyl nalezen.',
        409: 'Záznam byl mezitím změněn. Načtěte stránku znovu.',
        500: 'Na serveru nastala chyba. Zkuste to prosím později.'
    };

    const init = {
        method,
        signal,
        headers: { Accept: 'application/json', ...headers }
    };

    // Měnící požadavky nesou antiforgery token (ASP.NET [ValidateAntiForgeryToken]); token je v <meta> z _Layout.
    if (!['GET', 'HEAD'].includes(method.toUpperCase())) {
        const token = document.querySelector('meta[name="csrf-token"]')?.content;
        if (token) init.headers['X-CSRF-TOKEN'] = token;
    }

    if (body !== undefined) {
        const isRaw = body instanceof FormData || body instanceof URLSearchParams || typeof body === 'string';
        init.body = isRaw ? body : JSON.stringify(body);
        if (!isRaw) init.headers['Content-Type'] = 'application/json';
    }

    let response;
    try {
        response = await fetch(url, init);
    } catch (error) {
        if (error.name === 'AbortError') {
            return { ok: false, aborted: true, status: 0, error: { message: 'Požadavek byl zrušen.', errors: {} } };
        }
        console.error('[request]', method, url, error);
        return { ok: false, status: 0, error: { message: 'Server není dostupný. Zkontrolujte připojení.', errors: {} } };
    }

    // Cookie autentizace při chybějícím přihlášení / oprávnění nevrací 401/403, ale přesměruje na /login.
    // fetch přesměrování sám následuje, takže to poznáme podle výsledné URL.
    if (response.redirected && new URL(response.url).pathname.toLowerCase() === '/login') {
        return { ok: false, status: 401, error: { message: 'Přihlášení vypršelo nebo k této akci nemáte oprávnění.', errors: {} } };
    }

    const data = await readBody(response);

    if (response.ok) {
        return { ok: true, status: response.status, data };
    }

    const error = toError(response.status, data);
    console.error('[request]', method, url, response.status, data);
    return { ok: false, status: response.status, error };

    async function readBody(res) {
        if (res.status === 204) return null;
        const contentType = res.headers.get('Content-Type') ?? '';
        try {
            return contentType.includes('json') ? await res.json() : await res.text();
        } catch {
            return null; // prázdné nebo poškozené tělo odpovědi
        }
    }

    // ASP.NET vrací chyby jako ProblemDetails: { title, detail, status, errors: { pole: [zprávy] } }.
    function toError(status, payload) {
        const errors = payload && typeof payload === 'object' && payload.errors ? payload.errors : {};
        const validationMessages = Object.values(errors).flat();

        const message =
            validationMessages.length ? validationMessages.join(' ') :
            payload?.detail ?? (typeof payload === 'string' && payload.trim() && payload.length < 300 ? payload : null) ??
            defaultMessages[status] ?? (status >= 500 ? defaultMessages[500] : `Požadavek selhal (HTTP ${status}).`);

        return { message, errors };
    }
};

