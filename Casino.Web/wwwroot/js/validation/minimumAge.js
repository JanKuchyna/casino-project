// Klientská část vlastního validačního atributu [MinimumAge] (Casino.Web/Validation/MinimumAgeAttribute.cs).
// Načítá se v _ValidationScriptsPartial.cshtml za jQuery Validation. Žádné volání serveru – jen kontrola
// data narození v prohlížeči před odesláním; stejné pravidlo pak znovu ověří server.
$.validator.addMethod('minimumage', function (value, element, age) {
    if (!value) return true; // prázdné pole řeší [Required]

    const born = new Date(value + 'T00:00:00'); // <input type="date"> dává YYYY-MM-DD
    if (isNaN(born)) return true;              // neplatný formát nahlásí server

    const latestAllowed = new Date();
    latestAllowed.setHours(0, 0, 0, 0);
    latestAllowed.setFullYear(latestAllowed.getFullYear() - Number(age));
    return born <= latestAllowed;
});

$.validator.unobtrusive.adapters.addSingleVal('minimumage', 'age');
