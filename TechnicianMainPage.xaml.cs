using System.Collections.ObjectModel;
using CoIT.Models;
using CoIT.Services;

namespace CoIT;

public partial class TechnicianMainPage : ContentPage
{
    private ObservableCollection<Request> requests;
    private List<Request> _allRequests;

    private bool _myFilter;
    private bool _newFilter;
    private string _searchText = "";

    public TechnicianMainPage()
    {
        InitializeComponent();
        requests = new ObservableCollection<Request>();
        RequestsCollection.ItemsSource = requests;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        LoadRequests();
    }

    private async void OnRefreshing(object sender, EventArgs e)
    {
        await LoadRequests();
    }

    private async Task LoadRequests()
    {
        try
        {
            var active = await Task.Run(() => DatabaseService.GetActiveRequests());
            _allRequests = active.ToList();
            ApplyFiltersAndSearch();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Ошибка загрузки", ex.Message, "OK");
        }
        finally
        {
            RefreshView.IsRefreshing = false;
        }
    }

    private void OnMyFilter(object sender, EventArgs e)
    {
        _myFilter = !_myFilter;
        _newFilter = false;
        UpdateFilterButtons();
        ApplyFiltersAndSearch();
    }

    private void OnNewFilter(object sender, EventArgs e)
    {
        _newFilter = !_newFilter;
        _myFilter = false;
        UpdateFilterButtons();
        ApplyFiltersAndSearch();
    }

    private void UpdateFilterButtons()
    {
        MyFilterBtn.BackgroundColor = _myFilter ? Color.FromArgb("#0D47A1") : Color.FromArgb("#2196F3");
        NewFilterBtn.BackgroundColor = _newFilter ? Color.FromArgb("#0D47A1") : Color.FromArgb("#2196F3");
    }

    private void OnSearchTextChanged(object sender, TextChangedEventArgs e)
    {
        _searchText = e.NewTextValue ?? "";
        ApplyFiltersAndSearch();
    }

    private void ApplyFiltersAndSearch()
    {
        if (_allRequests == null) return;

        var filtered = _allRequests.AsEnumerable();

        // Фильтр "Мои" только для текущего техника
        if (_myFilter && App.CurrentTechnic != null)
        {
            string fullName = App.CurrentTechnic.TechnicName;
            string firstName = fullName.Split(' ')[0];
            filtered = filtered.Where(r =>
                r.RequestStatus != null &&
                (r.RequestStatus.Contains($"Принял {fullName}") ||
                 r.RequestStatus.Contains($"Выполнил {fullName}") ||
                 r.RequestStatus.Contains($"Принял на доработку {fullName}") ||
                 r.RequestStatus.Contains($"Принял {firstName}") ||
                 r.RequestStatus.Contains($"Выполнил {firstName}") ||
                 r.RequestStatus.Contains($"Принял на доработку {firstName}"))
            );
        }

        // Фильтр "Новые"
        if (_newFilter)
        {
            filtered = filtered.Where(r => r.RequestStatus == "Новая");
        }

        if (!string.IsNullOrWhiteSpace(_searchText))
        {
            string s = _searchText.ToLower();
            filtered = filtered.Where(r =>
                (r.Fsl?.ToLower().Contains(s) ?? false) ||
                (r.Build?.ToLower().Contains(s) ?? false) ||
                (r.Classroom?.ToLower().Contains(s) ?? false) ||
                (r.RequestText?.ToLower().Contains(s) ?? false) ||
                (r.RequestStatus?.ToLower().Contains(s) ?? false) ||
                (r.PhoneNumber?.ToLower().Contains(s) ?? false) ||
                r.RequestDate.ToString("dd.MM.yy HH:mm").Contains(s)
            );
        }

        requests.Clear();
        foreach (var req in filtered)
            requests.Add(req);
    }

    private async void OnRequestTapped(object sender, EventArgs e)
    {
        var frame = (Frame)sender;
        if (frame.BindingContext is Request selected)
            await Navigation.PushAsync(new RequestDetailPage(selected));
    }
}