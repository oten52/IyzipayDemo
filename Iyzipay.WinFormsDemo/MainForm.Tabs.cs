using Iyzipay.Model;
using Iyzipay.Model.V2.Subscription;
using Iyzipay.Request;
using Iyzipay.Request.V2.Subscription;
using Iyzipay.WinFormsDemo.Forms;
using Iyzipay.WinFormsDemo.Helpers;

namespace Iyzipay.WinFormsDemo;

public partial class MainForm
{
    private void BuildOverviewTab()
    {
        var tab = new TabPage("Genel Bakis") { Padding = new Padding(12) };
        var rtb = new RichTextBox
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            BorderStyle = BorderStyle.None,
            Font = new Font("Segoe UI", 10F),
            BackColor = SystemColors.Window
        };

        rtb.Text = """
            iyzico .NET SDK - Senaryo Simulasyon Araci
            ==========================================

            Bu uygulama iyzipay kutuphanesinin neler yapabildigini sekme sekme test etmenizi saglar.
            Her sekmede Turkce aciklama, ornek alanlar ve API yaniti JSON olarak gosterilir.

            ONEMLI ADIMLAR:
            1) "Ayarlar" sekmesine gidin
            2) iyzico Sandbox API Key ve Secret Key girin
            3) "Ayarlari Kaydet" butonuna basin
            4) Dilediginiz senaryo sekmesinden test yapin

            SEKMELER:
            - Ayarlar          : API Key, Secret Key, BaseUrl (settings.json'a kaydedilir)
            - Dogrudan Odeme   : Kart bilgisi ile aninda odeme (Payment.Create)
            - Odeme Formu      : iyzico guvenli odeme sayfasi baslatma (CheckoutForm)
            - 3D Secure        : 3DS dogrulamali odeme baslatma (ThreedsInitialize)
            - Iptal & Iade     : Odeme iptali ve iade islemleri
            - Taksit & BIN     : Kart BIN sorgulama ve taksit secenekleri
            - Kart Saklama     : Karti token olarak kaydetme ve listeleme
            - iyziLink         : Tek urun icin odeme linki olusturma
            - Pay with iyzico  : iyzico hesabi ile hizli odeme baslatma
            - Abonelik         : Abonelik urunu olusturma (Subscription Product)

            TEST KARTI (Sandbox):
            Kart No: 5528790000000008 | SKT: 12/2030 | CVV: 123

            YAPAMAYACAKLARINIZ (kutuphane sinirlari):
            - Hazir odeme ekrani / e-ticaret sitesi sunmaz
            - Siparis, stok, kargo yonetimi yoktur
            - Webhook dinleyicisi yoktur (sadece API cagrisi)
            - iyzico hesabi olmadan calismaz
            """;

        tab.Controls.Add(rtb);
        _tabControl.TabPages.Add(tab);
    }

    private void BuildSettingsTab()
    {
        var tab = new TabPage("Ayarlar") { Padding = new Padding(12) };
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var desc = new Label
        {
            Text = "iyzico API baglanti bilgilerinizi buradan girin. Kaydettiginizde tum sekmeler bu ayarlari kullanir.\n" +
                   "Sandbox test icin: https://sandbox-merchant.iyzipay.com adresinden API anahtarlarinizi alabilirsiniz.",
            AutoSize = true,
            MaximumSize = new Size(900, 0),
            ForeColor = Color.DarkSlateGray,
            Margin = new Padding(0, 0, 0, 12)
        };

        var formPanel = new Panel { Dock = DockStyle.Fill, AutoSize = true };
        int y = 0;
        _txtApiKey = ScenarioTabBuilder.AddField(formPanel, "API Key", _settings.ApiKey, ref y, 450);
        _txtSecretKey = ScenarioTabBuilder.AddField(formPanel, "Secret Key", _settings.SecretKey, ref y, 450);
        _txtBaseUrl = ScenarioTabBuilder.AddField(formPanel, "Base URL", _settings.BaseUrl, ref y, 450);
        _txtCallbackUrl = ScenarioTabBuilder.AddField(formPanel, "Varsayilan Callback URL", _settings.DefaultCallbackUrl, ref y, 450);

        _lblSettingsPath = new Label
        {
            Text = $"Kayit dosyasi: {Services.SettingsManager.GetSettingsFilePath()}",
            Location = new Point(0, y),
            AutoSize = true,
            ForeColor = Color.Gray
        };
        formPanel.Controls.Add(_lblSettingsPath);
        y += 28;

        var btnSave = new Button
        {
            Text = "Ayarlari Kaydet",
            Location = new Point(0, y),
            BackColor = Color.SeaGreen,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Padding = new Padding(14, 8, 14, 8)
        };
        btnSave.FlatAppearance.BorderSize = 0;
        btnSave.Click += (_, _) => SaveSettingsFromUi();
        formPanel.Controls.Add(btnSave);

        var btnReload = new Button
        {
            Text = "Yeniden Yukle",
            Location = new Point(160, y),
            Padding = new Padding(14, 8, 14, 8)
        };
        btnReload.Click += (_, _) => ReloadSettingsToUi();
        formPanel.Controls.Add(btnReload);

        layout.Controls.Add(desc, 0, 0);
        layout.Controls.Add(formPanel, 0, 1);
        tab.Controls.Add(layout);
        _tabControl.TabPages.Add(tab);
    }

    private void BuildPaymentTab()
    {
        var ctx = ScenarioTabBuilder.Create("Dogrudan Odeme",
            "NE YAPAR: Kart bilgilerini dogrudan API'ye gondererek aninda odeme alir (Payment.Create).\n" +
            "NE ZAMAN KULLANILIR: Backend-to-backend odeme, mobil uygulama veya ozel entegrasyonlarda.\n" +
            "DIKKAT: Kart bilgisi sizin formunuzda toplanir; PCI-DSS sorumlulugu artar. E-ticaret icin Checkout Form onerilir.\n" +
            "YAPAMAZ: 3DS dogrulama otomatik tamamlanmaz (ayri 3DS sekmesini kullanin).");

        int y = 0;
        var txtPrice = ScenarioTabBuilder.AddField(ctx.InputPanel, "Fiyat (Price)", "1.0", ref y);
        var txtPaidPrice = ScenarioTabBuilder.AddField(ctx.InputPanel, "Odenen Tutar (PaidPrice)", "1.2", ref y);
        var txtInstallment = ScenarioTabBuilder.AddField(ctx.InputPanel, "Taksit", "1", ref y);
        var txtCardNumber = ScenarioTabBuilder.AddField(ctx.InputPanel, "Kart No", "5528790000000008", ref y);
        var txtExpireMonth = ScenarioTabBuilder.AddField(ctx.InputPanel, "SKT Ay", "12", ref y);
        var txtExpireYear = ScenarioTabBuilder.AddField(ctx.InputPanel, "SKT Yil", "2030", ref y);
        var txtCvc = ScenarioTabBuilder.AddField(ctx.InputPanel, "CVV", "123", ref y);
        var txtCardHolder = ScenarioTabBuilder.AddField(ctx.InputPanel, "Kart Sahibi", "AHMET YILMAZ", ref y);

        ctx.ExecuteButton.Text = "Odeme Olustur (Payment.Create)";
        ctx.ExecuteButton.Click += async (_, _) => await RunScenarioAsync(ctx.ExecuteButton, ctx.ResponseBox, async () =>
        {
            var price = PaymentRequestHelper.NormalizePrice(txtPrice.Text);
            var paidPrice = PaymentRequestHelper.NormalizePrice(txtPaidPrice.Text, PaymentRequestHelper.DefaultPaidPrice(price));

            var request = new CreatePaymentRequest
            {
                Locale = Locale.TR.ToString(),
                ConversationId = Guid.NewGuid().ToString("N")[..12],
                Price = price,
                PaidPrice = paidPrice,
                Currency = Currency.TRY.ToString(),
                Installment = int.TryParse(txtInstallment.Text, out var ins) ? ins : 1,
                BasketId = "BASKET-001",
                PaymentChannel = PaymentChannel.WEB.ToString(),
                PaymentGroup = PaymentGroup.PRODUCT.ToString(),
                PaymentCard = new PaymentCard
                {
                    CardHolderName = txtCardHolder.Text.Trim(),
                    CardNumber = txtCardNumber.Text.Trim(),
                    ExpireMonth = txtExpireMonth.Text.Trim(),
                    ExpireYear = txtExpireYear.Text.Trim(),
                    Cvc = txtCvc.Text.Trim(),
                    RegisterCard = 0
                },
                Buyer = PaymentTestData.CreateBuyer(),
                ShippingAddress = PaymentTestData.CreateAddress(),
                BillingAddress = PaymentTestData.CreateAddress(),
                BasketItems = PaymentRequestHelper.CreateBasketMatchingPrice(price)
            };
            return await Payment.Create(request, GetOptions());
        });

        _tabControl.TabPages.Add(ctx.TabPage);
    }

    private void BuildCheckoutFormTab()
    {
        var ctx = ScenarioTabBuilder.Create("Odeme Formu",
            "NE YAPAR: iyzico'nun guvenli odeme sayfasini baslatir (CheckoutFormInitialize). Token ve paymentPageUrl doner.\n" +
            "NE ZAMAN KULLANILIR: Web e-ticaret siteleri icin EN ONERILEN yontem. Kart bilgisi iyzico formunda girilir.\n" +
            "NASIL KULLANILIR: Yanittaki paymentPageUrl'ye kullaniciyi yonlendirin. Odeme sonrasi callback URL'den token ile sonuc sorgulayin.\n" +
            "YAPAMAZ: Otomatik yonlendirme veya callback sunucusu saglamaz; bunlari kendi uygulamanizda yaparsiniz.");

        int y = 0;
        var txtPrice = ScenarioTabBuilder.AddField(ctx.InputPanel, "Fiyat", "1.0", ref y);
        var txtPaidPrice = ScenarioTabBuilder.AddField(ctx.InputPanel, "Odenen Tutar", "1.2", ref y);
        var txtCallback = ScenarioTabBuilder.AddField(ctx.InputPanel, "Callback URL", _settings.DefaultCallbackUrl, ref y, 450);
        var txtToken = ScenarioTabBuilder.AddField(ctx.InputPanel, "Token (sonuc sorgulama icin)", "", ref y, 450);

        var btnInit = new Button
        {
            Text = "Form Baslat (Initialize)",
            Location = new Point(0, y),
            BackColor = Color.SteelBlue,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };
        btnInit.FlatAppearance.BorderSize = 0;
        ctx.InputPanel.Controls.Add(btnInit);
        y += 40;

        var btnRetrieve = new Button
        {
            Text = "Sonuc Sorgula (Retrieve)",
            Location = new Point(180, y - 40)
        };
        ctx.InputPanel.Controls.Add(btnRetrieve);

        btnInit.Click += async (_, _) => await RunScenarioAsync(btnInit, ctx.ResponseBox, async () =>
        {
            var price = PaymentRequestHelper.NormalizePrice(txtPrice.Text);
            var paidPrice = PaymentRequestHelper.NormalizePrice(txtPaidPrice.Text, PaymentRequestHelper.DefaultPaidPrice(price));

            var request = new CreateCheckoutFormInitializeRequest
            {
                Locale = Locale.TR.ToString(),
                ConversationId = Guid.NewGuid().ToString("N")[..12],
                Price = price,
                PaidPrice = paidPrice,
                Currency = Currency.TRY.ToString(),
                BasketId = "BASKET-CF-001",
                PaymentGroup = PaymentGroup.PRODUCT.ToString(),
                CallbackUrl = txtCallback.Text.Trim(),
                EnabledInstallments = [1, 2, 3, 6, 9],
                Buyer = PaymentTestData.CreateBuyer(),
                ShippingAddress = PaymentTestData.CreateAddress(),
                BillingAddress = PaymentTestData.CreateAddress(),
                BasketItems = PaymentRequestHelper.CreateBasketMatchingPrice(price)
            };
            var result = await CheckoutFormInitialize.Create(request, GetOptions());
            if (!string.IsNullOrWhiteSpace(result.Token))
                txtToken.Text = result.Token;
            return result;
        });

        btnRetrieve.Click += async (_, _) => await RunScenarioAsync(btnRetrieve, ctx.ResponseBox, async () =>
        {
            var request = new RetrieveCheckoutFormRequest
            {
                Locale = Locale.TR.ToString(),
                ConversationId = Guid.NewGuid().ToString("N")[..12],
                Token = txtToken.Text.Trim()
            };
            return await CheckoutForm.Retrieve(request, GetOptions());
        });

        ctx.ExecuteButton.Visible = false;
        _tabControl.TabPages.Add(ctx.TabPage);
    }

    private void BuildThreedsTab()
    {
        var ctx = ScenarioTabBuilder.Create("3D Secure",
            "NE YAPAR: 3D Secure dogrulamali odeme surecini baslatir (ThreedsInitialize). Banka dogrulama HTML'i doner.\n" +
            "NE ZAMAN KULLANILIR: Guvenli kart odemesi gerektiginde; Turk bankalarinda genelde zorunludur.\n" +
            "AKIS: 3DS Baslat → HTML otomatik acilir → Mock/banka sayfasinda dogrula → Odeme Tamamla (ThreedsPayment).\n" +
            "NOT: Basarili yanitta threeDSHtmlContent ayri bir pencerede gosterilir ve form otomatik submit edilir.");

        int y = 0;
        var txtPrice = ScenarioTabBuilder.AddField(ctx.InputPanel, "Fiyat (Price)", "1.0", ref y);
        var txtPaidPrice = ScenarioTabBuilder.AddField(ctx.InputPanel, "Odenen Tutar (PaidPrice)", "1.2", ref y);
        var txtCallback = ScenarioTabBuilder.AddField(ctx.InputPanel, "Callback URL", _settings.DefaultCallbackUrl, ref y, 450);
        var txtCardNumber = ScenarioTabBuilder.AddField(ctx.InputPanel, "Kart No", "5528790000000008", ref y);
        var txtPaymentId = ScenarioTabBuilder.AddField(ctx.InputPanel, "Payment ID (3DS sonrasi)", "", ref y, 400);
        var txtConversationData = ScenarioTabBuilder.AddField(ctx.InputPanel, "Conversation Data (opsiyonel)", "", ref y, 400);

        string? lastHtmlContent = null;
        string lastBasketId = "BASKET-3DS";
        string lastPrice = "1.0";
        string lastPaidPrice = "1.2";

        var btnInit = new Button { Text = "3DS Baslat", Location = new Point(0, y + 10), BackColor = Color.SteelBlue, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
        btnInit.FlatAppearance.BorderSize = 0;

        var btnShowHtml = new Button { Text = "HTML'i Tekrar Goster", Location = new Point(120, y + 10) };

        var btnComplete = new Button
        {
            Text = "Odeme Tamamla (ThreedsPayment)",
            Location = new Point(280, y + 10),
            BackColor = Color.SeaGreen,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };
        btnComplete.FlatAppearance.BorderSize = 0;

        ctx.InputPanel.Controls.Add(btnInit);
        ctx.InputPanel.Controls.Add(btnShowHtml);
        ctx.InputPanel.Controls.Add(btnComplete);

        btnInit.Click += async (_, _) =>
        {
            if (!ValidateOptions()) return;

            btnInit.Enabled = false;
            ctx.ResponseBox.Text = "3DS baslatiliyor...";
            try
            {
                lastPrice = PaymentRequestHelper.NormalizePrice(txtPrice.Text);
                lastPaidPrice = PaymentRequestHelper.NormalizePrice(txtPaidPrice.Text, PaymentRequestHelper.DefaultPaidPrice(lastPrice));
                lastBasketId = "BASKET-3DS";

                var request = new CreatePaymentRequest
                {
                    Locale = Locale.TR.ToString(),
                    ConversationId = Guid.NewGuid().ToString("N")[..12],
                    Price = lastPrice,
                    PaidPrice = lastPaidPrice,
                    Currency = Currency.TRY.ToString(),
                    Installment = 1,
                    BasketId = lastBasketId,
                    PaymentChannel = PaymentChannel.WEB.ToString(),
                    PaymentGroup = PaymentGroup.PRODUCT.ToString(),
                    CallbackUrl = txtCallback.Text.Trim(),
                    PaymentCard = new PaymentCard
                    {
                        CardHolderName = "AHMET YILMAZ",
                        CardNumber = txtCardNumber.Text.Trim(),
                        ExpireMonth = "12",
                        ExpireYear = "2030",
                        Cvc = "123",
                        RegisterCard = 0
                    },
                    Buyer = PaymentTestData.CreateBuyer(),
                    ShippingAddress = PaymentTestData.CreateAddress(),
                    BillingAddress = PaymentTestData.CreateAddress(),
                    BasketItems = PaymentRequestHelper.CreateBasketMatchingPrice(lastPrice)
                };

                var result = await ThreedsInitialize.Create(request, GetOptions());
                ctx.ResponseBox.Text = PaymentRequestHelper.AppendError11HintIfNeeded(result, JsonDisplayHelper.ToJson(result));

                if (!string.IsNullOrWhiteSpace(result.PaymentId))
                    txtPaymentId.Text = result.PaymentId;

                if (!string.IsNullOrWhiteSpace(result.HtmlContent))
                {
                    lastHtmlContent = result.HtmlContent;
                    ThreedsHtmlViewerForm.ShowHtml(result.HtmlContent, result.PaymentId);
                }
                else if (result.Status == Status.SUCCESS.ToString())
                {
                    MessageBox.Show("3DS baslatildi ancak HTML icerigi bos dondu.",
                        "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                ctx.ResponseBox.Text = $"HATA: {ex.Message}\n\n{ex.StackTrace}";
            }
            finally
            {
                btnInit.Enabled = true;
            }
        };

        btnShowHtml.Click += (_, _) =>
        {
            if (string.IsNullOrWhiteSpace(lastHtmlContent))
            {
                MessageBox.Show("Once '3DS Baslat' ile islem yapin. Kayitli HTML icerigi bulunamadi.",
                    "Uyari", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ThreedsHtmlViewerForm.ShowHtml(lastHtmlContent, txtPaymentId.Text.Trim());
        };

        btnComplete.Click += async (_, _) => await RunScenarioAsync(btnComplete, ctx.ResponseBox, async () =>
        {
            if (string.IsNullOrWhiteSpace(txtPaymentId.Text))
                throw new InvalidOperationException("Payment ID bos. Once 3DS Baslat yapin ve mock sayfada dogrulamayi tamamlayin.");

            var requestV2 = new CreateThreedsPaymentRequestV2
            {
                Locale = Locale.TR.ToString(),
                ConversationId = Guid.NewGuid().ToString("N")[..12],
                PaymentId = txtPaymentId.Text.Trim(),
                PaidPrice = lastPaidPrice,
                BasketId = lastBasketId,
                Currency = Currency.TRY.ToString()
            };
            return await ThreedsPayment.CreateV2(requestV2, GetOptions());
        });

        ctx.ExecuteButton.Visible = false;
        _tabControl.TabPages.Add(ctx.TabPage);
    }

    private void BuildCancelRefundTab()
    {
        var ctx = ScenarioTabBuilder.Create("Iptal & Iade",
            "NE YAPAR: Basarili odemeleri iptal eder (Cancel) veya iade eder (Refund).\n" +
            "IPTAL (Cancel): Ayni gun, henuz hesaba gecmemis odemeler icin tam iptal.\n" +
            "IADE (Refund): Hesaba gecmis odemelerde kismi veya tam iade. PaymentTransactionId gerekir.\n" +
            "YAPAMAZ: Otomatik siparis iptali veya musteriye bildirim gondermez.");

        int y = 0;
        var txtPaymentId = ScenarioTabBuilder.AddField(ctx.InputPanel, "Payment ID (iptal icin)", "", ref y);
        var txtTransactionId = ScenarioTabBuilder.AddField(ctx.InputPanel, "Payment Transaction ID (iade icin)", "", ref y);
        var txtRefundPrice = ScenarioTabBuilder.AddField(ctx.InputPanel, "Iade Tutari", "0.5", ref y);
        var txtIp = ScenarioTabBuilder.AddField(ctx.InputPanel, "IP", "85.34.78.112", ref y);

        var btnCancel = new Button { Text = "Odeme Iptal Et", Location = new Point(0, y), BackColor = Color.IndianRed, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
        btnCancel.FlatAppearance.BorderSize = 0;
        var btnRefund = new Button { Text = "Iade Et", Location = new Point(150, y) };
        ctx.InputPanel.Controls.Add(btnCancel);
        ctx.InputPanel.Controls.Add(btnRefund);

        btnCancel.Click += async (_, _) => await RunScenarioAsync(btnCancel, ctx.ResponseBox, async () =>
        {
            var request = new CreateCancelRequest
            {
                Locale = Locale.TR.ToString(),
                ConversationId = Guid.NewGuid().ToString("N")[..12],
                PaymentId = txtPaymentId.Text.Trim(),
                Ip = txtIp.Text.Trim()
            };
            return await Cancel.Create(request, GetOptions());
        });

        btnRefund.Click += async (_, _) => await RunScenarioAsync(btnRefund, ctx.ResponseBox, async () =>
        {
            var request = new CreateRefundRequest
            {
                Locale = Locale.TR.ToString(),
                ConversationId = Guid.NewGuid().ToString("N")[..12],
                PaymentTransactionId = txtTransactionId.Text.Trim(),
                Price = txtRefundPrice.Text.Trim(),
                Currency = Currency.TRY.ToString(),
                Ip = txtIp.Text.Trim()
            };
            return await Refund.Create(request, GetOptions());
        });

        ctx.ExecuteButton.Visible = false;
        _tabControl.TabPages.Add(ctx.TabPage);
    }

    private void BuildInstallmentBinTab()
    {
        var ctx = ScenarioTabBuilder.Create("Taksit & BIN",
            "NE YAPAR: Kart BIN numarasindan banka/kart tipi ogrenir; fiyata gore taksit seceneklerini listeler.\n" +
            "NE ZAMAN KULLANILIR: Odeme formu oncesi kullaniciya hangi taksitlerin gecerli oldugunu gostermek icin.\n" +
            "YAPAMAZ: Taksit oranlarini siz belirlemez; iyzico ve banka anlasmasina baglidir.");

        int y = 0;
        var txtBin = ScenarioTabBuilder.AddField(ctx.InputPanel, "BIN (ilk 6-8 hane)", "552879", ref y);
        var txtPrice = ScenarioTabBuilder.AddField(ctx.InputPanel, "Fiyat", "100", ref y);

        var btnBin = new Button { Text = "BIN Sorgula", Location = new Point(0, y), BackColor = Color.SteelBlue, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
        btnBin.FlatAppearance.BorderSize = 0;
        var btnInstallment = new Button { Text = "Taksit Sorgula", Location = new Point(140, y) };
        ctx.InputPanel.Controls.Add(btnBin);
        ctx.InputPanel.Controls.Add(btnInstallment);

        btnBin.Click += async (_, _) => await RunScenarioAsync(btnBin, ctx.ResponseBox, async () =>
        {
            var request = new RetrieveBinNumberRequest
            {
                Locale = Locale.TR.ToString(),
                ConversationId = Guid.NewGuid().ToString("N")[..12],
                BinNumber = txtBin.Text.Trim()
            };
            return await BinNumber.Retrieve(request, GetOptions());
        });

        btnInstallment.Click += async (_, _) => await RunScenarioAsync(btnInstallment, ctx.ResponseBox, async () =>
        {
            var request = new RetrieveInstallmentInfoRequest
            {
                Locale = Locale.TR.ToString(),
                ConversationId = Guid.NewGuid().ToString("N")[..12],
                BinNumber = txtBin.Text.Trim(),
                Price = txtPrice.Text.Trim()
            };
            return await InstallmentInfo.Retrieve(request, GetOptions());
        });

        ctx.ExecuteButton.Visible = false;
        _tabControl.TabPages.Add(ctx.TabPage);
    }

    private void BuildCardStorageTab()
    {
        var ctx = ScenarioTabBuilder.Create("Kart Saklama",
            "NE YAPAR: Karti guvenli token olarak kaydeder; kayitli kartla tekrar odeme yapilabilir.\n" +
            "NE ZAMAN KULLANILIR: 'Kartimi kaydet' ozelligi, abonelik odemeleri, hizli tekrar odeme.\n" +
            "DONEN DEGERLER: CardUserKey ve CardToken — bunlari saklayarak PaymentCard'da kullanin.\n" +
            "YAPAMAZ: Kart bilgilerini acik metin olarak saklamaz; sadece iyzico token kullanilir.");

        int y = 0;
        var txtEmail = ScenarioTabBuilder.AddField(ctx.InputPanel, "E-posta", "ahmet.yilmaz@email.com", ref y);
        var txtCardUserKey = ScenarioTabBuilder.AddField(ctx.InputPanel, "Card User Key (listeleme icin)", "", ref y, 400);
        var txtCardNumber = ScenarioTabBuilder.AddField(ctx.InputPanel, "Kart No", "5528790000000008", ref y);

        var btnSave = new Button { Text = "Kart Kaydet", Location = new Point(0, y), BackColor = Color.SteelBlue, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
        btnSave.FlatAppearance.BorderSize = 0;
        var btnList = new Button { Text = "Kartlari Listele", Location = new Point(130, y) };
        ctx.InputPanel.Controls.Add(btnSave);
        ctx.InputPanel.Controls.Add(btnList);

        btnSave.Click += async (_, _) => await RunScenarioAsync(btnSave, ctx.ResponseBox, async () =>
        {
            var request = new CreateCardRequest
            {
                Locale = Locale.TR.ToString(),
                ConversationId = Guid.NewGuid().ToString("N")[..12],
                Email = txtEmail.Text.Trim(),
                ExternalId = "EXT-" + Guid.NewGuid().ToString("N")[..8],
                Card = new CardInformation
                {
                    CardAlias = "Varsayilan Kart",
                    CardHolderName = "AHMET YILMAZ",
                    CardNumber = txtCardNumber.Text.Trim(),
                    ExpireMonth = "12",
                    ExpireYear = "2030"
                }
            };
            var result = await Card.Create(request, GetOptions());
            if (!string.IsNullOrWhiteSpace(result.CardUserKey))
                txtCardUserKey.Text = result.CardUserKey;
            return result;
        });

        btnList.Click += async (_, _) => await RunScenarioAsync(btnList, ctx.ResponseBox, async () =>
        {
            var request = new RetrieveCardListRequest
            {
                Locale = Locale.TR.ToString(),
                ConversationId = Guid.NewGuid().ToString("N")[..12],
                CardUserKey = txtCardUserKey.Text.Trim()
            };
            return await CardList.Retrieve(request, GetOptions());
        });

        ctx.ExecuteButton.Visible = false;
        _tabControl.TabPages.Add(ctx.TabPage);
    }

    private void BuildIyziLinkTab()
    {
        var ctx = ScenarioTabBuilder.Create("iyziLink",
            "NE YAPAR: Tek bir urun icin paylasilabilir odeme linki olusturur (WhatsApp, Instagram satisi).\n" +
            "NE ZAMAN KULLANILIR: Sosyal medya uzerinden hizli satis, fatura/link ile odeme alma.\n" +
            "DONEN DEGER: url — musteriye gonderilecek odeme linki.\n" +
            "YAPAMAZ: Sepet veya coklu urun yonetimi sunmaz; tek urun odeme linkidir.");

        int y = 0;
        var txtName = ScenarioTabBuilder.AddField(ctx.InputPanel, "Urun Adi", "El Yapimi Seramik Vazo", ref y);
        var txtDesc = ScenarioTabBuilder.AddField(ctx.InputPanel, "Aciklama", "Ozel tasarim seramik vazo", ref y);
        var txtPrice = ScenarioTabBuilder.AddField(ctx.InputPanel, "Fiyat", "250.0", ref y);

        ctx.ExecuteButton.Text = "Odeme Linki Olustur";
        ctx.ExecuteButton.Click += async (_, _) => await RunScenarioAsync(ctx.ExecuteButton, ctx.ResponseBox, async () =>
        {
            var request = new IyziLinkSaveRequest
            {
                Locale = Locale.TR.ToString(),
                ConversationId = Guid.NewGuid().ToString("N")[..12],
                Name = txtName.Text.Trim(),
                Description = txtDesc.Text.Trim(),
                Price = txtPrice.Text.Trim(),
                Currency = Currency.TRY.ToString(),
                AddressIgnorable = true,
                StockEnabled = true,
                StockCount = 10,
                SourceType = "API",
                Base64EncodedImage = "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mP8H8BwGwAF0QIs4BDpAAAAAABJRU5ErkJggg=="
            };
            return Iyzipay.Model.V2.Iyzilink.IyziLink.Create(request, GetOptions());
        });

        _tabControl.TabPages.Add(ctx.TabPage);
    }

    private void BuildPayWithIyzicoTab()
    {
        var ctx = ScenarioTabBuilder.Create("Pay with iyzico",
            "NE YAPAR: iyzico hesabi olan kullanicilarin tek tikla odeme yapmasini saglar.\n" +
            "NE ZAMAN KULLANILIR: iyzico kullanicilarina hizli odeme deneyimi sunmak icin.\n" +
            "BENZER: Checkout Form gibi calisir; token ve odeme sayfasi URL'si doner.\n" +
            "YAPAMAZ: iyzico hesabi olmayan kullanicilar icin alternatif odeme sunmaz.");

        int y = 0;
        var txtPrice = ScenarioTabBuilder.AddField(ctx.InputPanel, "Fiyat", "1.0", ref y);
        var txtPaidPrice = ScenarioTabBuilder.AddField(ctx.InputPanel, "Odenen Tutar", "1.2", ref y);
        var txtCallback = ScenarioTabBuilder.AddField(ctx.InputPanel, "Callback URL", _settings.DefaultCallbackUrl, ref y, 450);

        ctx.ExecuteButton.Text = "Pay with iyzico Baslat";
        ctx.ExecuteButton.Click += async (_, _) => await RunScenarioAsync(ctx.ExecuteButton, ctx.ResponseBox, async () =>
        {
            var price = PaymentRequestHelper.NormalizePrice(txtPrice.Text);
            var paidPrice = PaymentRequestHelper.NormalizePrice(txtPaidPrice.Text, PaymentRequestHelper.DefaultPaidPrice(price));

            var request = new CreatePayWithIyzicoInitializeRequest
            {
                Locale = Locale.TR.ToString(),
                ConversationId = Guid.NewGuid().ToString("N")[..12],
                Price = price,
                PaidPrice = paidPrice,
                Currency = Currency.TRY.ToString(),
                BasketId = "BASKET-PWI",
                PaymentGroup = PaymentGroup.PRODUCT.ToString(),
                CallbackUrl = txtCallback.Text.Trim(),
                EnabledInstallments = [1, 2, 3, 6, 9],
                Buyer = PaymentTestData.CreateBuyer(),
                ShippingAddress = PaymentTestData.CreateAddress(),
                BillingAddress = PaymentTestData.CreateAddress(),
                BasketItems = PaymentRequestHelper.CreateBasketMatchingPrice(price)
            };
            return await PayWithIyzicoInitialize.Create(request, GetOptions());
        });

        _tabControl.TabPages.Add(ctx.TabPage);
    }

    private void BuildSubscriptionTab()
    {
        var ctx = ScenarioTabBuilder.Create("Abonelik",
            "NE YAPAR: Abonelik sistemi icin urun (Product) ve plan (Plan) olusturur.\n" +
            "NE ZAMAN KULLANILIR: Netflix/Spotify tarzi tekrarlayan odemeler (aylik/yillik).\n" +
            "TAM AKIS: Product → Plan → Customer → Subscription.Initialize (bu sekmede urun olusturma test edilir).\n" +
            "YAPAMAZ: Abonelik yasam dongusunu (iptal, yukseltme) otomatik yonetmez; ayri API cagrilari gerekir.");

        int y = 0;
        var txtProductName = ScenarioTabBuilder.AddField(ctx.InputPanel, "Urun Adi", $"Abonelik-Urun-{DateTime.Now:HHmmss}", ref y);
        var txtProductDesc = ScenarioTabBuilder.AddField(ctx.InputPanel, "Urun Aciklamasi", "Aylik premium uyelik", ref y);
        var txtPlanName = ScenarioTabBuilder.AddField(ctx.InputPanel, "Plan Adi (2. adim)", $"Plan-{DateTime.Now:HHmmss}", ref y);
        var txtPlanPrice = ScenarioTabBuilder.AddField(ctx.InputPanel, "Plan Fiyati", "99.90", ref y);
        var txtProductRef = ScenarioTabBuilder.AddField(ctx.InputPanel, "Product Reference Code (plan icin)", "", ref y, 400);

        var btnProduct = new Button { Text = "1) Urun Olustur", Location = new Point(0, y), BackColor = Color.SteelBlue, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
        btnProduct.FlatAppearance.BorderSize = 0;
        var btnPlan = new Button { Text = "2) Plan Olustur", Location = new Point(150, y) };
        ctx.InputPanel.Controls.Add(btnProduct);
        ctx.InputPanel.Controls.Add(btnPlan);

        btnProduct.Click += async (_, _) => await RunScenarioAsync(btnProduct, ctx.ResponseBox, async () =>
        {
            var request = new CreateProductRequest
            {
                Locale = Locale.TR.ToString(),
                ConversationId = Guid.NewGuid().ToString("N")[..12],
                Name = txtProductName.Text.Trim(),
                Description = txtProductDesc.Text.Trim()
            };
            var result = Product.Create(request, GetOptions());
            if (result.Data?.ReferenceCode is { } refCode)
                txtProductRef.Text = refCode;
            return result;
        });

        btnPlan.Click += async (_, _) => await RunScenarioAsync(btnPlan, ctx.ResponseBox, () =>
        {
            var request = new CreatePlanRequest
            {
                Locale = Locale.TR.ToString(),
                ConversationId = Guid.NewGuid().ToString("N")[..12],
                ProductReferenceCode = txtProductRef.Text.Trim(),
                Name = txtPlanName.Text.Trim(),
                Price = txtPlanPrice.Text.Trim(),
                CurrencyCode = Currency.TRY.ToString(),
                PaymentInterval = PaymentInterval.MONTHLY.ToString(),
                PaymentIntervalCount = 1,
                PlanPaymentType = PlanPaymentType.RECURRING.ToString()
            };
            return Task.FromResult<object?>(Plan.Create(request, GetOptions()));
        });

        ctx.ExecuteButton.Visible = false;
        _tabControl.TabPages.Add(ctx.TabPage);
    }
}
