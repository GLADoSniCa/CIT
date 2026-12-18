using System.Collections.ObjectModel;
using CoIT.Services;

namespace CoIT;

public partial class StatisticsPage : ContentPage
{
    public StatisticsPage()
    {
        InitializeComponent();
        LoadStatistics();
    }

    private void LoadStatistics()
    {
        int activeCount = DatabaseService.GetActiveRequestsCount();
        int archiveCount = DatabaseService.GetArchivedRequestsCount();
        int totalCount = activeCount + archiveCount;

        ActiveCountLabel.Text = $"Активных заявок: {activeCount}";
        ArchivedCountLabel.Text = $"Выполненных заявок: {archiveCount}";
        TotalCountLabel.Text = $"Всего заявок: {totalCount}";

        var (overallProblem, overallCount) = DatabaseService.GetMostProblematicClassroomOverall();
        OverallProblematicLabel.Text = $"Самый проблемный кабинет: {overallProblem} ({overallCount} заявок)";

        var frequentRequester = DatabaseService.GetMostFrequentRequesterOverall();
        OverallFrequentRequesterLabel.Text = $"Чаще всего отправляет заявки: {frequentRequester}";

        var buildStats = new ObservableCollection<BuildStat>();
        var builds = DatabaseService.GetBuildings();
        foreach (var build in builds)
        {
            int buildTotal = DatabaseService.GetTotalRequestsByBuild(build);
            var (buildProblemClass, _) = DatabaseService.GetMostProblematicClassroomByBuild(build);
            string buildFrequent = DatabaseService.GetMostFrequentRequesterByBuild(build);
            buildStats.Add(new BuildStat
            {
                BuildName = build,
                TotalRequests = buildTotal,
                ProblematicClassroom = buildProblemClass ?? "нет данных",
                FrequentRequester = buildFrequent ?? "нет данных"
            });
        }
        BuildStatsCollection.ItemsSource = buildStats;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        LoadStatistics();
    }

    private async void OnCreateReport(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new StatsReportPage());
    }
}

public class BuildStat
{
    public string BuildName { get; set; }
    public int TotalRequests { get; set; }
    public string ProblematicClassroom { get; set; }
    public string FrequentRequester { get; set; }
}