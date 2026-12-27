using MediTrack.UI;

namespace MediTrack.Pages;

/// <summary>Charts and the text report.</summary>
public partial class ReportsPage : PageControl
{
    private const int DaysInChart = 7;

    public ReportsPage()
    {
        InitializeComponent();
    }

    public override void RefreshPage()
    {
        if (Service == null) return;
        categoryChart.SetData(Service.CountByCategory());
        dosesChart.SetData(Service.CountDosesPerDay(DaysInChart));
    }

    private async void saveReportButton_Click(object sender, EventArgs e)
    {
        using var dialog = new SaveFileDialog
        {
            Filter = "Text file (*.txt)|*.txt",
            FileName = $"MediTrack report {DateTime.Today:yyyy-MM-dd}.txt"
        };
        if (dialog.ShowDialog(FindForm()) != DialogResult.OK) return;
        await RunAsync(async service =>
        {
            await service.ExportReportAsync(dialog.FileName);
            Dialogs.ShowInfo("The report was saved.");
        });
    }
}
