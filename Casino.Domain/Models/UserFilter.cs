using Casino.Domain.Enums;

namespace Casino.Domain.Models;

// Filtr seznamu uživatelů. Prázdné (null) hodnoty se ignorují, textové filtry hledají podřetězec.
public record UserFilter(
    string? GlobalFilter = null,
    string? Name = null,
    string? Email = null,
    UserRole? Role = null);
