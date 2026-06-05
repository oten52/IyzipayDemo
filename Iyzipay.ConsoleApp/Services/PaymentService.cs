using Iyzipay.ConsoleApp.Models;
using Iyzipay.Model;
using Iyzipay.Request;

namespace Iyzipay.ConsoleApp.Services;

// Builds iyzipay payment requests and executes the payment API call
public class PaymentService
{
    private readonly Options _options;

    public PaymentService(Options options)
    {
        _options = options;
    }

    // Creates and sends a payment request for the selected product
    public async Task<Payment> ProcessPaymentAsync(
        Product product,
        BuyerInfo buyer,
        PaymentCardInfo card,
        string conversationId)
    {
        var price = product.Price.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture);
        var paidPrice = product.Price.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture);

        var request = new CreatePaymentRequest
        {
            Locale = Locale.TR.ToString(),
            ConversationId = conversationId,
            Price = price,
            PaidPrice = paidPrice,
            Currency = Currency.TRY.ToString(),
            Installment = card.Installment,
            BasketId = $"BASKET-{product.Id}",
            PaymentChannel = PaymentChannel.WEB.ToString(),
            PaymentGroup = PaymentGroup.PRODUCT.ToString(),
            PaymentCard = new PaymentCard
            {
                CardHolderName = card.CardHolderName,
                CardNumber = card.CardNumber,
                ExpireMonth = card.ExpireMonth,
                ExpireYear = card.ExpireYear,
                Cvc = card.Cvc,
                RegisterCard = 0
            },
            Buyer = new Buyer
            {
                Id = buyer.Id,
                Name = buyer.Name,
                Surname = buyer.Surname,
                GsmNumber = buyer.GsmNumber,
                Email = buyer.Email,
                IdentityNumber = buyer.IdentityNumber,
                LastLoginDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                RegistrationDate = DateTime.Now.AddYears(-2).ToString("yyyy-MM-dd HH:mm:ss"),
                RegistrationAddress = buyer.Address,
                Ip = buyer.Ip,
                City = buyer.City,
                Country = buyer.Country,
                ZipCode = buyer.ZipCode
            },
            ShippingAddress = new Address
            {
                ContactName = $"{buyer.Name} {buyer.Surname}",
                City = buyer.City,
                Country = buyer.Country,
                Description = buyer.Address,
                ZipCode = buyer.ZipCode
            },
            BillingAddress = new Address
            {
                ContactName = $"{buyer.Name} {buyer.Surname}",
                City = buyer.City,
                Country = buyer.Country,
                Description = buyer.Address,
                ZipCode = buyer.ZipCode
            },
            BasketItems =
            [
                new BasketItem
                {
                    Id = product.Id,
                    Name = product.Name,
                    Category1 = product.Category,
                    Category2 = product.SubCategory,
                    ItemType = BasketItemType.PHYSICAL.ToString(),
                    Price = price
                }
            ]
        };

        return await Payment.Create(request, _options);
    }
}
