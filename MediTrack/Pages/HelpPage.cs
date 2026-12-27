namespace MediTrack.Pages;

/// <summary>Short instructions and information about the app.</summary>
public partial class HelpPage : PageControl
{
    public HelpPage()
    {
        InitializeComponent();
        versionLabel.Text = "Version " + Application.ProductVersion.Split('+')[0];
    }
}
