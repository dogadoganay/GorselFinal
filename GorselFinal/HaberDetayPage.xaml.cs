using GorselFinal.Models;

namespace GorselFinal;

public partial class HaberDetayPage : ContentPage
{
    // Haber modelini sayfa içinde tutmak için deðiþken
    HaberModel secilenHaber;

    public HaberDetayPage(HaberModel haber)
    {
        InitializeComponent();

        secilenHaber = haber;

        // XAML tarafýndaki WebView'in adý HaberWeb olmalý
        if (secilenHaber != null && !string.IsNullOrEmpty(secilenHaber.link))
        {
            HaberWeb.Source = secilenHaber.link;
        }
    }

    private async void ShareClicked(object sender, EventArgs e)
    {
        if (secilenHaber != null)
        {
            await Share.Default.RequestAsync(new ShareTextRequest
            {
                Uri = secilenHaber.link,
                Title = secilenHaber.title
            });
        }
    }
}