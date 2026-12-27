using MediTrack.Services;
using MediTrack.UI;

namespace MediTrack.Pages;

/// <summary>The shared base of every page inside the main window.</summary>
public class PageControl : UserControl
{
    private bool _busy;

    /// <summary>Is null until the main window attaches the page.</summary>
    protected MedicineService? Service { get; private set; }

    public void Attach(MedicineService service)
    {
        Service = service;
    }

    /// <summary>Shows the current data. Called when the page opens and after each change.</summary>
    public virtual void RefreshPage()
    {
    }

    /// <summary>
    /// Runs an action without freezing the window. Errors are shown as friendly messages,
    /// and a second click is ignored while the first action is still running.
    /// </summary>
    protected async Task RunAsync(Func<MedicineService, Task> action)
    {
        if (_busy || Service == null) return;
        _busy = true;
        UseWaitCursor = true;
        try
        {
            await action(Service);
        }
        catch (Exception error)
        {
            Dialogs.ShowError(error);
        }
        finally
        {
            UseWaitCursor = false;
            _busy = false;
        }
    }

    protected static void PaintStatusCell(DataGridViewCellFormattingEventArgs e, Models.MedicineStatus status)
    {
        if (e.CellStyle == null) return;
        Color color = status switch
        {
            Models.MedicineStatus.Expired => Theme.Current.Danger,
            Models.MedicineStatus.Ok => Theme.Current.Good,
            _ => Theme.Current.Warning
        };
        e.CellStyle.ForeColor = color;
        e.CellStyle.SelectionForeColor = color;
    }
}
