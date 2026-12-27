namespace MediTrack.Pages;

partial class ReportsPage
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
        this.chartsPanel = new System.Windows.Forms.TableLayoutPanel();
        this.categoryChart = new MediTrack.UI.BarChart();
        this.dosesChart = new MediTrack.UI.BarChart();
        this.actionPanel = new System.Windows.Forms.FlowLayoutPanel();
        this.saveReportButton = new System.Windows.Forms.Button();
        this.titleLabel = new System.Windows.Forms.Label();
        this.chartsPanel.SuspendLayout();
        this.actionPanel.SuspendLayout();
        this.SuspendLayout();
        //
        // chartsPanel
        //
        this.chartsPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
        this.chartsPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
        this.chartsPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.chartsPanel.Controls.Add(this.categoryChart, 0, 0);
        this.chartsPanel.Controls.Add(this.dosesChart, 1, 0);
        this.chartsPanel.Name = "chartsPanel";
        this.chartsPanel.ColumnCount = 2;
        this.chartsPanel.Dock = System.Windows.Forms.DockStyle.Fill;
        this.chartsPanel.RowCount = 1;
        this.chartsPanel.TabIndex = 2;
        //
        // categoryChart
        //
        this.categoryChart.Name = "categoryChart";
        this.categoryChart.Dock = System.Windows.Forms.DockStyle.Fill;
        this.categoryChart.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
        this.categoryChart.Title = "Medicines per category";
        this.categoryChart.TabIndex = 0;
        //
        // dosesChart
        //
        this.dosesChart.Name = "dosesChart";
        this.dosesChart.Dock = System.Windows.Forms.DockStyle.Fill;
        this.dosesChart.Margin = new System.Windows.Forms.Padding(0);
        this.dosesChart.Title = "Doses in the last 7 days";
        this.dosesChart.TabIndex = 1;
        //
        // actionPanel
        //
        this.actionPanel.Controls.Add(this.saveReportButton);
        this.actionPanel.Name = "actionPanel";
        this.actionPanel.AutoSize = true;
        this.actionPanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
        this.actionPanel.Dock = System.Windows.Forms.DockStyle.Top;
        this.actionPanel.Padding = new System.Windows.Forms.Padding(0, 0, 0, 6);
        this.actionPanel.TabIndex = 1;
        //
        // saveReportButton
        //
        this.saveReportButton.Name = "saveReportButton";
        this.saveReportButton.AutoSize = true;
        this.saveReportButton.MinimumSize = new System.Drawing.Size(190, 34);
        this.saveReportButton.Margin = new System.Windows.Forms.Padding(0, 0, 8, 8);
        this.saveReportButton.Text = "Save report as text file";
        this.saveReportButton.Tag = "primary";
        this.saveReportButton.UseVisualStyleBackColor = false;
        this.saveReportButton.TabIndex = 0;
        this.saveReportButton.Click += new System.EventHandler(this.saveReportButton_Click);
        //
        // titleLabel
        //
        this.titleLabel.Name = "titleLabel";
        this.titleLabel.AutoSize = true;
        this.titleLabel.Dock = System.Windows.Forms.DockStyle.Top;
        this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
        this.titleLabel.Padding = new System.Windows.Forms.Padding(0, 0, 0, 12);
        this.titleLabel.Text = "Reports";
        this.titleLabel.TabIndex = 0;
        //
        // ReportsPage
        //
        this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
        this.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.Padding = new System.Windows.Forms.Padding(24, 20, 24, 16);
        this.Size = new System.Drawing.Size(880, 600);
        this.Controls.Add(this.chartsPanel);
        this.Controls.Add(this.actionPanel);
        this.Controls.Add(this.titleLabel);
        this.Name = "ReportsPage";
        this.chartsPanel.ResumeLayout(false);
        this.chartsPanel.PerformLayout();
        this.actionPanel.ResumeLayout(false);
        this.actionPanel.PerformLayout();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.TableLayoutPanel chartsPanel;
    private MediTrack.UI.BarChart categoryChart;
    private MediTrack.UI.BarChart dosesChart;
    private System.Windows.Forms.FlowLayoutPanel actionPanel;
    private System.Windows.Forms.Button saveReportButton;
    private System.Windows.Forms.Label titleLabel;
}
