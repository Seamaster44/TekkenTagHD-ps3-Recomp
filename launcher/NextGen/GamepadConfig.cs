using System;
using System.IO;
using System.Collections.Generic;
using System.Windows.Forms;

public static class GamepadConfig
{
    public static readonly string[] Names = {
        "BACK","LS","RS","START",
        "UP","RIGHT","DOWN","LEFT",
        "LT","RT","LB","RB",
        "Y","B","A","X"
    };

    public static readonly string[] Labels = {
        "Back","Left Stick","Right Stick","Start",
        "D-Pad Up","D-Pad Right",
        "D-Pad Down","D-Pad Left",
        "LT","RT","LB","RB","Y","B","A","X"
    };

    public static readonly string[] Actions = {
        "None","Select","L3","R3","Start",
        "Up","Right","Down","Left",
        "L2","R2","L1","Tag",
        "RP","RK","LK","LP",
        "LP + RP","LK + RK",
        "LP + LK","RP + RK",
        "LP + RK","LK + RP",
        "LP + RP + LK","LP + RP + RK",
        "LP + LK + RK","RP + LK + RK",
        "LP + RP + LK + RK"
    };

    public static readonly int[] Masks = {
        0,1,2,4,8,16,32,64,128,
        256,512,1024,2048,
        4096,8192,16384,32768,
        36864,24576,49152,12288,
        40960,20480,53248,45056,
        57344,28672,61440
    };

    public static string Name(int player,int index)
    {
        return "TTT_GP" + (player+1) + "_" + Names[index];
    }

    public static int[,] Load()
    {
        int[,] result = new int[2,16];

        for(int p=0;p<2;p++)
            for(int i=0;i<16;i++)
                result[p,i] = 1 << i;

        if(!File.Exists(LauncherConfig.ConfigPath))
            return result;

        var values = new Dictionary<string,string>(
            StringComparer.OrdinalIgnoreCase);

        foreach(string line in File.ReadAllLines(
            LauncherConfig.ConfigPath))
        {
            int n = line.IndexOf('=');
            if(n>0)
                values[line.Substring(0,n).Trim()] =
                    line.Substring(n+1).Trim();
        }

        for(int p=0;p<2;p++)
            for(int i=0;i<16;i++)
            {
                string v;
                int mask;
                if(values.TryGetValue(Name(p,i),out v)
                    && int.TryParse(v,out mask)
                    && Array.IndexOf(Masks,mask)>=0)
                    result[p,i]=mask;
            }

        return result;
    }

    public static void Append(int[,] values)
    {
        var lines = new List<string>();

        for(int p=0;p<2;p++)
        {
            lines.Add("");
            lines.Add("[Gamepad"+(p+1)+"]");

            for(int i=0;i<16;i++)
                lines.Add(Name(p,i)+"="+values[p,i]);
        }

        File.AppendAllLines(
            LauncherConfig.ConfigPath,lines);
    }
}
