using System.Text;
using MediTrack.Models;

namespace MediTrack.Services;

/// <summary>Creates the text report.</summary>
public static class ReportBuilder
{
    public static string Build(MedicineService service)
    {
        MedicineSummary summary = service.GetSummary();
        var report = new StringBuilder();

        report.AppendLine("MEDITRACK REPORT");
        report.AppendLine($"Created: {DateTime.Now:dd.MM.yyyy HH:mm}");

        AddTitle(report, "Summary");
        report.AppendLine($"All medicines:  {summary.Total}");
        report.AppendLine($"Expired:        {summary.Expired}");
        report.AppendLine($"Expiring soon:  {summary.ExpiringSoon}");
        report.AppendLine($"Low stock:      {summary.LowStock}");

        AddTitle(report, "Needs attention");
        List<Medicine> urgent = service.GetNeedingAttention();
        if (urgent.Count == 0) report.AppendLine("Nothing. Everything is in order.");
        foreach (Medicine m in urgent)
            report.AppendLine($"- {m.Name} {m.Strength}".TrimEnd()
                              + $": {m.StatusText}, {m.Quantity} left, expires {m.ExpiryDate:dd.MM.yyyy}");

        AddTitle(report, "Medicines per category");
        foreach (KeyValuePair<string, int> pair in service.CountByCategory())
            report.AppendLine($"{pair.Key,-14} {pair.Value}");

        AddTitle(report, "Doses in the last 7 days");
        foreach (KeyValuePair<string, int> pair in service.CountDosesPerDay(7))
            report.AppendLine($"{pair.Key,-14} {pair.Value}");

        return report.ToString();
    }

    private static void AddTitle(StringBuilder report, string title)
    {
        report.AppendLine();
        report.AppendLine(title);
        report.AppendLine(new string('-', title.Length));
    }
}
