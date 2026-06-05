using Iyzipay;
using Iyzipay.WinFormsDemo.Models;
using Iyzipay.WinFormsDemo.Services;

namespace Iyzipay.WinFormsDemo;

public partial class MainForm : Form
{
    private readonly TabControl _tabControl = new() { Dock = DockStyle.Fill };
    private AppSettings _settings = new();

    // Settings tab fields kept as fields so other tabs can read callback URL etc.
    private TextBox _txtApiKey = null!;
    private TextBox _txtSecretKey = null!;
    private TextBox _txtBaseUrl = null!;
    private TextBox _txtCallbackUrl = null!;
    private Label _lblSettingsPath = null!;

    public MainForm()
    {
        InitializeComponent();
        _settings = SettingsManager.Load();
        BuildTabs();
        Controls.Add(_tabControl);
    }

    // Reads latest values from the settings tab before each API call
    private void SyncSettingsFromUi()
    {
        if (_txtApiKey is null) return;

        _settings.ApiKey = _txtApiKey.Text.Trim();
        _settings.SecretKey = _txtSecretKey.Text.Trim();
        _settings.BaseUrl = string.IsNullOrWhiteSpace(_txtBaseUrl.Text)
            ? "https://sandbox-api.iyzipay.com"
            : _txtBaseUrl.Text.Trim();
        _settings.DefaultCallbackUrl = _txtCallbackUrl.Text.Trim();
    }

    // Builds iyzipay Options from the current settings tab values
    private Options GetOptions()
    {
        SyncSettingsFromUi();
        return new Options
        {
            ApiKey = _settings.ApiKey,
            SecretKey = _settings.SecretKey,
            BaseUrl = _settings.BaseUrl
        };
    }

    // Persists settings from the settings tab inputs into JSON file
    private void SaveSettingsFromUi()
    {
        _settings.ApiKey = _txtApiKey.Text.Trim();
        _settings.SecretKey = _txtSecretKey.Text.Trim();
        _settings.BaseUrl = _txtBaseUrl.Text.Trim();
        _settings.DefaultCallbackUrl = _txtCallbackUrl.Text.Trim();
        SettingsManager.Save(_settings);
        MessageBox.Show($"Ayarlar kaydedildi.\n\nDosya: {SettingsManager.GetSettingsFilePath()}",
            "Basarili", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    // Reloads settings from disk into the settings tab
    private void ReloadSettingsToUi()
    {
        _settings = SettingsManager.Load();
        _txtApiKey.Text = _settings.ApiKey;
        _txtSecretKey.Text = _settings.SecretKey;
        _txtBaseUrl.Text = _settings.BaseUrl;
        _txtCallbackUrl.Text = _settings.DefaultCallbackUrl;
    }

    // Validates API credentials before sending a request
    private bool ValidateOptions()
    {
        SyncSettingsFromUi();

        if (string.IsNullOrWhiteSpace(_settings.ApiKey) || string.IsNullOrWhiteSpace(_settings.SecretKey))
        {
            MessageBox.Show("Once 'Ayarlar' sekmesinden API Key ve Secret Key girin ve kaydedin.",
                "Eksik Ayar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _tabControl.SelectedIndex = 1;
            return false;
        }

        if (_settings.ApiKey.Contains("your", StringComparison.OrdinalIgnoreCase) ||
            _settings.SecretKey.Contains("your", StringComparison.OrdinalIgnoreCase))
        {
            MessageBox.Show("Gecerli iyzico Sandbox API Key ve Secret Key girmelisiniz.\n\n" +
                            "https://sandbox-merchant.iyzipay.com adresinden alabilirsiniz.",
                "Gecersiz API Anahtari", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _tabControl.SelectedIndex = 1;
            return false;
        }

        if (!_settings.BaseUrl.Contains("iyzipay.com", StringComparison.OrdinalIgnoreCase))
        {
            MessageBox.Show("Base URL gecersiz. Sandbox icin:\nhttps://sandbox-api.iyzipay.com",
                "Gecersiz Base URL", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _tabControl.SelectedIndex = 1;
            return false;
        }

        return true;
    }

    // Wraps async API calls with loading state and error handling
    private async Task RunScenarioAsync(Button button, RichTextBox responseBox, Func<Task<object?>> action)
    {
        if (!ValidateOptions()) return;

        button.Enabled = false;
        responseBox.Text = "Istek gonderiliyor...";
        try
        {
            var result = await action();
            var json = Helpers.JsonDisplayHelper.ToJson(result);
            responseBox.Text = Helpers.PaymentRequestHelper.AppendError11HintIfNeeded(result, json);
        }
        catch (Exception ex)
        {
            responseBox.Text = $"HATA: {ex.Message}\n\n{ex.StackTrace}";
        }
        finally
        {
            button.Enabled = true;
        }
    }

    private void BuildTabs()
    {
        BuildOverviewTab();
        BuildSettingsTab();
        BuildPaymentTab();
        BuildCheckoutFormTab();
        BuildThreedsTab();
        BuildCancelRefundTab();
        BuildInstallmentBinTab();
        BuildCardStorageTab();
        BuildIyziLinkTab();
        BuildPayWithIyzicoTab();
        BuildSubscriptionTab();
    }
}
