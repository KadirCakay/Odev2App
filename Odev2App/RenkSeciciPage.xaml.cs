namespace Odev2App;

public partial class RenkSeciciPage : ContentPage
{
    // Rastgele renk üretmek için bir Random nesnesi
    private readonly Random _random = new Random();

    public RenkSeciciPage()
    {
        InitializeComponent();

        // Sayfa açýldýðýnda mevcut slider deðerleri ile rengi ayarla
        UpdateColor();
    }

    
    private void OnColorChanged(object sender, ValueChangedEventArgs e)
    {
        UpdateColor();
    }

    
    private void UpdateColor()
    {
        // Slider'lardan 0-255 arasý tam sayý deðerlerini al
        int red = (int)SliderRed.Value;
        int green = (int)SliderGreen.Value;
        int blue = (int)SliderBlue.Value;

        
        // Deðerler 0-1 aralýðýnda (float/double) olmalý, bu yüzden 255'e bölüyoruz
        Color bgColor = Color.FromRgb(red / 255.0, green / 255.0, blue / 255.0);

        
        ColorDisplayGrid.BackgroundColor = bgColor;

        // Slider etiketlerini güncelle
        LabelRed.Text = $"Kýrmýzý: {red}";
        LabelGreen.Text = $"Yeþil: {green}";
        LabelBlue.Text = $"Mavi: {blue}";

        // Hex kodunu oluþturma ve etikete yazdýrma (#RRGGBB)
       
        string hexCode = $"#{red:X2}{green:X2}{blue:X2}";
        LabelHexColor.Text = hexCode;

       
        LabelHexColor.TextColor = GetContrastingColor(bgColor);
    }

    
    private Color GetContrastingColor(Color bgColor)
    {
       
        double luminance = (0.299 * bgColor.Red) + (0.587 * bgColor.Green) + (0.114 * bgColor.Blue);

        
        return luminance > 0.5 ? Colors.Black : Colors.White;
    }

    // Rastgele Renk Butonu
    private void BtnRastgele_Clicked(object sender, EventArgs e)
    {
        // Slider'lara 0-255 arasý rastgele deðerler ata
        SliderRed.Value = _random.Next(0, 256);
        SliderGreen.Value = _random.Next(0, 256);
        SliderBlue.Value = _random.Next(0, 256);

        
    }

   
    private async void BtnKopyala_Clicked(object sender, EventArgs e)
    {
        string renkKodu = LabelHexColor.Text;

        // Kodu panoya kopyala
        await Clipboard.SetTextAsync(renkKodu);

        // Kullanýcýya bildirim göster
        await DisplayAlert("Kopyalandý", $"{renkKodu} deðeri panoya kopyalandý.", "OK");
    }
}