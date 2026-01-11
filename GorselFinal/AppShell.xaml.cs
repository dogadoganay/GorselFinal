namespace GorselFinal;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
    }

    // Çıkış yapma
    private async void OnLogoutClicked(object sender, EventArgs e)
    {
        bool answer = await DisplayAlert("Çıkış", "Çıkış yapmak istediğinize emin misiniz?", "Evet", "Hayır");
        if (answer)
        {
            Application.Current.MainPage = new NavigationPage(new LoginPage());
        }
    }
}