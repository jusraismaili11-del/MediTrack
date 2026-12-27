using MediTrack.Models;

namespace MediTrack.Pages;

/// <summary>Shows which doses were taken, with search and a date range.</summary>
public partial class HistoryPage : PageControl
{
    public HistoryPage()
    {
        InitializeComponent();
        dosesGrid.AutoGenerateColumns = false;
        fromPicker.Value = DateTime.Today.AddDays(-30);
        toPicker.Value = DateTime.Today;
    }

    public override void RefreshPage()
    {
        if (Service == null) return;
        if (fromPicker.Value.Date > toPicker.Value.Date)
        {
            dosesGrid.DataSource = new List<DoseRecord>();
            countLabel.Text = "The \"From\" date must be before the \"To\" date.";
            return;
        }

        List<DoseRecord> doses = Service.GetDoses(searchBox.Text, fromPicker.Value, toPicker.Value);
        dosesGrid.DataSource = doses;
        countLabel.Text = doses.Count == 0
            ? "No doses found. Record one with \"Take dose\" on the Medicines page."
            : $"Doses found: {doses.Count}";
    }

    private void Filter_Changed(object sender, EventArgs e) => RefreshPage();
}
