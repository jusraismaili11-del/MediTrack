namespace MediTrack.Models;

/// <summary>The fixed list of categories offered in the app.</summary>
public static class MedicineCategories
{
    public const string Other = "Other";

    public static readonly IReadOnlyList<string> All = new[]
    {
        "Pain relief", "Allergy", "Antibiotic", "Cold and flu",
        "Digestion", "First aid", "Vitamins", Other
    };
}
