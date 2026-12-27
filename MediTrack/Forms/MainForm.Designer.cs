namespace MediTrack.Forms;

partial class MainForm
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
        this.contentPanel = new System.Windows.Forms.Panel();
        this.menuPanel = new System.Windows.Forms.Panel();
        this.statusStrip = new System.Windows.Forms.StatusStrip();
        this.statusLabel = new System.Windows.Forms.ToolStripStatusLabel();
        this.helpButton = new System.Windows.Forms.Button();
        this.reportsButton = new System.Windows.Forms.Button();
        this.historyButton = new System.Windows.Forms.Button();
        this.medicinesButton = new System.Windows.Forms.Button();
        this.dashboardButton = new System.Windows.Forms.Button();
        this.logoLabel = new System.Windows.Forms.Label();
        this.themeButton = new System.Windows.Forms.Button();
        this.contentPanel.SuspendLayout();
        this.menuPanel.SuspendLayout();
        this.statusStrip.SuspendLayout();
        this.SuspendLayout();
        //
        // contentPanel
        //
        this.contentPanel.Name = "contentPanel";
        this.contentPanel.Dock = System.Windows.Forms.DockStyle.Fill;
        this.contentPanel.TabIndex = 2;
        //
        // menuPanel
        //
        this.menuPanel.Controls.Add(this.helpButton);
        this.menuPanel.Controls.Add(this.reportsButton);
        this.menuPanel.Controls.Add(this.historyButton);
        this.menuPanel.Controls.Add(this.medicinesButton);
        this.menuPanel.Controls.Add(this.dashboardButton);
        this.menuPanel.Controls.Add(this.logoLabel);
        this.menuPanel.Controls.Add(this.themeButton);
        this.menuPanel.Name = "menuPanel";
        this.menuPanel.BackColor = System.Drawing.Color.FromArgb(19, 47, 52);
        this.menuPanel.Dock = System.Windows.Forms.DockStyle.Left;
        this.menuPanel.Size = new System.Drawing.Size(200, 640);
        this.menuPanel.TabIndex = 1;
        //
        // statusStrip
        //
        this.statusStrip.Items.Add(this.statusLabel);
        this.statusStrip.Name = "statusStrip";
        this.statusStrip.ShowItemToolTips = false;
        this.statusStrip.SizingGrip = false;
        this.statusStrip.TabIndex = 0;
        //
        // statusLabel
        //
        this.statusLabel.Name = "statusLabel";
        this.statusLabel.Text = "Loading...";
        //
        // helpButton
        //
        this.helpButton.Name = "helpButton";
        this.helpButton.Dock = System.Windows.Forms.DockStyle.Top;
        this.helpButton.FlatAppearance.BorderSize = 0;
        this.helpButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.helpButton.Font = new System.Drawing.Font("Segoe UI", 10.5F);
        this.helpButton.ForeColor = System.Drawing.Color.White;
        this.helpButton.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
        this.helpButton.Size = new System.Drawing.Size(200, 46);
        this.helpButton.Text = "Help and about";
        this.helpButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.helpButton.UseVisualStyleBackColor = false;
        this.helpButton.TabIndex = 6;
        this.helpButton.Click += new System.EventHandler(this.helpButton_Click);
        //
        // reportsButton
        //
        this.reportsButton.Name = "reportsButton";
        this.reportsButton.Dock = System.Windows.Forms.DockStyle.Top;
        this.reportsButton.FlatAppearance.BorderSize = 0;
        this.reportsButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.reportsButton.Font = new System.Drawing.Font("Segoe UI", 10.5F);
        this.reportsButton.ForeColor = System.Drawing.Color.White;
        this.reportsButton.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
        this.reportsButton.Size = new System.Drawing.Size(200, 46);
        this.reportsButton.Text = "Reports";
        this.reportsButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.reportsButton.UseVisualStyleBackColor = false;
        this.reportsButton.TabIndex = 5;
        this.reportsButton.Click += new System.EventHandler(this.reportsButton_Click);
        //
        // historyButton
        //
        this.historyButton.Name = "historyButton";
        this.historyButton.Dock = System.Windows.Forms.DockStyle.Top;
        this.historyButton.FlatAppearance.BorderSize = 0;
        this.historyButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.historyButton.Font = new System.Drawing.Font("Segoe UI", 10.5F);
        this.historyButton.ForeColor = System.Drawing.Color.White;
        this.historyButton.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
        this.historyButton.Size = new System.Drawing.Size(200, 46);
        this.historyButton.Text = "Dose history";
        this.historyButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.historyButton.UseVisualStyleBackColor = false;
        this.historyButton.TabIndex = 4;
        this.historyButton.Click += new System.EventHandler(this.historyButton_Click);
        //
        // medicinesButton
        //
        this.medicinesButton.Name = "medicinesButton";
        this.medicinesButton.Dock = System.Windows.Forms.DockStyle.Top;
        this.medicinesButton.FlatAppearance.BorderSize = 0;
        this.medicinesButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.medicinesButton.Font = new System.Drawing.Font("Segoe UI", 10.5F);
        this.medicinesButton.ForeColor = System.Drawing.Color.White;
        this.medicinesButton.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
        this.medicinesButton.Size = new System.Drawing.Size(200, 46);
        this.medicinesButton.Text = "Medicines";
        this.medicinesButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.medicinesButton.UseVisualStyleBackColor = false;
        this.medicinesButton.TabIndex = 3;
        this.medicinesButton.Click += new System.EventHandler(this.medicinesButton_Click);
        //
        // dashboardButton
        //
        this.dashboardButton.Name = "dashboardButton";
        this.dashboardButton.Dock = System.Windows.Forms.DockStyle.Top;
        this.dashboardButton.FlatAppearance.BorderSize = 0;
        this.dashboardButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.dashboardButton.Font = new System.Drawing.Font("Segoe UI", 10.5F);
        this.dashboardButton.ForeColor = System.Drawing.Color.White;
        this.dashboardButton.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
        this.dashboardButton.Size = new System.Drawing.Size(200, 46);
        this.dashboardButton.Text = "Dashboard";
        this.dashboardButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.dashboardButton.UseVisualStyleBackColor = false;
        this.dashboardButton.TabIndex = 2;
        this.dashboardButton.Click += new System.EventHandler(this.dashboardButton_Click);
        //
        // logoLabel
        //
        this.logoLabel.Name = "logoLabel";
        this.logoLabel.Dock = System.Windows.Forms.DockStyle.Top;
        this.logoLabel.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
        this.logoLabel.ForeColor = System.Drawing.Color.White;
        this.logoLabel.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
        this.logoLabel.Size = new System.Drawing.Size(200, 72);
        this.logoLabel.Text = "MediTrack";
        this.logoLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.logoLabel.TabIndex = 1;
        //
        // themeButton
        //
        this.themeButton.Name = "themeButton";
        this.themeButton.Dock = System.Windows.Forms.DockStyle.Bottom;
        this.themeButton.FlatAppearance.BorderSize = 0;
        this.themeButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.themeButton.Font = new System.Drawing.Font("Segoe UI", 10.5F);
        this.themeButton.ForeColor = System.Drawing.Color.White;
        this.themeButton.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
        this.themeButton.Size = new System.Drawing.Size(200, 46);
        this.themeButton.Text = "Dark theme";
        this.themeButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.themeButton.UseVisualStyleBackColor = false;
        this.themeButton.TabIndex = 0;
        this.themeButton.Click += new System.EventHandler(this.themeButton_Click);
        //
        // MainForm
        //
        this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
        this.ClientSize = new System.Drawing.Size(1120, 660);
        this.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.MinimumSize = new System.Drawing.Size(960, 600);
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "MediTrack - Home medicine manager";
        this.Controls.Add(this.contentPanel);
        this.Controls.Add(this.menuPanel);
        this.Controls.Add(this.statusStrip);
        this.Name = "MainForm";
        this.Load += new System.EventHandler(this.MainForm_Load);
        this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
        this.contentPanel.ResumeLayout(false);
        this.contentPanel.PerformLayout();
        this.menuPanel.ResumeLayout(false);
        this.menuPanel.PerformLayout();
        this.statusStrip.ResumeLayout(false);
        this.statusStrip.PerformLayout();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.Panel contentPanel;
    private System.Windows.Forms.Panel menuPanel;
    private System.Windows.Forms.StatusStrip statusStrip;
    private System.Windows.Forms.ToolStripStatusLabel statusLabel;
    private System.Windows.Forms.Button helpButton;
    private System.Windows.Forms.Button reportsButton;
    private System.Windows.Forms.Button historyButton;
    private System.Windows.Forms.Button medicinesButton;
    private System.Windows.Forms.Button dashboardButton;
    private System.Windows.Forms.Label logoLabel;
    private System.Windows.Forms.Button themeButton;
}
