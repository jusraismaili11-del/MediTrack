using System.Text;
using MediTrack.Data;
using MediTrack.Models;

namespace MediTrack.Services;

/// <summary>
/// The logic of the app: create, read, update and delete, search, doses,
/// statistics, import and export. It does not know anything about the screens.
/// </summary>
public class MedicineService
{
    private readonly IDataStore _store;
    private readonly SemaphoreSlim _saveLock = new(1, 1);
    private AppData _data = new();

    public MedicineService(IDataStore store)
    {
        _store = store;
    }

    /// <summary>Raised after every successful change, so the screens can refresh.</summary>
    public event EventHandler? DataChanged;

    public bool DarkMode => _data.DarkMode;

    public bool IsSaving => _saveLock.CurrentCount == 0;

    /// <summary>Loads the saved data. Returns a warning for the user, or null.</summary>
    public async Task<string?> LoadAsync()
    {
        LoadResult result = await _store.LoadAsync();
        _data = result.Data;
        DataChanged?.Invoke(this, EventArgs.Empty);
        return result.Warning;
    }

    // ----- Read -----

    public List<Medicine> Search(MedicineQuery query)
    {
        string text = query.Text.Trim();
        IEnumerable<Medicine> found = _data.Medicines
            .Where(m => Contains(m.Name, text) || Contains(m.Strength, text) || Contains(m.Notes, text))
            .Where(m => query.Category == null || m.Category == query.Category)
            .Where(m => MatchesStatus(m, query.Status));

        found = query.SortBy switch
        {
            SortField.Category => Sort(found, m => m.Category, query.Descending),
            SortField.Quantity => Sort(found, m => m.Quantity, query.Descending),
            SortField.ExpiryDate => Sort(found, m => m.ExpiryDate, query.Descending),
            _ => Sort(found, m => m.Name, query.Descending)
        };
        return found.ToList();
    }

    /// <summary>Medicines that are expired, expiring soon or low, most urgent first.</summary>
    public List<Medicine> GetNeedingAttention() =>
        _data.Medicines.Where(m => m.Status != MedicineStatus.Ok)
            .OrderByDescending(m => m.Status)
            .ThenBy(m => m.ExpiryDate)
            .ToList();

    public List<DoseRecord> GetDoses(string text, DateTime from, DateTime to) =>
        _data.Doses.Where(d => Contains(d.MedicineName, text.Trim()))
            .Where(d => d.TakenAt.Date >= from.Date && d.TakenAt.Date <= to.Date)
            .OrderByDescending(d => d.TakenAt)
            .ToList();

    public MedicineSummary GetSummary() => new()
    {
        Total = _data.Medicines.Count,
        Expired = _data.Medicines.Count(m => m.IsExpired),
        ExpiringSoon = _data.Medicines.Count(m => m.IsExpiringSoon),
        LowStock = _data.Medicines.Count(m => m.IsLowStock)
    };

    public List<KeyValuePair<string, int>> CountByCategory() =>
        _data.Medicines.GroupBy(m => m.Category)
            .Select(g => new KeyValuePair<string, int>(g.Key, g.Count()))
            .OrderByDescending(p => p.Value)
            .ThenBy(p => p.Key)
            .ToList();

    /// <summary>Doses taken on each of the last days, oldest first, including days without any.</summary>
    public List<KeyValuePair<string, int>> CountDosesPerDay(int days) =>
        Enumerable.Range(0, days)
            .Select(i => DateTime.Today.AddDays(i - days + 1))
            .Select(day => new KeyValuePair<string, int>(
                day.ToString("ddd dd.MM"), _data.Doses.Count(d => d.TakenAt.Date == day)))
            .ToList();

    // ----- Create, update, delete -----

    public Task AddAsync(Medicine medicine) => ChangeAsync(data =>
    {
        EnsureValid(medicine, data);
        data.Medicines.Add(medicine);
    });

    public Task UpdateAsync(Medicine medicine) => ChangeAsync(data =>
    {
        EnsureValid(medicine, data);
        data.Medicines[FindIndex(data, medicine.Id)] = medicine;
    });

    public Task DeleteAsync(Guid id) => ChangeAsync(data => data.Medicines.RemoveAt(FindIndex(data, id)));

    public Task AddSampleDataAsync() => ChangeAsync(data =>
        data.Medicines.AddRange(SampleData.Create().Where(s => !data.Medicines.Any(m => m.IsSameAs(s)))));

    /// <summary>Records a dose and takes the amount out of the stock.</summary>
    public Task TakeDoseAsync(Guid id, int amount) => ChangeAsync(data =>
    {
        int index = FindIndex(data, id);
        Medicine updated = data.Medicines[index].Clone();
        if (updated.IsExpired)
            throw new MedicineRuleException($"{updated.Name} has expired, so a dose cannot be recorded.");
        if (amount < 1 || amount > updated.Quantity)
            throw new MedicineRuleException($"The amount must be between 1 and {updated.Quantity}.");

        updated.Quantity -= amount;
        data.Medicines[index] = updated;
        data.Doses.Add(new DoseRecord
        {
            MedicineId = id,
            MedicineName = updated.Name,
            Amount = amount,
            TakenAt = DateTime.Now
        });
    });

    public Task SetDarkModeAsync(bool darkMode) => ChangeAsync(data => data.DarkMode = darkMode);

    // ----- Import, export, report -----

    // The UTF-8 mark at the start makes Excel show letters such as č, š and Cyrillic correctly.
    public Task ExportCsvAsync(string path, IEnumerable<Medicine> medicines) =>
        File.WriteAllTextAsync(path, MedicineCsv.Write(medicines), new UTF8Encoding(true));

    public async Task<ImportResult> ImportCsvAsync(string path)
    {
        string text = await File.ReadAllTextAsync(path);
        List<Medicine> imported = MedicineCsv.Read(text, out int badRows);
        var result = new ImportResult { Invalid = badRows };

        await ChangeAsync(data =>
        {
            foreach (Medicine medicine in imported)
            {
                if (MedicineValidator.Validate(medicine).Count > 0) result.Invalid++;
                else if (data.Medicines.Any(m => m.IsSameAs(medicine))) result.Duplicates++;
                else
                {
                    data.Medicines.Add(medicine);
                    result.Added++;
                }
            }
        });
        return result;
    }

    public Task ExportReportAsync(string path) =>
        File.WriteAllTextAsync(path, ReportBuilder.Build(this), new UTF8Encoding(true));

    // ----- Helpers -----

    /// <summary>
    /// Every change goes through here. The change is made on a copy and saved first.
    /// If saving fails, the app keeps the old data, so screen and file always match.
    /// </summary>
    private async Task ChangeAsync(Action<AppData> change)
    {
        await _saveLock.WaitAsync();
        try
        {
            AppData copy = _data.Copy();
            change(copy);
            await _store.SaveAsync(copy);
            _data = copy;
        }
        finally
        {
            _saveLock.Release();
        }
        DataChanged?.Invoke(this, EventArgs.Empty);
    }

    private static void EnsureValid(Medicine medicine, AppData data)
    {
        Dictionary<string, string> errors = MedicineValidator.Validate(medicine);
        if (errors.Count > 0)
            throw new MedicineRuleException(string.Join("\n", errors.Values));
        if (data.Medicines.Any(m => m.Id != medicine.Id && m.IsSameAs(medicine)))
            throw new MedicineRuleException(
                "This medicine is already in the list with the same strength and expiry date.");
    }

    private static int FindIndex(AppData data, Guid id)
    {
        int index = data.Medicines.FindIndex(m => m.Id == id);
        if (index < 0) throw new MedicineRuleException("This medicine no longer exists.");
        return index;
    }

    private static bool MatchesStatus(Medicine medicine, StatusFilter filter) => filter switch
    {
        StatusFilter.Ok => medicine.Status == MedicineStatus.Ok,
        StatusFilter.LowStock => medicine.IsLowStock,
        StatusFilter.ExpiringSoon => medicine.IsExpiringSoon,
        StatusFilter.Expired => medicine.IsExpired,
        _ => true
    };

    private static bool Contains(string value, string text) =>
        value.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0;

    private static IEnumerable<Medicine> Sort<TKey>(
        IEnumerable<Medicine> items, Func<Medicine, TKey> key, bool descending) =>
        descending ? items.OrderByDescending(key) : items.OrderBy(key);
}
