namespace CoIT;

public partial class App : Application
{
    public static Models.Technic CurrentTechnic { get; set; }

    public App()
    {
        InitializeComponent();

        try
        {
            //MainPage = new NavigationPage(new MainPage());
            MainPage = new NavigationPage(new MainPage())
            {
                BarBackgroundColor = Color.FromArgb("#0D47A1"),
                BarTextColor = Colors.White
            };
        }
        catch (Exception ex)
        {
            MainPage = new ContentPage
            {
                Content = new ScrollView
                {
                    Content = new Label
                    {
                        Text = $"❌ ОШИБКА ЗАПУСКА:\n\n{ex}",
                        TextColor = Colors.Red,
                        FontSize = 12,
                        Margin = 20
                    }
                }
            };
        }
    }
}