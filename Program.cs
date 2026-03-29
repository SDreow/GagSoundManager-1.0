namespace GagSoundManager;

using GagSoundManager.Forms;
using GagSoundManager.Services;

internal static class Program
{
    [STAThread]
    internal static void Main()
    {
        ApplicationConfiguration.Initialize();

        // Addon folders (GagCustomSoundpack, etc.) live one level above the exe
        // (Interface\) while the exe itself sits in Interface\Gag addon\
        var exeDir  = Path.GetDirectoryName(Environment.ProcessPath)
                      ?? AppContext.BaseDirectory;
        var baseDir = Directory.GetParent(exeDir)?.FullName ?? exeDir;

        var soundService   = new SoundService(baseDir);
        var packageService = new PackageService(soundService);

        Application.Run(new MainForm(soundService, packageService));
    }
}
