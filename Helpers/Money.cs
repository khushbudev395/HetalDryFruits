using System.Globalization;

namespace HetalDryFruits.Helpers;

public static class Money
{
    private static readonly CultureInfo India = CultureInfo.GetCultureInfo("en-IN");

    public static string Rupees(decimal amount) => "₹" + amount.ToString("N0", India);
}
