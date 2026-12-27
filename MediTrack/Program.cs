using MediTrack.Data;
using MediTrack.Forms;
using MediTrack.Services;
using MediTrack.UI;

namespace MediTrack;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        // Last safety net: an unexpected error shows a message instead of closing the app.
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (_, e) => Dialogs.ShowError(e.Exception);

        var service = new MedicineService(new JsonDataStore(JsonDataStore.DefaultPath));
        Application.Run(new MainForm(service));
    }
}
