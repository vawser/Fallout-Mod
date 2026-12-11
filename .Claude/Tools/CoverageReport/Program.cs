// CoverageReport: which country tags have their own mission tree, and which pack/class they belong to.
// See README.md.
using System.Text;
using System.Text.RegularExpressions;

var root = args.Length > 0 ? args[0] : FindModRoot();
var outFile = args.Length > 1 ? args[1] : Path.Combine(root, ".Claude", "Plans", "Coverage - Mission Trees.md");
var startDate = new GameDate(2290, 1, 1);

// ---------------------------------------------------------------- rules (edit as packs are confirmed)
string[] class1 = { "NCR", "CAE", "ENC", "BOS", "NVG", "SHI", "NRN", "VAU", "GRK", "BEC" };

var packOverrides = new Dictionary<string, string[]>
{
    ["01 Mojave War"] = new[] { "NCR", "CAE" },
    ["02 Mojave"] = new[] { "NVG", "GRK", "BOO", "MCT", "JAC", "PRI", "GDS", "NOV", "POW", "FIE", "DRG", "SLN", "SOU" },
    ["03 Arizona"] = new[] { "BKF", "TWH", "FRE", "HAN", "KAI", "RID", "SUN", "SOJ", "HID", "MAL" },
    ["04 Zion"] = new[] { "SOR", "DED", "WLS" },
    ["04b Great Basin"] = new[] { "BCA", "BBN", "BVS", "MOW", "NGH", "RAD", "WTO", "SKY", "GD1", "GD2" },
    ["05 Core California"] = new[] { "SHA", "FOA", "BOS", "NEC", "BBR", "MAR", "SPL" },
    ["06 Northern California"] = new[] { "DEN", "VAU", "NRN", "RED", "ARR", "WND", "VIP", "RTS", "MOD", "SLG", "VB1", "DMT", "WSK", "GEC", "RNC" },
    ["07 San Francisco"] = new[] { "SHI", "HUB", "LPN", "YAK", "VBO", "ST1" },
    ["08 Capital Wasteland"] = new[] { "BEC", "MEG", "RIV", "LLL", "PAF", "V11", "BIG", "FAM", "BRO", "CRM" },
    ["09 Enclave"] = new[] { "ENC", "NAV" },
};

var regionPacks = new Dictionary<string, string>
{
    ["nevada_region"] = "02 Mojave",
    ["arizona_region"] = "03 Arizona",
    ["utah_region"] = "04 Zion",
    ["california_region"] = "05/06 California (formable/releasable)",
    ["the_capital_wasteland_region"] = "08 Capital Wasteland",
    ["washington_region"] = "10 Pacific Northwest",
    ["oregon_region"] = "10 Pacific Northwest",
    ["british_columbia_region"] = "10 Pacific Northwest",
    ["idaho_region"] = "10 Mountain West",
    ["montana_region"] = "10 Mountain West",
    ["wyoming_region"] = "10 Mountain West",
    ["colorado_region"] = "10 Mountain West",
    ["new_mexico_region"] = "10 Mountain West",
    ["texas_region"] = "10 Texas",
    ["oklahoma_region"] = "10 Texas",
    ["the_commonwealth_region"] = "10 Commonwealth",
    ["big_mt_region"] = "10 Big MT",
    ["louisiana_region"] = "10 Deep South",
    ["mississippi_fm_region"] = "10 Deep South",
    ["alabama_region"] = "10 Deep South",
    ["arkansas_region"] = "10 Deep South",
    ["georgia_region"] = "10 Southeast",
    ["florida_region"] = "10 Southeast",
    ["tennessee_region"] = "10 Southeast",
    ["north_carolina_region"] = "10 Southeast",
    ["south_carolina_region"] = "10 Southeast",
    ["west_virginia_region"] = "10 Appalachia",
    ["kentucky_region"] = "10 Appalachia",
    ["ohio_region"] = "10 Appalachia",
    ["indiana_region"] = "10 Appalachia",
    ["illinois_region"] = "10 Plains",
    ["missouri_region"] = "10 Plains",
    ["kansas_region"] = "10 Plains",
    ["baja_california_region"] = "10 Mexico",
};

var superregionPacks = new Dictionary<string, string>
{
    ["midwest_superregion"] = "10 Midwest",
    ["gulf_superregion"] = "10 Gulf",
    ["east_coast_superregion"] = "10 East Coast",
    ["canada_superregion"] = "10 Canada",
    ["mexico_superregion"] = "10 Mexico",
    ["caribbean_superregion"] = "10 Caribbean",
};

// Role / outcome modifiers in series potentials, and the tag whose chain they belong to.
(string Prefix, string Tag)[] roleOwners =
{
    ("mission_role_new_california_empire", "NCR"),
    ("mission_role_ncr_state", "NCR"),
    ("mission_role_legion_reborn", "CAE"),
    ("mission_role_empire_of_the_legion", "CAE"),
    ("mission_ncr_", "NCR"),
    ("mission_cae_", "CAE"),
    ("mission_purist_ideology", "ENC"),
    ("mission_reformist_ideology", "ENC"),
    ("mission_role_house_", "NVG"),
    ("mission_role_khan_", "GRK"),
    ("mission_role_dead_horses", "DED"),
    ("mission_role_white_legs", "WLS"),
    ("mission_role_sorrows", "SOR"),
};
string[] ignoredTags = { "REB", "PIR", "NAT" };

// ---------------------------------------------------------------- tags
var tags = new List<string>();
foreach (var file in Directory.GetFiles(Path.Combine(root, "common", "country_tags"), "*.txt"))
    foreach (var n in Pdx.ParseFile(file).Children)
        if (n.Key is { Length: 3 } k && n.Value != null && !ignoredTags.Contains(k)) tags.Add(k);

// ---------------------------------------------------------------- map
var provinceArea = new Dictionary<int, string>();
foreach (var n in Pdx.ParseFile(Path.Combine(root, "map", "area.txt")).Children.Where(c => c.Key != null))
    foreach (var c in n.Children.Where(c => c.Key == null && c.Value != null))
        if (int.TryParse(c.Value, out var id)) provinceArea[id] = n.Key!;

var areaRegion = new Dictionary<string, string>();
foreach (var n in Pdx.ParseFile(Path.Combine(root, "map", "region.txt")).Children.Where(c => c.Key != null))
    foreach (var areas in n.Children.Where(c => c.Key == "areas"))
        foreach (var a in areas.Children.Where(c => c.Value != null))
            areaRegion[a.Value!] = n.Key!;

var regionSuper = new Dictionary<string, string>();
var superFile = Path.Combine(root, "map", "superregion.txt");
if (File.Exists(superFile))
    foreach (var n in Pdx.ParseFile(superFile).Children.Where(c => c.Key != null))
        foreach (var r in n.Children.Where(c => c.Key == null && c.Value != null))
            regionSuper[r.Value!] = n.Key!;

// ---------------------------------------------------------------- provinces owned at start
var owned = new Dictionary<string, int>();
var provinceName = new Dictionary<int, string>();
foreach (var file in Directory.GetFiles(Path.Combine(root, "history", "provinces"), "*.txt"))
{
    var m = Regex.Match(Path.GetFileName(file), @"^(\d+)\s*-?\s*(.*)\.txt$");
    if (!m.Success) continue;
    var id = int.Parse(m.Groups[1].Value);
    provinceName[id] = m.Groups[2].Value.Trim();
    var owner = Pdx.ValueAtDate(Pdx.ParseFile(file), "owner", startDate);
    if (owner != null) owned[owner] = owned.GetValueOrDefault(owner) + 1;
}

// ---------------------------------------------------------------- country history
var info = new Dictionary<string, CountryInfo>();
foreach (var file in Directory.GetFiles(Path.Combine(root, "history", "countries"), "*.txt"))
{
    var m = Regex.Match(Path.GetFileName(file), @"^([A-Z0-9]{3})\s*-\s*(.*)\.txt$");
    if (!m.Success) continue;
    var tree = Pdx.ParseFile(file);
    var capital = Pdx.ValueAtDate(tree, "capital", startDate);
    var reform = Pdx.ValueAtDate(tree, "add_government_reform", startDate);
    info[m.Groups[1].Value] = new CountryInfo(
        m.Groups[2].Value.Trim(),
        int.TryParse(capital, out var cap) ? cap : null,
        Pdx.ValueAtDate(tree, "technology_group", startDate),
        Pdx.ValueAtDate(tree, "government", startDate),
        reform);
}

// ---------------------------------------------------------------- mission trees
var treeFiles = new Dictionary<string, SortedSet<string>>();
var potentialAtoms = new SortedSet<string>(); // "tag = X" and "has_country_modifier = X" in unique-tree potentials
var missionsDir = Path.Combine(root, "missions");
foreach (var file in Directory.GetFiles(missionsDir, "*.txt"))
{
    var fileName = Path.GetFileName(file);
    if (fileName.Contains("Generic", StringComparison.OrdinalIgnoreCase) || fileName.StartsWith("_")) continue;
    foreach (var series in Pdx.ParseFile(file).Children.Where(c => c.Key != null && c.Children.Count > 0))
    {
        var potential = series.Children.FirstOrDefault(c => c.Key == "potential");
        if (potential == null) continue;
        var found = new HashSet<string>();
        var seriesAtoms = new List<string>();
        Pdx.Walk(potential, (node, negated) =>
        {
            if (negated || node.Value == null) return;
            if (node.Key is "tag" or "has_country_modifier") seriesAtoms.Add($"{node.Key} = {node.Value}");
            if (node.Key == "tag") found.Add(node.Value);
            if (node.Key == "has_country_modifier")
                foreach (var (prefix, tag) in roleOwners)
                    if (node.Value.StartsWith(prefix)) { found.Add(tag); break; }
        });
        // A potential that names a tag is covered by that tag; its modifiers only pick the branch.
        var tagAtoms = seriesAtoms.Where(a => a.StartsWith("tag = ")).ToList();
        foreach (var a in tagAtoms.Count > 0 ? tagAtoms : seriesAtoms) potentialAtoms.Add(a);
        foreach (var t in found)
        {
            if (!treeFiles.TryGetValue(t, out var set)) treeFiles[t] = set = new SortedSet<string>();
            set.Add(Path.GetFileNameWithoutExtension(file).Replace("Missions - ", ""));
        }
    }
}

// ---------------------------------------------------------------- generic fallback check
// Every tag or modifier that opens a unique tree must be listed in has_unique_mission_tree, or that
// nation gets the generic series as well.
var fallbackAtoms = new HashSet<string>();
var triggerFile = Path.Combine(root, "common", "scripted_triggers", "Triggers - Missions.txt");
var fallback = Pdx.ParseFile(triggerFile).Children.FirstOrDefault(c => c.Key == "has_unique_mission_tree");
if (fallback != null)
    Pdx.Walk(fallback, (node, negated) =>
    {
        if (!negated && node.Value != null && node.Key is "tag" or "has_country_modifier") fallbackAtoms.Add($"{node.Key} = {node.Value}");
    });
var missingFallback = potentialAtoms.Where(a => !fallbackAtoms.Contains(a)).ToList();

// ---------------------------------------------------------------- rows
var rows = new List<Row>();
foreach (var tag in tags.Distinct())
{
    info.TryGetValue(tag, out var ci);
    string? area = null, region = null, super = null;
    if (ci?.Capital is int capId && provinceArea.TryGetValue(capId, out area))
    {
        areaRegion.TryGetValue(area, out region);
        if (region != null) regionSuper.TryGetValue(region, out super);
    }
    var size = owned.GetValueOrDefault(tag);
    var pack = packOverrides.FirstOrDefault(p => p.Value.Contains(tag)).Key
        ?? (region != null && regionPacks.TryGetValue(region, out var rp) ? rp : null)
        ?? (super != null && superregionPacks.TryGetValue(super, out var sp) ? sp : null)
        ?? (size == 0 ? "-- Not on the map at start" : "?? Unassigned");
    var cls = class1.Contains(tag) ? "1" : size >= 15 ? "1" : size >= 7 ? "2" : size >= 1 ? "3" : "-";
    rows.Add(new Row(tag, ci?.Name ?? "(no history file)", ci?.Capital, ci?.Capital is int c2 && provinceName.TryGetValue(c2, out var cn) ? cn : "",
        region ?? "", ci?.TechGroup ?? "", ci?.Reform ?? ci?.Government ?? "", size, pack, cls,
        treeFiles.TryGetValue(tag, out var tf) ? string.Join(", ", tf) : ""));
}

// ---------------------------------------------------------------- report
var sb = new StringBuilder();
sb.AppendLine("# Coverage - Mission Trees");
sb.AppendLine();
sb.AppendLine($"Generated {DateTime.Now:yyyy-MM-dd HH:mm} by `.Claude/Tools/CoverageReport` (see its README). Do not edit by hand.");
sb.AppendLine("Pack and class are suggestions from the rules in the tool; the roadmap (`Brainstorm - Mission Trees.md` §3.1–3.2) is the authority.");
sb.AppendLine();
var onMap = rows.Where(r => r.Size > 0).ToList();
sb.AppendLine($"- Tags: **{rows.Count}** ({onMap.Count} on the map at 2290.1.1, {rows.Count - onMap.Count} formable/releasable).");
sb.AppendLine($"- With their own tree: **{rows.Count(r => r.Trees != "")}**.");
sb.AppendLine($"- Classes on the map: Class 1 **{onMap.Count(r => r.Class == "1")}**, Class 2 **{onMap.Count(r => r.Class == "2")}**, Class 3 **{onMap.Count(r => r.Class == "3")}**.");
sb.AppendLine(missingFallback.Count == 0
    ? "- Generic fallback: every unique-tree potential is listed in `has_unique_mission_tree`."
    : $"- **Generic fallback: missing from `has_unique_mission_tree`** (these nations also get the generic series): {string.Join(", ", missingFallback.Select(a => $"`{a}`"))}");
sb.AppendLine();
sb.AppendLine("## By pack");
sb.AppendLine();
sb.AppendLine("| Pack | Tags | On map | Class 1 / 2 / 3 | With a tree |");
sb.AppendLine("|---|---|---|---|---|");
foreach (var g in rows.GroupBy(r => r.Pack).OrderBy(g => g.Key))
{
    var om = g.Where(r => r.Size > 0).ToList();
    sb.AppendLine($"| {g.Key} | {g.Count()} | {om.Count} | {om.Count(r => r.Class == "1")} / {om.Count(r => r.Class == "2")} / {om.Count(r => r.Class == "3")} | {g.Count(r => r.Trees != "")} |");
}
foreach (var g in rows.GroupBy(r => r.Pack).OrderBy(g => g.Key))
{
    sb.AppendLine();
    sb.AppendLine($"## {g.Key}");
    sb.AppendLine();
    sb.AppendLine("| Tag | Name | Capital | Region | Tech | Government | Provinces | Class | Tree |");
    sb.AppendLine("|---|---|---|---|---|---|---|---|---|");
    foreach (var r in g.OrderByDescending(r => r.Size).ThenBy(r => r.Tag))
        sb.AppendLine($"| {r.Tag} | {r.Name} | {(r.Capital is int c ? $"{c} {r.CapitalName}" : "")} | {r.Region.Replace("_region", "")} | {r.Tech} | {r.Government} | {r.Size} | {r.Class} | {r.Trees} |");
}
Directory.CreateDirectory(Path.GetDirectoryName(outFile)!);
File.WriteAllText(outFile, sb.ToString().Replace("\n", "\r\n").Replace("\r\r\n", "\r\n"), new UTF8Encoding(false));
Console.WriteLine($"{rows.Count} tags, {rows.Count(r => r.Trees != "")} with a tree. Report: {outFile}");
if (missingFallback.Count > 0) Console.WriteLine($"MISSING from has_unique_mission_tree: {string.Join(", ", missingFallback)}");

static string FindModRoot()
{
    var dir = new DirectoryInfo(Directory.GetCurrentDirectory());
    for (var d = dir; d != null; d = d.Parent)
        if (Directory.Exists(Path.Combine(d.FullName, "common")) && Directory.Exists(Path.Combine(d.FullName, "missions")))
            return d.FullName;
    return dir.FullName;
}

record CountryInfo(string Name, int? Capital, string? TechGroup, string? Government, string? Reform);
record Row(string Tag, string Name, int? Capital, string CapitalName, string Region, string Tech, string Government,
    int Size, string Pack, string Class, string Trees);

record struct GameDate(int Y, int M, int D) : IComparable<GameDate>
{
    public int CompareTo(GameDate o) => (Y, M, D).CompareTo((o.Y, o.M, o.D));
    public static GameDate? Parse(string s)
    {
        var m = Regex.Match(s, @"^(\d+)\.(\d+)\.(\d+)$");
        return m.Success ? new GameDate(int.Parse(m.Groups[1].Value), int.Parse(m.Groups[2].Value), int.Parse(m.Groups[3].Value)) : null;
    }
}

// Minimal Paradox script reader: key = value, key = { ... }, bare values in lists. Comments stripped.
class Node
{
    public string? Key;
    public string? Value;
    public List<Node> Children = new();
}

static class Pdx
{
    public static Node ParseFile(string path)
    {
        var text = File.ReadAllText(path);
        var tokens = Tokenize(text);
        var i = 0;
        var rootNode = new Node();
        ParseBlock(tokens, ref i, rootNode);
        return rootNode;
    }

    static List<string> Tokenize(string text)
    {
        var list = new List<string>();
        var i = 0;
        while (i < text.Length)
        {
            var c = text[i];
            if (char.IsWhiteSpace(c) || c == '﻿') { i++; continue; }
            if (c == '#') { while (i < text.Length && text[i] != '\n') i++; continue; }
            if (c is '{' or '}' or '=') { list.Add(c.ToString()); i++; continue; }
            if (c == '"')
            {
                var end = text.IndexOf('"', i + 1);
                if (end < 0) end = text.Length - 1;
                list.Add(text.Substring(i + 1, end - i - 1));
                i = end + 1;
                continue;
            }
            var start = i;
            while (i < text.Length && !char.IsWhiteSpace(text[i]) && text[i] is not ('{' or '}' or '=' or '#' or '"')) i++;
            list.Add(text[start..i]);
        }
        return list;
    }

    static void ParseBlock(List<string> t, ref int i, Node parent)
    {
        while (i < t.Count)
        {
            if (t[i] == "}") { i++; return; }
            if (t[i] == "{") { i++; var anon = new Node(); ParseBlock(t, ref i, anon); parent.Children.Add(anon); continue; }
            var word = t[i++];
            if (i < t.Count && t[i] == "=")
            {
                i++;
                var n = new Node { Key = word };
                if (i < t.Count && t[i] == "{") { i++; ParseBlock(t, ref i, n); }
                else if (i < t.Count) n.Value = t[i++];
                parent.Children.Add(n);
            }
            else parent.Children.Add(new Node { Value = word });
        }
    }

    // Value of KEY at the start date: top-level assignments, then dated blocks up to the date, in order.
    public static string? ValueAtDate(Node file, string key, GameDate date)
    {
        string? value = null;
        foreach (var n in file.Children)
        {
            if (n.Key == key && n.Value != null) value = n.Value;
            else if (n.Key != null && GameDate.Parse(n.Key) is GameDate d && d.CompareTo(date) <= 0)
                foreach (var c in n.Children)
                    if (c.Key == key && c.Value != null) value = c.Value;
        }
        return value;
    }

    // Visit every node under N; "negated" is true inside NOT = { } (and NOR).
    public static void Walk(Node n, Action<Node, bool> visit, bool negated = false)
    {
        foreach (var c in n.Children)
        {
            visit(c, negated);
            Walk(c, visit, negated || c.Key is "NOT" or "NOR");
        }
    }
}
