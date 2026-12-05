using System;
using System.IO;
using System.Collections.Generic;
using System.Windows.Forms;

public static class ControlConfig
{
    public static readonly string[] Names = {
        "UP","DOWN","LEFT","RIGHT",
        "LP","RP","LK","RK",
        "LP_RP","LK_RK","LP_LK",
        "RP_RK","LP_RK","LK_RP",
        "TAG","L2","R2","START","SELECT",
        "LP_RP_LK","LP_RP_RK","LP_LK_RK",
        "RP_LK_RK","LP_RP_LK_RK"
    };

    public static readonly string[] Labels = {
        "Up","Down","Left","Right",
        "Left Punch","Right Punch","Left Kick","Right Kick",
        "LP + RP","LK + RK","LP + LK",
        "RP + RK","LP + RK","LK + RP",
        "Tag","L2","R2","Start","Select",
        "LP + RP + LK","LP + RP + RK",
        "LP + LK + RK","RP + LK + RK",
        "LP + RP + LK + RK"
    };

    static readonly int[][] Defaults = {
        new int[] {
            87,90,65,83,84,85,71,74,
            89,72,75,73,76,79,82,116,117,51,49,0,0,0,0,0
        },
        new int[] {
            38,40,37,39,103,105,100,102,
            104,101,96,110,97,98,107,111,106,52,50,0,0,0,0,0
        }
    };

    public static int DefaultKey(int player, int index)
    {
        return Defaults[player][index];
    }

    public static string Name(int player, int index)
    {
        return "TTT_P" + (player + 1) + "_" + Names[index];
    }

    public static int[,] Load()
    {
        int[,] keys = new int[2,Names.Length];

        for (int p=0;p<2;p++)
            for (int i=0;i<Names.Length;i++)
                keys[p,i] = DefaultKey(p,i);

        if (!File.Exists(LauncherConfig.ConfigPath))
            return keys;

        var values = new Dictionary<string,string>(
            StringComparer.OrdinalIgnoreCase);

        foreach (string line in File.ReadAllLines(
            LauncherConfig.ConfigPath))
        {
            int n = line.IndexOf('=');
            if (n > 0)
                values[line.Substring(0,n).Trim()] =
                    line.Substring(n+1).Trim();
        }

        for (int p=0;p<2;p++)
            for (int i=0;i<Names.Length;i++)
            {
                string v;
                int key;
                if (values.TryGetValue(Name(p,i),out v) &&
                    int.TryParse(v,out key) &&
                    (key >= 1 || (key == 0 && i >= 19)) && key <= 254)
                    keys[p,i] = key;
            }

        return keys;
    }

    public static void Append(int[,] keys)
    {
        var lines = new List<string>();

        for (int p=0;p<2;p++)
        {
            lines.Add("");
            lines.Add("[Player" + (p+1) + "]");

            for (int i=0;i<Names.Length;i++)
                lines.Add(Name(p,i) + "=" + keys[p,i]);
        }

        File.AppendAllLines(LauncherConfig.ConfigPath,lines);
    }

    public static string KeyName(int key)
    {
                if (key == 0) return "None";
        if (key >= 48 && key <= 57)
            return ((char)key).ToString();
        if (key >= 96 && key <= 105)
            return "Num " + (key - 96);
        if (key == 110) return "Num .";
        if (key == 107) return "Num +";
        if (key == 111) return "Num /";
        if (key == 106) return "Num *";
        return ((Keys)key).ToString();
    }
}
