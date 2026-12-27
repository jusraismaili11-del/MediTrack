namespace MediTrack.Pages;

partial class HelpPage
{
    /// <summary>Required designer variable.</summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>Clean up any resources being used.</summary>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        this.safetyLabel = new System.Windows.Forms.Label();
        this.versionLabel = new System.Windows.Forms.Label();
        this.aboutTitle = new System.Windows.Forms.Label();
        this.helpLabel = new System.Windows.Forms.Label();
        this.helpTitle = new System.Windows.Forms.Label();
        this.titleLabel = new System.Windows.Forms.Label();
        this.SuspendLayout();
        //
        // safetyLabel
        //
        this.safetyLabel.Name = "safetyLabel";
        this.safetyLabel.AutoSize = true;
        this.safetyLabel.Dock = System.Windows.Forms.DockStyle.Top;
        this.safetyLabel.Padding = new System.Windows.Forms.Padding(0, 8, 0, 0);
        this.safetyLabel.Text = "MediTrack only keeps a list. It does not give medical advice.\nPlease ask a doctor or pharmacist about medicines and doses.";
        this.safetyLabel.TabIndex = 5;
        //
        // versionLabel
        //
        this.versionLabel.Name = "versionLabel";
        this.versionLabel.AutoSize = true;
        this.versionLabel.Dock = System.Windows.Forms.DockStyle.Top;
        this.versionLabel.Text = "Version";
        this.versionLabel.TabIndex = 4;
        //
        // aboutTitle
        //
        this.aboutTitle.Name = "aboutTitle";
        this.aboutTitle.AutoSize = true;
        this.aboutTitle.Dock = System.Windows.Forms.DockStyle.Top;
        this.aboutTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
        this.aboutTitle.Padding = new System.Windows.Forms.Padding(0, 24, 0, 8);
        this.aboutTitle.Text = "About";
        this.aboutTitle.TabIndex = 3;
        //
        // helpLabel
        //
        this.helpLabel.Name = "helpLabel";
        this.helpLabel.AutoSize = true;
        this.helpLabel.Dock = System.Windows.Forms.DockStyle.Top;
        this.helpLabel.Text = "1.  Add your medicines on the Medicines page. Set a minimum quantity so the app can warn you in time.\n2.  Use \"Take dose\" when you take a medicine. The stock goes down and the dose is saved in the history.\n3.  Check the Dashboard. Click a card to see the medicines behind the number.\n4.  Click a column title to sort. Click it again to turn the order around.\n5.  Use \"Export CSV\" to open your list in Excel, and \"Import CSV\" to add a list.\n6.  Save a text report on the Reports page.\n\nYour data is saved automatically on this computer only.";
        this.helpLabel.TabIndex = 2;
        //
        // helpTitle
        //
        this.helpTitle.Name = "helpTitle";
        this.helpTitle.AutoSize = true;
        this.helpTitle.Dock = System.Windows.Forms.DockStyle.Top;
        this.helpTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
        this.helpTitle.Padding = new System.Windows.Forms.Padding(0, 0, 0, 8);
        this.helpTitle.Text = "How to use MediTrack";
        this.helpTitle.TabIndex = 1;
        //
        // titleLabel
        //
        this.titleLabel.Name = "titleLabel";
        this.titleLabel.AutoSize = true;
        this.titleLabel.Dock = System.Windows.Forms.DockStyle.Top;
        this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
        this.titleLabel.Padding = new System.Windows.Forms.Padding(0, 0, 0, 12);
        this.titleLabel.Text = "Help and about";
        this.titleLabel.TabIndex = 0;
        //
        // HelpPage
        //
        this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
        this.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.Padding = new System.Windows.Forms.Padding(24, 20, 24, 16);
        this.Size = new System.Drawing.Size(880, 600);
        this.Controls.Add(this.safetyLabel);
        this.Controls.Add(this.versionLabel);
        this.Controls.Add(this.aboutTitle);
        this.Controls.Add(this.helpLabel);
        this.Controls.Add(this.helpTitle);
        this.Controls.Add(this.titleLabel);
        this.Name = "HelpPage";
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.Label safetyLabel;
    private System.Windows.Forms.Label versionLabel;
    private System.Windows.Forms.Label aboutTitle;
    private System.Windows.Forms.Label helpLabel;
    private System.Windows.Forms.Label helpTitle;
    private System.Windows.Forms.Label titleLabel;
}
