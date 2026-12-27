using MediTrack.Models;

namespace MediTrack.Pages;

/// <summary>The first page: totals and the medicines that need attention.</summary>
public partial class DashboardPage : PageControl
{
    public DashboardPage()
    {
        InitializeComponent();
        attentionGrid.AutoGenerateColumns = false;
    }

    /// <summary>Raised when a card is clicked, with the filter to show on the Medicines page.</summary>
    public event EventHandler<StatusFilter>? FilterRequested;

    public override void RefreshPage()
    {
        if (Service == null) return;

        MedicineSummary summary = Service.GetSummary();
        totalCard.Value = summary.Total;
        expiredCard.Value = summary.Expired;
        expiringCard.Value = summary.ExpiringSoon;
        lowStockCard.Value = summary.LowStock;

        List<Medicine> urgent = Service.GetNeedingAttention();
        attentionGrid.DataSource = urgent;
        attentionLabel.Text = summary.Total == 0 ? "Your list is empty. Add a medicine or try the sample data."
            : urgent.Count == 0 ? "Everything is in order."
            : "Needs your attention";
        sampleButton.Visible = summary.Total == 0;
    }

    private void totalCard_Click(object sender, EventArgs e) => FilterRequested?.Invoke(this, StatusFilter.All);

    private void expiredCard_Click(object sender, EventArgs e) => FilterRequested?.Invoke(this, StatusFilter.Expired);

    private void expiringCard_Click(object sender, EventArgs e) => FilterRequested?.Invoke(this, StatusFilter.ExpiringSoon);

    private void lowStockCard_Click(object sender, EventArgs e) => FilterRequested?.Invoke(this, StatusFilter.LowStock);

    private async void sampleButton_Click(object sender, EventArgs e) =>
        await RunAsync(service => service.AddSampleDataAsync());

    private void attentionGrid_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.ColumnIndex == statusColumn.Index
            && attentionGrid.Rows[e.RowIndex].DataBoundItem is Medicine medicine)
            PaintStatusCell(e, medicine.Status);
    }
}
