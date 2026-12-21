using System.Windows.Forms;
using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;
using ProjectBrainLite.Data;
using ProjectBrainLite.Forms;

namespace ProjectBrainLite;

/// <summary>
/// Provides the main entry point for the Project Brain Lite desktop application.
/// </summary>
public static class Program
{
    /// <summary>
    /// Initializes DevExpress appearance, prepares the local SQLite database, and launches the main window.
    /// </summary>
    [STAThread]
    public static void Main()
    {
        ApplicationConfiguration.Initialize();
        WindowsFormsSettings.ForceDirectXPaint();
        UserLookAndFeel.Default.SetSkinStyle(SkinStyle.WXI);

        try
        {
            DatabaseInitializer.Initialize();
            Application.Run(new MainForm());
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show(
                $"Uygulama başlatılırken bir hata oluştu:\n{ex.Message}",
                "Project Brain Lite",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}
