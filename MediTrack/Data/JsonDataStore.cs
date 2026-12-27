using System.Text.Json;
using MediTrack.Models;

namespace MediTrack.Data;

/// <summary>
/// Stores the data as JSON. A save writes a temporary file first and then swaps it in,
/// so the real file is never half written. The previous version is kept as a backup.
/// </summary>
public class JsonDataStore : IDataStore
{
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };
    private readonly string _path;

    public JsonDataStore(string path)
    {
        _path = path;
    }

    public static string DefaultPath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "MediTrack", "data.json");

    private string BackupPath => _path + ".bak";

    public async Task<LoadResult> LoadAsync()
    {
        if (File.Exists(_path))
        {
            AppData? data = await TryReadAsync(_path);
            if (data != null) return new LoadResult(data);

            // Keep the damaged file so nothing is lost, then try the backup.
            string damagedCopy = $"{_path}.damaged-{DateTime.Now:yyyyMMdd-HHmmss}";
            File.Copy(_path, damagedCopy, overwrite: true);
            File.Delete(_path);

            AppData? backup = File.Exists(BackupPath) ? await TryReadAsync(BackupPath) : null;
            string result = backup != null
                ? "The last backup was loaded, so your most recent change may be missing."
                : "No backup was found, so the app starts with an empty list.";
            return new LoadResult(backup ?? new AppData(),
                $"The data file was damaged. {result}\n\nThe damaged file was kept here:\n{damagedCopy}");
        }

        if (File.Exists(BackupPath))
        {
            AppData? backup = await TryReadAsync(BackupPath);
            if (backup != null)
                return new LoadResult(backup, "The data file was missing, so the last backup was loaded.");
        }

        return new LoadResult(new AppData());
    }

    public async Task SaveAsync(AppData data)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(_path)!);

        string temporaryPath = _path + ".tmp";
        await File.WriteAllTextAsync(temporaryPath, JsonSerializer.Serialize(data, Options));

        if (File.Exists(_path))
            File.Replace(temporaryPath, _path, BackupPath);
        else
            File.Move(temporaryPath, _path);
    }

    /// <summary>Returns null if the content is not valid. Disk errors are not hidden.</summary>
    private static async Task<AppData?> TryReadAsync(string path)
    {
        string json = await File.ReadAllTextAsync(path);
        try
        {
            AppData? data = JsonSerializer.Deserialize<AppData>(json);
            return data?.Medicines == null || data.Doses == null
                   || data.Medicines.Any(m => m?.Name == null || m.Category == null
                                              || m.Strength == null || m.Notes == null)
                   || data.Doses.Any(d => d?.MedicineName == null)
                ? null
                : data;
        }
        catch (JsonException)
        {
            return null;
        }
    }
}
