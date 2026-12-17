using System.ComponentModel.DataAnnotations;
using Casino.Application.Common;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Casino.Web.Validation;

// Vlastní validační atribut: datum narození musí odpovídat věku alespoň 'age' let.
//
//   [MinimumAge(AgePolicy.MinimumAge, ErrorMessage = "Registrace je povolena až od {1} let.")]
//   public DateTime? DateOfBirth { get; set; }
//
// Serverová validace: IsValid (při model bindingu, výsledek v ModelState → chyba u pole).
// Klientská validace: AddValidation vloží do <input> atributy data-val-minimumage*, které čte
// wwwroot/js/validation/minimumAge.js (jQuery Unobtrusive Validation) ještě před odesláním formuláře.
// Prázdná hodnota je platná – povinnost pole řeší [Required].
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
public sealed class MinimumAgeAttribute : ValidationAttribute, IClientModelValidator
{
    public MinimumAgeAttribute(int age)
        : base("{0}: musíte mít alespoň {1} let.")
    {
        Age = age;
    }

    public int Age { get; }

    public override bool IsValid(object? value)
    {
        return value is not DateTime dateOfBirth || AgePolicy.GetAge(dateOfBirth, DateTime.Today) >= Age;
    }

    // {0} = název pole (Display), {1} = minimální věk.
    public override string FormatErrorMessage(string name) => string.Format(ErrorMessageString, name, Age);

    public void AddValidation(ClientModelValidationContext context)
    {
        var message = FormatErrorMessage(context.ModelMetadata.GetDisplayName());
        context.Attributes.TryAdd("data-val", "true");
        context.Attributes.TryAdd("data-val-minimumage", message);
        context.Attributes.TryAdd("data-val-minimumage-age", Age.ToString());
    }
}
