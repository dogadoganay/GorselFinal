using Firebase.Auth;
using Firebase.Auth.Providers;

namespace GorselFinal;

public partial class LoginPage : ContentPage
{
    private const string FirebaseApiKey = "AIzaSyDAoDfxI-l0A_zvDSMmFMjXZE5j9SzP9iU";
    private FirebaseAuthClient authClient;

    public LoginPage()
    {
        InitializeComponent();

        var config = new FirebaseAuthConfig
        {
            ApiKey = FirebaseApiKey,
            AuthDomain = "dogadb-7c3fd.firebaseapp.com",
            Providers = new FirebaseAuthProvider[]
            {
                new EmailProvider()
            }
        };
        authClient = new FirebaseAuthClient(config);
    }

    //giriþ butonuna týklanýnca
    private async void OnLoginClicked(object sender, EventArgs e)
    {
        try
        {
            // Validasyon
            if (string.IsNullOrWhiteSpace(EmailEntry.Text))
            {
                await DisplayAlert("Hata", "Email adresi boþ olamaz!", "Tamam");
                return;
            }

            if (string.IsNullOrWhiteSpace(PasswordEntry.Text))
            {
                await DisplayAlert("Hata", "Þifre boþ olamaz!", "Tamam");
                return;
            }

            // Loading göster
            LoadingIndicator.IsRunning = true;
            LoadingIndicator.IsVisible = true;

            // Firebase authentication
            var userCredential = await authClient.SignInWithEmailAndPasswordAsync(
                EmailEntry.Text.Trim(),
                PasswordEntry.Text
            );

            if (userCredential.User != null)
            {
                // Kullanýcý email'ini sakla (Yapýlacaklar için gerekli)
                App.CurrentUserEmail = EmailEntry.Text.Trim();

                // Ana uygulamaya geç
                ((App)Application.Current).NavigateToMainApp();
            }
        }
        catch (FirebaseAuthException ex)
        {
            string errorMessage = ex.Reason switch
            {
                AuthErrorReason.InvalidEmailAddress => "Geçersiz email adresi!",
                AuthErrorReason.WrongPassword => "Hatalý þifre!",
                AuthErrorReason.UserNotFound => "Kullanýcý bulunamadý! Önce kayýt olun.",
                AuthErrorReason.TooManyAttemptsTryLater => "Çok fazla deneme. Lütfen bekleyin.",
                _ => "Giriþ hatasý: " + ex.Message
            };

            await DisplayAlert("Hata", errorMessage, "Tamam");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Hata", ex.Message, "Tamam");
        }
        finally
        {
            LoadingIndicator.IsRunning = false;
            LoadingIndicator.IsVisible = false;
        }
    }
    //kayýt ol butonuna týklanýnca
    private async void OnRegisterClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new RegisterPage());
    }
}