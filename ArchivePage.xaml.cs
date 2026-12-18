using System.Collections.ObjectModel;
using CoIT.Models;
using CoIT.Services;

namespace CoIT;

public partial class ArchivePage : ContentPage
{
    private ObservableCollection<Request> archiveRequests;
    private List<Request> _allArchive;

    private bool _myFilter;
    private string _searchText = "";

    public ArchivePage()
    {
        InitializeComponent();
        archiveRequests = new ObservableCollection<Request>();
        ArchiveCollection.ItemsSource = archiveRequests;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        LoadArchive();
    }

    private async void OnRefreshing(object sender, EventArgs e)
    {
        await LoadArchive();
    }

    private async Task LoadArchive()
    {
        try
        {
            var archived = await Task.Run(() => DatabaseService.GetArchivedRequests());
            _allArchive = archived.ToList();
            ApplyFiltersAndSearch();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Ошибка загрузки архива", ex.Message, "OK");
        }
        finally
        {
            ArchiveRefreshView.IsRefreshing = false;
        }
    }

    private void OnMyFilter(object sender, EventArgs e)
    {
        _myFilter = !_myFilter;
        UpdateFilterButtons();
        ApplyFiltersAndSearch();
    }

    private void UpdateFilterButtons()
    {
        MyFilterBtn.BackgroundColor = _myFilter ? Color.FromArgb("#0D47A1") : Color.FromArgb("#2196F3");
    }

    private void OnSearchTextChanged(object sender, TextChangedEventArgs e)
    {
        _searchText = e.NewTextValue ?? "";
        ApplyFiltersAndSearch();
    }

    private void ApplyFiltersAndSearch()
    {
        if (_allArchive == null) return;

        var filtered = _allArchive.AsEnumerable();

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

        archiveRequests.Clear();
        foreach (var req in filtered)
            archiveRequests.Add(req);
    }

    private async void OnRequestTapped(object sender, EventArgs e)
    {
        var frame = (Frame)sender;
        if (frame.BindingContext is Request selected)
        {
            var detailPage = new RequestDetailPage(selected);
            detailPage.IsArchive = true;
            await Navigation.PushAsync(detailPage);
        }
    }
}