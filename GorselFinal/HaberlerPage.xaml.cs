using GorselFinal.Models;
using Newtonsoft.Json;

namespace GorselFinal;

public partial class HaberlerPage : ContentPage
{
    string suAnkiKategori = "manset";

    public HaberlerPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await HaberleriYukle();
    }

    private async Task HaberleriYukle()
    {
        try
        {
            YukleniyorSimgesi.IsVisible = true;
            YukleniyorSimgesi.IsRunning = true;

            using var client = new HttpClient();
            string rssUrl = $"https://www.trthaber.com/{suAnkiKategori}_articles.rss";
            string apiUrl = $"https://api.rss2json.com/v1/api.json?rss_url={rssUrl}";

            var json = await client.GetStringAsync(apiUrl);
            var result = JsonConvert.DeserializeObject<RssResult>(json);

            HaberlerCollectionView.ItemsSource = result.items;
        }
        catch (Exception ex)
        {
            await DisplayAlert("Hata", "Haberler yüklenemedi", "Tamam");
        }
        finally
        {
            YukleniyorSimgesi.IsRunning = false;
            YukleniyorSimgesi.IsVisible = false;
            HaberRefresh.IsRefreshing = false;
        }
    }

    private async void KategoriDegistir(object sender, EventArgs e)
    {
        var btn = sender as Button;
        suAnkiKategori = btn.CommandParameter.ToString();
        await HaberleriYukle();
    }

    private async void OnHaberTapped(object sender, TappedEventArgs e)
    {
        var haber = e.Parameter as HaberModel;
        // Haber detay sayfasýna git
        await Navigation.PushAsync(new HaberDetayPage(haber));
    }

    private async void OnRefresh(object sender, EventArgs e) => await HaberleriYukle();
}