using CoIT;
using CoIT.Models;
using CoIT.Services;

namespace CoIT;

public partial class ProfilePage : ContentPage
{
    public ProfilePage()
    {
        InitializeComponent();
        LoadTechnics();
    }

    private void LoadTechnics()
    {
        var techs = DatabaseService.GetAllTechnics();
        TechnicPicker.ItemsSource = techs;
        TechnicPicker.ItemDisplayBinding = new Binding("TechnicName");

        if (App.CurrentTechnic != null)
        {
            CurrentTechLabel.Text = $"Текущий техник: {App.CurrentTechnic.TechnicName}";
            // Выделить текущего в пикере
            for (int i = 0; i < techs.Count; i++)
            {
                if (techs[i].Id == App.CurrentTechnic.Id)
                {
                    TechnicPicker.SelectedIndex = i;
                    break;
                }
            }
        }
    }

    private void OnChangeTechnicClicked(object sender, EventArgs e)
    {
        if (TechnicPicker.SelectedItem is Technic selected)
        {
            App.CurrentTechnic = selected;
            CurrentTechLabel.Text = $"Текущий техник: {selected.TechnicName}";
            DisplayAlert("Успешно", "Техник изменён", "OK");
        }
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        LoadTechnics();
    }
}