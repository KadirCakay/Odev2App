namespace Odev2App;

public partial class VkiHesaplamaPage : ContentPage
{
    public VkiHesaplamaPage()
    {
        InitializeComponent();

       
        HesaplaVeGuncelle();
    }

    
    private void OnVkiHesapla(object sender, ValueChangedEventArgs e)
    {
        HesaplaVeGuncelle();
    }

    private void HesaplaVeGuncelle()
    {
        
        double kilo = SliderKilo.Value;
        double boyCm = SliderBoy.Value;

        
        double boyMetre = boyCm / 100.0;

        
        // 0'a bölme hatasýný engellemek için kontrol
        if (boyMetre == 0)
            return;

        double vki = kilo / (boyMetre * boyMetre);

        
        string durum = GetVkiDurumu(vki);

        // 5. Arayüzü Güncelle
        // Slider'larýn yanýndaki etiketleri güncelle
        LabelKilo.Text = $"Kilonuz (KG): {kilo:F1}"; // F1 = 1 ondalýk basamak
        LabelBoy.Text = $"Boyunuz (CM): {boyCm:F0}"; // F0 = ondalýk yok

        // Sonuç etiketlerini güncelle
        LabelVkiSonuc.Text = vki.ToString("F2"); // F2 = 2 ondalýk basamak
        LabelVkiDurum.Text = durum;
    }

    
    private string GetVkiDurumu(double vki)
    {
        if (vki < 16) return "Ýleri Düzeyde Zayýf";
        if (vki < 17) return "Orta Düzeyde Zayýf";
        if (vki < 18.5) return "Hafif Düzeyde Zayýf";
        if (vki < 25) return "Normal Kilolu";
        if (vki < 30) return "Hafif Þiþman / Fazla Kilolu";
        if (vki < 35) return "1. Derecede Obez";
        if (vki < 40) return "2. Derecede Obez";

        return "3. Derecede Obez / Morbid Obez";
    }
}