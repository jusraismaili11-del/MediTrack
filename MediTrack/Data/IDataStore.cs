using MediTrack.Models;

namespace MediTrack.Data;

/// <summary>Loads and saves the app data. The rest of the app does not know how.</summary>
public interface IDataStore
{
    Task<LoadResult> LoadAsync();
    Task SaveAsync(AppData data);
}

public class LoadResult
{
    public LoadResult(AppData data, string? warning = null)
    {
        Data = data;
        Warning = warning;
    }

    public AppData Data { get; }

    /// <summary>A message for the user if the file was damaged, otherwise null.</summary>
    public string? Warning { get; }
}
