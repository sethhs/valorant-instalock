using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace Instalock
{
    public class Release
    {
        public Version Version;
        public string Url;
    }

    static class Updater
    {
        const string Latest = "https://api.github.com/repos/sethhs/valorant-instalock/releases/latest";
        static readonly Version Assembly = System.Reflection.Assembly.GetExecutingAssembly().GetName().Version;
        public static readonly Version Current = new Version(Assembly.Major, Assembly.Minor, Math.Max(Assembly.Build, 0));
        static readonly HttpClient Http = new HttpClient { Timeout = TimeSpan.FromMinutes(5) };

        static Updater() => Http.DefaultRequestHeaders.UserAgent.ParseAdd("Instalock/" + Current);

        static string Exe => Process.GetCurrentProcess().MainModule.FileName;

        public static Release Pick(string json, Version current)
        {
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;
            if (!Version.TryParse(root.GetProperty("tag_name").GetString().TrimStart('v', 'V'), out var v)) return null;
            v = new Version(v.Major, v.Minor, Math.Max(v.Build, 0));
            if (v <= current) return null;
            var asset = root.GetProperty("assets").EnumerateArray()
                .FirstOrDefault(a => a.GetProperty("name").GetString().EndsWith(".exe", StringComparison.OrdinalIgnoreCase));
            if (asset.ValueKind == JsonValueKind.Undefined) return null;
            return new Release { Version = v, Url = asset.GetProperty("browser_download_url").GetString() };
        }

        public static async Task<Release> Check() => Pick(await Http.GetStringAsync(Latest), Current);

        public static async Task Install(Release release)
        {
            var exe = Exe;
            string fresh = exe + ".new", old = exe + ".old";
            using (var stream = await Http.GetStreamAsync(release.Url))
            using (var file = File.Create(fresh))
                await stream.CopyToAsync(file);
            if (File.Exists(old)) File.Delete(old);
            File.Move(exe, old);
            try
            {
                File.Move(fresh, exe);
            }
            catch
            {
                File.Move(old, exe);
                throw;
            }
            Process.Start(exe);
        }

        public static void Cleanup()
        {
            try
            {
                var exe = Exe;
                foreach (var leftover in new[] { exe + ".old", exe + ".new" })
                    if (File.Exists(leftover)) File.Delete(leftover);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException) { }
        }

        public static void SelfTest()
        {
            string Json(string tag) => "{\"tag_name\":\"" + tag + "\",\"assets\":[{\"name\":\"notes.txt\",\"browser_download_url\":\"x\"},{\"name\":\"instalock-" + tag + "-win-x64.exe\",\"browser_download_url\":\"u\"}]}";
            var current = new Version(1, 1, 0);
            if (Pick(Json("v1.1.0"), current) != null) throw new Exception("same version offered");
            if (Pick(Json("v1.0.9"), current) != null) throw new Exception("older version offered");
            var newer = Pick(Json("v1.2.0"), current);
            if (newer?.Version != new Version(1, 2, 0) || newer.Url != "u") throw new Exception("newer version missed");
            if (Pick("{\"tag_name\":\"v2.0.0\",\"assets\":[]}", current) != null) throw new Exception("release without exe offered");
        }
    }
}
