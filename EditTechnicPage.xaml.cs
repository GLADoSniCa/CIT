using CoIT.Models;
using CoIT.Services;

namespace CoIT;

public partial class EditTechnicPage : ContentPage
{
    private Technic _technic;

    public EditTechnicPage(Technic technic)
    {
        InitializeComponent();
        _technic = technic;
        FioEntry.Text = technic.TechnicName;
        LoginEntry.Text = technic.Login;
        PasswordEntry.Text = technic.Password;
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

        _technic.TechnicName = FioEntry.Text;
        _technic.Login = LoginEntry.Text;
        _technic.Password = PasswordEntry.Text;

        DatabaseService.UpdateTechnic(_technic);
        await Navigation.PopModalAsync();
    }
}