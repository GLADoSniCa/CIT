using CoIT.Models;
using CoIT.Services;

namespace CoIT;

public partial class RequestPage : ContentPage
{
    public RequestPage()
    {
        InitializeComponent();
        LoadBuildings();
    }

    private void LoadBuildings()
    {
        var buildings = DatabaseService.GetBuildings();
        BuildPicker.ItemsSource = buildings;
    }

    private async void OnSendClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(FioEntry.Text) ||
            BuildPicker.SelectedItem == null ||
            string.IsNullOrWhiteSpace(ClassroomEntry.Text) ||
            string.IsNullOrWhiteSpace(RequestEditor.Text) ||
            string.IsNullOrWhiteSpace(PhoneEntry.Text))
        {
            await DisplayAlert("Ошибка", "Заполните все поля", "OK");
            return;
        }

        string digits = new string(PhoneEntry.Text.Where(char.IsDigit).ToArray());

        if (digits.Length != 11 || !digits.StartsWith("7"))
        {
            await DisplayAlert("Ошибка", "Введите номер в формате +7-XXX-XXX-XX-XX", "OK");
            return;
        }

        string formatted = $"+7-{digits.Substring(1, 3)}-{digits.Substring(4, 3)}-{digits.Substring(7, 2)}-{digits.Substring(9, 2)}";

        var request = new Request
        {
            Fsl = FioEntry.Text,
            Build = BuildPicker.SelectedItem.ToString(),
            Classroom = ClassroomEntry.Text,
            RequestText = RequestEditor.Text,
            PhoneNumber = formatted,
            RequestStatus = "Новая"
        };

        try
        {
            DatabaseService.AddRequest(request);
            await DisplayAlert("Успешно", "Заявка отправлена", "OK");
            FioEntry.Text = ClassroomEntry.Text = RequestEditor.Text = "";
            PhoneEntry.Text = "";
            BuildPicker.SelectedIndex = -1;
        }
        catch (Exception ex)
        {
            await DisplayAlert("Ошибка БД", ex.Message, "OK");
        }
    }
}