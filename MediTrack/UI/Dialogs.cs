using MediTrack.Services;

namespace MediTrack.UI;

/// <summary>All message boxes of the app, so they look and sound the same.</summary>
public static class Dialogs
{
    private const string Title = "MediTrack";

    public static void ShowInfo(string message) =>
        MessageBox.Show(message, Title, MessageBoxButtons.OK, MessageBoxIcon.Information);

    public static void ShowWarning(string message) =>
        MessageBox.Show(message, Title, MessageBoxButtons.OK, MessageBoxIcon.Warning);

    public static bool Confirm(string question) =>
        MessageBox.Show(question, Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question,
            MessageBoxDefaultButton.Button2) == DialogResult.Yes;

    public static void ShowError(Exception error) => ShowWarning(Describe(error));

    /// <summary>Turns a technical error into a sentence the user understands.</summary>
    public static string Describe(Exception error) => error switch
    {
        MedicineRuleException or FormatException => error.Message,
        UnauthorizedAccessException =>
            "MediTrack is not allowed to use this file or folder. Please choose another place.",
        IOException =>
            "The file could not be read or saved. Check that it is not open in another program "
            + "and that the disk is not full, then try again.",
        _ => "Something went wrong and the action was not completed.\n\nDetails: " + error.Message
    };
}
