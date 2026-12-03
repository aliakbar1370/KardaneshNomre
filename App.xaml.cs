namespace KardaneshAndroid;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
        MainPage = new NavigationPage(new MainPage())
        {
            BarBackgroundColor = Color.FromArgb("#F4F4F4"),
            BarTextColor = Color.FromArgb("#222222")
        };
    }
}
