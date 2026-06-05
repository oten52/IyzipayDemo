using System.Diagnostics;
using System.Text;
using System.Text.RegularExpressions;

namespace Iyzipay.WinFormsDemo.Helpers;

// Prepares iyzico 3DS HTML for reliable rendering and form submission
public static class ThreedsHtmlHelper
{
    // Ensures UTF-8 charset meta exists so Turkish/special chars render correctly
    public static string PrepareHtml(string htmlContent)
    {
        if (string.IsNullOrWhiteSpace(htmlContent))
            return string.Empty;

        var html = htmlContent.Trim();

        // API may return plain HTML or still-encoded content in edge cases
        if (LooksLikeBase64(html))
        {
            try
            {
                html = Encoding.UTF8.GetString(Convert.FromBase64String(html));
            }
            catch
            {
                // Keep original text when base64 decode fails
            }
        }

        if (!html.Contains("charset", StringComparison.OrdinalIgnoreCase))
        {
            const string metaTag = "<meta charset=\"UTF-8\">";
            if (html.Contains("<head>", StringComparison.OrdinalIgnoreCase))
                html = Regex.Replace(html, "<head>", "<head>\n    " + metaTag, RegexOptions.IgnoreCase);
            else
                html = metaTag + "\n" + html;
        }

        return html;
    }

    // Saves prepared HTML to a temp file and returns a file:// URI for the browser control
    public static (string FilePath, Uri FileUri) SaveToTempFile(string htmlContent)
    {
        var prepared = PrepareHtml(htmlContent);
        var filePath = Path.Combine(Path.GetTempPath(), $"iyzico-3ds-{Guid.NewGuid():N}.html");
        File.WriteAllText(filePath, prepared, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
        var fileUri = new Uri(filePath);
        return (filePath, fileUri);
    }

    // Opens the HTML file in the user's default browser (Chrome/Edge) as a reliable fallback
    public static void OpenInDefaultBrowser(string htmlContent)
    {
        var (filePath, _) = SaveToTempFile(htmlContent);
        Process.Start(new ProcessStartInfo
        {
            FileName = filePath,
            UseShellExecute = true
        });
    }

    // JavaScript executed after page load to trigger the iyzico 3DS auto-submit form
    public const string SubmitFormScript = """
        (function () {
            var form = document.getElementById('iyzico-3ds-form');
            if (form) {
                form.submit();
                return 'form-submitted';
            }
            var forms = document.getElementsByTagName('form');
            if (forms.length > 0) {
                forms[0].submit();
                return 'first-form-submitted';
            }
            return 'form-not-found';
        })();
        """;

    private static bool LooksLikeBase64(string value)
    {
        if (value.StartsWith('<') || value.Contains("<!doctype", StringComparison.OrdinalIgnoreCase))
            return false;

        return value.Length > 40 && Regex.IsMatch(value, @"^[A-Za-z0-9+/=\s]+$");
    }
}
