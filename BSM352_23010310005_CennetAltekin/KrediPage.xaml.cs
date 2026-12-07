using System.Globalization;

namespace BSM352_23010310005_CennetAltekin;
/// <summary>
/// Kredi türüne göre KKDF ve BSMV vergilerini uygulayarak aylık taksit,
/// toplam ödeme ve toplam faiz hesaplaması yapan sayfa.
/// </summary>
public partial class KrediPage : ContentPage
{
	public KrediPage()
	{
		InitializeComponent();
        // Sayfa ilk açıldığında varsayılan olarak ilk kredi türünü (İhtiyaç Kredisi) seçili yapıyoruz.
        pickerKrediTuru.SelectedIndex = 0;
    }
    /// <summary>
    /// Vade slider'ı her hareket ettiğinde çalışır ve yanındaki etiketi tam sayı olarak günceller.
    /// </summary>
    /// 
    private void SliderVade_ValueChanged(object sender, ValueChangedEventArgs e)
    {
        // Slider ondalıklı değer ürettiği için Math.Round ile en yakın tam sayıya yuvarlıyoruz.
        int vade = (int)Math.Round(e.NewValue);
        lblVade.Text = $"{vade} Ay";
    }
    /// <summary>
    /// Hesapla butonuna basıldığında girişleri doğrular (validasyon) ve kredi formülünü uygular.
    /// </summary>
    /// 
    private async void BtnHesapla_Clicked(object sender, EventArgs e)
    {
        // 1. VALIDASYON: Kredi türü seçilmiş mi?
        if (pickerKrediTuru.SelectedIndex == -1)
        {
            await DisplayAlert("Uyarı", "Lütfen bir kredi türü seçiniz.", "Tamam");
            return;
        }

        // 2. VALIDASYON: Kredi tutarı ve faiz oranı boş mu?
        if (string.IsNullOrWhiteSpace(entryTutar.Text) || string.IsNullOrWhiteSpace(entryFaiz.Text))
        {
            await DisplayAlert("Hatalı Giriş", "Lütfen kredi tutarı ve faiz oranı alanlarını boş bırakmayınız.", "Tamam");
            return;
        }
        // Kullanıcının nokta veya virgül girmesi durumunda hata çıkmaması için virgülü noktaya çeviriyoruz.
        string tutarMetin = entryTutar.Text.Replace(',', '.');
        string faizMetin = entryFaiz.Text.Replace(',', '.');

        // 3. VALIDASYON: Girilen değerler geçerli sayı mı ve sıfırdan büyük mü?
        if (!double.TryParse(tutarMetin, NumberStyles.Any, CultureInfo.InvariantCulture, out double tutar) || tutar <= 0)
        {
            await DisplayAlert("Hatalı Giriş", "Lütfen geçerli ve sıfırdan büyük bir kredi tutarı giriniz.", "Tamam");
            return;
        }

        if (!double.TryParse(faizMetin, NumberStyles.Any, CultureInfo.InvariantCulture, out double oran) || oran <= 0)
        {
            await DisplayAlert("Hatalı Giriş", "Lütfen geçerli ve sıfırdan büyük bir faiz oranı giriniz.", "Tamam");
            return;
        }
        // Slider'dan seçilen vade (ay) değerini tam sayı olarak alıyoruz.
        int vade = (int)Math.Round(sliderVade.Value);

        // Seçilen kredi türüne göre KKDF ve BSMV vergi oranlarını belirliyoruz.
        double kkdf = 0;
        double bsmv = 0;
        string secilenKredi = pickerKrediTuru.SelectedItem.ToString();

        switch (secilenKredi)
        {
            case "İhtiyaç Kredisi":
                kkdf = 0.15; // %15
                bsmv = 0.10; // %10
                break;
            case "Konut Kredisi":
                kkdf = 0.0;  // %0
                bsmv = 0.0;  // %0
                break;
            case "Taşıt Kredisi":
                kkdf = 0.15; // %15
                bsmv = 0.05; // %5
                break;
            case "Ticari Kredi":
                kkdf = 0.0;  // %0
                bsmv = 0.05; // %5
                break;
        }
        //  brüt faiz, aylık taksit ve toplam ödeme formülleri:
        double brutFaiz = (oran + (oran * bsmv) + (oran * kkdf)) / 100.0;
        double taksit = ((Math.Pow(1 + brutFaiz, vade) * brutFaiz) / (Math.Pow(1 + brutFaiz, vade) - 1)) * tutar;
        double toplamOdeme = taksit * vade;
        double toplamFaiz = toplamOdeme - tutar;

        // Sonuçları binlik ayraç ve 2 ondalık basamak formatında (:N2) etiketlere yazdırıyoruz.
        lblAylikTaksit.Text = $"{taksit:N2} ₺";
        lblToplamOdeme.Text = $"{toplamOdeme:N2} ₺";
        lblToplamFaiz.Text = $"{toplamFaiz:N2} ₺";
    }




}