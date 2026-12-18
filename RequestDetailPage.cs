using CoIT.Models;
using CoIT.Services;

namespace CoIT;

public partial class RequestDetailPage : ContentPage
{
    private Request currentRequest;
    public bool IsArchive { get; set; }

    public RequestDetailPage(Request request)
    {
        InitializeComponent();
        currentRequest = request;
        BindingContext = currentRequest;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        UpdateButtons();
    }

    private void UpdateButtons()
    {
        if (IsArchive)
        {
            AcceptButton.IsVisible = false;
            CompleteButton.IsVisible = false;
            ReworkButton.IsVisible = true;
            StatusLabel.TextColor = Color.FromArgb("#4CAF50");
            return;
        }

        // активная заявка
        bool isAccepted = !string.IsNullOrEmpty(currentRequest.RequestStatus) &&
                          currentRequest.RequestStatus.Contains("Принял");

        AcceptButton.IsVisible = !isAccepted;
        CompleteButton.IsVisible = true;
        StatusLabel.TextColor = Color.FromArgb("#2196F3");
        ReworkButton.IsVisible = IsArchive;
    }

    private async void OnAcceptClicked(object sender, EventArgs e)
    {
        if (App.CurrentTechnic == null)
        {
            await DisplayAlert("Ошибка", "Не выбран текущий техник", "OK");
            return;
        }

        string fullName = App.CurrentTechnic.TechnicName;
        string newStatus = $"Принял {fullName}";

        try
        {
            DatabaseService.UpdateRequestStatus(currentRequest.Id, newStatus);
            currentRequest.RequestStatus = newStatus;
            StatusLabel.Text = newStatus;
            StatusLabel.TextColor = Color.FromArgb("#2196F3");
            UpdateButtons();
            await DisplayAlert("Успешно", "Заявка принята", "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Ошибка", ex.Message, "OK");
        }
    }

    private async void OnCompleteClicked(object sender, EventArgs e)
    {
        try
        {
            string techFullName = App.CurrentTechnic?.TechnicName ?? "Неизвестный";
            string newStatus = $"Выполнил {techFullName}";

            DatabaseService.UpdateRequestStatus(currentRequest.Id, newStatus);
            DatabaseService.MoveToArchive(currentRequest.Id);
            await DisplayAlert("Успешно", "Заявка перемещена в архив", "OK");
            await Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Ошибка", ex.Message, "OK");
        }
    }
    private async void OnReworkClicked(object sender, EventArgs e)
    {
        try
        {
            DatabaseService.ReturnFromArchive(currentRequest.Id);
            string techFullName = App.CurrentTechnic?.TechnicName ?? "Неизвестный";
            string newStatus = $"Принял на доработку {techFullName}";
            DatabaseService.UpdateRequestStatus(currentRequest.Id, newStatus);
            await DisplayAlert("Успешно", "Заявка возвращена в работу", "OK");
            await Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Ошибка", ex.Message, "OK");
        }
    }
}