namespace MediTrack.Services;

/// <summary>A rule of the app was broken. The message is written for the user.</summary>
public class MedicineRuleException : Exception
{
    public MedicineRuleException(string message) : base(message)
    {
    }
}
