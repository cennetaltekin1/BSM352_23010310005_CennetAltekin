namespace BSM352_23010310005_CennetAltekin;

/// <summary>
/// Kullanıcının Slider ile seçtiği kilo ve boy değerlerine göre
/// Vücut Kitle İndeksini (VKİ) anlık olarak hesaplayan sayfa.
/// </summary>
public partial class VkiPage : ContentPage
{
    public VkiPage()
    {
        InitializeComponent();

        // Sayfa ilk açıldığında varsayılan değerlerle (70 kg, 170 cm) ilk hesaplamayı yaptırıyoruz.
        VkiHesapla();
    }

    /// <summary>
    /// Kilo veya Boy slider'larından herhangi biri hareket ettiğinde otomatik tetiklenir.
    /// </summary>
    private void Slider_ValueChanged(object sender, ValueChangedEventArgs e)
    {
        VkiHesapla();
    }

    /// <summary>
    /// Slider değerlerini okuyarak etiketleri günceller, VKİ formülünü uygular ve kategori belirler.
    /// </summary>
    private void VkiHesapla()
    {
        // Arayüz kontrolleri henüz belleğe yüklenmeden tetiklenirse hata almamak için güvenlik kontrolü
        if (sliderKilo == null || sliderBoy == null)
            return;

        // Kilo değerini 1 ondalık hassasiyetle, boy değerini tam sayı (cm) olarak alıyoruz.
        double kilo = Math.Round(sliderKilo.Value, 1);
        double boyCm = Math.Round(sliderBoy.Value, 0);

        // Güncel değerleri slider yanındaki etiketlere yazdırıyoruz.
        lblKilo.Text = $"{kilo:F1} kg";
        lblBoy.Text = $"{boyCm:F0} cm";

        // Validasyon: Sıfıra bölme hatasını (DivideByZero) önlemek için boy kontrolü
        if (boyCm <= 0)
            return;

        // Santimetreyi metreye çeviriyoruz (170 cm -> 1.70 m)
        double boyMetre = boyCm / 100.0;

        // VKİ Formülü: Kilo / (Boy * Boy)
        double vki = kilo / (boyMetre * boyMetre);

        // Hesaplanan VKİ değerini virgülden sonra 2 basamak olacak şekilde yazdırıyoruz.
        lblVkiDeger.Text = $"{vki:F2}";

        //  aralıklara göre VKİ durumunu ve kart rengini belirliyoruz.
        if (vki < 16)
        {
            lblVkiDurum.Text = "İleri Düzeyde Zayıf";
            DurumRengiGuncelle("#EFF6FF", "#BFDBFE", "#1D4ED8");
        }
        else if (vki >= 16 && vki <= 16.99)
        {
            lblVkiDurum.Text = "Orta Düzeyde Zayıf";
            DurumRengiGuncelle("#EFF6FF", "#BFDBFE", "#2563EB");
        }
        else if (vki >= 17 && vki <= 18.49)
        {
            lblVkiDurum.Text = "Hafif Düzeyde Zayıf";
            DurumRengiGuncelle("#F0F9FF", "#BAE6FD", "#0284C7");
        }
        else if (vki >= 18.50 && vki <= 24.99)
        {
            lblVkiDurum.Text = "Normal Kilolu";
            DurumRengiGuncelle("#ECFDF5", "#A7F3D0", "#059669");
        }
        else if (vki >= 25 && vki <= 29.99)
        {
            lblVkiDurum.Text = "Hafif Şişman / Fazla Kilolu";
            DurumRengiGuncelle("#FFFBEB", "#FDE68A", "#D97706");
        }
        else if (vki >= 30 && vki <= 34.99)
        {
            lblVkiDurum.Text = "1. Derecede Obez";
            DurumRengiGuncelle("#FFF7ED", "#FED7AA", "#EA580C");
        }
        else if (vki >= 35 && vki <= 39.99)
        {
            lblVkiDurum.Text = "2. Derecede Obez";
            DurumRengiGuncelle("#FEF2F2", "#FECACA", "#DC2626");
        }
        else
        {
            lblVkiDurum.Text = "3. Derecede Obez / Morbid Obez";
            DurumRengiGuncelle("#FEF2F2", "#FCA5A5", "#991B1B");
        }
    }

    /// <summary>
    /// Sonuç kartının arka plan, kenarlık ve yazı rengini kategoriye göre günceller.
    /// </summary>
    private void DurumRengiGuncelle(string arkaPlanHex, string kenarlikHex, string yaziHex)
    {
        borderSonuc.BackgroundColor = Color.FromArgb(arkaPlanHex);
        borderSonuc.Stroke = Color.FromArgb(kenarlikHex);
        lblVkiDeger.TextColor = Color.FromArgb(yaziHex);
        lblVkiDurum.TextColor = Color.FromArgb(yaziHex);
    }
}