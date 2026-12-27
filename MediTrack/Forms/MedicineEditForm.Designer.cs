namespace MediTrack.Forms;

partial class MedicineEditForm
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
        this.components = new System.ComponentModel.Container();
        this.nameLabel = new System.Windows.Forms.Label();
        this.nameBox = new System.Windows.Forms.TextBox();
        this.categoryLabel = new System.Windows.Forms.Label();
        this.categoryBox = new System.Windows.Forms.ComboBox();
        this.strengthLabel = new System.Windows.Forms.Label();
        this.strengthBox = new System.Windows.Forms.TextBox();
        this.quantityLabel = new System.Windows.Forms.Label();
        this.quantityBox = new System.Windows.Forms.NumericUpDown();
        this.minimumLabel = new System.Windows.Forms.Label();
        this.minimumBox = new System.Windows.Forms.NumericUpDown();
        this.expiryLabel = new System.Windows.Forms.Label();
        this.expiryPicker = new System.Windows.Forms.DateTimePicker();
        this.notesLabel = new System.Windows.Forms.Label();
        this.notesBox = new System.Windows.Forms.TextBox();
        this.messageLabel = new System.Windows.Forms.Label();
        this.saveButton = new System.Windows.Forms.Button();
        this.cancelButton = new System.Windows.Forms.Button();
        this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
        ((System.ComponentModel.ISupportInitialize)(this.quantityBox)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.minimumBox)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
        this.SuspendLayout();
        //
        // nameLabel
        //
        this.nameLabel.Name = "nameLabel";
        this.nameLabel.AutoSize = true;
        this.nameLabel.Location = new System.Drawing.Point(20, 23);
        this.nameLabel.Text = "Name *";
        this.nameLabel.TabIndex = 0;
        //
        // nameBox
        //
        this.nameBox.Name = "nameBox";
        this.nameBox.Location = new System.Drawing.Point(160, 20);
        this.nameBox.Size = new System.Drawing.Size(260, 25);
        this.nameBox.TabIndex = 1;
        //
        // categoryLabel
        //
        this.categoryLabel.Name = "categoryLabel";
        this.categoryLabel.AutoSize = true;
        this.categoryLabel.Location = new System.Drawing.Point(20, 61);
        this.categoryLabel.Text = "Category *";
        this.categoryLabel.TabIndex = 2;
        //
        // categoryBox
        //
        this.categoryBox.Name = "categoryBox";
        this.categoryBox.Location = new System.Drawing.Point(160, 58);
        this.categoryBox.Size = new System.Drawing.Size(260, 25);
        this.categoryBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.categoryBox.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.categoryBox.TabIndex = 3;
        //
        // strengthLabel
        //
        this.strengthLabel.Name = "strengthLabel";
        this.strengthLabel.AutoSize = true;
        this.strengthLabel.Location = new System.Drawing.Point(20, 99);
        this.strengthLabel.Text = "Strength";
        this.strengthLabel.TabIndex = 4;
        //
        // strengthBox
        //
        this.strengthBox.Name = "strengthBox";
        this.strengthBox.Location = new System.Drawing.Point(160, 96);
        this.strengthBox.Size = new System.Drawing.Size(260, 25);
        this.strengthBox.MaxLength = 30;
        this.strengthBox.TabIndex = 5;
        //
        // quantityLabel
        //
        this.quantityLabel.Name = "quantityLabel";
        this.quantityLabel.AutoSize = true;
        this.quantityLabel.Location = new System.Drawing.Point(20, 137);
        this.quantityLabel.Text = "Quantity";
        this.quantityLabel.TabIndex = 6;
        //
        // quantityBox
        //
        this.quantityBox.Name = "quantityBox";
        this.quantityBox.Location = new System.Drawing.Point(160, 134);
        this.quantityBox.Size = new System.Drawing.Size(120, 25);
        this.quantityBox.TabIndex = 7;
        //
        // minimumLabel
        //
        this.minimumLabel.Name = "minimumLabel";
        this.minimumLabel.AutoSize = true;
        this.minimumLabel.Location = new System.Drawing.Point(20, 175);
        this.minimumLabel.Text = "Warn me at";
        this.minimumLabel.TabIndex = 8;
        //
        // minimumBox
        //
        this.minimumBox.Name = "minimumBox";
        this.minimumBox.Location = new System.Drawing.Point(160, 172);
        this.minimumBox.Size = new System.Drawing.Size(120, 25);
        this.minimumBox.TabIndex = 9;
        //
        // expiryLabel
        //
        this.expiryLabel.Name = "expiryLabel";
        this.expiryLabel.AutoSize = true;
        this.expiryLabel.Location = new System.Drawing.Point(20, 213);
        this.expiryLabel.Text = "Expiry date";
        this.expiryLabel.TabIndex = 10;
        //
        // expiryPicker
        //
        this.expiryPicker.Name = "expiryPicker";
        this.expiryPicker.Location = new System.Drawing.Point(160, 210);
        this.expiryPicker.Size = new System.Drawing.Size(150, 25);
        this.expiryPicker.CustomFormat = "dd.MM.yyyy";
        this.expiryPicker.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
        this.expiryPicker.TabIndex = 11;
        //
        // notesLabel
        //
        this.notesLabel.Name = "notesLabel";
        this.notesLabel.AutoSize = true;
        this.notesLabel.Location = new System.Drawing.Point(20, 251);
        this.notesLabel.Text = "Notes";
        this.notesLabel.TabIndex = 12;
        //
        // notesBox
        //
        this.notesBox.Name = "notesBox";
        this.notesBox.Location = new System.Drawing.Point(160, 248);
        this.notesBox.Size = new System.Drawing.Size(260, 64);
        this.notesBox.MaxLength = 200;
        this.notesBox.Multiline = true;
        this.notesBox.TabIndex = 13;
        //
        // messageLabel
        //
        this.messageLabel.Name = "messageLabel";
        this.messageLabel.Location = new System.Drawing.Point(20, 322);
        this.messageLabel.Size = new System.Drawing.Size(420, 60);
        this.messageLabel.ForeColor = System.Drawing.Color.FromArgb(200, 40, 40);
        this.messageLabel.Tag = "keep";
        this.messageLabel.TabIndex = 14;
        //
        // saveButton
        //
        this.saveButton.Name = "saveButton";
        this.saveButton.Location = new System.Drawing.Point(224, 392);
        this.saveButton.Size = new System.Drawing.Size(94, 34);
        this.saveButton.Tag = "primary";
        this.saveButton.Text = "Save";
        this.saveButton.UseVisualStyleBackColor = false;
        this.saveButton.TabIndex = 15;
        this.saveButton.Click += new System.EventHandler(this.saveButton_Click);
        //
        // cancelButton
        //
        this.cancelButton.Name = "cancelButton";
        this.cancelButton.Location = new System.Drawing.Point(326, 392);
        this.cancelButton.Size = new System.Drawing.Size(94, 34);
        this.cancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        this.cancelButton.Text = "Cancel";
        this.cancelButton.UseVisualStyleBackColor = false;
        this.cancelButton.TabIndex = 16;
        //
        // errorProvider
        //
        this.errorProvider.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
        this.errorProvider.ContainerControl = this;
        //
        // MedicineEditForm
        //
        this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
        this.AcceptButton = this.saveButton;
        this.CancelButton = this.cancelButton;
        this.ClientSize = new System.Drawing.Size(450, 444);
        this.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.ShowInTaskbar = false;
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "Medicine";
        this.Controls.Add(this.nameLabel);
        this.Controls.Add(this.nameBox);
        this.Controls.Add(this.categoryLabel);
        this.Controls.Add(this.categoryBox);
        this.Controls.Add(this.strengthLabel);
        this.Controls.Add(this.strengthBox);
        this.Controls.Add(this.quantityLabel);
        this.Controls.Add(this.quantityBox);
        this.Controls.Add(this.minimumLabel);
        this.Controls.Add(this.minimumBox);
        this.Controls.Add(this.expiryLabel);
        this.Controls.Add(this.expiryPicker);
        this.Controls.Add(this.notesLabel);
        this.Controls.Add(this.notesBox);
        this.Controls.Add(this.messageLabel);
        this.Controls.Add(this.saveButton);
        this.Controls.Add(this.cancelButton);
        this.Name = "MedicineEditForm";
        ((System.ComponentModel.ISupportInitialize)(this.quantityBox)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.minimumBox)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.Label nameLabel;
    private System.Windows.Forms.TextBox nameBox;
    private System.Windows.Forms.Label categoryLabel;
    private System.Windows.Forms.ComboBox categoryBox;
    private System.Windows.Forms.Label strengthLabel;
    private System.Windows.Forms.TextBox strengthBox;
    private System.Windows.Forms.Label quantityLabel;
    private System.Windows.Forms.NumericUpDown quantityBox;
    private System.Windows.Forms.Label minimumLabel;
    private System.Windows.Forms.NumericUpDown minimumBox;
    private System.Windows.Forms.Label expiryLabel;
    private System.Windows.Forms.DateTimePicker expiryPicker;
    private System.Windows.Forms.Label notesLabel;
    private System.Windows.Forms.TextBox notesBox;
    private System.Windows.Forms.Label messageLabel;
    private System.Windows.Forms.Button saveButton;
    private System.Windows.Forms.Button cancelButton;
    private System.Windows.Forms.ErrorProvider errorProvider;
}
