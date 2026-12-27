namespace MediTrack.Services;

public class ImportResult
{
    public int Added { get; set; }
    public int Duplicates { get; set; }
    public int Invalid { get; set; }
}
