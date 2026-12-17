namespace Casino.Application.Common;

// Věková hranice pro účty v kasinu – platí pro registraci i pro účty zakládané adminem.
// Používají ji use cases i validační atribut [MinimumAge] ve webu, aby byla hranice jen na jednom místě.
public static class AgePolicy
{
    public const int MinimumAge = 18;

    public static int GetAge(DateTime dateOfBirth, DateTime today)
    {
        var age = today.Year - dateOfBirth.Year;
        if (dateOfBirth.Date > today.AddYears(-age))
        {
            age--;
        }

        return age;
    }

    public static bool IsAdult(DateTime dateOfBirth, DateTime today) => GetAge(dateOfBirth, today) >= MinimumAge;
}
