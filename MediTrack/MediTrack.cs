// MediTrack - Home medicine manager
// Author: Jusra Ismaili
//
// 1. Program      starts the app
// 2. Models       describe the data
// 3. DataStore    loads and saves the JSON file
// 4. Service      the logic: add, edit, delete, search, take a dose
// 5. MedicineForm the small window for adding and editing
// 6. MainForm     the main window with five tabs

using System.ComponentModel;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace MediTrack;

// ===== 1. PROGRAM =====

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm());
    }
}

// ===== 2. MODELS =====

public class Medicine
{
    public static readonly string[] Categories =
        { "Pain relief", "Allergy", "Antibiotic", "Cold and flu", "First aid", "Vitamins", "Other" };

    // Browsable(false) hides a property in the table. JsonIgnore keeps it out of the file.
    [Browsable(false)] public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = "";
    public string Category { get; set; } = "Other";
    public int Quantity { get; set; }
    public int Minimum { get; set; } = 5;
    [DisplayName("Expiry date")] public DateTime ExpiryDate { get; set; } = DateTime.Today.AddYears(1);

    [JsonIgnore, Browsable(false)] public bool IsExpired => ExpiryDate.Date < DateTime.Today;
    [JsonIgnore, Browsable(false)] public bool IsExpiringSoon => !IsExpired && ExpiryDate.Date <= DateTime.Today.AddDays(30);
    [JsonIgnore, Browsable(false)] public bool IsLow => Quantity <= Minimum;

    // The most urgent status is shown first.
    [JsonIgnore]
    public string Status => IsExpired ? "Expired" : IsExpiringSoon ? "Expiring soon" : IsLow ? "Low stock" : "OK";

    public Medicine Clone() => (Medicine)MemberwiseClone();
}

public class Dose
{
    [DisplayName("Medicine")] public string MedicineName { get; set; } = "";
    public int Amount { get; set; }
    [DisplayName("Taken at")] public DateTime TakenAt { get; set; }
}

public class AppData
{
    public List<Medicine> Medicines { get; set; } = new();
    public List<Dose> Doses { get; set; } = new();
}

// ===== 3. DATA STORE =====

public class DataStore
{
    private readonly string _path;

    public DataStore(string path)
    {
        _path = path;
    }

    public async Task<AppData> LoadAsync()
    {
        if (!File.Exists(_path)) return new AppData();
        string json = await File.ReadAllTextAsync(_path);
        try
        {
            return JsonSerializer.Deserialize<AppData>(json) ?? new AppData();
        }
        catch (JsonException)
        {
            // The file is damaged: keep a copy of it and start with an empty list.
            File.Copy(_path, _path + ".damaged", overwrite: true);
            return new AppData();
        }
    }

    public async Task SaveAsync(AppData data)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(_path)!);
        string json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });

        // Write a temporary file first, so the real file is never half written.
        await File.WriteAllTextAsync(_path + ".tmp", json);
        File.Copy(_path + ".tmp", _path, overwrite: true);
    }
}

// ===== 4. SERVICE =====

public class MedicineService
{
    private readonly DataStore _store;
    private AppData _data = new();

    public MedicineService(DataStore store)
    {
        _store = store;
    }

    public IReadOnlyList<Medicine> Medicines => _data.Medicines;

    public List<Dose> GetDoses() => _data.Doses.OrderByDescending(d => d.TakenAt).ToList();

    public async Task LoadAsync() => _data = await _store.LoadAsync();

    public List<Medicine> Search(string text, string category, string status) =>
        _data.Medicines
            .Where(m => m.Name.IndexOf(text.Trim(), StringComparison.OrdinalIgnoreCase) >= 0)
            .Where(m => category == "All categories" || m.Category == category)
            .Where(m => status == "All statuses" || m.Status == status)
            .OrderBy(m => m.Name)
            .ToList();

    // Returns an error message, or an empty text if the medicine is valid.
    public string Validate(Medicine medicine)
    {
        if (medicine.Name.Trim() == "") return "Please enter the name of the medicine.";
        bool exists = _data.Medicines.Any(m => m.Id != medicine.Id
            && m.Name.Equals(medicine.Name, StringComparison.OrdinalIgnoreCase)
            && m.ExpiryDate.Date == medicine.ExpiryDate.Date);
        return exists ? "This medicine is already in the list with the same expiry date." : "";
    }

    public Task AddAsync(Medicine medicine) =>
        ChangeAsync(data => data.Medicines.Add(medicine));

    public Task UpdateAsync(Medicine medicine) =>
        ChangeAsync(data => data.Medicines[data.Medicines.FindIndex(m => m.Id == medicine.Id)] = medicine);

    public Task DeleteAsync(Medicine medicine) =>
        ChangeAsync(data => data.Medicines.RemoveAll(m => m.Id == medicine.Id));

    // Takes one from the stock and writes it in the history.
    public Task TakeDoseAsync(Medicine medicine) => ChangeAsync(data =>
    {
        Medicine updated = medicine.Clone();
        updated.Quantity--;
        data.Medicines[data.Medicines.FindIndex(m => m.Id == medicine.Id)] = updated;
        data.Doses.Add(new Dose { MedicineName = medicine.Name, Amount = 1, TakenAt = DateTime.Now });
    });

    public Task AddSampleDataAsync() => ChangeAsync(data => data.Medicines.AddRange(new[]
    {
        new Medicine { Name = "Paracetamol", Category = "Pain relief", Quantity = 20 },
        new Medicine { Name = "Ibuprofen", Category = "Pain relief", Quantity = 4 },
        new Medicine { Name = "Cetirizine", Category = "Allergy", Quantity = 14, ExpiryDate = DateTime.Today.AddDays(18) },
        new Medicine { Name = "Amoxicillin", Category = "Antibiotic", Quantity = 8, ExpiryDate = DateTime.Today.AddDays(-40) },
        new Medicine { Name = "Vitamin D", Category = "Vitamins", Quantity = 60 }
    }));

    public Task ExportCsvAsync(string path)
    {
        var csv = new StringBuilder("Name,Category,Quantity,Minimum,ExpiryDate\n");
        foreach (Medicine m in _data.Medicines)
            csv.Append($"\"{m.Name.Replace("\"", "\"\"")}\",{m.Category},{m.Quantity},{m.Minimum},{m.ExpiryDate:yyyy-MM-dd}\n");
        return File.WriteAllTextAsync(path, csv.ToString(), new UTF8Encoding(true));
    }

    // Every change is made on a copy and saved first. If saving fails, the old data stays.
    private async Task ChangeAsync(Action<AppData> change)
    {
        var copy = new AppData { Medicines = _data.Medicines.ToList(), Doses = _data.Doses.ToList() };
        change(copy);
        await _store.SaveAsync(copy);
        _data = copy;
    }
}

// ===== 5. MEDICINE FORM =====

public class MedicineForm : Form
{
    private readonly MedicineService _service;
    private readonly TextBox _nameBox = new() { Width = 220, MaxLength = 60 };
    private readonly ComboBox _categoryBox = new() { Width = 220, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly NumericUpDown _quantityBox = new() { Maximum = 10000 };
    private readonly NumericUpDown _minimumBox = new() { Maximum = 10000 };
    private readonly DateTimePicker _expiryPicker = new() { Width = 220, Format = DateTimePickerFormat.Short };
    private readonly Label _errorLabel = new() { AutoSize = true, ForeColor = Color.Firebrick, MaximumSize = new Size(330, 0) };

    public MedicineForm(MedicineService service, Medicine medicine, string title)
    {
        _service = service;
        Medicine = medicine.Clone();

        Text = title;
        Font = new Font("Segoe UI", 10F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MaximizeBox = MinimizeBox = false;
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;

        var saveButton = new Button { Text = "Save", AutoSize = true };
        saveButton.Click += SaveButton_Click;
        AcceptButton = saveButton;

        var table = new TableLayoutPanel { ColumnCount = 2, AutoSize = true, Padding = new Padding(16) };
        AddRow(table, "Name", _nameBox);
        AddRow(table, "Category", _categoryBox);
        AddRow(table, "Quantity", _quantityBox);
        AddRow(table, "Warn me at", _minimumBox);
        AddRow(table, "Expiry date", _expiryPicker);
        AddRow(table, "", saveButton);
        table.Controls.Add(_errorLabel);
        table.SetColumnSpan(_errorLabel, 2);
        Controls.Add(table);

        _categoryBox.Items.AddRange(Medicine.Categories);
        _nameBox.Text = Medicine.Name;
        _categoryBox.SelectedItem = Medicine.Category;
        _quantityBox.Value = Medicine.Quantity;
        _minimumBox.Value = Medicine.Minimum;
        _expiryPicker.Value = Medicine.ExpiryDate;
    }

    public Medicine Medicine { get; }

    private static void AddRow(TableLayoutPanel table, string text, Control control)
    {
        table.Controls.Add(new Label { Text = text, AutoSize = true, Margin = new Padding(3, 7, 12, 3) });
        table.Controls.Add(control);
    }

    private void SaveButton_Click(object? sender, EventArgs e)
    {
        Medicine.Name = _nameBox.Text.Trim();
        Medicine.Category = _categoryBox.Text;
        Medicine.Quantity = (int)_quantityBox.Value;
        Medicine.Minimum = (int)_minimumBox.Value;
        Medicine.ExpiryDate = _expiryPicker.Value.Date;

        _errorLabel.Text = _service.Validate(Medicine);
        if (_errorLabel.Text == "") DialogResult = DialogResult.OK;
    }
}

// ===== 6. MAIN FORM =====

public class MainForm : Form
{
    private readonly MedicineService _service;
    private readonly Label _summaryLabel = new() { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(8, 12, 8, 12) };
    private readonly DataGridView _urgentGrid = CreateGrid();
    private readonly DataGridView _medicineGrid = CreateGrid();
    private readonly DataGridView _doseGrid = CreateGrid();
    private readonly TextBox _searchBox = new() { Width = 160 };
    private readonly ComboBox _categoryFilter = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 130 };
    private readonly ComboBox _statusFilter = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 130 };
    private readonly Panel _chart = new() { Dock = DockStyle.Fill, BackColor = Color.White };
    private bool _busy;

    public MainForm()
    {
        string folder = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        _service = new MedicineService(new DataStore(Path.Combine(folder, "MediTrackShort", "data.json")));

        Text = "MediTrack - Home medicine manager";
        Font = new Font("Segoe UI", 10F);
        ClientSize = new Size(1000, 600);
        StartPosition = FormStartPosition.CenterScreen;

        var tabs = new TabControl { Dock = DockStyle.Fill };
        tabs.TabPages.Add(CreateTab("Dashboard", _urgentGrid, _summaryLabel));
        tabs.TabPages.Add(CreateTab("Medicines", _medicineGrid, CreateToolbar()));
        tabs.TabPages.Add(CreateTab("Dose history", _doseGrid));
        tabs.TabPages.Add(CreateTab("Reports", _chart));
        tabs.TabPages.Add(CreateTab("About", new Label
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(16),
            Text = "MediTrack keeps a list of your medicines at home and warns you when they expire or run low.\n\n"
                 + "Add your medicines on the Medicines tab. Your data is saved automatically.\n\n"
                 + "MediTrack does not give medical advice. Please ask a doctor or pharmacist."
        }));
        Controls.Add(tabs);

        // Events: these methods run when something happens.
        Load += MainForm_Load;
        _searchBox.TextChanged += Filter_Changed;
        _categoryFilter.SelectedIndexChanged += Filter_Changed;
        _statusFilter.SelectedIndexChanged += Filter_Changed;
        _chart.Paint += Chart_Paint;
        _chart.Resize += (_, _) => _chart.Invalidate();
    }

    private Medicine? Selected => _medicineGrid.CurrentRow?.DataBoundItem as Medicine;

    // ----- Building the window -----

    private static TabPage CreateTab(string title, params Control[] controls)
    {
        var page = new TabPage(title) { Padding = new Padding(8) };
        page.Controls.AddRange(controls);
        return page;
    }

    private static DataGridView CreateGrid() => new()
    {
        Dock = DockStyle.Fill,
        ReadOnly = true,
        AllowUserToAddRows = false,
        RowHeadersVisible = false,
        MultiSelect = false,
        BackgroundColor = Color.White,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
    };

    private FlowLayoutPanel CreateToolbar()
    {
        _categoryFilter.Items.Add("All categories");
        _categoryFilter.Items.AddRange(Medicine.Categories);
        _categoryFilter.SelectedIndex = 0;
        _statusFilter.Items.AddRange(new object[] { "All statuses", "OK", "Low stock", "Expiring soon", "Expired" });
        _statusFilter.SelectedIndex = 0;

        var toolbar = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true };
        toolbar.Controls.Add(CreateButton("Add", AddButton_Click));
        toolbar.Controls.Add(CreateButton("Edit", EditButton_Click));
        toolbar.Controls.Add(CreateButton("Delete", DeleteButton_Click));
        toolbar.Controls.Add(CreateButton("Take one", DoseButton_Click));
        toolbar.Controls.Add(CreateButton("Export CSV", ExportButton_Click));
        toolbar.Controls.Add(new Label { Text = "Search", AutoSize = true, Margin = new Padding(12, 8, 3, 3) });
        toolbar.Controls.AddRange(new Control[] { _searchBox, _categoryFilter, _statusFilter });
        return toolbar;
    }

    private static Button CreateButton(string text, EventHandler onClick)
    {
        var button = new Button { Text = text, AutoSize = true };
        button.Click += onClick;
        return button;
    }

    // ----- Showing the data -----

    private void RefreshAll()
    {
        IReadOnlyList<Medicine> all = _service.Medicines;
        _summaryLabel.Text = $"All medicines: {all.Count}     Expired: {all.Count(m => m.IsExpired)}     "
            + $"Expiring soon: {all.Count(m => m.IsExpiringSoon)}     Low stock: {all.Count(m => m.IsLow)}\n\n"
            + "Needs your attention:";
        _urgentGrid.DataSource = all.Where(m => m.Status != "OK").OrderBy(m => m.ExpiryDate).ToList();
        _medicineGrid.DataSource = _service.Search(_searchBox.Text, _categoryFilter.Text, _statusFilter.Text);
        _doseGrid.DataSource = _service.GetDoses();
        _chart.Invalidate();
    }

    private void Chart_Paint(object? sender, PaintEventArgs e)
    {
        int line = Font.Height;
        int y = line;
        e.Graphics.DrawString("Medicines per category", Font, Brushes.Black, line, y);
        foreach (string category in Medicine.Categories)
        {
            y += line * 2;
            int count = _service.Medicines.Count(m => m.Category == category);
            int width = (_chart.Width - line * 12) * count / Math.Max(1, _service.Medicines.Count);
            e.Graphics.DrawString(category, Font, Brushes.Black, line, y);
            e.Graphics.FillRectangle(Brushes.Teal, line * 7, y, width, line);
            e.Graphics.DrawString(count.ToString(), Font, Brushes.Black, line * 7 + width + 5, y);
        }
    }

    // ----- Events -----

    private async void MainForm_Load(object? sender, EventArgs e)
    {
        try
        {
            await _service.LoadAsync();
        }
        catch (Exception error)
        {
            // Close the app, so an empty list never replaces the real data.
            MessageBox.Show("Your data could not be opened.\n\n" + error.Message, "MediTrack");
            Close();
            return;
        }

        RefreshAll();
        if (_service.Medicines.Count == 0 && Confirm("Your list is empty. Do you want to add sample data?"))
            await RunAsync(() => _service.AddSampleDataAsync());
    }

    private void Filter_Changed(object? sender, EventArgs e) => RefreshAll();

    private async void AddButton_Click(object? sender, EventArgs e)
    {
        using var form = new MedicineForm(_service, new Medicine(), "Add medicine");
        if (form.ShowDialog(this) == DialogResult.OK)
            await RunAsync(() => _service.AddAsync(form.Medicine));
    }

    private async void EditButton_Click(object? sender, EventArgs e)
    {
        if (Selected == null) return;
        using var form = new MedicineForm(_service, Selected, "Edit medicine");
        if (form.ShowDialog(this) == DialogResult.OK)
            await RunAsync(() => _service.UpdateAsync(form.Medicine));
    }

    private async void DeleteButton_Click(object? sender, EventArgs e)
    {
        Medicine? medicine = Selected;
        if (medicine != null && Confirm($"Delete {medicine.Name}?"))
            await RunAsync(() => _service.DeleteAsync(medicine));
    }

    private async void DoseButton_Click(object? sender, EventArgs e)
    {
        Medicine? medicine = Selected;
        if (medicine == null) return;
        if (medicine.IsExpired || medicine.Quantity == 0)
            MessageBox.Show("This medicine has expired or is out of stock.", "MediTrack");
        else
            await RunAsync(() => _service.TakeDoseAsync(medicine));
    }

    private async void ExportButton_Click(object? sender, EventArgs e)
    {
        using var dialog = new SaveFileDialog { Filter = "CSV file (*.csv)|*.csv", FileName = "medicines.csv" };
        if (dialog.ShowDialog(this) == DialogResult.OK)
            await RunAsync(() => _service.ExportCsvAsync(dialog.FileName));
    }

    // ----- Helpers -----

    private static bool Confirm(string question) =>
        MessageBox.Show(question, "MediTrack", MessageBoxButtons.YesNo) == DialogResult.Yes;

    // Runs one action at a time, shows errors as a message and refreshes the screen.
    private async Task RunAsync(Func<Task> action)
    {
        if (_busy) return;
        _busy = true;
        try
        {
            await action();
            RefreshAll();
        }
        catch (Exception error)
        {
            MessageBox.Show("This did not work. Please try again.\n\n" + error.Message, "MediTrack");
        }
        finally
        {
            _busy = false;
        }
    }
}
