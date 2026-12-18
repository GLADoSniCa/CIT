using CoIT.Services;

namespace CoIT;

public partial class StatsReportPage : ContentPage
{
    private bool _isUpdatingDates;

    public StatsReportPage()
    {
        InitializeComponent();
        SetCurrentAcademicYear();
        LoadBuildings();
    }

    private void SetCurrentAcademicYear()
    {
        DateTime today = DateTime.Today;
        int startYear = (today.Month >= 9) ? today.Year : today.Year - 1;
        int endYear = startYear + 1;
        StartDatePicker.Date = new DateTime(startYear, 9, 1);
        EndDatePicker.Date = new DateTime(endYear, 6, 30);
        UpdateHighlightedPeriodButton();
    }

    private void LoadBuildings()
    {
        var buildings = DatabaseService.GetRequestBuildings();
        BuildPicker.Items.Clear();
        BuildPicker.Items.Add("Все");
        foreach (var b in buildings)
            BuildPicker.Items.Add(b);
        BuildPicker.SelectedIndex = 0;
    }

    private void OnDateChanged(object sender, DateChangedEventArgs e)
    {
        if (_isUpdatingDates) return;
        UpdateHighlightedPeriodButton();
    }

    private void SetDatesAndHighlight(DateTime start, DateTime end, Button activeButton)
    {
        _isUpdatingDates = true;
        StartDatePicker.Date = start;
        EndDatePicker.Date = end;
        _isUpdatingDates = false;
        UpdatePeriodButtons(activeButton);
    }

    private void OnFirstHalf(object sender, EventArgs e)
    {
        DateTime today = DateTime.Today;
        int startYear = (today.Month >= 9) ? today.Year : today.Year - 1;
        SetDatesAndHighlight(new DateTime(startYear, 9, 1), new DateTime(startYear, 12, 31), BtnFirstHalf);
    }

    private void OnSecondHalf(object sender, EventArgs e)
    {
        DateTime today = DateTime.Today;
        int year = (today.Month >= 9) ? today.Year + 1 : today.Year;
        SetDatesAndHighlight(new DateTime(year, 1, 1), new DateTime(year, 6, 30), BtnSecondHalf);
    }

    private void OnFullYear(object sender, EventArgs e)
    {
        DateTime today = DateTime.Today;
        int startYear = (today.Month >= 9) ? today.Year : today.Year - 1;
        SetDatesAndHighlight(new DateTime(startYear, 9, 1), new DateTime(startYear + 1, 6, 30), BtnFullYear);
    }

    private void UpdatePeriodButtons(Button active = null)
    {
        var buttons = new[] { BtnFirstHalf, BtnSecondHalf, BtnFullYear };
        foreach (var btn in buttons)
        {
            if (btn == null) continue;
            btn.BackgroundColor = Color.FromArgb("#2196F3");
            btn.FontAttributes = FontAttributes.None;
        }

        if (active != null)
        {
            active.BackgroundColor = Color.FromArgb("#0D47A1");
            active.FontAttributes = FontAttributes.Bold;
        }
    }

    private void UpdateHighlightedPeriodButton()
    {
        if (StartDatePicker.Date == null || EndDatePicker.Date == null) return;

        DateTime start = StartDatePicker.Date.Value;
        DateTime end = EndDatePicker.Date.Value;

        DateTime today = DateTime.Today;
        int startYear = (today.Month >= 9) ? today.Year : today.Year - 1;

        DateTime firstHalfStart = new DateTime(startYear, 9, 1);
        DateTime firstHalfEnd = new DateTime(startYear, 12, 31);
        DateTime secondHalfStart = new DateTime(startYear + 1, 1, 1);
        DateTime secondHalfEnd = new DateTime(startYear + 1, 6, 30);
        DateTime fullYearStart = firstHalfStart;
        DateTime fullYearEnd = secondHalfEnd;

        if (start == firstHalfStart && end == firstHalfEnd)
            UpdatePeriodButtons(BtnFirstHalf);
        else if (start == secondHalfStart && end == secondHalfEnd)
            UpdatePeriodButtons(BtnSecondHalf);
        else if (start == fullYearStart && end == fullYearEnd)
            UpdatePeriodButtons(BtnFullYear);
        else
            UpdatePeriodButtons();   // сбрасываем все выделения
    }

    private async void OnCreateExcel(object sender, EventArgs e)
    {
        if (StartDatePicker.Date == null || EndDatePicker.Date == null)
        {
            await DisplayAlert("Ошибка", "Выберите обе даты", "OK");
            return;
        }

        DateTime from = StartDatePicker.Date.Value;
        DateTime to = EndDatePicker.Date.Value.AddDays(1);
        string build = BuildPicker.SelectedItem?.ToString();
        string roomsText = RoomsEntry.Text?.Trim();
        bool includeRequests = IncludeRequestsCheckBox.IsChecked;

        try
        {
            var stats = DatabaseService.GetStatsForPeriod(from, to, build, null, roomsText);
            var exportList = new List<StatsExportModel>
            {
                new StatsExportModel { Section = "Общая", Label = "Активных заявок", Value = stats.ActiveCount.ToString() },
                new StatsExportModel { Section = "Общая", Label = "Архивных заявок", Value = stats.ArchiveCount.ToString() },
                new StatsExportModel { Section = "Общая", Label = "Всего заявок", Value = stats.TotalCount.ToString() },
                new StatsExportModel { Section = "Общая", Label = "Проблемный кабинет", Value = stats.ProblematicClassroom },
                new StatsExportModel { Section = "Общая", Label = "Частый заявитель", Value = stats.FrequentRequester }
            };

            List<Models.Request> requests = includeRequests
                ? DatabaseService.GetRequestsForPeriod(from, to, build, null, roomsText)
                : null;

            await StatsExportService.ExportStatsToExcel(exportList, requests, "stats_report.xlsx");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Ошибка", ex.Message, "OK");
        }
    }
}