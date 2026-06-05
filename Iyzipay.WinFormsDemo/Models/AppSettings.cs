namespace Iyzipay.WinFormsDemo.Models;

// Persisted iyzipay connection settings used across all scenario tabs
public class AppSettings
{
    public string ApiKey { get; set; } = string.Empty;
    public string SecretKey { get; set; } = string.Empty;
    public string BaseUrl { get; set; } = "https://sandbox-api.iyzipay.com";
    public string DefaultCallbackUrl { get; set; } = "https://www.merchant.com/callback";
}
