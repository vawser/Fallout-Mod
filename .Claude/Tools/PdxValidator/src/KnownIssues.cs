namespace PdxValidator;

/// <summary>
/// Accepted, documented diagnostics (known_issues.txt). Each non-comment line is
///   check | message substring | reason
/// A warning or error whose check matches and whose message contains the substring is
/// downgraded to info and tagged "[known: reason]". Entries that match nothing are reported,
/// so the list doesn't keep hiding issues that have since been fixed or renamed.
/// </summary>
public static class KnownIssues
{
    private sealed record Entry(string Check, string Text, string Reason, int Line);

    public static IReadOnlyList<Diagnostic> Apply(IReadOnlyList<Diagnostic> items, string? path, Func<string, bool> checkRan)
    {
        if (path == null || !File.Exists(path)) return items;
        var entries = new List<Entry>();
        var rel = Path.GetFileName(path);
        var lines = File.ReadAllLines(path);
        var result = new List<Diagnostic>(items.Count);
        for (int i = 0; i < lines.Length; i++)
        {
            var line = lines[i].Trim();
            if (line.Length == 0 || line.StartsWith('#')) continue;
            var parts = line.Split('|', 3, StringSplitOptions.TrimEntries);
            if (parts.Length < 3 || parts[0].Length == 0 || parts[1].Length == 0)
            {
                result.Add(new Diagnostic("known-issue", Severity.Warning, rel, i + 1, "Malformed entry; expected 'check | message substring | reason'"));
                continue;
            }
            entries.Add(new Entry(parts[0], parts[1], parts[2], i + 1));
        }

        var used = new HashSet<Entry>();
        foreach (var d in items)
        {
            var hit = d.Severity == Severity.Info ? null : entries.FirstOrDefault(e =>
                e.Check.Equals(d.Check, StringComparison.OrdinalIgnoreCase) &&
                d.Message.Contains(e.Text, StringComparison.OrdinalIgnoreCase));
            if (hit == null) { result.Add(d); continue; }
            used.Add(hit);
            result.Add(d with { Severity = Severity.Info, Message = $"{d.Message} [known: {hit.Reason}]" });
        }
        foreach (var e in entries.Where(e => !used.Contains(e) && checkRan(e.Check)))
            result.Add(new Diagnostic("known-issue", Severity.Warning, rel, e.Line,
                $"Entry '{e.Check} | {e.Text}' matches no diagnostic; remove it if the issue is fixed"));
        return result;
    }
}
