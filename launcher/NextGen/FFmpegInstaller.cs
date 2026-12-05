using System;
using System.IO;
using System.Net;
using System.IO.Compression;

static class FFmpegInstaller
{
    public static void Install(string root, Action<int> progress)
    {
        if (FFmpegRuntime.IsReady(root))
        {
            if (progress != null) progress(100);
            return;
        }

        string temp = Path.Combine(
            Path.GetTempPath(),
            "TTTHD-FFmpeg-" + Guid.NewGuid().ToString("N"));

        Directory.CreateDirectory(temp);
        string zip = Path.Combine(temp, "ffmpeg.zip");

        try
        {
            ServicePointManager.SecurityProtocol =
                SecurityProtocolType.Tls12;

            using (var client = new WebClient())
            using (var input = client.OpenRead(FFmpegRuntime.Url))
            using (var output = File.Create(zip))
            {
                byte[] buffer = new byte[65536];
                long total = 0;
                int count;

                while ((count = input.Read(buffer, 0, buffer.Length)) > 0)
                {
                    total += count;

                    if (total > FFmpegRuntime.ZipSize)
                        throw new Exception("Invalid download size.");

                    output.Write(buffer, 0, count);

                    if (progress != null)
                        progress((int)(total * 90 / FFmpegRuntime.ZipSize));
                }
            }

            if (new FileInfo(zip).Length != FFmpegRuntime.ZipSize ||
                FFmpegRuntime.Hash(zip) != FFmpegRuntime.ZipHash)
                throw new Exception("FFmpeg archive verification failed.");

            using (var archive = ZipFile.OpenRead(zip))
            {
                foreach (var item in FFmpegRuntime.Files)
                {
                    ZipArchiveEntry found = null;

                    foreach (var entry in archive.Entries)
                    {
                        if (entry.FullName.EndsWith(
                            "/bin/" + item.Key,
                            StringComparison.OrdinalIgnoreCase))
                        {
                            if (found != null)
                                throw new Exception("Duplicate DLL entry.");

                            found = entry;
                        }
                    }

                    if (found == null)
                        throw new Exception("Missing DLL: " + item.Key);

                    string target = Path.Combine(temp, item.Key);
                    found.ExtractToFile(target, true);

                    if (FFmpegRuntime.Hash(target) != item.Value)
                        throw new Exception("Invalid DLL: " + item.Key);
                }
            }

            foreach (var item in FFmpegRuntime.Files)
                File.Copy(Path.Combine(temp, item.Key),
                    Path.Combine(root, item.Key), true);

            if (!FFmpegRuntime.IsReady(root))
                throw new Exception("Installation verification failed.");

            if (progress != null) progress(100);
        }
        finally
        {
            try { Directory.Delete(temp, true); }
            catch { }
        }
    }
}
