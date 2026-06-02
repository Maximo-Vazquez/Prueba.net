using System.Globalization;

namespace Portal.Utilidades.Formatting;

public static class MoneyFormatter
{
    private static readonly CultureInfo Ar = CultureInfo.GetCultureInfo("es-AR");

    public static string Pesos(decimal value) => value.ToString("C0", Ar);
}
