using System;
using System.IO;
using System.Collections.Generic;

public class LauncherConfig
{
    public static readonly string Root =
        AppDomain.CurrentDomain.BaseDirectory;

    public static readonly string ConfigPath =
        Path.Combine(Root, "settings.ini");

    public string GamePath = "";
    public string ElfPath = "";
    public string FirmwarePath = "";
    public string HddPath = "";

    public bool Fullscreen = false;
    public bool Sound = true;
    public bool ShowFPS = true;
    public int MovieMode = 1;

    public static string ResolvePath(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
            return "";

        return Path.GetFullPath(
            Path.IsPathRooted(path)
                ? path
                : Path.Combine(Root, path));
    }

    public static string StorePath(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
            return "";

        string full = ResolvePath(path);
        string root = Path.GetFullPath(Root)
            .TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar) + Path.DirectorySeparatorChar;

        if (full.StartsWith(root,
            StringComparison.OrdinalIgnoreCase))
            return full.Substring(root.Length);

        return full;
    }

    public void DetectLocalPaths()
    {
        string hdd = Path.Combine(Root, "dev_hdd0");
        string game = Path.Combine(hdd, @"game\NPUB30590");
        string elf = Path.Combine(game, @"USRDIR\EBOOT.elf");
        string fw = Path.Combine(Root, "dev_flash");

        if (!File.Exists(ElfPath) && File.Exists(elf))
        {
            GamePath = game;
            ElfPath = elf;
            HddPath = hdd;
        }

        if (!Directory.Exists(FirmwarePath) &&
            Directory.Exists(fw))
            FirmwarePath = fw;
    }

    public static LauncherConfig Load()
    {
        var c = new LauncherConfig();

        if (!File.Exists(ConfigPath)) { c.DetectLocalPaths(); return c; }

        var d = new Dictionary<string, string>(
            StringComparer.OrdinalIgnoreCase);

        foreach (string line in File.ReadAllLines(ConfigPath))
        {
            int i = line.IndexOf('=');
            if (i > 0)
                d[line.Substring(0, i).Trim()] =
                    line.Substring(i + 1).Trim();
        }

        string v;

        if (d.TryGetValue("GamePath", out v)) c.GamePath = ResolvePath(v);
        if (d.TryGetValue("ElfPath", out v)) c.ElfPath = ResolvePath(v);
        if (d.TryGetValue("FirmwarePath", out v)) c.FirmwarePath = ResolvePath(v);
        if (d.TryGetValue("HddPath", out v)) c.HddPath = ResolvePath(v);
        if (d.TryGetValue("Fullscreen", out v)) c.Fullscreen = v == "1";
        if (d.TryGetValue("Sound", out v)) c.Sound = v == "1";
        if (d.TryGetValue("ShowFPS", out v)) c.ShowFPS = v == "1";

        int mode;
        if (d.TryGetValue("MovieMode", out v) &&
            int.TryParse(v, out mode) && mode >= 0 && mode <= 2)
            c.MovieMode = mode;

        c.DetectLocalPaths();
        return c;
    }

    public void Save()
    {
        File.WriteAllLines(ConfigPath, new string[] {
            "[Game]",
            "GamePath=" + StorePath(GamePath),
            "ElfPath=" + StorePath(ElfPath),
            "FirmwarePath=" + StorePath(FirmwarePath),
            "HddPath=" + StorePath(HddPath),
            "",
            "[Display]",
            "Fullscreen=" + (Fullscreen ? "1" : "0"),
            "ShowFPS=" + (ShowFPS ? "1" : "0"),
            "MovieMode=" + MovieMode,
            "",
            "[Audio]",
            "Sound=" + (Sound ? "1" : "0")
        });
    }
}
