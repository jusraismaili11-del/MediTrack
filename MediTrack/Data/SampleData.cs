using MediTrack.Models;

namespace MediTrack.Data;

/// <summary>Example medicines for trying out the app. Dates are relative to today.</summary>
public static class SampleData
{
    public static List<Medicine> Create() => new()
    {
        New("Paracetamol", "Pain relief", "500 mg", 20, 6, 400),
        New("Ibuprofen", "Pain relief", "400 mg", 4, 6, 250),
        New("Cetirizine", "Allergy", "10 mg", 14, 5, 18),
        New("Amoxicillin", "Antibiotic", "500 mg", 8, 2, -40),
        New("Nasal spray", "Cold and flu", "10 ml", 1, 1, 90),
        New("Throat lozenges", "Cold and flu", "", 24, 8, 300),
        New("Antacid tablets", "Digestion", "", 30, 10, 500),
        New("Bandages", "First aid", "", 12, 5, 900),
        New("Antiseptic cream", "First aid", "30 g", 1, 0, -5),
        New("Vitamin D", "Vitamins", "1000 IU", 60, 15, 600)
    };

    private static Medicine New(string name, string category, string strength,
        int quantity, int minimum, int expiresInDays) => new()
    {
        Name = name,
        Category = category,
        Strength = strength,
        Quantity = quantity,
        MinimumQuantity = minimum,
        ExpiryDate = DateTime.Today.AddDays(expiresInDays)
    };
}
