using System.Drawing;
using System.Windows.Forms;

using Krypton.Toolkit;

namespace NUnit.WinForms.Krypton.Toolkit.Tests.TestForms;

public class KryptonButtonTestForm : KryptonForm
{
    public KryptonButtonTestForm()
    {
        Text = nameof(KryptonButtonTestForm);
        Name = nameof(KryptonButtonTestForm);
        ClientSize = new Size(320, 180);

        PrimaryButton = new KryptonButton
        {
            Name = "kryptonButton1",
            Text = "Primary",
            DialogResult = DialogResult.OK,
            Location = new Point(20, 20),
            Size = new Size(140, 32)
        };

        StatusLabel = new Label
        {
            Name = "statusLabel",
            Text = "0",
            Location = new Point(20, 70),
            AutoSize = true
        };

        PrimaryButton.Click += (_, _) => StatusLabel.Text = (int.Parse(StatusLabel.Text) + 1).ToString();

        Controls.Add(StatusLabel);
        Controls.Add(PrimaryButton);
    }

    public KryptonButton PrimaryButton { get; }

    public Label StatusLabel { get; }
}
