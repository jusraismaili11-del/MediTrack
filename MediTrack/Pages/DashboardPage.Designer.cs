namespace MediTrack.Pages;

partial class DashboardPage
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
        this.attentionGrid = new System.Windows.Forms.DataGridView();
        this.nameColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.strengthColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.quantityColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.expiryColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.statusColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.samplePanel = new System.Windows.Forms.FlowLayoutPanel();
        this.sampleButton = new System.Windows.Forms.Button();
        this.attentionLabel = new System.Windows.Forms.Label();
        this.cardsPanel = new System.Windows.Forms.TableLayoutPanel();
        this.totalCard = new MediTrack.UI.StatCard();
        this.expiredCard = new MediTrack.UI.StatCard();
        this.expiringCard = new MediTrack.UI.StatCard();
        this.lowStockCard = new MediTrack.UI.StatCard();
        this.titleLabel = new System.Windows.Forms.Label();
        ((System.ComponentModel.ISupportInitialize)(this.attentionGrid)).BeginInit();
        this.samplePanel.SuspendLayout();
        this.cardsPanel.SuspendLayout();
        this.SuspendLayout();
        //
        // attentionGrid
        //
        this.attentionGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.nameColumn, this.strengthColumn, this.quantityColumn, this.expiryColumn, this.statusColumn });
        this.attentionGrid.Name = "attentionGrid";
        this.attentionGrid.AllowUserToAddRows = false;
        this.attentionGrid.AllowUserToDeleteRows = false;
        this.attentionGrid.AllowUserToResizeRows = false;
        this.attentionGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        this.attentionGrid.ColumnHeadersHeight = 36;
        this.attentionGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        this.attentionGrid.Dock = System.Windows.Forms.DockStyle.Fill;
        this.attentionGrid.MultiSelect = false;
        this.attentionGrid.ReadOnly = true;
        this.attentionGrid.RowHeadersVisible = false;
        this.attentionGrid.RowTemplate.Height = 32;
        this.attentionGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.attentionGrid.StandardTab = true;
        this.attentionGrid.TabIndex = 4;
        this.attentionGrid.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.attentionGrid_CellFormatting);
        //
        // nameColumn
        //
        this.nameColumn.Name = "nameColumn";
        this.nameColumn.DataPropertyName = "Name";
        this.nameColumn.FillWeight = 130F;
        this.nameColumn.HeaderText = "Name";
        this.nameColumn.ReadOnly = true;
        this.nameColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
        //
        // strengthColumn
        //
        this.strengthColumn.Name = "strengthColumn";
        this.strengthColumn.DataPropertyName = "Strength";
        this.strengthColumn.FillWeight = 70F;
        this.strengthColumn.HeaderText = "Strength";
        this.strengthColumn.ReadOnly = true;
        this.strengthColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
        //
        // quantityColumn
        //
        this.quantityColumn.Name = "quantityColumn";
        this.quantityColumn.DataPropertyName = "Quantity";
        this.quantityColumn.FillWeight = 60F;
        this.quantityColumn.HeaderText = "Quantity";
        this.quantityColumn.ReadOnly = true;
        this.quantityColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
        //
        // expiryColumn
        //
        this.expiryColumn.Name = "expiryColumn";
        this.expiryColumn.DataPropertyName = "ExpiryDate";
        this.expiryColumn.FillWeight = 80F;
        this.expiryColumn.HeaderText = "Expiry date";
        this.expiryColumn.ReadOnly = true;
        this.expiryColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
        this.expiryColumn.DefaultCellStyle.Format = "dd.MM.yyyy";
        //
        // statusColumn
        //
        this.statusColumn.Name = "statusColumn";
        this.statusColumn.DataPropertyName = "StatusText";
        this.statusColumn.FillWeight = 80F;
        this.statusColumn.HeaderText = "Status";
        this.statusColumn.ReadOnly = true;
        this.statusColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
        //
        // samplePanel
        //
        this.samplePanel.Controls.Add(this.sampleButton);
        this.samplePanel.Name = "samplePanel";
        this.samplePanel.AutoSize = true;
        this.samplePanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
        this.samplePanel.Dock = System.Windows.Forms.DockStyle.Top;
        this.samplePanel.TabIndex = 3;
        //
        // sampleButton
        //
        this.sampleButton.Name = "sampleButton";
        this.sampleButton.AutoSize = true;
        this.sampleButton.MinimumSize = new System.Drawing.Size(160, 34);
        this.sampleButton.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
        this.sampleButton.Tag = "primary";
        this.sampleButton.Text = "Add sample data";
        this.sampleButton.UseVisualStyleBackColor = false;
        this.sampleButton.Visible = false;
        this.sampleButton.TabIndex = 0;
        this.sampleButton.Click += new System.EventHandler(this.sampleButton_Click);
        //
        // attentionLabel
        //
        this.attentionLabel.Name = "attentionLabel";
        this.attentionLabel.AutoSize = true;
        this.attentionLabel.Dock = System.Windows.Forms.DockStyle.Top;
        this.attentionLabel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
        this.attentionLabel.Padding = new System.Windows.Forms.Padding(0, 20, 0, 10);
        this.attentionLabel.Text = "Needs your attention";
        this.attentionLabel.TabIndex = 2;
        //
        // cardsPanel
        //
        this.cardsPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
        this.cardsPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
        this.cardsPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
        this.cardsPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
        this.cardsPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.cardsPanel.Controls.Add(this.totalCard, 0, 0);
        this.cardsPanel.Controls.Add(this.expiredCard, 1, 0);
        this.cardsPanel.Controls.Add(this.expiringCard, 2, 0);
        this.cardsPanel.Controls.Add(this.lowStockCard, 3, 0);
        this.cardsPanel.Name = "cardsPanel";
        this.cardsPanel.ColumnCount = 4;
        this.cardsPanel.Dock = System.Windows.Forms.DockStyle.Top;
        this.cardsPanel.RowCount = 1;
        this.cardsPanel.Size = new System.Drawing.Size(832, 104);
        this.cardsPanel.TabIndex = 1;
        //
        // totalCard
        //
        this.totalCard.Name = "totalCard";
        this.totalCard.CardColor = MediTrack.UI.CardColor.Neutral;
        this.totalCard.Dock = System.Windows.Forms.DockStyle.Fill;
        this.totalCard.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
        this.totalCard.Title = "All medicines";
        this.totalCard.TabIndex = 0;
        this.totalCard.Click += new System.EventHandler(this.totalCard_Click);
        //
        // expiredCard
        //
        this.expiredCard.Name = "expiredCard";
        this.expiredCard.CardColor = MediTrack.UI.CardColor.Danger;
        this.expiredCard.Dock = System.Windows.Forms.DockStyle.Fill;
        this.expiredCard.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
        this.expiredCard.Title = "Expired";
        this.expiredCard.TabIndex = 1;
        this.expiredCard.Click += new System.EventHandler(this.expiredCard_Click);
        //
        // expiringCard
        //
        this.expiringCard.Name = "expiringCard";
        this.expiringCard.CardColor = MediTrack.UI.CardColor.Warning;
        this.expiringCard.Dock = System.Windows.Forms.DockStyle.Fill;
        this.expiringCard.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
        this.expiringCard.Title = "Expiring within 30 days";
        this.expiringCard.TabIndex = 2;
        this.expiringCard.Click += new System.EventHandler(this.expiringCard_Click);
        //
        // lowStockCard
        //
        this.lowStockCard.Name = "lowStockCard";
        this.lowStockCard.CardColor = MediTrack.UI.CardColor.Warning;
        this.lowStockCard.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lowStockCard.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
        this.lowStockCard.Title = "Low stock";
        this.lowStockCard.TabIndex = 3;
        this.lowStockCard.Click += new System.EventHandler(this.lowStockCard_Click);
        //
        // titleLabel
        //
        this.titleLabel.Name = "titleLabel";
        this.titleLabel.AutoSize = true;
        this.titleLabel.Dock = System.Windows.Forms.DockStyle.Top;
        this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
        this.titleLabel.Padding = new System.Windows.Forms.Padding(0, 0, 0, 12);
        this.titleLabel.Text = "Dashboard";
        this.titleLabel.TabIndex = 0;
        //
        // DashboardPage
        //
        this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
        this.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.Padding = new System.Windows.Forms.Padding(24, 20, 24, 16);
        this.Size = new System.Drawing.Size(880, 600);
        this.Controls.Add(this.attentionGrid);
        this.Controls.Add(this.samplePanel);
        this.Controls.Add(this.attentionLabel);
        this.Controls.Add(this.cardsPanel);
        this.Controls.Add(this.titleLabel);
        this.Name = "DashboardPage";
        ((System.ComponentModel.ISupportInitialize)(this.attentionGrid)).EndInit();
        this.samplePanel.ResumeLayout(false);
        this.samplePanel.PerformLayout();
        this.cardsPanel.ResumeLayout(false);
        this.cardsPanel.PerformLayout();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.DataGridView attentionGrid;
    private System.Windows.Forms.DataGridViewTextBoxColumn nameColumn;
    private System.Windows.Forms.DataGridViewTextBoxColumn strengthColumn;
    private System.Windows.Forms.DataGridViewTextBoxColumn quantityColumn;
    private System.Windows.Forms.DataGridViewTextBoxColumn expiryColumn;
    private System.Windows.Forms.DataGridViewTextBoxColumn statusColumn;
    private System.Windows.Forms.FlowLayoutPanel samplePanel;
    private System.Windows.Forms.Button sampleButton;
    private System.Windows.Forms.Label attentionLabel;
    private System.Windows.Forms.TableLayoutPanel cardsPanel;
    private MediTrack.UI.StatCard totalCard;
    private MediTrack.UI.StatCard expiredCard;
    private MediTrack.UI.StatCard expiringCard;
    private MediTrack.UI.StatCard lowStockCard;
    private System.Windows.Forms.Label titleLabel;
}
