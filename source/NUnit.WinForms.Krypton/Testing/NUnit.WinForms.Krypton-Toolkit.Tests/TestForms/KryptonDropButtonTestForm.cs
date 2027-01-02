using System;
using System.Windows.Forms;

using Krypton.Toolkit;

namespace NUnit.WinForms.Krypton.Toolkit.Tests.TestForms;

public class KryptonDropButtonTestForm : KryptonForm
{
    public KryptonDropButtonTestForm()
    {
        Text = nameof(KryptonDropButtonTestForm);
        Name = nameof(KryptonDropButtonTestForm);
        ClientSize = new System.Drawing.Size(320, 180);

        PrimaryButton = new KryptonDropButton
        {
            Name = "kryptonDropButton1",
            Text = "Primary",
            Location = new System.Drawing.Point(20, 20),
            Size = new System.Drawing.Size(140, 32)
        };

        StatusLabel = new Label
        {
            Name = "statusLabel",
            Text = "0",
            Location = new System.Drawing.Point(20, 70),
            AutoSize = true
        };

        PrimaryButton.Click += (_, _) => StatusLabel.Text = (int.Parse(StatusLabel.Text) + 1).ToString();

        Controls.Add(StatusLabel);
        Controls.Add(PrimaryButton);
    }

    public KryptonDropButton PrimaryButton { get; }

    public Label StatusLabel { get; }
}
