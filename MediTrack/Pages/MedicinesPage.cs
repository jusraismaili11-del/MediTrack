using MediTrack.Forms;
using MediTrack.Models;
using MediTrack.Services;
using MediTrack.UI;

namespace MediTrack.Pages;

/// <summary>The list of medicines with search, filters, sorting and all actions.</summary>
public partial class MedicinesPage : PageControl
{
    private const string AllCategories = "All categories";

    public MedicinesPage()
    {
        InitializeComponent();
        medicinesGrid.AutoGenerateColumns = false;

        categoryFilter.Items.Add(AllCategories);
        foreach (string category in MedicineCategories.All) categoryFilter.Items.Add(category);

        // The order must match the enums StatusFilter and SortField.
        statusFilter.Items.AddRange(new object[] { "All statuses", "OK", "Low stock", "Expiring soon", "Expired" });
        sortBox.Items.AddRange(new object[] { "Name", "Category", "Quantity", "Expiry date" });

        sortBox.SelectedIndex = 0;
        ClearFilters();
    }

    private Medicine? Selected => medicinesGrid.CurrentRow?.DataBoundItem as Medicine;

    public void ShowStatus(StatusFilter status)
    {
        ClearFilters();
        statusFilter.SelectedIndex = (int)status;
    }

    public override void RefreshPage()
    {
        if (Service == null) return;

        Guid? selectedId = Selected?.Id;
        List<Medicine> found = Service.Search(ReadQuery());
        medicinesGrid.DataSource = found;

        int index = found.FindIndex(m => m.Id == selectedId);
        if (index >= 0 && index < medicinesGrid.Rows.Count)
            medicinesGrid.CurrentCell = medicinesGrid.Rows[index].Cells[0];

        countLabel.Text = found.Count == 0
            ? "No medicines found. Change the filters or add a medicine."
            : $"Showing {found.Count} of {Service.GetSummary().Total} medicines";
        UpdateButtons();
    }

    private MedicineQuery ReadQuery() => new()
    {
        Text = searchBox.Text,
        Category = categoryFilter.SelectedIndex <= 0 ? null : categoryFilter.Text,
        Status = (StatusFilter)statusFilter.SelectedIndex,
        SortBy = (SortField)sortBox.SelectedIndex,
        Descending = descendingBox.Checked
    };

    private void ClearFilters()
    {
        searchBox.Clear();
        categoryFilter.SelectedIndex = 0;
        statusFilter.SelectedIndex = 0;
    }

    private void UpdateButtons()
    {
        Medicine? medicine = Selected;
        editButton.Enabled = medicine != null;
        deleteButton.Enabled = medicine != null;
        doseButton.Enabled = medicine != null && !medicine.IsExpired && medicine.Quantity > 0;
    }

    // Used by the search box, both filters and both sort controls.
    private void Filter_Changed(object sender, EventArgs e) => RefreshPage();

    private void clearButton_Click(object sender, EventArgs e) => ClearFilters();

    private void medicinesGrid_SelectionChanged(object sender, EventArgs e) => UpdateButtons();

    private void medicinesGrid_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
    {
        DataGridViewColumn column = medicinesGrid.Columns[e.ColumnIndex];
        SortField field;
        if (column == nameColumn) field = SortField.Name;
        else if (column == categoryColumn) field = SortField.Category;
        else if (column == quantityColumn) field = SortField.Quantity;
        else if (column == expiryColumn) field = SortField.ExpiryDate;
        else return;

        // A second click on the same column turns the order around.
        if (sortBox.SelectedIndex == (int)field) descendingBox.Checked = !descendingBox.Checked;
        else sortBox.SelectedIndex = (int)field;
    }

    private void medicinesGrid_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.ColumnIndex == statusColumn.Index
            && medicinesGrid.Rows[e.RowIndex].DataBoundItem is Medicine medicine)
            PaintStatusCell(e, medicine.Status);
    }

    private void medicinesGrid_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0) editButton.PerformClick();
    }

    private void medicinesGrid_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Delete) deleteButton.PerformClick();
    }

    private void addButton_Click(object sender, EventArgs e) =>
        OpenEditor(new Medicine(), isNew: true);

    private void editButton_Click(object sender, EventArgs e)
    {
        if (Selected != null) OpenEditor(Selected, isNew: false);
    }

    private void OpenEditor(Medicine medicine, bool isNew)
    {
        if (Service == null) return;
        using var form = new MedicineEditForm(Service, medicine, isNew);
        form.ShowDialog(FindForm());
    }

    private async void deleteButton_Click(object sender, EventArgs e)
    {
        Medicine? medicine = Selected;
        if (medicine == null || !Dialogs.Confirm($"Delete {medicine.Name}? This cannot be undone.")) return;
        await RunAsync(service => service.DeleteAsync(medicine.Id));
    }

    private async void doseButton_Click(object sender, EventArgs e)
    {
        Medicine? medicine = Selected;
        if (medicine == null) return;
        using var form = new DoseForm(medicine);
        if (form.ShowDialog(FindForm()) == DialogResult.OK)
            await RunAsync(service => service.TakeDoseAsync(medicine.Id, form.Amount));
    }

    private async void importButton_Click(object sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog { Filter = "CSV file (*.csv)|*.csv" };
        if (dialog.ShowDialog(FindForm()) != DialogResult.OK) return;
        await RunAsync(async service =>
        {
            ImportResult result = await service.ImportCsvAsync(dialog.FileName);
            Dialogs.ShowInfo($"Added: {result.Added}\nAlready in the list: {result.Duplicates}\n"
                             + $"Skipped because of invalid values: {result.Invalid}");
        });
    }

    private async void exportButton_Click(object sender, EventArgs e)
    {
        using var dialog = new SaveFileDialog { Filter = "CSV file (*.csv)|*.csv", FileName = "medicines.csv" };
        if (dialog.ShowDialog(FindForm()) != DialogResult.OK) return;
        await RunAsync(async service =>
        {
            List<Medicine> visible = service.Search(ReadQuery());
            await service.ExportCsvAsync(dialog.FileName, visible);
            Dialogs.ShowInfo($"{visible.Count} medicines from the current view were exported.");
        });
    }
}
