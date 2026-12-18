using CoIT.Models;
using CoIT.Services;

namespace CoIT;

public partial class AddTechnicPage : ContentPage
{
    public AddTechnicPage()
    {
        InitializeComponent();
    }

    private async void OnCancelClicked(object sender, EventArgs e)
    {
        await Navigation.PopModalAsync();
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(FioEntry.Text) ||
            string.IsNullOrWhiteSpace(LoginEntry.Text) ||
            string.IsNullOrWhiteSpace(PasswordEntry.Text))
        {
            await DisplayAlert("Ошибка", "Заполните все поля", "OK");
            return;
        }

        var tech = new Technic
        {
            TechnicName = FioEntry.Text,
            Login = LoginEntry.Text,
            Password = PasswordEntry.Text
        };

        DatabaseService.AddTechnic(tech);
        await Navigation.PopModalAsync();
    }
}