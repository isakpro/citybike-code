using System.Globalization;

namespace CityBike.Core;

public class ReceiptBuilder
{
    private const int SecondsPerMinute = 60;
    private const decimal StudentDiscountRate = 0.1m;
    private const decimal PensionerDiscountRate = 0.2m;
    private const decimal StaffDiscountRate = 0.5m;

    private readonly PriceCalculator _priceCalculator = new();

    public string Build(ReceiptRequest request)
    {
        string receipt = "";
        receipt = receipt + Greeting(request.CustomerName);
        receipt = receipt + "Kvitto för cykel " + request.BikeId + "\n";
        int startedMinutes = StartedMinutes(request.Seconds);
        decimal price = _priceCalculator.Calculate(request.Seconds);
        receipt = receipt + "Tid: " + startedMinutes + " påbörjade minuter\n";
        receipt = receipt + "Pris före rabatt: " + FormatAmount(price) + " kr\n";
        decimal discount = Discount(price, request.CustomerType);
        if (discount > 0)
        {
            receipt = receipt + "Rabatt: " + FormatAmount(discount) + " kr\n";
        }
        decimal amountToPay = price - discount;
        receipt = receipt + "Att betala: " + FormatAmount(amountToPay) + " kr\n";
        if (request.SendEmail)
        {
            receipt = receipt + EmailLine(request.Email);
        }
        return receipt;
    }

    private static string Greeting(string? customerName)
    {
        if (string.IsNullOrEmpty(customerName))
        {
            return "Hej!\n";
        }

        return "Hej " + customerName + "!\n";
    }

    private static int StartedMinutes(int seconds)
    {
        int startedMinutes = seconds / SecondsPerMinute;
        if (seconds % SecondsPerMinute != 0)
        {
            startedMinutes = startedMinutes + 1;
        }

        return startedMinutes;
    }

    private static decimal Discount(decimal price, CustomerType customerType)
    {
        if (customerType == CustomerType.Student)
        {
            return price * StudentDiscountRate;
        }

        if (customerType == CustomerType.Pensioner)
        {
            return price * PensionerDiscountRate;
        }

        if (customerType == CustomerType.Staff)
        {
            return price * StaffDiscountRate;
        }

        return 0;
    }

    private static string EmailLine(string? email)
    {
        if (email != null && email.Contains("@"))
        {
            return "Skickas till " + email + "\n";
        }

        return "Ingen giltig e-postadress, kvittot skickas inte\n";
    }

    private static string FormatAmount(decimal amount)
    {
        return amount.ToString("0.00", CultureInfo.InvariantCulture).Replace('.', ',');
    }
}
