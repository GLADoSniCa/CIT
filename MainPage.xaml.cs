namespace CoIT;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private async void OnRequestClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new RequestPage());
    }

    private async void OnTechLoginClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new LoginPage());
    }

    private async void OnInventoryClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new Inventarization.BuildingListPage());
    }
}