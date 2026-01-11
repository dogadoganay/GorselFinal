using GorselFinal.Models;
using System.Collections.ObjectModel;
using System.Text.Json;

namespace GorselFinal;

public partial class HavaDurumuPage : ContentPage
{
    // ObservableCollection kullanýmý doðru, UI güncellemelerini otomatik yakalar
    public ObservableCollection<SehirHavaDurumu> Sehirler { get; set; } = new();

    // Verilerin kaydedileceði JSON dosya yolu
    string path = Path.Combine(FileSystem.AppDataDirectory, "saved_cities.json");

    public HavaDurumuPage()
    {
        InitializeComponent();

        // Önemli: Liste kaynaðýný burada bir kez baðla
        SehirListesi.ItemsSource = Sehirler;

        VerileriYukle();
    }

    private void OnEkleClicked(object sender, EventArgs e)
    {
        if (!string.IsNullOrWhiteSpace(SehirGiris.Text))
        {
            // Yeni þehir eklendiðinde modeldeki TurkceKarakterDuzenle çalýþýr
            Sehirler.Add(new SehirHavaDurumu { Name = SehirGiris.Text });
            SehirGiris.Text = "";
            Kaydet(); // JSON dosyasýna kalýcý olarak yazar
        }
    }

    private void OnSilClicked(object sender, EventArgs e)
    {
        // Butonun CommandParameter'ý üzerinden ilgili þehri bulur ve siler
        if (sender is Button buton && buton.CommandParameter is SehirHavaDurumu sehir)
        {
            Sehirler.Remove(sehir);
            Kaydet(); // Silme iþleminden sonra JSON'u günceller
        }
    }

    private void Kaydet()
    {
        // Koleksiyonu JSON formatýna çevirip kaydeder
        var json = JsonSerializer.Serialize(Sehirler);
        File.WriteAllText(path, json);
    }

    private void VerileriYukle()
    {
        try
        {
            if (File.Exists(path))
            {
                var json = File.ReadAllText(path);
                var liste = JsonSerializer.Deserialize<List<SehirHavaDurumu>>(json);

                if (liste != null)
                {
                    Sehirler.Clear(); // Mükerrer kayýt oluþmamasý için listeyi temizle
                    foreach (var s in liste)
                    {
                        Sehirler.Add(s);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            // Dosya okuma hatasý olursa listeyi boþ baþlat
            System.Diagnostics.Debug.WriteLine($"Yükleme hatasý: {ex.Message}");
        }
    }
}