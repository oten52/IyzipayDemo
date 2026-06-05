using Iyzipay.WinFormsDemo.Helpers;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

namespace Iyzipay.WinFormsDemo.Forms;

// Displays iyzico 3DS HTML with WebView2 (Chromium) for full page load and form redirect
public class ThreedsHtmlViewerForm : Form
{
    private readonly string _htmlContent;
    private readonly string? _paymentId;
    private readonly WebView2 _webView;
    private readonly Label _statusLabel;
    private readonly Button _btnSubmit;
    private readonly Button _btnBrowser;
    private string? _tempHtmlPath;
    private bool _formSubmitAttempted;

    private ThreedsHtmlViewerForm(string htmlContent, string? paymentId)
    {
        _htmlContent = htmlContent;
        _paymentId = paymentId;

        Text = "iyzico 3D Secure Dogrulama";
        Size = new Size(960, 700);
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(640, 480);

        var header = new Panel
        {
            Dock = DockStyle.Top,
            Height = 72,
            BackColor = Color.FromArgb(240, 248, 255),
            Padding = new Padding(12, 8, 12, 8)
        };

        var infoLabel = new Label
        {
            Dock = DockStyle.Top,
            Height = 36,
            Text = string.IsNullOrWhiteSpace(paymentId)
                ? "3D Secure sayfasi yukleniyor. Form otomatik olarak mock/banka sayfasina yonlendirilecektir."
                : $"Payment ID: {paymentId} — 3D Secure sayfasi yukleniyor.",
            ForeColor = Color.DarkSlateGray,
            Font = new Font("Segoe UI", 9F)
        };

        var toolbar = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            Height = 32,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            Padding = new Padding(0)
        };

        _btnSubmit = new Button
        {
            Text = "Formu Manuel Gonder",
            AutoSize = true,
            Margin = new Padding(0, 0, 8, 0)
        };
        _btnSubmit.Click += async (_, _) => await SubmitFormManuallyAsync();

        _btnBrowser = new Button
        {
            Text = "Varsayilan Tarayicida Ac",
            AutoSize = true,
            Margin = new Padding(0, 0, 8, 0)
        };
        _btnBrowser.Click += (_, _) => ThreedsHtmlHelper.OpenInDefaultBrowser(_htmlContent);

        _statusLabel = new Label
        {
            Text = "Durum: Hazirlaniyor...",
            AutoSize = true,
            ForeColor = Color.DimGray,
            Margin = new Padding(8, 6, 0, 0)
        };

        toolbar.Controls.Add(_btnSubmit);
        toolbar.Controls.Add(_btnBrowser);
        toolbar.Controls.Add(_statusLabel);

        header.Controls.Add(toolbar);
        header.Controls.Add(infoLabel);

        _webView = new WebView2 { Dock = DockStyle.Fill };

        Controls.Add(_webView);
        Controls.Add(header);

        FormClosed += (_, _) => CleanupTempFile();
        Shown += async (_, _) => await InitializeBrowserAsync();
    }

    public static void ShowHtml(string htmlContent, string? paymentId = null)
    {
        if (string.IsNullOrWhiteSpace(htmlContent))
            return;

        var form = new ThreedsHtmlViewerForm(htmlContent, paymentId);
        form.Show();
    }

    // Initializes WebView2 runtime and loads the 3DS HTML from a local temp file
    private async Task InitializeBrowserAsync()
    {
        try
        {
            SetStatus("WebView2 baslatiliyor...");
            await _webView.EnsureCoreWebView2Async();

            _webView.CoreWebView2.Settings.IsScriptEnabled = true;
            _webView.CoreWebView2.Settings.AreDefaultScriptDialogsEnabled = true;
            _webView.CoreWebView2.Settings.IsWebMessageEnabled = true;
            _webView.CoreWebView2.NavigationCompleted += OnNavigationCompleted;

            LoadHtmlToBrowser();
        }
        catch (Exception ex)
        {
            SetStatus("WebView2 yuklenemedi, varsayilan tarayici aciliyor...");
            MessageBox.Show(
                "WebView2 calistirilamadi. HTML varsayilan tarayicinizda acilacak.\n\n" +
                $"Detay: {ex.Message}\n\n" +
                "Kalici cozum: Microsoft Edge WebView2 Runtime yukleyin.",
                "WebView2 Uyarisi", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            ThreedsHtmlHelper.OpenInDefaultBrowser(_htmlContent);
        }
    }

    // Loads HTML via temp file URI; file:// origin allows POST redirect to iyzico sandbox
    private void LoadHtmlToBrowser()
    {
        try
        {
            var (filePath, fileUri) = ThreedsHtmlHelper.SaveToTempFile(_htmlContent);
            _tempHtmlPath = filePath;
            _formSubmitAttempted = false;

            SetStatus("HTML yukleniyor...");
            _webView.Source = fileUri;
        }
        catch (Exception ex)
        {
            SetStatus($"Hata: {ex.Message}");
            MessageBox.Show($"3DS HTML yuklenemedi: {ex.Message}", "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // Auto-submits the 3DS form after the local HTML page finishes loading
    private async void OnNavigationCompleted(object? sender, CoreWebView2NavigationCompletedEventArgs e)
    {
        if (!e.IsSuccess || _webView.CoreWebView2 is null)
        {
            SetStatus("Sayfa yuklenemedi.");
            return;
        }

        var currentUri = _webView.Source?.AbsoluteUri ?? string.Empty;

        if (currentUri.StartsWith("file:", StringComparison.OrdinalIgnoreCase) && !_formSubmitAttempted)
        {
            _formSubmitAttempted = true;
            SetStatus("Form otomatik gonderiliyor...");
            await Task.Delay(300);
            await SubmitFormManuallyAsync();
            return;
        }

        if (currentUri.Contains("iyzipay.com", StringComparison.OrdinalIgnoreCase))
            SetStatus("iyzico 3DS sayfasi yuklendi. Dogrulamayi tamamlayin.");
        else
            SetStatus($"Yuklendi: {currentUri}");
    }

    // Manually triggers form submit when auto-script does not fire
    private async Task SubmitFormManuallyAsync()
    {
        if (_webView.CoreWebView2 is null)
            return;

        try
        {
            var result = await _webView.CoreWebView2.ExecuteScriptAsync(ThreedsHtmlHelper.SubmitFormScript);
            SetStatus($"Form gonderildi ({result}). Yonlendirme bekleniyor...");
        }
        catch (Exception ex)
        {
            SetStatus($"Form gonderilemedi: {ex.Message}");
        }
    }

    private void SetStatus(string message) => _statusLabel.Text = $"Durum: {message}";

    private void CleanupTempFile()
    {
        if (_tempHtmlPath is null || !File.Exists(_tempHtmlPath))
            return;

        try
        {
            File.Delete(_tempHtmlPath);
        }
        catch
        {
            // Temp file may still be locked by WebView2; ignore delete errors
        }
    }
}
