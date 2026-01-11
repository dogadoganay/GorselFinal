using Firebase.Database;
using Firebase.Database.Query;
using GorselFinal.Models;

namespace GorselFinal.Services
{
    public class FirebaseService
    {
        private readonly FirebaseClient firebase;
        private readonly string userId;

        public FirebaseService(string userEmail)
        {
            firebase = new FirebaseClient("https://dogadb-7c3fd-default-rtdb.firebaseio.com");
            userId = userEmail.Replace(".", "_").Replace("@", "_");
        }

        public async Task<List<GorevModel>> GetGorevlerAsync()
        {
            try
            {
                var gorevler = await firebase
                    .Child("gorevler")
                    .Child(userId)
                    .OnceAsync<GorevModel>();

                return gorevler.Select(g => new GorevModel
                {
                    Id = g.Key,
                    Baslik = g.Object.Baslik,
                    Detay = g.Object.Detay,
                    Tarih = g.Object.Tarih,
                    Saat = g.Object.Saat,
                    Tamamlandi = g.Object.Tamamlandi
                }).ToList();
            }
            catch
            {
                return new List<GorevModel>();
            }
        }

        // FirebaseService.cs içindeki metodu bu şekilde değiştirin:
        public async Task<string> EkleAsync(GorevModel gorev)
        {
            try
            {
                var result = await firebase
                    .Child("gorevler")
                    .Child(userId)
                    .PostAsync(gorev);

                return result.Key; // Firebase'in oluşturduğu benzersiz ID'yi döndürür
            }
            catch (Exception)
            {
                return null;
            }
        }

        // GuncelleAsync metodunu Task<bool> döndürecek şekilde değiştir:
        public async Task<bool> GuncelleAsync(GorevModel gorev)
        {
            try
            {
                await firebase
                    .Child("gorevler")
                    .Child(userId)
                    .Child(gorev.Id)
                    .PutAsync(gorev);
                return true; // İşlem başarılıysa true dön
            }
            catch { return false; }
        }

        // FirebaseService.cs dosyasındaki SilAsync metodunu bu şekilde güncelleyin
        public async Task<bool> SilAsync(string gorevId)
        {
            try
            {
                await firebase
                    .Child("gorevler")
                    .Child(userId)
                    .Child(gorevId)
                    .DeleteAsync();

                return true; // Silme işlemi başarılı
            }
            catch
            {
                return false; // Bir hata oluştu
            }
        }
    }
}