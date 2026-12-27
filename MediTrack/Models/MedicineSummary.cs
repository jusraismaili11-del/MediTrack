namespace MediTrack.Models;

/// <summary>
/// Totals for the dashboard. A medicine can be counted twice, for example
/// when it is both expiring soon and low in stock.
/// </summary>
public class MedicineSummary
{
    public int Total { get; set; }
    public int Expired { get; set; }
    public int ExpiringSoon { get; set; }
    public int LowStock { get; set; }
}
