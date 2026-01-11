using Firebase.Auth;
using Firebase.Auth.Providers;

namespace GorselFinal;

public partial class RegisterPage : ContentPage
{
    private const string FirebaseApiKey = "AIzaSyDAoDfxI-l0A_zvDSMmFMjXZE5j9SzP9iU";
    private FirebaseAuthClient authClient;

    public RegisterPage()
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

    private async void OnRegisterClicked(object sender, EventArgs e)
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

            if (PasswordEntry.Text.Length < 6)
            {
                await DisplayAlert("Hata", "Þifre en az 6 karakter olmalý!", "Tamam");
                return;
            }

            if (PasswordEntry.Text != ConfirmPasswordEntry.Text)
            {
                await DisplayAlert("Hata", "Þifreler eþleþmiyor!", "Tamam");
                return;
            }

            // Loading göster
            LoadingIndicator.IsRunning = true;
            LoadingIndicator.IsVisible = true;

            // Firebase'e kaydet
            var userCredential = await authClient.CreateUserWithEmailAndPasswordAsync(
                EmailEntry.Text.Trim(),
                PasswordEntry.Text
            );

            if (userCredential.User != null)
            {
                await DisplayAlert("Baþarýlý", "Kayýt baþarýlý! Giriþ yapabilirsiniz.", "Tamam");
                await Navigation.PopAsync();
            }
        }
        catch (FirebaseAuthException ex)
        {
            string errorMessage = ex.Reason switch
            {
                AuthErrorReason.EmailExists => "Bu email zaten kayýtlý!",
                AuthErrorReason.InvalidEmailAddress => "Geçersiz email adresi!",
                AuthErrorReason.WeakPassword => "Þifre çok zayýf!",
                _ => "Kayýt hatasý: " + ex.Message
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

    private async void OnBackToLoginClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}