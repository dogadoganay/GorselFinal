using GorselFinal.Models;
using GorselFinal.Services;

namespace GorselFinal;

public partial class GorevDetayPage : ContentPage
{
    private GorevModel mevcutGorev;
    private FirebaseService firebaseService;
    private bool yeniGorev;

    public GorevDetayPage(GorevModel gorev, FirebaseService service)
    {
        InitializeComponent();

        mevcutGorev = gorev;
        yeniGorev = (gorev == null);

        // Firebase servisini al - eðer null ise yeni oluþtur
        if (service == null)
        {
            if (!string.IsNullOrEmpty(App.CurrentUserEmail))
            {
                firebaseService = new FirebaseService(App.CurrentUserEmail);
            }
        }
        else
        {
            firebaseService = service;
        }

        // Düzenleme modundaysa verileri doldur
        if (mevcutGorev != null)
        {
            Title = "Görevi Düzenle";
            BaslikEntry.Text = mevcutGorev.Baslik;
            DetayEditor.Text = mevcutGorev.Detay;
            TarihPicker.Date = mevcutGorev.Tarih;
            SaatPicker.Time = mevcutGorev.Saat;
            SilButonu.IsVisible = true;
        }
        else
        {
            Title = "Yeni Görev";
            TarihPicker.Date = DateTime.Now;
            SaatPicker.Time = DateTime.Now.TimeOfDay;
        }
    }

    private async void OnKaydetClicked(object sender, EventArgs e)
    {
        try
        {
            // Firebase kontrolü
            if (firebaseService == null)
            {
                await DisplayAlert("Hata", "Firebase baðlantýsý kurulamadý!", "Tamam");
                return;
            }

            // Validasyon
            if (string.IsNullOrWhiteSpace(BaslikEntry.Text))
            {
                await DisplayAlert("Hata", "Baþlýk boþ olamaz!", "Tamam");
                return;
            }

            if (yeniGorev)
            {
                // Yeni görev ekle
                var yeniGorevModel = new GorevModel
                {
                    Baslik = BaslikEntry.Text.Trim(),
                    Detay = DetayEditor.Text?.Trim() ?? "",
                    Tarih = (DateTime)TarihPicker.Date, // Nullable hatasýný engeller
                    Saat = (TimeSpan)SaatPicker.Time,    // Tür uyuþmazlýðýný engeller
                    Tamamlandi = false
                };

                var id = await firebaseService.EkleAsync(yeniGorevModel);

                if (!string.IsNullOrEmpty(id))
                {
                    await DisplayAlert("Baþarýlý", "Görev eklendi!", "Tamam");
                    await Navigation.PopAsync();
                }
                else
                {
                    await DisplayAlert("Hata", "Görev eklenemedi!", "Tamam");
                }
            }
            else
            {
                // Mevcut görevi güncelle
                mevcutGorev.Baslik = BaslikEntry.Text.Trim();
                mevcutGorev.Detay = DetayEditor.Text?.Trim() ?? "";
                mevcutGorev.Tarih = (DateTime)TarihPicker.Date;
                mevcutGorev.Saat = (TimeSpan)SaatPicker.Time;

                var sonuc = await firebaseService.GuncelleAsync(mevcutGorev);

                if (sonuc)
                {
                    await DisplayAlert("Baþarýlý", "Görev güncellendi!", "Tamam");
                    await Navigation.PopAsync();
                }
                else
                {
                    await DisplayAlert("Hata", "Görev güncellenemedi!", "Tamam");
                }
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Hata", $"Bir hata oluþtu: {ex.Message}", "Tamam");
        }
    }
    private async void OnSilClicked(object sender, EventArgs e)
    {
        // ÖDEV KRÝTERÝ: Onay kutusu gösterimi
        bool onay = await DisplayAlert("Silinsin mi?", "Bu görevi silmeyi onaylýyor musunuz?", "Evet", "Hayýr");

        if (onay)
        {
            try
            {
                var sonuc = await firebaseService.SilAsync(mevcutGorev.Id);
                if (sonuc)
                {
                    await DisplayAlert("Baþarýlý", "Görev baþarýyla silindi.", "Tamam");
                    await Navigation.PopAsync(); // Listeye geri dön
                }
                else
                {
                    await DisplayAlert("Hata", "Silme iþlemi sýrasýnda bir sorun oluþtu.", "Tamam");
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Sistem Hatasý", ex.Message, "Tamam");
            }
        }
    }
}