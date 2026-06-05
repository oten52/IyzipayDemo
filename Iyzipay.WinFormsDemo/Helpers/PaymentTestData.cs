using Iyzipay.Model;

namespace Iyzipay.WinFormsDemo.Helpers;

// Provides sandbox-friendly default buyer, address, card and basket data
public static class PaymentTestData
{
    public static Buyer CreateBuyer(string ip = "85.34.78.112")
    {
        return new Buyer
        {
            Id = "BY789",
            Name = "Ahmet",
            Surname = "Yilmaz",
            GsmNumber = "+905551234567",
            Email = "ahmet.yilmaz@email.com",
            IdentityNumber = "74300864791",
            LastLoginDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
            RegistrationDate = DateTime.Now.AddYears(-2).ToString("yyyy-MM-dd HH:mm:ss"),
            RegistrationAddress = "Nidakule Goztepe, Merdivenkoy Mah. Bora Sok. No:1",
            Ip = ip,
            City = "Istanbul",
            Country = "Turkey",
            ZipCode = "34732"
        };
    }

    public static Address CreateAddress()
    {
        return new Address
        {
            ContactName = "Ahmet Yilmaz",
            City = "Istanbul",
            Country = "Turkey",
            Description = "Nidakule Goztepe, Merdivenkoy Mah. Bora Sok. No:1",
            ZipCode = "34732"
        };
    }

    public static PaymentCard CreatePaymentCard()
    {
        return new PaymentCard
        {
            CardHolderName = "AHMET YILMAZ",
            CardNumber = "5528790000000008",
            ExpireMonth = "12",
            ExpireYear = "2030",
            Cvc = "123",
            RegisterCard = 0
        };
    }

    public static List<BasketItem> CreateBasketItems(string price = "1.0")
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
                Price = price
            }
        ];
    }
}
