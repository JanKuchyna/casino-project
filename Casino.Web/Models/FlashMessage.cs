namespace Casino.Web.Models;

// Klíče TempData pro hlášky po přesměrování („Uživatel byl uložen.“). Zobrazuje je _Layout.cshtml.
public static class FlashMessage
{
    public const string Success = "FlashSuccess";
    public const string Error = "FlashError";
}
