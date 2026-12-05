using System;
using System.IO;
using System.Diagnostics;

public static class GameMount
{
    public static void Ensure(LauncherConfig c)
    {
        if (!File.Exists(c.ElfPath))
            throw new Exception("Invalid game folder.");

        if (string.IsNullOrWhiteSpace(c.HddPath))
            throw new Exception("Select a PS3 HDD folder.");

        string game = Path.GetFullPath(c.GamePath)
            .TrimEnd(Path.DirectorySeparatorChar);

        string mount = Path.GetFullPath(
            Path.Combine(c.HddPath, @"game\NPUB30590"));

        if (string.Equals(game, mount,
            StringComparison.OrdinalIgnoreCase))
            return;

        if (Directory.Exists(mount))
        {
            var info = new DirectoryInfo(mount);

            if ((info.Attributes & FileAttributes.ReparsePoint) == 0)
                throw new Exception(
                    "The HDD already contains a real game folder. Select another HDD folder.");

            if (File.Exists(Path.Combine(mount, @"USRDIR\EBOOT.elf")))
            {
                var check = new ProcessStartInfo();
                check.FileName = Path.Combine(
                    Environment.SystemDirectory, "WindowsPowerShell",
                    "v1.0", "powershell.exe");
                check.Arguments = "-NoProfile -NonInteractive -Command " +
                    "\"(Get-Item -LiteralPath $env:TTT_CHECK_MOUNT).Target\"";
                check.EnvironmentVariables["TTT_CHECK_MOUNT"] = mount;
                check.UseShellExecute = false;
                check.CreateNoWindow = true;
                check.RedirectStandardOutput = true;

                using (var proc = Process.Start(check))
                {
                    string target = proc.StandardOutput.ReadToEnd().Trim();
                    proc.WaitForExit();

                    if (proc.ExitCode == 0 &&
                        !string.IsNullOrWhiteSpace(target) &&
                        string.Equals(
                            Path.GetFullPath(target).TrimEnd('\\'),
                            game.TrimEnd('\\'),
                            StringComparison.OrdinalIgnoreCase))
                        return;
                }

                throw new Exception(
                    "The existing junction points to another game folder. Select a new HDD folder.");
            }

            throw new Exception(
                "Invalid existing junction. Select another HDD folder.");
        }

        if (File.Exists(mount))
            throw new Exception("Game mount path is occupied.");

        Directory.CreateDirectory(Path.GetDirectoryName(mount));

        if (game.IndexOfAny(new char[] {
            '"', '%', '!', '\r', '\n'
        }) >= 0 || mount.IndexOfAny(new char[] {
            '"', '%', '!', '\r', '\n'
        }) >= 0)
            throw new Exception("Unsupported junction path.");

        var p = new ProcessStartInfo();
        p.FileName = Path.Combine(
            Environment.SystemDirectory, "cmd.exe");
        p.Arguments = "/d /v:off /c mklink /J \"" +
            mount + "\" \"" + game + "\"";
        p.UseShellExecute = false;
        p.CreateNoWindow = true;

        using (var proc = Process.Start(p))
        {
            proc.WaitForExit();

            if (proc.ExitCode != 0)
                throw new Exception(
                    "Cannot create game junction. Use a writable NTFS HDD folder.");
        }

        if (!File.Exists(Path.Combine(
            mount, @"USRDIR\EBOOT.elf")))
            throw new Exception("Game mount verification failed.");
    }
}
