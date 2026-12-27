namespace MediTrack.Models;

/// <summary>Everything the app saves in its data file.</summary>
public class AppData
{
    public List<Medicine> Medicines { get; set; } = new();
    public List<DoseRecord> Doses { get; set; } = new();
    public bool DarkMode { get; set; }

    /// <summary>Copies the lists so a change can be saved before it becomes visible.</summary>
    public AppData Copy() => new()
    {
        Medicines = new List<Medicine>(Medicines),
        Doses = new List<DoseRecord>(Doses),
        DarkMode = DarkMode
    };
}
