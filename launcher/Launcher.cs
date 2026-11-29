using System;
using System.IO;
using System.Diagnostics;
using System.Windows.Forms;

class Launcher
{
    [STAThread]
    static void Main()
    {
        string root = AppDomain.CurrentDomain.BaseDirectory;
        string game = @"C:\Games\rpcs3\dev_hdd0\game\NPUB30590";
        string elf = Path.Combine(game, @"USRDIR\EBOOT.elf");
        string exe = Path.Combine(root, @"build\game\MyGameRecomp.exe");

        if (!File.Exists(elf) || !File.Exists(exe))
        {
            MessageBox.Show("Game files or engine not found.", "Tekken Tag HD");
            return;
        }

        var p = new ProcessStartInfo();
        p.FileName = exe;
        p.Arguments = "\"" + elf + "\"";
        p.WorkingDirectory = root;
        p.UseShellExecute = false;
        p.CreateNoWindow = true;

        p.EnvironmentVariables["PS3_VFS_ROOT"] = game;
        p.EnvironmentVariables["PS3_HDD0_ROOT"] = @"C:\Games\rpcs3\dev_hdd0";
        p.EnvironmentVariables["PS3_DEV_FLASH"] = @"C:\Games\rpcs3\dev_flash";
        p.EnvironmentVariables["PS3RECOMP_VK_WINDOW"] = "1";
        p.EnvironmentVariables["PS3RECOMP_VK_GUEST_PROGRAMS"] = "1";
        p.EnvironmentVariables["PS3_NO_SAIL"] = "1";
        p.EnvironmentVariables["SPU_INTERP_UNLIFTED"] = "1";
        p.EnvironmentVariables["VK_DRAW_BATCH"] = "1";
        p.EnvironmentVariables["VK_DRAW_BATCH_MAX"] = "1024";
        p.EnvironmentVariables["PS3RECOMP_GCM_FLIP_PACING"] = "adaptive";

        p.EnvironmentVariables.Remove("PAD_ALWAYS_CHANGE");
        p.EnvironmentVariables.Remove("PS3_MUTE");
        p.EnvironmentVariables.Remove("PS3_NO_AUDIO");

        Process.Start(p);
    }
}
