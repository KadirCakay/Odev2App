namespace Odev2App;

public partial class KrediHesaplamaPage : ContentPage
{
    public KrediHesaplamaPage()
    {
        InitializeComponent();

       
        PickerKrediTuru.SelectedIndex = 0;
    }

    
    private void SliderVade_ValueChanged(object sender, ValueChangedEventArgs e)
    {
        
    }

    private void BtnHesapla_Clicked(object sender, EventArgs e)
    {
        //  Girdileri al ve doğrula ( hata yönetimi)
        if (!double.TryParse(EntryTutar.Text, out double anapara) || anapara <= 0)
        {
            DisplayAlert("Hata", "Lütfen geçerli bir Kredi Tutarı girin.", "OK");
            return;
        }

        if (!double.TryParse(EntryFaizOrani.Text, out double aylikFaizOrani) || aylikFaizOrani <= 0)
        {
            DisplayAlert("Hata", "Lütfen geçerli bir Aylık Faiz Oranı girin.", "OK");
            return;
        }

        if (PickerKrediTuru.SelectedItem == null)
        {
            DisplayAlert("Hata", "Lütfen bir Kredi Türü seçin.", "OK");
            return;
        }

        int vade = (int)SliderVade.Value;
        string krediTuru = PickerKrediTuru.SelectedItem.ToString();

        
        double bsmvOrani = 0;
        double kkdfOrani = 0;

       
        switch (krediTuru)
        {
            case "İhtiyaç Kredisi":
                bsmvOrani = 0.15; // Belgede BSMV: %15 görünüyor (Genelde %5 veya %10 olur ama belgeye uyalım)
                kkdfOrani = 0.15; // KKDF: %15
                break;
            case "Taşıt Kredisi":
                bsmvOrani = 0.05; // BSMV: %5
                kkdfOrani = 0.15; // KKDF: %15
                break;
            case "Konut Kredisi":
                bsmvOrani = 0;    // Konut kredisinde BSMV ve KKDF genellikle 0'dır
                kkdfOrani = 0;    //
                break;
        }

        
        double faiz = aylikFaizOrani / 100.0;

        // Vergi ve fonlar dahil efektif aylık faiz oranı
        
        double efektifFaiz = faiz * (1 + bsmvOrani + kkdfOrani);

        // Aylık Taksit Hesaplaması
        // Formül: [ anapara * (efektifFaiz * (1 + efektifFaiz)^vade) ] / [ (1 + efektifFaiz)^vade - 1 ]
        double ustTaraf = efektifFaiz * Math.Pow(1 + efektifFaiz, vade);
        double altTaraf = Math.Pow(1 + efektifFaiz, vade) - 1;
        double aylikTaksit = anapara * (ustTaraf / altTaraf);

      
        double toplamOdeme = aylikTaksit * vade;
        double toplamFaiz = toplamOdeme - anapara;

      
        LabelAylikTaksit.Text = $"Aylık Taksit: {aylikTaksit:C2}"; // C2 = Para birimi formatı 
        LabelToplamOdeme.Text = $"Toplam Ödeme: {toplamOdeme:C2}";
        LabelToplamFaiz.Text = $"Toplam Faiz: {toplamFaiz:C2}";
    }
}