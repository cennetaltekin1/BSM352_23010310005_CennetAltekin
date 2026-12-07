namespace BSM352_23010310005_CennetAltekin;
/// <summary>
/// RGB (Kırmızı, Yeşil, Mavi) slider değerlerine göre anlık Hex renk kodu (#RRGGBB) üreten,
/// arka plan rengini dinamik değiştiren ve panoya kopyalama yapan sayfa.
/// </summary>
public partial class RenkPage : ContentPage
{
    private readonly Random _random = new Random();
    public RenkPage()
	{
		InitializeComponent();
        // Sayfa açıldığında başlangıç slider değerlerine göre rengi uygular.
        RengiGuncelle();
    }

    /// <summary>
    /// R, G veya B slider'larından herhangi biri değiştiğinde çalışır.
    /// </summary>
    private void RenkSlider_ValueChanged(object sender, ValueChangedEventArgs e)
    {
        RengiGuncelle();
    }
    /// <summary>
    /// Slider değerlerini tam sayıya yuvarlar, etiketleri günceller,
    /// #RRGGBB kodunu oluşturur ve sayfa arka plan rengini değiştirir.
    /// </summary>
    /// 
    private void RengiGuncelle()
    {
        if (sliderRed == null || sliderGreen == null || sliderBlue == null)
            return;

        // 0-255 arası tam sayı RGB değerlerini alıyoruz.
        int r = (int)Math.Round(sliderRed.Value);
        int g = (int)Math.Round(sliderGreen.Value);
        int b = (int)Math.Round(sliderBlue.Value);

        // Slider yanındaki değer etiketlerini güncelliyoruz.
        lblRed.Text = r.ToString();
        lblGreen.Text = g.ToString();
        lblBlue.Text = b.ToString();

        // :X2 formatı ile sayıları 2 haneli Hexadecimal (Onaltılık) formata çeviriyoruz.
        string hexKod = $"#{r:X2}{g:X2}{b:X2}";
        lblHexKod.Text = hexKod;

        // Sayfanın arka plan rengini dinamik olarak seçilen renge ayarlıyoruz.
        this.BackgroundColor = Color.FromRgb(r, g, b);
    }
    /// <summary>
    /// Üretilen Hex renk kodunu cihazın panosuna kopyalar ve kullanıcıya uyarı gösterir.
    /// </summary>
    /// 
    private async void BtnKopyala_Clicked(object sender, EventArgs e)
    {
        string renk_kodu = lblHexKod.Text;

        if (string.IsNullOrWhiteSpace(renk_kodu))
        {
            await DisplayAlert("Hata", "Kopyalanacak geçerli bir renk kodu bulunamadı.", "Tamam");
            return;
        }

        //  pano kopyalama ve bilgilendirme kodu
        await Clipboard.SetTextAsync(renk_kodu);
        await DisplayAlert("Kopyalandı", $"{renk_kodu}", "OK");
    }
    /// <summary>
    /// 0 ile 255 arasında rastgele R, G, B değerleri üreterek slider'lara atar.
    /// </summary>
    /// 
    private void BtnRastgele_Clicked(object sender, EventArgs e)
    {
        // Random.Next(0, 256) metodu 0 dahil, 256 hariç (yani 0-255 arası) tam sayı üretir.
        sliderRed.Value = _random.Next(0, 256);
        sliderGreen.Value = _random.Next(0, 256);
        sliderBlue.Value = _random.Next(0, 256);

        // Slider değerleri değiştiğinde RenkSlider_ValueChanged otomatik tetikleneceği için
        // arka plan ve etiketler anında güncellenir.
    }
}

