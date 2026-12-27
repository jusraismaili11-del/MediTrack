using System.Globalization;
using System.Text;
using MediTrack.Models;

namespace MediTrack.Data;

/// <summary>Converts medicines to CSV text and back.</summary>
public static class MedicineCsv
{
    private const string DateFormat = "yyyy-MM-dd";
    private static readonly string[] Header =
        { "Name", "Category", "Strength", "Quantity", "MinimumQuantity", "ExpiryDate", "Notes" };

    public static string Write(IEnumerable<Medicine> medicines)
    {
        var csv = new StringBuilder();
        csv.AppendLine(string.Join(",", Header));
        foreach (Medicine m in medicines)
        {
            string[] fields =
            {
                m.Name, m.Category, m.Strength,
                m.Quantity.ToString(CultureInfo.InvariantCulture),
                m.MinimumQuantity.ToString(CultureInfo.InvariantCulture),
                m.ExpiryDate.ToString(DateFormat, CultureInfo.InvariantCulture),
                m.Notes
            };
            csv.AppendLine(string.Join(",", fields.Select(Escape)));
        }
        return csv.ToString();
    }

    /// <summary>Reads CSV text. Rows that cannot be understood are counted in badRows.</summary>
    /// <exception cref="FormatException">The header does not match a MediTrack file.</exception>
    public static List<Medicine> Read(string text, out int badRows)
    {
        text = text.TrimStart('\uFEFF');

        // Excel uses semicolons in many European countries, so both separators are accepted.
        string firstLine = text.Split('\n')[0];
        char separator = firstLine.Contains(';') ? ';' : ',';
        List<List<string>> rows = SplitRows(text, separator);

        if (rows.Count == 0 || !rows[0].Select(h => h.Trim()).SequenceEqual(Header, StringComparer.OrdinalIgnoreCase))
            throw new FormatException("This is not a MediTrack CSV file. The first line must be: "
                                      + string.Join(",", Header));

        var medicines = new List<Medicine>();
        badRows = 0;
        foreach (List<string> row in rows.Skip(1))
        {
            if (TryParse(row, out Medicine medicine)) medicines.Add(medicine);
            else badRows++;
        }
        return medicines;
    }

    private static bool TryParse(List<string> row, out Medicine medicine)
    {
        medicine = new Medicine();
        if (row.Count != Header.Length
            || !int.TryParse(row[3], NumberStyles.Integer, CultureInfo.InvariantCulture, out int quantity)
            || !int.TryParse(row[4], NumberStyles.Integer, CultureInfo.InvariantCulture, out int minimum)
            || !DateTime.TryParseExact(row[5].Trim(), DateFormat, CultureInfo.InvariantCulture,
                DateTimeStyles.None, out DateTime expiryDate))
            return false;

        string category = row[1].Trim();
        medicine.Name = row[0].Trim();
        medicine.Category = MedicineCategories.All.FirstOrDefault(
            c => c.Equals(category, StringComparison.OrdinalIgnoreCase)) ?? MedicineCategories.Other;
        medicine.Strength = row[2].Trim();
        medicine.Quantity = quantity;
        medicine.MinimumQuantity = minimum;
        medicine.ExpiryDate = expiryDate;
        medicine.Notes = row[6].Trim();
        return true;
    }

    private static string Escape(string field) =>
        field.IndexOfAny(new[] { ',', ';', '"', '\n', '\r' }) >= 0
            ? "\"" + field.Replace("\"", "\"\"") + "\""
            : field;

    /// <summary>Splits CSV text into rows and fields, including quoted fields with line breaks.</summary>
    private static List<List<string>> SplitRows(string text, char separator)
    {
        var rows = new List<List<string>>();
        var row = new List<string>();
        var field = new StringBuilder();
        bool quoted = false;

        void EndRow()
        {
            row.Add(field.ToString());
            field.Clear();
            if (row.Any(f => f.Trim().Length > 0)) rows.Add(row);
            row = new List<string>();
        }

        for (int i = 0; i < text.Length; i++)
        {
            char c = text[i];
            if (quoted)
            {
                if (c != '"') field.Append(c);
                else if (i + 1 < text.Length && text[i + 1] == '"') { field.Append('"'); i++; }
                else quoted = false;
            }
            else if (c == '"') quoted = true;
            else if (c == separator) { row.Add(field.ToString()); field.Clear(); }
            else if (c == '\n') EndRow();
            else if (c != '\r') field.Append(c);
        }
        EndRow();
        return rows;
    }
}
