using Casino.Domain.Models;

namespace Casino.Domain.Interfaces;

// Úpravy a mazání uživatelů (implementace nad ASP.NET Identity v Infrastructure).
// Obchodní pravidla (kdo smí co upravit / smazat) řeší use case v Application, ne tato vrstva.
public interface IUserEditor
{
    // Přepíše jméno, e-mail (= přihlašovací jméno), blokaci a případně heslo. Vše, nebo nic.
    Task<UserOperationResult> UpdateAsync(string id, UserUpdate update, CancellationToken cancellationToken = default);

    // Smaže uživatele včetně peněženky a jejích transakcí.
    Task<UserOperationResult> DeleteAsync(string id, CancellationToken cancellationToken = default);

    // Má uživatel tikety, nebo jako bookmaker spravuje události / tikety? Takového nelze smazat.
    Task<bool> HasRelatedRecordsAsync(string id, CancellationToken cancellationToken = default);
}
