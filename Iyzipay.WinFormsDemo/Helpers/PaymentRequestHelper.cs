using System.Globalization;
using Iyzipay.Model;

namespace Iyzipay.WinFormsDemo.Helpers;

// Normalizes price values and builds basket items that match iyzico API rules
public static class PaymentRequestHelper
{
    // Converts user input like "1,20" or "1.20" to iyzico format "1.20"
    public static string NormalizePrice(string? value, string fallback = "1.0")
    {
        if (string.IsNullOrWhiteSpace(value))
            return fallback;

        var normalized = value.Trim().Replace(',', '.');
        return decimal.TryParse(normalized, NumberStyles.Number, CultureInfo.InvariantCulture, out var amount)
            ? amount.ToString("0.##", CultureInfo.InvariantCulture)
            : fallback;
    }

    // Basket item prices must sum exactly to the Price field (not PaidPrice)
    public static List<BasketItem> CreateBasketMatchingPrice(string price)
    {
        var normalizedPrice = NormalizePrice(price);

        if (normalizedPrice == "1" || normalizedPrice == "1.0" || normalizedPrice == "1.00")
        {
            return
            [
                new BasketItem
                {
                    Id = "BI101",
                    Name = "Kablosuz Kulaklik",
                    Category1 = "Elektronik",
                    Category2 = "Ses Cihazlari",
                    ItemType = BasketItemType.PHYSICAL.ToString(),
                    Price = "0.3"
                },
                new BasketItem
                {
                    Id = "BI102",
                    Name = "Telefon Kilifi",
                    Category1 = "Aksesuar",
                    Category2 = "Kilif",
                    ItemType = BasketItemType.PHYSICAL.ToString(),
                    Price = "0.5"
                },
                new BasketItem
                {
                    Id = "BI103",
                    Name = "USB Kablo",
                    Category1 = "Elektronik",
                    Category2 = "Kablo",
                    ItemType = BasketItemType.PHYSICAL.ToString(),
                    Price = "0.2"
                }
            ];
        }

        return PaymentTestData.CreateBasketItems(normalizedPrice);
    }

    // PaidPrice is usually Price + commission; default adds 0.2 like iyzico samples
    public static string DefaultPaidPrice(string price)
    {
        var normalizedPrice = NormalizePrice(price);
        if (!decimal.TryParse(normalizedPrice, NumberStyles.Number, CultureInfo.InvariantCulture, out var amount))
            return "1.2";

        return (amount + 0.2m).ToString("0.##", CultureInfo.InvariantCulture);
    }

    // Returns a hint when iyzico responds with error code 11
    public static string GetError11Hint()
    {
        return """

            --- iyzico Hata 11 - Gecersiz Istek ---
            1) API Key / Secret Key yanlis veya sandbox anahtari kullanilmiyor
            2) Base URL: https://sandbox-api.iyzipay.com (sandbox icin)
            3) Price = sepet urun toplami (ornek: 0.3+0.5+0.2 = 1.0)
            4) PaidPrice = tahsil edilecek tutar (ornek: 1.2, komisyon dahil olabilir)
            5) Fiyatlarda nokta kullanin: 1.20 (virgul degil)
            6) 3DS Odeme Tamamla: once mock sayfada dogrulamayi bitirin
            """;
    }

    // Appends troubleshooting hints when the API returns error code 11
    public static string AppendError11HintIfNeeded(object? result, string json)
    {
        if (result is null) return json;

        var errorCode = result.GetType().GetProperty("ErrorCode")?.GetValue(result)?.ToString();
        if (errorCode == "11")
            return json + GetError11Hint();

        return json;
    }
}
