namespace MediTrack.Models;

public enum StatusFilter
{
    All,
    Ok,
    LowStock,
    ExpiringSoon,
    Expired
}

public enum SortField
{
    Name,
    Category,
    Quantity,
    ExpiryDate
}

/// <summary>Describes what to search for, how to filter and how to sort.</summary>
public class MedicineQuery
{
    public string Text { get; set; } = "";

    /// <summary>Null means every category.</summary>
    public string? Category { get; set; }

    public StatusFilter Status { get; set; } = StatusFilter.All;
    public SortField SortBy { get; set; } = SortField.Name;
    public bool Descending { get; set; }
}
