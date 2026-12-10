using System.Text.RegularExpressions;

namespace PdxValidator;

public sealed record LocEntry(string Key, string Text, SourceFile File, int Line);

/// <summary>Parses EU4 localisation .yml files ("l_english:" header, " key:0 \"text\"" lines).</summary>
public sealed class Localisation
{
    // language -> key -> entries (more than one = duplicate definition)
    public Dictionary<string, Dictionary<string, List<LocEntry>>> ByLanguage { get; } = new(StringComparer.OrdinalIgnoreCase);

    public sealed record FormatProblem(SourceFile File, int Line, string Message, bool IsError);
    public List<FormatProblem> Problems { get; } = new();

    private static readonly Regex HeaderRx = new(@"^\s*(l_[a-z_]+)\s*:\s*(#.*)?$", RegexOptions.Compiled);
    private static readonly Regex EntryRx = new(@"^\s*([^\s:#""]+):(\d*)\s*""(.*)$", RegexOptions.Compiled);

    public void Load(IEnumerable<SourceFile> files)
    {
        foreach (var f in files) LoadFile(f);
    }

    private void LoadFile(SourceFile f)
    {
        if (f.IsMod && !f.HasUtf8Bom)
            Problems.Add(new FormatProblem(f, 1, "Localisation file is not UTF-8 with BOM: the game will ignore or garble it", true));

        string? lang = null;
        var lines = f.Text.Split('\n');
        for (int i = 0; i < lines.Length; i++)
        {
            var raw = lines[i].TrimEnd('\r');
            var trimmed = raw.Trim().TrimStart('﻿');
            if (trimmed.Length == 0 || trimmed.StartsWith('#')) continue;

            var h = HeaderRx.Match(trimmed);
            if (h.Success && lang == null) { lang = h.Groups[1].Value; continue; }
            if (lang == null)
            {
                if (f.IsMod) Problems.Add(new FormatProblem(f, i + 1, "Content before the 'l_<language>:' header", true));
                lang = "l_unknown";
            }

            var m = EntryRx.Match(raw);
            if (!m.Success)
            {
                if (f.IsMod) Problems.Add(new FormatProblem(f, i + 1, $"Malformed localisation line: {Trunc(trimmed)}", false));
                continue;
            }

            var key = m.Groups[1].Value;
            var rest = m.Groups[3].Value;
            int endQuote = FindClosingQuote(rest);
            if (endQuote < 0 && f.IsMod)
                Problems.Add(new FormatProblem(f, i + 1, $"Localisation value for '{key}' has no closing quote", false));
            var text = endQuote >= 0 ? rest[..endQuote] : rest;

            if (!ByLanguage.TryGetValue(lang, out var dict))
                ByLanguage[lang] = dict = new Dictionary<string, List<LocEntry>>(StringComparer.Ordinal);
            if (!dict.TryGetValue(key, out var list)) dict[key] = list = new List<LocEntry>(1);
            list.Add(new LocEntry(key, text, f, i + 1));
        }
    }

    /// <summary>The last '"' on the line that is followed only by whitespace or a comment.</summary>
    private static int FindClosingQuote(string s)
    {
        for (int i = s.Length - 1; i >= 0; i--)
        {
            if (s[i] != '"') continue;
            var after = s[(i + 1)..].Trim();
            if (after.Length == 0 || after.StartsWith('#')) return i;
        }
        return -1;
    }

    private static string Trunc(string s) => s.Length > 80 ? s[..80] + "…" : s;

    public bool Has(string key, string lang = "l_english") =>
        ByLanguage.TryGetValue(lang, out var d) && d.ContainsKey(key);

    public LocEntry? Get(string key, string lang = "l_english") =>
        ByLanguage.TryGetValue(lang, out var d) && d.TryGetValue(key, out var l) ? l[^1] : null;
}
