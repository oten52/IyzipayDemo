using Iyzipay;
using Iyzipay.ConsoleApp.Models;
using Iyzipay.ConsoleApp.Services;
using Iyzipay.Model;
using Microsoft.Extensions.Configuration;

// Load iyzipay credentials from appsettings.json
var configuration = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .Build();

var apiKey = configuration["Iyzipay:ApiKey"] ?? string.Empty;
var secretKey = configuration["Iyzipay:SecretKey"] ?? string.Empty;
var baseUrl = configuration["Iyzipay:BaseUrl"] ?? "https://sandbox-api.iyzipay.com";

if (apiKey is "your-api-key" or "" || secretKey is "your-secret-key" or "")
{
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine("UYARI: appsettings.json dosyasina iyzico sandbox API anahtarlarinizi girin.");
    Console.ResetColor();
    Console.WriteLine();
}

var options = new Options
{
    ApiKey = apiKey,
    SecretKey = secretKey,
    BaseUrl = baseUrl
};

// Pre-selected product that the customer has already added to cart
var product = new Product
{
    Id = "PRD-001",
    Name = "Kablosuz Bluetooth Kulaklik",
    Category = "Elektronik",
    SubCategory = "Ses Cihazlari",
    Price = 1499.90m,
    Description = "Aktif gurultu engelleme, 30 saat pil omru, USB-C sarj"
};

PrintHeader();
DisplayProduct(product);

if (!ConfirmPurchase())
{
    Console.WriteLine("\nSatin alma islemi iptal edildi.");
    return;
}

Console.WriteLine("\n--- Alici Bilgileri ---");
var buyer = CollectBuyerInfo();

Console.WriteLine("\n--- Odeme Bilgileri ---");
var card = CollectPaymentInfo();

Console.WriteLine("\nOdeme isleniyor, lutfen bekleyin...");
var conversationId = Guid.NewGuid().ToString("N")[..12];
var paymentService = new PaymentService(options);

try
{
    
    var payment = await paymentService.ProcessPaymentAsync(product, buyer, card, conversationId);
    DisplayPaymentResult(payment);
}
catch (Exception ex)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine($"\nHata: {ex.Message}");
    Console.ResetColor();
}

static void PrintHeader()
{
    Console.WriteLine("========================================");
    Console.WriteLine("       iyzico Odeme Konsol Uygulamasi   ");
    Console.WriteLine("========================================\n");
}

// Shows product details as if the user already selected it
static void DisplayProduct(Product product)
{
    Console.WriteLine("Sepetinizdeki Urun:");
    Console.WriteLine($"  Urun Adi    : {product.Name}");
    Console.WriteLine($"  Aciklama    : {product.Description}");
    Console.WriteLine($"  Kategori    : {product.Category} / {product.SubCategory}");
    Console.WriteLine($"  Fiyat       : {product.Price:N2} TL");
    Console.WriteLine();
}

// Asks the user to confirm before proceeding to payment
static bool ConfirmPurchase()
{
    Console.Write("Bu urunu satin almak istiyor musunuz? (E/H): ");
    var answer = Console.ReadLine()?.Trim().ToUpperInvariant();
    return answer is "E" or "EVET" or "Y";
}

// Collects buyer details with sandbox-friendly defaults
static BuyerInfo CollectBuyerInfo()
{
    Console.WriteLine("(Enter'a basarak varsayilan degerleri kullanabilirsiniz)\n");

    return new BuyerInfo
    {
        Id = ReadOrDefault("Musteri ID", "BY-1001"),
        Name = ReadOrDefault("Ad", "Ahmet"),
        Surname = ReadOrDefault("Soyad", "Yilmaz"),
        Email = ReadOrDefault("E-posta", "ahmet.yilmaz@email.com"),
        GsmNumber = ReadOrDefault("Telefon (+90...)", "+905551234567"),
        IdentityNumber = ReadOrDefault("TC Kimlik No", "74300864791"),
        Address = ReadOrDefault("Adres", "Nidakule Goztepe, Merdivenkoy Mah. Bora Sok. No:1"),
        City = ReadOrDefault("Sehir", "Istanbul"),
        Country = ReadOrDefault("Ulke", "Turkey"),
        ZipCode = ReadOrDefault("Posta Kodu", "34732"),
        Ip = ReadOrDefault("IP Adresi", "85.34.78.112")
    };
}

// Collects card details; defaults use iyzico sandbox test card
static PaymentCardInfo CollectPaymentInfo()
{
    Console.WriteLine("(Enter'a basarak iyzico sandbox test kartini kullanabilirsiniz)\n");

    var installmentInput = ReadOrDefault("Taksit Sayisi (1=tek cekim)", "1");
    _ = int.TryParse(installmentInput, out var installment);
    if (installment < 1) installment = 1;

    return new PaymentCardInfo
    {
        CardHolderName = ReadOrDefault("Kart Uzerindeki Isim", "AHMET YILMAZ"),
        CardNumber = ReadOrDefault("Kart Numarasi", "5528790000000008"),
        ExpireMonth = ReadOrDefault("Son Kullanma Ayi (MM)", "12"),
        ExpireYear = ReadOrDefault("Son Kullanma Yili (YYYY)", "2030"),
        Cvc = ReadOrDefault("CVV", "123"),
        Installment = installment
    };
}

// Reads console input or returns the provided default value
static string ReadOrDefault(string label, string defaultValue)
{
    Console.Write($"{label} [{defaultValue}]: ");
    var input = Console.ReadLine()?.Trim();
    return string.IsNullOrWhiteSpace(input) ? defaultValue : input;
}

// Prints payment API response in a user-friendly format
static void DisplayPaymentResult(Payment payment)
{
    Console.WriteLine("\n========================================");
    Console.WriteLine("           Odeme Sonucu                 ");
    Console.WriteLine("========================================");

    var isSuccess = payment.Status == Status.SUCCESS.ToString();

    Console.ForegroundColor = isSuccess ? ConsoleColor.Green : ConsoleColor.Red;
    Console.WriteLine($"Durum          : {payment.Status}");
    Console.ResetColor();

    Console.WriteLine($"Islem ID       : {payment.PaymentId ?? "-"}");
    Console.WriteLine($"ConversationId : {payment.ConversationId ?? "-"}");
    Console.WriteLine($"Fiyat          : {payment.Price ?? "-"} {payment.Currency ?? ""}");
    Console.WriteLine($"Odenen Tutar   : {payment.PaidPrice ?? "-"} {payment.Currency ?? ""}");
    Console.WriteLine($"Taksit         : {payment.Installment?.ToString() ?? "-"}");

    if (!string.IsNullOrWhiteSpace(payment.CardAssociation))
        Console.WriteLine($"Kart           : {payment.CardAssociation} *{payment.LastFourDigits}");

    if (!string.IsNullOrWhiteSpace(payment.ErrorMessage))
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"Hata Mesaji    : {payment.ErrorMessage}");
        Console.WriteLine($"Hata Kodu      : {payment.ErrorCode ?? "-"}");
        Console.ResetColor();
    }
    else if (isSuccess)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("\nOdeme basariyla tamamlandi. Tesekkur ederiz!");
        Console.ResetColor();
    }
}
