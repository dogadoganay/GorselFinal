namespace GorselFinal;

public partial class AyarlarPage : ContentPage
{
    public AyarlarPage()
    {
        InitializeComponent();

        // Uygulamanýn o anki temasýný kontrol et ve Switch'i ayarla
        TemaSwitch.IsToggled = Application.Current.UserAppTheme == AppTheme.Dark;
    }

    private void OnTemaToggled(object sender, ToggledEventArgs e)
    {
        // Switch konumuna göre temayý deðiþtir
        if (e.Value)
        {
            Application.Current.UserAppTheme = AppTheme.Dark;
        }
        else
        {
            Application.Current.UserAppTheme = AppTheme.Light;
        }
    }
}