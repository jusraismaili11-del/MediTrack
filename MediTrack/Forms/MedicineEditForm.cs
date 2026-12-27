using MediTrack.Models;
using MediTrack.Services;
using MediTrack.UI;

namespace MediTrack.Forms;

/// <summary>Adds a new medicine or changes an existing one.</summary>
public partial class MedicineEditForm : Form
{
    private readonly MedicineService _service;
    private readonly Medicine _medicine;
    private readonly bool _isNew;

    public MedicineEditForm(MedicineService service, Medicine medicine, bool isNew)
    {
        InitializeComponent();
        _service = service;
        _medicine = medicine.Clone(); // The list only changes after a successful save.
        _isNew = isNew;

        Text = isNew ? "Add medicine" : "Edit medicine";
        nameBox.MaxLength = MedicineValidator.MaxNameLength;
        quantityBox.Maximum = minimumBox.Maximum = MedicineValidator.MaxQuantity;
        foreach (string category in MedicineCategories.All) categoryBox.Items.Add(category);
        Theme.Current.Apply(this);
        ShowMedicine();
    }

    private void ShowMedicine()
    {
        nameBox.Text = _medicine.Name;
        categoryBox.SelectedItem = _medicine.Category;
        strengthBox.Text = _medicine.Strength;
        quantityBox.Value = Limit(_medicine.Quantity, quantityBox);
        minimumBox.Value = Limit(_medicine.MinimumQuantity, minimumBox);
        expiryPicker.Value = _medicine.ExpiryDate < expiryPicker.MinDate ? DateTime.Today : _medicine.ExpiryDate;
        notesBox.Text = _medicine.Notes;
    }

    private static decimal Limit(int value, NumericUpDown box) =>
        Math.Min(box.Maximum, Math.Max(box.Minimum, value));

    private void ReadMedicine()
    {
        _medicine.Name = nameBox.Text.Trim();
        _medicine.Category = categoryBox.Text;
        _medicine.Strength = strengthBox.Text.Trim();
        _medicine.Quantity = (int)quantityBox.Value;
        _medicine.MinimumQuantity = (int)minimumBox.Value;
        _medicine.ExpiryDate = expiryPicker.Value.Date;
        _medicine.Notes = notesBox.Text.Trim();
    }

    private bool ShowErrors()
    {
        Dictionary<string, string> errors = MedicineValidator.Validate(_medicine);
        SetError(nameBox, nameof(Medicine.Name));
        SetError(categoryBox, nameof(Medicine.Category));
        SetError(quantityBox, nameof(Medicine.Quantity));
        SetError(minimumBox, nameof(Medicine.MinimumQuantity));
        messageLabel.Text = string.Join("\n", errors.Values);
        return errors.Count > 0;

        void SetError(Control control, string property) =>
            errorProvider.SetError(control, errors.TryGetValue(property, out string? message) ? message : "");
    }

    private async void saveButton_Click(object sender, EventArgs e)
    {
        ReadMedicine();
        if (ShowErrors()) return;
        if (_isNew && _medicine.IsExpired
            && !Dialogs.Confirm("This medicine has already expired. Do you still want to add it?")) return;

        saveButton.Enabled = false;
        try
        {
            if (_isNew) await _service.AddAsync(_medicine);
            else await _service.UpdateAsync(_medicine);
            DialogResult = DialogResult.OK;
        }
        catch (Exception error)
        {
            messageLabel.Text = Dialogs.Describe(error);
        }
        finally
        {
            saveButton.Enabled = true;
        }
    }
}
