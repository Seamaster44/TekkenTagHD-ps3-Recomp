using System;
using System.IO;
using System.Diagnostics;
using System.Security.Cryptography;
using System.Windows.Forms;

class Play
{
    [STAThread]
    static void Main()
    {
        try
        {
            var c = LauncherConfig.Load();
            string root = LauncherConfig.Root;
            string exe = Path.Combine(root, "MyGameRecomp.exe");

            if (!FFmpegRuntime.HasRequiredFiles(root))
            {
                MessageBox.Show(
                    "FFmpeg runtime is missing or invalid. Please install it using Setup.exe.",
                    "Tekken Tag Tournament HD",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                Process.Start(Path.Combine(root, "Setup.exe"));
                return;
            }

            if (!File.Exists(Path.Combine(root, "atrac_decoder.dll")))
                throw new Exception("ATRAC decoder not found.");

if (!File.Exists(exe))
                throw new Exception("Game engine not found.");

            if (!File.Exists(c.ElfPath) ||
                !Directory.Exists(c.GamePath) ||
                !Directory.Exists(c.FirmwarePath) ||
                !Directory.Exists(c.HddPath))
                throw new Exception("Please configure game files using Setup.exe.");

            if (!File.Exists(Path.Combine(
                c.HddPath, @"game\NPUB30590\USRDIR\EBOOT.elf")))
                throw new Exception("Invalid PS3 HDD folder. Open Setup.exe.");

            using (var sha = SHA256.Create())
            using (var stream = File.OpenRead(c.ElfPath))
            {
                string hash = BitConverter.ToString(
                    sha.ComputeHash(stream)).Replace("-", "");

                if (hash != "975ED9B03AA3A664D912534ACDF4D391FE2A2132EEAD3D51B3FD1CE52498C42B")
                    throw new Exception("Unsupported EBOOT.elf version.");
            }

            var p = new ProcessStartInfo();
            p.FileName = exe;
            p.Arguments = "\"" + c.ElfPath + "\"";
            p.WorkingDirectory = root;
            p.UseShellExecute = false;
            p.CreateNoWindow = true;

            var e = p.EnvironmentVariables;

            e["PS3_VFS_ROOT"] = c.GamePath;
            e["PS3_HDD0_ROOT"] = c.HddPath;
            e["PS3_DEV_FLASH"] = c.FirmwarePath;

            e["PS3RECOMP_FULLSCREEN"] = c.Fullscreen ? "1" : "0";
            e["PS3RECOMP_VK_FPS"] = c.ShowFPS ? "1" : "0";
            e["PS3RECOMP_MOVIE_MODE"] = c.MovieMode.ToString();

            e["PS3RECOMP_VK_WINDOW"] = "1";
            e["PS3RECOMP_VK_GUEST_PROGRAMS"] = "1";
            e["PS3RECOMP_VK_DIRECT_PRESENT"] = "1";
            e["PS3RECOMP_GCM_FLIP_PACING"] = "adaptive";

            e["SPU_INTERP_UNLIFTED"] = "1";
            e["VK_DRAW_BATCH"] = "1";
            e["VK_DRAW_BATCH_MAX"] = "256";
            e["TTT_VK_NARROW_BARRIER"] = "1";
            e["TTT_VK_RP_MERGE"] = "1";
            e["TTT_P2_ENABLE"] = "1";

            e.Remove("VK_DRAW_DOUBLE_BUFFER");
            e.Remove("TTT_VK_STAGE_OPT");
            e.Remove("TTT_VK_RP_PROFILE");
            e.Remove("TTT_VK_DETAIL_PROFILE");
            e.Remove("PAD_NO_KEYBOARD");

            e.Remove("PS3_NO_SAIL");
            e.Remove("PAD_ALWAYS_CHANGE");
            e.Remove("PS3_NO_AUDIO");
            e.Remove("PS3_MUTE");

            if (!c.Sound)
                e["PS3_MUTE"] = "1";

            int[,] keys = ControlConfig.Load();

            for (int player=0;player<2;player++)
                for (int i=0;i<ControlConfig.Names.Length;i++)
                    e[ControlConfig.Name(player,i)] =
                        keys[player,i].ToString();

            int[,] pads = GamepadConfig.Load();

            for(int player=0;player<2;player++)
                for(int i=0;i<16;i++)
                    e[GamepadConfig.Name(player,i)] =
                        pads[player,i].ToString();

            Process.Start(p);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message,
                "Tekken Tag Tournament HD",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}
