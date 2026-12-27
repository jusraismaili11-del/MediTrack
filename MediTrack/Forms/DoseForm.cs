using MediTrack.Models;
using MediTrack.UI;

namespace MediTrack.Forms;

/// <summary>Asks how much of a medicine was taken.</summary>
public partial class DoseForm : Form
{
    public DoseForm(Medicine medicine)
    {
        InitializeComponent();
        questionLabel.Text = $"How much {medicine.Name} did you take?";
        stockLabel.Text = $"In stock: {medicine.Quantity}";
        amountBox.Maximum = Math.Max(1, medicine.Quantity);
        Theme.Current.Apply(this);
    }

    public int Amount => (int)amountBox.Value;
}
