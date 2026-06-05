namespace Iyzipay.ConsoleApp.Models;

// Holds buyer identity and contact details required by iyzipay
public class BuyerInfo
{
    public string Id { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public string Surname { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string GsmNumber { get; init; } = string.Empty;
    public string IdentityNumber { get; init; } = string.Empty;
    public string Address { get; init; } = string.Empty;
    public string City { get; init; } = string.Empty;
    public string Country { get; init; } = string.Empty;
    public string ZipCode { get; init; } = string.Empty;
    public string Ip { get; init; } = string.Empty;
}
