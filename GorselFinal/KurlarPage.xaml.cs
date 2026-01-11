using GorselFinal.Models;
using Newtonsoft.Json.Linq;
using System.Collections.ObjectModel;

namespace GorselFinal;

public partial class KurlarPage : ContentPage
{
    public KurlarPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await KurlariYukle();
    }

    private async Task KurlariYukle()
    {
        try
        {
            YukleniyorSimgesi.IsVisible = true;
            YukleniyorSimgesi.IsRunning = true;

            using var client = new HttpClient();
            var json = await client.GetStringAsync("https://finans.truncgil.com/today.json");

            var jObject = JObject.Parse(json);
            var dovizListesi = new ObservableCollection<DovizVerisi>();

            foreach (var prop in jObject.Properties())
            {
                // Tarih satýrýný atla
                if (prop.Name == "Update_Date") continue;

                // Veriyi modele dönüþtür (Alýþ, Satýþ ve Deðiþim otomatik eþleþecek)
                var veri = prop.Value.ToObject<DovizVerisi>();

                // Kur adýný (USD, EUR, gram-altin vb.) Isim alanýna ata
                veri.Isim = prop.Name;

                dovizListesi.Add(veri);
            }

            KurlarCollectionView.ItemsSource = dovizListesi;
        }
        catch (Exception ex)
        {
            await DisplayAlert("Hata", "Veriler alýnamadý: " + ex.Message, "Tamam");
        }
        finally
        {
            YukleniyorSimgesi.IsRunning = false;
            YukleniyorSimgesi.IsVisible = false;
        }
    }
}