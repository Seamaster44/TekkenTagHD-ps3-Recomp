using System;
using System.IO;
using System.Diagnostics;
using System.Security.Cryptography;
using System.Windows.Forms;

class Launcher
{
    [STAThread]
    static void Main()
    {
        string root = AppDomain.CurrentDomain.BaseDirectory;
        string config = Path.Combine(root, "config.ini");
        string rpcs3 = File.Exists(config)
            ? File.ReadAllText(config).Trim()
            : @"C:\Games\rpcs3";

        string relative = @"dev_hdd0\game\NPUB30590\USRDIR\EBOOT.elf";

        if (!File.Exists(Path.Combine(rpcs3, relative)))
        {
            using (var dialog = new FolderBrowserDialog())
            {
                dialog.Description = "Select your RPCS3 root folder";
                if (dialog.ShowDialog() != DialogResult.OK)
                    return;

                rpcs3 = dialog.SelectedPath;
            }
        }

        string elf = Path.Combine(rpcs3, relative);
        string game = Path.Combine(rpcs3, @"dev_hdd0\game\NPUB30590");
        string exe = Path.Combine(root, "MyGameRecomp.exe");

        if (!File.Exists(elf) || !File.Exists(exe) ||
            !Directory.Exists(Path.Combine(rpcs3, "dev_flash")))
        {
            MessageBox.Show("Required NPUB30590 game or firmware files not found.");
            return;
        }

        using (var sha = SHA256.Create())
        using (var stream = File.OpenRead(elf))
        {
            string hash = BitConverter.ToString(
                sha.ComputeHash(stream)).Replace("-", "");

            if (hash != "975ED9B03AA3A664D912534ACDF4D391FE2A2132EEAD3D51B3FD1CE52498C42B")
            {
                MessageBox.Show("EBOOT.elf hash mismatch. Unsupported game version.");
                return;
            }
        }

        File.WriteAllText(config, rpcs3);

        var p = new ProcessStartInfo();
        p.FileName = exe;
        p.Arguments = "\"" + elf + "\"";
        p.WorkingDirectory = root;
        p.UseShellExecute = false;
        p.CreateNoWindow = true;

        p.EnvironmentVariables["PS3_VFS_ROOT"] = game;
        p.EnvironmentVariables["PS3_HDD0_ROOT"] = Path.Combine(rpcs3, "dev_hdd0");
        p.EnvironmentVariables["PS3_DEV_FLASH"] = Path.Combine(rpcs3, "dev_flash");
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
