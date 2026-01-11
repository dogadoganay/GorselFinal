namespace GorselFinal
{
    public partial class App : Application
    {
        public static string CurrentUserEmail { get; set; }

        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            // İlk başta login sayfası
            return new Window(new NavigationPage(new LoginPage()));
        }

        // Login başarılı olunca çağırılacak
        public void NavigateToMainApp()
        {
            MainPage = new AppShell();
        }
    }
}