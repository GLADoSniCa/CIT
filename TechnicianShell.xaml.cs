using CoIT;

namespace CoIT;

public partial class TechnicianShell : Shell
{
    public TechnicianShell()
    {
        InitializeComponent();
    }

    private async void OnExitClicked(object sender, EventArgs e)
    {
        App.CurrentTechnic = null;
        // Возвращаемся на главную
        Application.Current.MainPage = new NavigationPage(new MainPage());
    }
}