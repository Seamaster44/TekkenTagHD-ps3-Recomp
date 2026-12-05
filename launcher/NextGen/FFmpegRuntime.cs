using System;
using System.IO;
using System.Security.Cryptography;
using System.Collections.Generic;

static class FFmpegRuntime
{
    public const string Url =
        "https://github.com/FFmpeg-Builds/FFmpeg-Builds/releases/download/autobuild-2026-10-31-12-59/ffmpeg-n9.0.2-39-g7adfbe40dc-win64-lgpl-shared-9.0.zip";

    public const string ZipHash =
        "E907B01FA4783913151237E37DF2A10FA97D99A1598A021BF59D4AE62FFED4C0";

    public const long ZipSize = 76576818;

    public static readonly Dictionary<string,string> Files =
        new Dictionary<string,string>
    {
        {"avcodec-63.dll","C20D1A5B282A83B5BC586B65B23CF4837D83C2CAA3B4DD4863EDE2DD0F1858B5"},
        {"avdevice-63.dll","A806E0C109646C3DACDFADBF2A9BB33B1E8E4FA8B1D49B6E27C025E27F12EE60"},
        {"avfilter-12.dll","A56C3F9B6BECF4809EE63F85FE1120BBBECE56DD2AD700CF2403F8C36499ED4A"},
        {"avformat-63.dll","7C13073A52F7AD76CFC1C7E76D782E89D88C1155CF2500C3320D034B507605F6"},
        {"avutil-61.dll","CB50CDEE16A5031090330997B51C016FE7788487150CD07FA20DDBDA4D108D09"},
        {"swresample-7.dll","12B907DDFFF765E10C3B7DA1A7985513DC9282C08953259F337F952F7B8A9F2A"},
        {"swscale-10.dll","40C20C66F9BDF08A79453056BD40293FF234927E8C4A1BAE5FAFDCF97DA3BE42"}
    };

    public static string Hash(string path)
    {
        using (var sha = SHA256.Create())
        using (var stream = File.OpenRead(path))
            return BitConverter.ToString(
                sha.ComputeHash(stream)).Replace("-", "");
    }

    public static bool IsReady(string root)
    {
        foreach (var item in Files)
        {
            string path = Path.Combine(root, item.Key);

            if (!File.Exists(path))
                return false;

            if (Hash(path) != item.Value)
                return false;
        }

        return true;
    }

    public static bool HasRequiredFiles(string root)
    {
        string[] names = {
            "avcodec-63.dll",
            "avdevice-63.dll",
            "avfilter-12.dll",
            "avformat-63.dll",
            "avutil-61.dll",
            "swresample-7.dll",
            "swscale-10.dll"
        };

        foreach (string name in names)
            if (!System.IO.File.Exists(
                System.IO.Path.Combine(root, name)))
                return false;

        return true;
    }
}
