using System.Text.Json.Serialization;

namespace MediTrack.Models;

/// <summary>One medicine kept at home.</summary>
public class Medicine
{
    /// <summary>How many days before the expiry date the app starts to warn.</summary>
    public const int ExpiryWarningDays = 30;

    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = "";
    public string Category { get; set; } = MedicineCategories.Other;
    public string Strength { get; set; } = "";
    public int Quantity { get; set; }
    public int MinimumQuantity { get; set; } = 5;
    public DateTime ExpiryDate { get; set; } = DateTime.Today.AddYears(1);
    public string Notes { get; set; } = "";

    [JsonIgnore]
    public bool IsExpired => ExpiryDate.Date < DateTime.Today;

    [JsonIgnore]
    public bool IsExpiringSoon =>
        !IsExpired && ExpiryDate.Date <= DateTime.Today.AddDays(ExpiryWarningDays);

    [JsonIgnore]
    public bool IsLowStock => Quantity <= MinimumQuantity;

    /// <summary>The most urgent status, used for display and statistics.</summary>
    [JsonIgnore]
    public MedicineStatus Status =>
        IsExpired ? MedicineStatus.Expired
        : IsExpiringSoon ? MedicineStatus.ExpiringSoon
        : IsLowStock ? MedicineStatus.LowStock
        : MedicineStatus.Ok;

    [JsonIgnore]
    public string StatusText => Status.ToDisplayText();

    /// <summary>Two entries are the same medicine if name, strength and expiry date match.</summary>
    public bool IsSameAs(Medicine other) =>
        string.Equals(Name, other.Name, StringComparison.OrdinalIgnoreCase)
        && string.Equals(Strength, other.Strength, StringComparison.OrdinalIgnoreCase)
        && ExpiryDate.Date == other.ExpiryDate.Date;

    public Medicine Clone() => (Medicine)MemberwiseClone();
}
