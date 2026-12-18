using System.Collections.ObjectModel;
using CoIT.Models;
using CoIT.Services;

namespace CoIT;

public partial class AdminTechniciansPage : ContentPage
{
    public ObservableCollection<Technic> Technics { get; set; }
    public Command DeleteCommand { get; }
    public Command EditCommand { get; }

    public AdminTechniciansPage()
    {
        InitializeComponent();
        DeleteCommand = new Command<Technic>(OnDelete);
        EditCommand = new Command<Technic>(OnEdit);
        LoadTechnics();
    }

    private void LoadTechnics()
    {
        Technics = DatabaseService.GetAllTechnics();
        TechnicsCollection.ItemsSource = Technics;
    }

    private async void OnDelete(Technic tech)
    {
        bool confirm = await DisplayAlert("Подтверждение", $"Удалить техника {tech.TechnicName}?", "Да", "Нет");
        if (confirm)
        {
            DatabaseService.DeleteTechnic(tech.Id);
            LoadTechnics();
        }
    }

    private async void OnEdit(Technic tech)
    {
        await Navigation.PushModalAsync(new EditTechnicPage(tech));
    }

    private async void OnAddTechnicClicked(object sender, EventArgs e)
    {
        await Navigation.PushModalAsync(new AddTechnicPage());
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        LoadTechnics();
    }
}