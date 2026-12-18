using CoIT.Services;

namespace CoIT;

public partial class LoginPage : ContentPage
{
    public LoginPage()
    {
        InitializeComponent();
    }

    private void OnLoginCompleted(object sender, EventArgs e)
    {
        PasswordEntry.Focus();
    }

    private void OnPasswordCompleted(object sender, EventArgs e)
    {
        OnLoginClicked(sender, e);
    }

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        var login = LoginEntry.Text?.Trim();
        var pass = PasswordEntry.Text?.Trim();

        if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(pass))
        {
            await DisplayAlert("Ошибка", "Введите логин и пароль", "OK");
            return;
        }

        var tech = DatabaseService.GetTechnicByLogin(login, pass);
        if (tech == null)
        {
            await DisplayAlert("Ошибка", "Неверный логин или пароль", "OK");
            return;
        }

        App.CurrentTechnic = tech;
        Application.Current.MainPage = new TechnicianShell();
    }
}