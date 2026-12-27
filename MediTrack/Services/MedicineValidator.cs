using MediTrack.Models;

namespace MediTrack.Services;

/// <summary>All rules for a valid medicine, in one place.</summary>
public static class MedicineValidator
{
    public const int MaxNameLength = 60;
    public const int MaxQuantity = 10000;

    /// <summary>Returns the error message for each invalid property. Empty means valid.</summary>
    public static Dictionary<string, string> Validate(Medicine medicine)
    {
        var errors = new Dictionary<string, string>();

        if (string.IsNullOrWhiteSpace(medicine.Name))
            errors[nameof(Medicine.Name)] = "Please enter the name of the medicine.";
        else if (medicine.Name.Length > MaxNameLength)
            errors[nameof(Medicine.Name)] = $"The name can have at most {MaxNameLength} characters.";

        if (!MedicineCategories.All.Contains(medicine.Category))
            errors[nameof(Medicine.Category)] = "Please choose a category from the list.";

        if (medicine.Quantity < 0 || medicine.Quantity > MaxQuantity)
            errors[nameof(Medicine.Quantity)] = $"The quantity must be between 0 and {MaxQuantity}.";

        if (medicine.MinimumQuantity < 0 || medicine.MinimumQuantity > MaxQuantity)
            errors[nameof(Medicine.MinimumQuantity)] = $"The minimum must be between 0 and {MaxQuantity}.";

        return errors;
    }
}
