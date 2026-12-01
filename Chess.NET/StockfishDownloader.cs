using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Net.Http;
using System.Runtime.Intrinsics.X86;
using System.Text;
using System.Text.Json;

namespace Chess.NET
{
    public static class StockfishDownloader
    {
        private const string LatestReleaseUrl = "https://api.github.com/repos/official-stockfish/Stockfish/releases/latest";
        private const string AssetName = "stockfish-windows-x86-64-universal.zip";

        public static string TargetDirectory => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Chess.NET", "Stockfish");

        public static async Task<string> DownloadAsync(IProgress<double>? progress = null, CancellationToken token = default)
        {
            using var client = new HttpClient();
            client.DefaultRequestHeaders.UserAgent.ParseAdd("Chess.NET");

            using var releaseJson = JsonDocument.Parse(await client.GetStringAsync(LatestReleaseUrl, token));
            var asset = releaseJson.RootElement.GetProperty("assets").EnumerateArray().FirstOrDefault(a => a.GetProperty("name").GetString()!.Equals(AssetName, StringComparison.OrdinalIgnoreCase));

            if (asset.ValueKind == JsonValueKind.Undefined)
                throw new InvalidOperationException($"{AssetName} not found in the latest release.");

            string zipPath = Path.Combine(Path.GetTempPath(), AssetName);

            using (var response = await client.GetAsync(asset.GetProperty("browser_download_url").GetString(), HttpCompletionOption.ResponseHeadersRead, token))
            {
                response.EnsureSuccessStatusCode();
                long? total = response.Content.Headers.ContentLength;

                await using var source = await response.Content.ReadAsStreamAsync(token);
                await using var target = File.Create(zipPath);

                var buffer = new byte[81920];
                long read = 0;
                int count;
                while ((count = await source.ReadAsync(buffer, token)) > 0)
                {
                    await target.WriteAsync(buffer.AsMemory(0, count), token);
                    read += count;
                    if (total > 0)
                        progress?.Report((double)read / total.Value);
                }
            }

            if (Directory.Exists(TargetDirectory))
                Directory.Delete(TargetDirectory, true);

            ZipFile.ExtractToDirectory(zipPath, TargetDirectory);
            File.Delete(zipPath);

            return Directory.GetFiles(TargetDirectory, "stockfish*.exe", SearchOption.AllDirectories).FirstOrDefault() ?? throw new FileNotFoundException("Stockfish executable not found after extraction.");
        }
    }
}
