namespace Iyzipay.ConsoleApp.Models;

// Holds credit card details entered by the customer at checkout
public class PaymentCardInfo
{
    public string CardHolderName { get; init; } = string.Empty;
    public string CardNumber { get; init; } = string.Empty;
    public string ExpireMonth { get; init; } = string.Empty;
    public string ExpireYear { get; init; } = string.Empty;
    public string Cvc { get; init; } = string.Empty;
    public int Installment { get; init; } = 1;
}
