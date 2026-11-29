using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace SuperClone;

/// <summary>A clone is just a name plus a URL. No password is ever stored.
/// The login lives inside the clone's own WebView2 profile folder.</summary>
public sealed class CloneItem
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public string Url { get; set; } = "";
}

public static class CloneStore
{
    public static string AppDir =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "SuperClone");

    public static string ClonesFile => Path.Combine(AppDir, "clones.json");

    public static string ProfilesDir => Path.Combine(AppDir, "profiles");

    public static string ProfileDir(string id) => Path.Combine(ProfilesDir, id);

    public static List<CloneItem> Load()
    {
        try
        {
            if (!File.Exists(ClonesFile))
            {
                return new List<CloneItem>();
            }
            var json = File.ReadAllText(ClonesFile);
            return JsonSerializer.Deserialize<List<CloneItem>>(json) ?? new List<CloneItem>();
        }
        catch
        {
            return new List<CloneItem>();
        }
    }

    public static void Save(List<CloneItem> clones)
    {
        Directory.CreateDirectory(AppDir);
        File.WriteAllText(ClonesFile, JsonSerializer.Serialize(clones, new JsonSerializerOptions { WriteIndented = true }));
    }

    public static long DirSize(string path)
    {
        long total = 0;
        try
        {
            if (!Directory.Exists(path))
            {
                return 0;
            }
            var stack = new Stack<string>();
            stack.Push(path);
            while (stack.Count > 0)
            {
                var dir = stack.Pop();
                foreach (var file in Directory.GetFiles(dir))
                {
                    try { total += new FileInfo(file).Length; } catch { }
                }
                foreach (var sub in Directory.GetDirectories(dir))
                {
                    stack.Push(sub);
                }
            }
        }
        catch
        {
            // Best effort only.
        }
        return total;
    }

    public static string FormatBytes(long bytes)
    {
        if (bytes < 1024)
        {
            return bytes + " B";
        }
        double kb = bytes / 1024.0;
        if (kb < 1024)
        {
            return kb.ToString("0") + " KB";
        }
        double mb = kb / 1024.0;
        return mb.ToString("0.0") + " MB";
    }

    /// <summary>Delete a folder, retrying a few times (WebView2 can hold a lock briefly after close).</summary>
    public static bool TryDeleteDir(string path)
    {
        for (int i = 0; i < 5; i++)
        {
            try
            {
                if (Directory.Exists(path))
                {
                    Directory.Delete(path, recursive: true);
                }
                return true;
            }
            catch
            {
                System.Threading.Thread.Sleep(300);
            }
        }
        return !Directory.Exists(path);
    }
}
