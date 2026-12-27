namespace MediTrack.Forms;

partial class DoseForm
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
        this.questionLabel = new System.Windows.Forms.Label();
        this.amountBox = new System.Windows.Forms.NumericUpDown();
        this.stockLabel = new System.Windows.Forms.Label();
        this.okButton = new System.Windows.Forms.Button();
        this.cancelButton = new System.Windows.Forms.Button();
        ((System.ComponentModel.ISupportInitialize)(this.amountBox)).BeginInit();
        this.SuspendLayout();
        //
        // questionLabel
        //
        this.questionLabel.Name = "questionLabel";
        this.questionLabel.Location = new System.Drawing.Point(20, 20);
        this.questionLabel.Size = new System.Drawing.Size(340, 44);
        this.questionLabel.Text = "How much did you take?";
        this.questionLabel.TabIndex = 0;
        //
        // amountBox
        //
        this.amountBox.Name = "amountBox";
        this.amountBox.Location = new System.Drawing.Point(20, 70);
        this.amountBox.Size = new System.Drawing.Size(100, 25);
        this.amountBox.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        this.amountBox.Value = new decimal(new int[] { 1, 0, 0, 0 });
        this.amountBox.TabIndex = 1;
        //
        // stockLabel
        //
        this.stockLabel.Name = "stockLabel";
        this.stockLabel.AutoSize = true;
        this.stockLabel.Location = new System.Drawing.Point(132, 73);
        this.stockLabel.Text = "In stock";
        this.stockLabel.TabIndex = 2;
        //
        // okButton
        //
        this.okButton.Name = "okButton";
        this.okButton.Location = new System.Drawing.Point(164, 118);
        this.okButton.Size = new System.Drawing.Size(94, 34);
        this.okButton.DialogResult = System.Windows.Forms.DialogResult.OK;
        this.okButton.Tag = "primary";
        this.okButton.Text = "Record";
        this.okButton.UseVisualStyleBackColor = false;
        this.okButton.TabIndex = 3;
        //
        // cancelButton
        //
        this.cancelButton.Name = "cancelButton";
        this.cancelButton.Location = new System.Drawing.Point(266, 118);
        this.cancelButton.Size = new System.Drawing.Size(94, 34);
        this.cancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        this.cancelButton.Text = "Cancel";
        this.cancelButton.UseVisualStyleBackColor = false;
        this.cancelButton.TabIndex = 4;
        //
        // DoseForm
        //
        this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
        this.AcceptButton = this.okButton;
        this.CancelButton = this.cancelButton;
        this.ClientSize = new System.Drawing.Size(380, 170);
        this.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.ShowInTaskbar = false;
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "Take dose";
        this.Controls.Add(this.questionLabel);
        this.Controls.Add(this.amountBox);
        this.Controls.Add(this.stockLabel);
        this.Controls.Add(this.okButton);
        this.Controls.Add(this.cancelButton);
        this.Name = "DoseForm";
        ((System.ComponentModel.ISupportInitialize)(this.amountBox)).EndInit();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.Label questionLabel;
    private System.Windows.Forms.NumericUpDown amountBox;
    private System.Windows.Forms.Label stockLabel;
    private System.Windows.Forms.Button okButton;
    private System.Windows.Forms.Button cancelButton;
}
