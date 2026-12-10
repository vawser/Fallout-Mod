// Temporary tool: lists loc keys referenced or defined by mod script that have no English localisation.
using System.Text;
using System.Text.RegularExpressions;

var mod = args.Length > 0 ? args[0] : Directory.GetCurrentDirectory();
var game = args.Length > 1 ? args[1] : @"F:\SteamLibrary\steamapps\common\Europa Universalis IV";
var enc = Encoding.Latin1;

var keys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
var locLine = new Regex(@"^\s*([A-Za-z0-9_.\-']+):\d*\s*""", RegexOptions.Compiled);
void LoadLoc(string root)
{
    if (!Directory.Exists(root)) return;
    foreach (var f in Directory.EnumerateFiles(root, "*_l_english.yml", SearchOption.AllDirectories))
        foreach (var l in File.ReadLines(f, Encoding.UTF8))
        { var m = locLine.Match(l); if (m.Success) keys.Add(m.Groups[1].Value); }
}
LoadLoc(Path.Combine(game, "localisation"));
LoadLoc(Path.Combine(mod, "localisation"));

string Strip(string s) => Regex.Replace(s, @"#[^\r\n]*", "");
var results = new SortedDictionary<string, (string cat, List<string> w)>(StringComparer.Ordinal);
void Report(string cat, string key, string where)
{
    if (keys.Contains(key) || key.EndsWith('_') || key.Contains('$')) return;
    if (!results.TryGetValue(key, out var e)) results[key] = e = (cat, new());
    if (e.w.Count < 2) e.w.Add(where);
}
string Rel(string f) => Path.GetRelativePath(mod, f).Replace('\\', '/');
int LineOf(string text, int idx) => text.AsSpan(0, idx).Count('\n') + 1;
IEnumerable<string> Files(string d) { var p = Path.Combine(mod, d); return Directory.Exists(p) ? Directory.EnumerateFiles(p, "*.txt", SearchOption.AllDirectories) : []; }

// Top-level (or depth-n) "key = {" blocks.
IEnumerable<(string key, int idx, string body)> Blocks(string t, int wantDepth = 0)
{
    int depth = 0;
    var re = new Regex(@"\G([A-Za-z_][A-Za-z0-9_]*)\s*=\s*\{");
    for (int i = 0; i < t.Length; i++)
    {
        char c = t[i];
        if (c == '{') { depth++; continue; }
        if (c == '}') { depth--; continue; }
        if (depth != wantDepth || !(char.IsLetter(c) || c == '_')) continue;
        if (i > 0 && (char.IsLetterOrDigit(t[i - 1]) || t[i - 1] == '_')) continue;
        var m = re.Match(t, i);
        if (!m.Success) continue;
        int start = m.Index + m.Length, d = 1, j = start;
        for (; j < t.Length && d > 0; j++) { if (t[j] == '{') d++; else if (t[j] == '}') d--; }
        yield return (m.Groups[1].Value, i, t.Substring(start, Math.Max(0, j - 1 - start)));
        i = m.Index + m.Length - 1; depth++;
    }
}

// 1. Tooltips in script.
var tipRe = new Regex(@"(?<![A-Za-z_])(custom_tooltip|tooltip|localisation_key)\s*=\s*""?([A-Za-z_][A-Za-z0-9_.]*)""?(?![A-Za-z0-9_.$\[])", RegexOptions.Compiled);
var addModRe = new Regex(@"(?<![A-Za-z_])add_(?:country|province|ruler|permanent_province|trade|unit)_modifier\s*=\s*\{([^{}]*)\}", RegexOptions.Compiled);
foreach (var d in new[] { "events", "decisions", "missions", "common" })
    foreach (var f in Files(d))
    {
        if (Rel(f).Contains("/.Archive")) continue;
        var t = Strip(File.ReadAllText(f, enc));
        foreach (Match m in tipRe.Matches(t))
        {
            var k = m.Groups[2].Value;
            if (k is "yes" or "no") continue;
            Report("tooltip", k, $"{Rel(f)}:{LineOf(t, m.Index)}");
        }
        foreach (Match m in addModRe.Matches(t))
        {
            var body = m.Groups[1].Value;
            if (Regex.IsMatch(body, @"\bhidden\s*=\s*yes")) continue;
            var n = Regex.Match(body, @"\bname\s*=\s*""?([A-Za-z_][A-Za-z0-9_]*)");
            if (n.Success) Report("modifier (added, not hidden)", n.Groups[1].Value, $"{Rel(f)}:{LineOf(t, m.Index)}");
        }
    }

// 2. Definitions that the UI always shows.
void Defs(string dir, string cat, Func<string, string[]> needed, int depth = 0, Func<string, string, bool>? skip = null)
{
    foreach (var f in Files(dir))
    {
        var t = Strip(File.ReadAllText(f, enc));
        foreach (var (k, i, body) in Blocks(t, depth))
        {
            if (skip != null && skip(k, body)) continue;
            foreach (var need in needed(k)) Report(cat, need, $"{Rel(f)}:{LineOf(t, i)}");
        }
    }
}
Defs("common/estate_privileges", "estate privilege", k => [k, k + "_desc"]);
Defs("common/estate_agendas", "estate agenda", k => [k]);
Defs("common/government_reforms", "government reform", k => [k, k + "_desc"], 0, (k, _) => k is "defaults_reform");
Defs("common/policies", "policy", k => [k, k + "_desc"]);
Defs("common/state_edicts", "state edict", k => [k]);
Defs("common/buildings", "building", k => ["building_" + k]);
Defs("common/disasters", "disaster", k => [k, "desc_" + k]);
Defs("common/triggered_modifiers", "triggered modifier", k => [k]);
Defs("common/province_triggered_modifiers", "province triggered modifier", k => [k]);
Defs("common/estates", "estate", k => [k, k + "_desc"]);
Defs("common/factions", "faction", k => [k]);
Defs("common/cb_types", "casus belli", k => [k, k + "_desc"]);
Defs("common/wargoal_types", "wargoal", k => [k]);
Defs("common/opinion_modifiers", "opinion modifier", k => [k]);
Defs("common/institutions", "institution", k => [k, "desc_" + k]);
Defs("common/ideas", "idea group", k => [k]);
Defs("common/ideas", "idea", k => [k, k + "_desc"], 1, (k, _) => k is "bonus" or "trigger" or "ai_will_do" or "start" or "free" or "category" or "important" or "removed_effect" or "required_type");

foreach (var g in results.GroupBy(r => r.Value.cat))
{
    Console.WriteLine($"## {g.Key} ({g.Count()})");
    foreach (var (k, (c, w)) in g) Console.WriteLine($"{k}\t{string.Join(" | ", w)}");
}
Console.Error.WriteLine($"{results.Count} missing keys");
