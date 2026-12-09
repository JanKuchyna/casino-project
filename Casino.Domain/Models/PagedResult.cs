namespace Casino.Domain.Models;

// Jedna stránka výsledků. Pokud je PageNumber mimo rozsah, Items je prázdné, ale TotalPages/TotalCount jsou vyplněné.
public record PagedResult<T>(
    IReadOnlyList<T> Items,
    int PageNumber,
    int PageSize,
    int TotalCount,
    int TotalPages);
