using System.Drawing;
using System.Windows.Forms;

using Krypton.Toolkit;

namespace NUnit.WinForms.Krypton.Toolkit.Tests.TestForms;

public class KryptonCheckButtonTestForm : KryptonForm
{
    public KryptonCheckButtonTestForm()
    {
        Text = nameof(KryptonCheckButtonTestForm);
        Name = nameof(KryptonCheckButtonTestForm);
        ClientSize = new Size(320, 180);

        PrimaryButton = new KryptonCheckButton
        {
            Name = "kryptonCheckButton1",
            Text = "Toggle",
            Location = new Point(20, 20),
            Size = new Size(140, 32)
        };

        StatusLabel = new Label
        {
            Name = "statusLabel",
            Text = "unchecked",
            Location = new Point(20, 70),
            AutoSize = true
        };

        PrimaryButton.CheckedChanged += (_, _) =>
            StatusLabel.Text = PrimaryButton.Checked ? "checked" : "unchecked";

        Controls.Add(StatusLabel);
        Controls.Add(PrimaryButton);
    }

    public KryptonCheckButton PrimaryButton { get; }

    public Label StatusLabel { get; }
}
