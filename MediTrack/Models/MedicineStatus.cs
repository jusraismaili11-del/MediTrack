namespace MediTrack.Models;

public enum MedicineStatus
{
    Ok,
    LowStock,
    ExpiringSoon,
    Expired
}

public static class MedicineStatusExtensions
{
    public static string ToDisplayText(this MedicineStatus status) => status switch
    {
        MedicineStatus.Expired => "Expired",
        MedicineStatus.ExpiringSoon => "Expiring soon",
        MedicineStatus.LowStock => "Low stock",
        _ => "OK"
    };
}
