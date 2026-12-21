using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraEditors;

namespace ProjectBrainLite.Forms;

/// <summary>
/// Minimal DevExpress main window used in Phase 0 to verify the local Windows environment.
/// </summary>
public class MainForm : XtraForm
{
    private readonly LabelControl _statusLabel;

    /// <summary>
    /// Initializes a new instance of the <see cref="MainForm"/> class.
    /// </summary>
    public MainForm()
    {
        Text = "Project Brain Lite";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(520, 220);
        MinimumSize = new Size(420, 180);

        _statusLabel = new LabelControl
        {
            Text = "Project Brain Lite — Ortam doğrulaması hazır.",
            AutoSizeMode = LabelAutoSizeMode.None,
            Dock = DockStyle.Fill
        };
        _statusLabel.Appearance.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        _statusLabel.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
        _statusLabel.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;

        Controls.Add(_statusLabel);
    }
}
