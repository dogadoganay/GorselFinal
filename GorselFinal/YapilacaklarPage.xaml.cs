using GorselFinal.Models;
using GorselFinal.Services;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace GorselFinal;

public partial class YapilacaklarPage : ContentPage
{
    private FirebaseService firebaseService;
    public ObservableCollection<GorevModel> Gorevler { get; set; }

    public ICommand DuzenleCommand { get; }
    public ICommand SilCommand { get; }

    public YapilacaklarPage()
    {
        InitializeComponent();

        Gorevler = new ObservableCollection<GorevModel>();

        // Commands
        DuzenleCommand = new Command<GorevModel>(async (gorev) => await GorevDuzenle(gorev));
        SilCommand = new Command<GorevModel>(async (gorev) => await GorevSil(gorev));

        BindingContext = this;
        GorevlerCollectionView.ItemsSource = Gorevler;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await GorevleriYukle();
    }

    private async Task GorevleriYukle()
    {
        try
        {
            LoadingIndicator.IsVisible = true;
            LoadingIndicator.IsRunning = true;

            // Firebase servisini baþlat
            if (string.IsNullOrEmpty(App.CurrentUserEmail))
            {
                await DisplayAlert("Hata", "Kullanýcý bilgisi bulunamadý!", "Tamam");
                return;
            }

            firebaseService = new FirebaseService(App.CurrentUserEmail);

            // Görevleri çek
            var gorevler = await firebaseService.GetGorevlerAsync();

            Gorevler.Clear();
            foreach (var gorev in gorevler.OrderBy(g => g.Tamamlandi).ThenByDescending(g => g.Tarih))
            {
                Gorevler.Add(gorev);
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Hata", $"Görevler yüklenemedi: {ex.Message}", "Tamam");
        }
        finally
        {
            LoadingIndicator.IsVisible = false;
            LoadingIndicator.IsRunning = false;
        }
    }

    private async void OnYeniGorevClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new GorevDetayPage(null, firebaseService));
    }

    private async Task GorevDuzenle(GorevModel gorev)
    {
        await Navigation.PushAsync(new GorevDetayPage(gorev, firebaseService));
    }

    private async void OnDuzenleClicked(object sender, EventArgs e)
    {
        var button = (ImageButton)sender;
        var gorev = (GorevModel)button.CommandParameter;
        await GorevDuzenle(gorev);
    }

    private async Task GorevSil(GorevModel gorev)
    {
        bool cevap = await DisplayAlert("Sil",
            $"'{gorev.Baslik}' görevi silinsin mi?",
            "Evet", "Hayýr");

        if (cevap)
        {
            var sonuc = await firebaseService.SilAsync(gorev.Id);
            if (sonuc)
            {
                Gorevler.Remove(gorev);
                await DisplayAlert("Baþarýlý", "Görev silindi", "Tamam");
            }
            else
            {
                await DisplayAlert("Hata", "Görev silinemedi", "Tamam");
            }
        }
    }

    private async void OnCheckBoxChanged(object sender, CheckedChangedEventArgs e)
    {
        var checkBox = (CheckBox)sender;
        var gorev = (GorevModel)checkBox.BindingContext;

        gorev.Tamamlandi = e.Value;
        await firebaseService.GuncelleAsync(gorev);
    }
}