namespace MediTrack.Pages;

partial class MedicinesPage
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
        this.medicinesGrid = new System.Windows.Forms.DataGridView();
        this.nameColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.categoryColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.strengthColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.quantityColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.expiryColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.statusColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.notesColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.countLabel = new System.Windows.Forms.Label();
        this.filterPanel = new System.Windows.Forms.FlowLayoutPanel();
        this.searchLabel = new System.Windows.Forms.Label();
        this.searchBox = new System.Windows.Forms.TextBox();
        this.categoryFilter = new System.Windows.Forms.ComboBox();
        this.statusFilter = new System.Windows.Forms.ComboBox();
        this.sortLabel = new System.Windows.Forms.Label();
        this.sortBox = new System.Windows.Forms.ComboBox();
        this.descendingBox = new System.Windows.Forms.CheckBox();
        this.clearButton = new System.Windows.Forms.Button();
        this.actionPanel = new System.Windows.Forms.FlowLayoutPanel();
        this.addButton = new System.Windows.Forms.Button();
        this.editButton = new System.Windows.Forms.Button();
        this.deleteButton = new System.Windows.Forms.Button();
        this.doseButton = new System.Windows.Forms.Button();
        this.importButton = new System.Windows.Forms.Button();
        this.exportButton = new System.Windows.Forms.Button();
        this.titleLabel = new System.Windows.Forms.Label();
        ((System.ComponentModel.ISupportInitialize)(this.medicinesGrid)).BeginInit();
        this.filterPanel.SuspendLayout();
        this.actionPanel.SuspendLayout();
        this.SuspendLayout();
        //
        // medicinesGrid
        //
        this.medicinesGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.nameColumn, this.categoryColumn, this.strengthColumn, this.quantityColumn, this.expiryColumn, this.statusColumn, this.notesColumn });
        this.medicinesGrid.Name = "medicinesGrid";
        this.medicinesGrid.AllowUserToAddRows = false;
        this.medicinesGrid.AllowUserToDeleteRows = false;
        this.medicinesGrid.AllowUserToResizeRows = false;
        this.medicinesGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        this.medicinesGrid.ColumnHeadersHeight = 36;
        this.medicinesGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        this.medicinesGrid.Dock = System.Windows.Forms.DockStyle.Fill;
        this.medicinesGrid.MultiSelect = false;
        this.medicinesGrid.ReadOnly = true;
        this.medicinesGrid.RowHeadersVisible = false;
        this.medicinesGrid.RowTemplate.Height = 32;
        this.medicinesGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.medicinesGrid.StandardTab = true;
        this.medicinesGrid.TabIndex = 4;
        this.medicinesGrid.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.medicinesGrid_CellFormatting);
        this.medicinesGrid.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.medicinesGrid_CellDoubleClick);
        this.medicinesGrid.ColumnHeaderMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.medicinesGrid_ColumnHeaderMouseClick);
        this.medicinesGrid.SelectionChanged += new System.EventHandler(this.medicinesGrid_SelectionChanged);
        this.medicinesGrid.KeyDown += new System.Windows.Forms.KeyEventHandler(this.medicinesGrid_KeyDown);
        //
        // nameColumn
        //
        this.nameColumn.Name = "nameColumn";
        this.nameColumn.DataPropertyName = "Name";
        this.nameColumn.FillWeight = 120F;
        this.nameColumn.HeaderText = "Name";
        this.nameColumn.ReadOnly = true;
        this.nameColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic;
        //
        // categoryColumn
        //
        this.categoryColumn.Name = "categoryColumn";
        this.categoryColumn.DataPropertyName = "Category";
        this.categoryColumn.FillWeight = 90F;
        this.categoryColumn.HeaderText = "Category";
        this.categoryColumn.ReadOnly = true;
        this.categoryColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic;
        //
        // strengthColumn
        //
        this.strengthColumn.Name = "strengthColumn";
        this.strengthColumn.DataPropertyName = "Strength";
        this.strengthColumn.FillWeight = 65F;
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
        this.quantityColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic;
        //
        // expiryColumn
        //
        this.expiryColumn.Name = "expiryColumn";
        this.expiryColumn.DataPropertyName = "ExpiryDate";
        this.expiryColumn.FillWeight = 75F;
        this.expiryColumn.HeaderText = "Expiry date";
        this.expiryColumn.ReadOnly = true;
        this.expiryColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic;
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
        // notesColumn
        //
        this.notesColumn.Name = "notesColumn";
        this.notesColumn.DataPropertyName = "Notes";
        this.notesColumn.FillWeight = 100F;
        this.notesColumn.HeaderText = "Notes";
        this.notesColumn.ReadOnly = true;
        this.notesColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
        //
        // countLabel
        //
        this.countLabel.Name = "countLabel";
        this.countLabel.AutoSize = true;
        this.countLabel.Dock = System.Windows.Forms.DockStyle.Bottom;
        this.countLabel.Padding = new System.Windows.Forms.Padding(0, 10, 0, 0);
        this.countLabel.Text = "";
        this.countLabel.TabIndex = 3;
        //
        // filterPanel
        //
        this.filterPanel.Controls.Add(this.searchLabel);
        this.filterPanel.Controls.Add(this.searchBox);
        this.filterPanel.Controls.Add(this.categoryFilter);
        this.filterPanel.Controls.Add(this.statusFilter);
        this.filterPanel.Controls.Add(this.sortLabel);
        this.filterPanel.Controls.Add(this.sortBox);
        this.filterPanel.Controls.Add(this.descendingBox);
        this.filterPanel.Controls.Add(this.clearButton);
        this.filterPanel.Name = "filterPanel";
        this.filterPanel.AutoSize = true;
        this.filterPanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
        this.filterPanel.Dock = System.Windows.Forms.DockStyle.Top;
        this.filterPanel.Padding = new System.Windows.Forms.Padding(0, 4, 0, 6);
        this.filterPanel.TabIndex = 2;
        //
        // searchLabel
        //
        this.searchLabel.Name = "searchLabel";
        this.searchLabel.AutoSize = true;
        this.searchLabel.Margin = new System.Windows.Forms.Padding(0, 8, 6, 0);
        this.searchLabel.Text = "Search";
        this.searchLabel.TabIndex = 0;
        //
        // searchBox
        //
        this.searchBox.Name = "searchBox";
        this.searchBox.Margin = new System.Windows.Forms.Padding(0, 4, 8, 8);
        this.searchBox.Size = new System.Drawing.Size(130, 25);
        this.searchBox.TabIndex = 1;
        this.searchBox.TextChanged += new System.EventHandler(this.Filter_Changed);
        //
        // categoryFilter
        //
        this.categoryFilter.Name = "categoryFilter";
        this.categoryFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.categoryFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.categoryFilter.Margin = new System.Windows.Forms.Padding(0, 4, 8, 8);
        this.categoryFilter.Size = new System.Drawing.Size(120, 25);
        this.categoryFilter.TabIndex = 2;
        this.categoryFilter.SelectedIndexChanged += new System.EventHandler(this.Filter_Changed);
        //
        // statusFilter
        //
        this.statusFilter.Name = "statusFilter";
        this.statusFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.statusFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.statusFilter.Margin = new System.Windows.Forms.Padding(0, 4, 8, 8);
        this.statusFilter.Size = new System.Drawing.Size(115, 25);
        this.statusFilter.TabIndex = 3;
        this.statusFilter.SelectedIndexChanged += new System.EventHandler(this.Filter_Changed);
        //
        // sortLabel
        //
        this.sortLabel.Name = "sortLabel";
        this.sortLabel.AutoSize = true;
        this.sortLabel.Margin = new System.Windows.Forms.Padding(0, 8, 6, 0);
        this.sortLabel.Text = "Sort by";
        this.sortLabel.TabIndex = 4;
        //
        // sortBox
        //
        this.sortBox.Name = "sortBox";
        this.sortBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.sortBox.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.sortBox.Margin = new System.Windows.Forms.Padding(0, 4, 8, 8);
        this.sortBox.Size = new System.Drawing.Size(100, 25);
        this.sortBox.TabIndex = 5;
        this.sortBox.SelectedIndexChanged += new System.EventHandler(this.Filter_Changed);
        //
        // descendingBox
        //
        this.descendingBox.Name = "descendingBox";
        this.descendingBox.AutoSize = true;
        this.descendingBox.Margin = new System.Windows.Forms.Padding(0, 7, 6, 0);
        this.descendingBox.Text = "Descending";
        this.descendingBox.TabIndex = 6;
        this.descendingBox.CheckedChanged += new System.EventHandler(this.Filter_Changed);
        //
        // clearButton
        //
        this.clearButton.Name = "clearButton";
        this.clearButton.AutoSize = true;
        this.clearButton.Margin = new System.Windows.Forms.Padding(0, 1, 0, 8);
        this.clearButton.MinimumSize = new System.Drawing.Size(80, 30);
        this.clearButton.Text = "Clear filters";
        this.clearButton.UseVisualStyleBackColor = false;
        this.clearButton.TabIndex = 7;
        this.clearButton.Click += new System.EventHandler(this.clearButton_Click);
        //
        // actionPanel
        //
        this.actionPanel.Controls.Add(this.addButton);
        this.actionPanel.Controls.Add(this.editButton);
        this.actionPanel.Controls.Add(this.deleteButton);
        this.actionPanel.Controls.Add(this.doseButton);
        this.actionPanel.Controls.Add(this.importButton);
        this.actionPanel.Controls.Add(this.exportButton);
        this.actionPanel.Name = "actionPanel";
        this.actionPanel.AutoSize = true;
        this.actionPanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
        this.actionPanel.Dock = System.Windows.Forms.DockStyle.Top;
        this.actionPanel.TabIndex = 1;
        //
        // addButton
        //
        this.addButton.Name = "addButton";
        this.addButton.AutoSize = true;
        this.addButton.MinimumSize = new System.Drawing.Size(90, 34);
        this.addButton.Margin = new System.Windows.Forms.Padding(0, 0, 8, 8);
        this.addButton.Text = "Add";
        this.addButton.Tag = "primary";
        this.addButton.UseVisualStyleBackColor = false;
        this.addButton.TabIndex = 0;
        this.addButton.Click += new System.EventHandler(this.addButton_Click);
        //
        // editButton
        //
        this.editButton.Name = "editButton";
        this.editButton.AutoSize = true;
        this.editButton.MinimumSize = new System.Drawing.Size(90, 34);
        this.editButton.Margin = new System.Windows.Forms.Padding(0, 0, 8, 8);
        this.editButton.Text = "Edit";
        this.editButton.UseVisualStyleBackColor = false;
        this.editButton.TabIndex = 1;
        this.editButton.Click += new System.EventHandler(this.editButton_Click);
        //
        // deleteButton
        //
        this.deleteButton.Name = "deleteButton";
        this.deleteButton.AutoSize = true;
        this.deleteButton.MinimumSize = new System.Drawing.Size(90, 34);
        this.deleteButton.Margin = new System.Windows.Forms.Padding(0, 0, 8, 8);
        this.deleteButton.Text = "Delete";
        this.deleteButton.UseVisualStyleBackColor = false;
        this.deleteButton.TabIndex = 2;
        this.deleteButton.Click += new System.EventHandler(this.deleteButton_Click);
        //
        // doseButton
        //
        this.doseButton.Name = "doseButton";
        this.doseButton.AutoSize = true;
        this.doseButton.MinimumSize = new System.Drawing.Size(90, 34);
        this.doseButton.Margin = new System.Windows.Forms.Padding(0, 0, 8, 8);
        this.doseButton.Text = "Take dose";
        this.doseButton.UseVisualStyleBackColor = false;
        this.doseButton.TabIndex = 3;
        this.doseButton.Click += new System.EventHandler(this.doseButton_Click);
        //
        // importButton
        //
        this.importButton.Name = "importButton";
        this.importButton.AutoSize = true;
        this.importButton.MinimumSize = new System.Drawing.Size(90, 34);
        this.importButton.Margin = new System.Windows.Forms.Padding(0, 0, 8, 8);
        this.importButton.Text = "Import CSV";
        this.importButton.UseVisualStyleBackColor = false;
        this.importButton.TabIndex = 4;
        this.importButton.Click += new System.EventHandler(this.importButton_Click);
        //
        // exportButton
        //
        this.exportButton.Name = "exportButton";
        this.exportButton.AutoSize = true;
        this.exportButton.MinimumSize = new System.Drawing.Size(90, 34);
        this.exportButton.Margin = new System.Windows.Forms.Padding(0, 0, 8, 8);
        this.exportButton.Text = "Export CSV";
        this.exportButton.UseVisualStyleBackColor = false;
        this.exportButton.TabIndex = 5;
        this.exportButton.Click += new System.EventHandler(this.exportButton_Click);
        //
        // titleLabel
        //
        this.titleLabel.Name = "titleLabel";
        this.titleLabel.AutoSize = true;
        this.titleLabel.Dock = System.Windows.Forms.DockStyle.Top;
        this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
        this.titleLabel.Padding = new System.Windows.Forms.Padding(0, 0, 0, 12);
        this.titleLabel.Text = "Medicines";
        this.titleLabel.TabIndex = 0;
        //
        // MedicinesPage
        //
        this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
        this.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.Padding = new System.Windows.Forms.Padding(24, 20, 24, 16);
        this.Size = new System.Drawing.Size(880, 600);
        this.Controls.Add(this.medicinesGrid);
        this.Controls.Add(this.countLabel);
        this.Controls.Add(this.filterPanel);
        this.Controls.Add(this.actionPanel);
        this.Controls.Add(this.titleLabel);
        this.Name = "MedicinesPage";
        ((System.ComponentModel.ISupportInitialize)(this.medicinesGrid)).EndInit();
        this.filterPanel.ResumeLayout(false);
        this.filterPanel.PerformLayout();
        this.actionPanel.ResumeLayout(false);
        this.actionPanel.PerformLayout();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.DataGridView medicinesGrid;
    private System.Windows.Forms.DataGridViewTextBoxColumn nameColumn;
    private System.Windows.Forms.DataGridViewTextBoxColumn categoryColumn;
    private System.Windows.Forms.DataGridViewTextBoxColumn strengthColumn;
    private System.Windows.Forms.DataGridViewTextBoxColumn quantityColumn;
    private System.Windows.Forms.DataGridViewTextBoxColumn expiryColumn;
    private System.Windows.Forms.DataGridViewTextBoxColumn statusColumn;
    private System.Windows.Forms.DataGridViewTextBoxColumn notesColumn;
    private System.Windows.Forms.Label countLabel;
    private System.Windows.Forms.FlowLayoutPanel filterPanel;
    private System.Windows.Forms.Label searchLabel;
    private System.Windows.Forms.TextBox searchBox;
    private System.Windows.Forms.ComboBox categoryFilter;
    private System.Windows.Forms.ComboBox statusFilter;
    private System.Windows.Forms.Label sortLabel;
    private System.Windows.Forms.ComboBox sortBox;
    private System.Windows.Forms.CheckBox descendingBox;
    private System.Windows.Forms.Button clearButton;
    private System.Windows.Forms.FlowLayoutPanel actionPanel;
    private System.Windows.Forms.Button addButton;
    private System.Windows.Forms.Button editButton;
    private System.Windows.Forms.Button deleteButton;
    private System.Windows.Forms.Button doseButton;
    private System.Windows.Forms.Button importButton;
    private System.Windows.Forms.Button exportButton;
    private System.Windows.Forms.Label titleLabel;
}
