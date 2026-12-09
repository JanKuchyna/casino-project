namespace Casino.Application.Common;

// Věková hranice pro účty v kasinu – platí pro registraci i pro účty zakládané adminem.
internal static class AgePolicy
{
    public const int MinimumAge = 18;

    public static bool IsAdult(DateTime dateOfBirth, DateTime today)
    {
        var age = today.Year - dateOfBirth.Year;
        if (dateOfBirth.Date > today.AddYears(-age))
        {
            age--;
        }

        return age >= MinimumAge;
    }
}
