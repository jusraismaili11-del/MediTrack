namespace MediTrack.Pages;

partial class HistoryPage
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
        this.dosesGrid = new System.Windows.Forms.DataGridView();
        this.takenColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.nameColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.amountColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.countLabel = new System.Windows.Forms.Label();
        this.filterPanel = new System.Windows.Forms.FlowLayoutPanel();
        this.searchLabel = new System.Windows.Forms.Label();
        this.searchBox = new System.Windows.Forms.TextBox();
        this.fromLabel = new System.Windows.Forms.Label();
        this.fromPicker = new System.Windows.Forms.DateTimePicker();
        this.toLabel = new System.Windows.Forms.Label();
        this.toPicker = new System.Windows.Forms.DateTimePicker();
        this.titleLabel = new System.Windows.Forms.Label();
        ((System.ComponentModel.ISupportInitialize)(this.dosesGrid)).BeginInit();
        this.filterPanel.SuspendLayout();
        this.SuspendLayout();
        //
        // dosesGrid
        //
        this.dosesGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.takenColumn, this.nameColumn, this.amountColumn });
        this.dosesGrid.Name = "dosesGrid";
        this.dosesGrid.AllowUserToAddRows = false;
        this.dosesGrid.AllowUserToDeleteRows = false;
        this.dosesGrid.AllowUserToResizeRows = false;
        this.dosesGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        this.dosesGrid.ColumnHeadersHeight = 36;
        this.dosesGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        this.dosesGrid.Dock = System.Windows.Forms.DockStyle.Fill;
        this.dosesGrid.MultiSelect = false;
        this.dosesGrid.ReadOnly = true;
        this.dosesGrid.RowHeadersVisible = false;
        this.dosesGrid.RowTemplate.Height = 32;
        this.dosesGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.dosesGrid.StandardTab = true;
        this.dosesGrid.TabIndex = 3;
        //
        // takenColumn
        //
        this.takenColumn.Name = "takenColumn";
        this.takenColumn.DataPropertyName = "TakenAt";
        this.takenColumn.FillWeight = 80F;
        this.takenColumn.HeaderText = "Taken at";
        this.takenColumn.ReadOnly = true;
        this.takenColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
        this.takenColumn.DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
        //
        // nameColumn
        //
        this.nameColumn.Name = "nameColumn";
        this.nameColumn.DataPropertyName = "MedicineName";
        this.nameColumn.FillWeight = 140F;
        this.nameColumn.HeaderText = "Medicine";
        this.nameColumn.ReadOnly = true;
        this.nameColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
        //
        // amountColumn
        //
        this.amountColumn.Name = "amountColumn";
        this.amountColumn.DataPropertyName = "Amount";
        this.amountColumn.FillWeight = 60F;
        this.amountColumn.HeaderText = "Amount";
        this.amountColumn.ReadOnly = true;
        this.amountColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
        //
        // countLabel
        //
        this.countLabel.Name = "countLabel";
        this.countLabel.AutoSize = true;
        this.countLabel.Dock = System.Windows.Forms.DockStyle.Bottom;
        this.countLabel.Padding = new System.Windows.Forms.Padding(0, 10, 0, 0);
        this.countLabel.Text = "";
        this.countLabel.TabIndex = 2;
        //
        // filterPanel
        //
        this.filterPanel.Controls.Add(this.searchLabel);
        this.filterPanel.Controls.Add(this.searchBox);
        this.filterPanel.Controls.Add(this.fromLabel);
        this.filterPanel.Controls.Add(this.fromPicker);
        this.filterPanel.Controls.Add(this.toLabel);
        this.filterPanel.Controls.Add(this.toPicker);
        this.filterPanel.Name = "filterPanel";
        this.filterPanel.AutoSize = true;
        this.filterPanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
        this.filterPanel.Dock = System.Windows.Forms.DockStyle.Top;
        this.filterPanel.Padding = new System.Windows.Forms.Padding(0, 4, 0, 6);
        this.filterPanel.TabIndex = 1;
        //
        // searchLabel
        //
        this.searchLabel.Name = "searchLabel";
        this.searchLabel.AutoSize = true;
        this.searchLabel.Margin = new System.Windows.Forms.Padding(0, 8, 6, 0);
        this.searchLabel.Text = "Medicine";
        this.searchLabel.TabIndex = 0;
        //
        // searchBox
        //
        this.searchBox.Name = "searchBox";
        this.searchBox.Margin = new System.Windows.Forms.Padding(0, 4, 12, 8);
        this.searchBox.Size = new System.Drawing.Size(180, 25);
        this.searchBox.TabIndex = 1;
        this.searchBox.TextChanged += new System.EventHandler(this.Filter_Changed);
        //
        // fromLabel
        //
        this.fromLabel.Name = "fromLabel";
        this.fromLabel.AutoSize = true;
        this.fromLabel.Margin = new System.Windows.Forms.Padding(0, 8, 6, 0);
        this.fromLabel.Text = "From";
        this.fromLabel.TabIndex = 2;
        //
        // fromPicker
        //
        this.fromPicker.Name = "fromPicker";
        this.fromPicker.CustomFormat = "dd.MM.yyyy";
        this.fromPicker.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
        this.fromPicker.Margin = new System.Windows.Forms.Padding(0, 4, 12, 8);
        this.fromPicker.Size = new System.Drawing.Size(125, 25);
        this.fromPicker.TabIndex = 3;
        this.fromPicker.ValueChanged += new System.EventHandler(this.Filter_Changed);
        //
        // toLabel
        //
        this.toLabel.Name = "toLabel";
        this.toLabel.AutoSize = true;
        this.toLabel.Margin = new System.Windows.Forms.Padding(0, 8, 6, 0);
        this.toLabel.Text = "To";
        this.toLabel.TabIndex = 4;
        //
        // toPicker
        //
        this.toPicker.Name = "toPicker";
        this.toPicker.CustomFormat = "dd.MM.yyyy";
        this.toPicker.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
        this.toPicker.Margin = new System.Windows.Forms.Padding(0, 4, 12, 8);
        this.toPicker.Size = new System.Drawing.Size(125, 25);
        this.toPicker.TabIndex = 5;
        this.toPicker.ValueChanged += new System.EventHandler(this.Filter_Changed);
        //
        // titleLabel
        //
        this.titleLabel.Name = "titleLabel";
        this.titleLabel.AutoSize = true;
        this.titleLabel.Dock = System.Windows.Forms.DockStyle.Top;
        this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
        this.titleLabel.Padding = new System.Windows.Forms.Padding(0, 0, 0, 12);
        this.titleLabel.Text = "Dose history";
        this.titleLabel.TabIndex = 0;
        //
        // HistoryPage
        //
        this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
        this.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.Padding = new System.Windows.Forms.Padding(24, 20, 24, 16);
        this.Size = new System.Drawing.Size(880, 600);
        this.Controls.Add(this.dosesGrid);
        this.Controls.Add(this.countLabel);
        this.Controls.Add(this.filterPanel);
        this.Controls.Add(this.titleLabel);
        this.Name = "HistoryPage";
        ((System.ComponentModel.ISupportInitialize)(this.dosesGrid)).EndInit();
        this.filterPanel.ResumeLayout(false);
        this.filterPanel.PerformLayout();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.DataGridView dosesGrid;
    private System.Windows.Forms.DataGridViewTextBoxColumn takenColumn;
    private System.Windows.Forms.DataGridViewTextBoxColumn nameColumn;
    private System.Windows.Forms.DataGridViewTextBoxColumn amountColumn;
    private System.Windows.Forms.Label countLabel;
    private System.Windows.Forms.FlowLayoutPanel filterPanel;
    private System.Windows.Forms.Label searchLabel;
    private System.Windows.Forms.TextBox searchBox;
    private System.Windows.Forms.Label fromLabel;
    private System.Windows.Forms.DateTimePicker fromPicker;
    private System.Windows.Forms.Label toLabel;
    private System.Windows.Forms.DateTimePicker toPicker;
    private System.Windows.Forms.Label titleLabel;
}
