using System.Diagnostics;
using System.Text.Json;

namespace QuickSheetGit;

class Program
{
    static readonly JsonSerializerOptions JsonOpts = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    static void Main()
    {
        string? line;
        while ((line = Console.ReadLine()) != null)
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            try
            {
                var request = JsonSerializer.Deserialize<ExtRequest>(line, JsonOpts);
                if (request == null) continue;
                var result = Handle(request.Input?.Trim() ?? "status");
                var response = new ExtResponse { Output = result };
                Console.WriteLine(JsonSerializer.Serialize(response, JsonOpts));
            }
            catch (Exception ex)
            {
                var err = new ExtResponse { Output = $"error: {ex.Message}" };
                Console.WriteLine(JsonSerializer.Serialize(err, JsonOpts));
            }
        }
    }

    static string Handle(string input)
    {
        var parts = input.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
        var cmd = parts.Length > 0 ? parts[0].ToLowerInvariant() : "status";
        var arg = parts.Length > 1 ? parts[1].Trim() : "";

        return cmd switch
        {
            "status" => GetStatus(),
            "branch" => RunGit("rev-parse --abbrev-ref HEAD"),
            "log" => GetLog(arg),
            "diff" => GetDiff(),
            "stash" => GetStashCount(),
            "remote" => RunGit("remote get-url origin"),
            "help" => GetHelp(),
            _ => $"unknown command: {cmd}. Try: status, branch, log, diff, stash, remote, help"
        };
    }

    static string GetStatus()
    {
        var branch = RunGit("rev-parse --abbrev-ref HEAD");
        var statusOutput = RunGit("status --porcelain");
        var lines = statusOutput.Split('\n', StringSplitOptions.RemoveEmptyEntries);

        int modified = 0, untracked = 0, staged = 0;
        foreach (var l in lines)
        {
            if (l.Length < 2) continue;
            char x = l[0], y = l[1];
            if (x == '?' && y == '?') untracked++;
            else if (x != ' ' && x != '?') staged++;
            if (y == 'M' || y == 'D') modified++;
        }

        var ahead = GetAheadBehind();
        var statusParts = new List<string> { $"\u238b {branch}" };
        if (staged > 0) statusParts.Add($"\u25cf{staged} staged");
        if (modified > 0) statusParts.Add($"\u270e{modified} modified");
        if (untracked > 0) statusParts.Add($"?{untracked} untracked");
        if (!string.IsNullOrEmpty(ahead)) statusParts.Add(ahead);
        if (staged == 0 && modified == 0 && untracked == 0) statusParts.Add("\u2713 clean");

        return string.Join(" \u2502 ", statusParts);
    }

    static string GetAheadBehind()
    {
        var result = RunGit("rev-list --left-right --count HEAD...@{upstream}");
        if (result.StartsWith("error") || string.IsNullOrWhiteSpace(result)) return "";
        var counts = result.Split('\t', StringSplitOptions.RemoveEmptyEntries);
        if (counts.Length < 2) return "";
        int.TryParse(counts[0], out int ahead);
        int.TryParse(counts[1], out int behind);
        var ab = new List<string>();
        if (ahead > 0) ab.Add($"\u2191{ahead}");
        if (behind > 0) ab.Add($"\u2193{behind}");
        return string.Join(" ", ab);
    }

    static string GetLog(string arg)
    {
        int count = 5;
        if (!string.IsNullOrEmpty(arg) && int.TryParse(arg, out int n) && n > 0 && n <= 50)
            count = n;
        var output = RunGit($"log --oneline --no-decorate -n {count}");
        return string.IsNullOrWhiteSpace(output) ? "no commits" : output.Replace("\n", " \u2502 ");
    }

    static string GetDiff()
    {
        var output = RunGit("diff --name-only");
        var staged = RunGit("diff --cached --name-only");
        var all = new HashSet<string>();
        foreach (var f in output.Split('\n', StringSplitOptions.RemoveEmptyEntries)) all.Add(f);
        foreach (var f in staged.Split('\n', StringSplitOptions.RemoveEmptyEntries)) all.Add($"+ {f}");
        return all.Count == 0 ? "no changes" : string.Join(" \u2502 ", all.Take(20));
    }

    static string GetStashCount()
    {
        var output = RunGit("stash list");
        var count = output.Split('\n', StringSplitOptions.RemoveEmptyEntries).Length;
        return count == 0 ? "no stashes" : $"{count} stash(es)";
    }

    static string GetHelp()
    {
        return "git: status | branch | log [N] | diff | stash | remote | help";
    }

    static string RunGit(string arguments)
    {
        try
        {
            var psi = new ProcessStartInfo("git", arguments)
            {
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };
            using var proc = Process.Start(psi);
            if (proc == null) return "error: failed to start git";
            var output = proc.StandardOutput.ReadToEnd().Trim();
            proc.WaitForExit(5000);
            return string.IsNullOrEmpty(output) ? proc.StandardError.ReadToEnd().Trim() : output;
        }
        catch (Exception ex)
        {
            return $"error: {ex.Message}";
        }
    }
}

record ExtRequest
{
    public string? Input { get; init; }
}

record ExtResponse
{
    public string? Output { get; init; }
}
