using System.Globalization;

namespace BankingChatbotWebAPI.Services;

public static class MoneyFormatter
{
    public static string? Format(string? input)
    {
        if (decimal.TryParse(input, out var amount))
        {
            var cultureInfo = new CultureInfo("fr-FR") { NumberFormat = { CurrencySymbol = "" } };
            return amount.ToString("C0", cultureInfo).Trim();
        }

        return input;
    }

    public static string Format(decimal amount)
    {
        var cultureInfo = new CultureInfo("fr-FR") { NumberFormat = { CurrencySymbol = "" } };
        return amount.ToString("C0", cultureInfo).Trim();
    }
}