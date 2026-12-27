namespace MediTrack.Models;

/// <summary>
/// One dose that was taken. It is linked to a medicine by MedicineId. The name is
/// also stored so the history stays readable after the medicine is deleted.
/// </summary>
public class DoseRecord
{
    public Guid MedicineId { get; set; }
    public string MedicineName { get; set; } = "";
    public int Amount { get; set; }
    public DateTime TakenAt { get; set; }
}
