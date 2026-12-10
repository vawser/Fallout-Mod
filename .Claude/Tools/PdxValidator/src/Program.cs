using System.Diagnostics;
using System.Text;
using PdxValidator;
using PdxValidator.Checks;

var opts = Options.Parse(args);
if (opts == null) return 2;

var sw = Stopwatch.StartNew();
Console.Error.WriteLine($"Mod:  {opts.ModRoot}");
Console.Error.WriteLine($"Game: {opts.GameRoot}");

var fs = new GameFileSystem(opts.ModRoot, opts.GameRoot);
Console.Error.WriteLine($"Indexed {fs.AllFiles.Count()} effective files ({fs.ReplacedVanillaFiles.Count} vanilla files hidden by replace_path) in {sw.ElapsedMilliseconds} ms");

var db = new ModDatabase(fs, opts.DocsDir);
Console.Error.WriteLine($"Built indexes in {sw.ElapsedMilliseconds} ms: {db.Events.Count} events, {db.ScriptedEffects.Count} scripted effects, " +
                        $"{db.ScriptedTriggers.Count} scripted triggers, {db.Modifiers.Count} modifiers, {db.Sprites.Count} sprites, " +
                        $"{db.CountryTags.Count} tags, {db.KnownKeys.Count} known keywords");

var sink = new DiagnosticSink();
var checks = new (string id, Action run)[]
{
    ("parse", () => StructureChecks.Parse(db, sink)),
    ("encoding", () => StructureChecks.Encoding(db, sink)),
    ("loc-dup", () => StructureChecks.LocDuplicates(db, sink)),
    ("event-dup", () => EventChecks.Duplicates(db, sink)),
    ("event-ns", () => EventChecks.Namespaces(db, sink)),
    ("event-ref", () => EventChecks.References(db, sink)),
    ("event-loc", () => EventChecks.Localisation(db, sink)),
    ("event-pic", () => EventChecks.Pictures(db, sink)),
    ("on-action", () => EventChecks.OnActions(db, sink)),
    ("gfx-texture", () => ReferenceChecks.GfxTextures(db, sink)),
    ("modifier", () => ReferenceChecks.Modifiers(db, sink)),
    ("decision-loc", () => ReferenceChecks.Decisions(db, sink)),
    ("mission", () => ReferenceChecks.Missions(db, sink)),
    ("tags", () => ReferenceChecks.Tags(db, sink)),
    ("unknown-key", () => ScriptChecks.UnknownKeys(db, sink, opts.Enabled("unknown-key"), opts.Enabled("unknown-tag"))),
    ("scripted-param", () => ScriptChecks.ScriptedCalls(db, sink)),
    ("flag", () => ScriptChecks.Flags(db, sink)),
    ("variable", () => ScriptChecks.Variables(db, sink)),
};

foreach (var (id, run) in checks)
{
    // unknown-key also drives unknown-tag
    bool wanted = id == "unknown-key"
        ? opts.Enabled("unknown-key") || opts.Enabled("unknown-tag")
        : opts.Enabled(id);
    if (!wanted) continue;
    try { run(); }
    catch (Exception ex) { sink.Add("internal", Severity.Error, "(validator)", 0, $"Check '{id}' crashed: {ex}"); }
}

var knownFile = opts.KnownFile ?? Path.Combine(opts.ModRoot, ".Claude", "Tools", "PdxValidator", "known_issues.txt");
var all = KnownIssues.Apply(sink.Items, knownFile, opts.Enabled);
var results = all
    .Where(d => d.Severity >= opts.MinSeverity)
    .Where(d => opts.PathFilter == null || d.File.Contains(opts.PathFilter, StringComparison.OrdinalIgnoreCase))
    .OrderBy(d => d.Check).ThenByDescending(d => d.Severity).ThenBy(d => d.File, StringComparer.OrdinalIgnoreCase).ThenBy(d => d.Line)
    .ToList();

Report.WriteSummary(results, Console.Out);
if (opts.OutFile != null)
{
    File.WriteAllText(opts.OutFile, Report.Markdown(results, opts), new UTF8Encoding(false));
    Console.Error.WriteLine($"Report written to {opts.OutFile}");
}
else
{
    foreach (var d in results)
        Console.WriteLine($"{Report.Sev(d.Severity)} [{d.Check}] {d.Location}: {d.Message}");
}
Console.Error.WriteLine($"Done in {sw.ElapsedMilliseconds} ms");
return results.Any(d => d.Severity == Severity.Error) ? 1 : 0;

sealed class Options
{
    public string ModRoot { get; set; } = "";
    public string GameRoot { get; set; } = @"F:\SteamLibrary\steamapps\common\Europa Universalis IV";
    public string DocsDir { get; set; } = "";
    public HashSet<string>? Only { get; set; }
    public HashSet<string> Skip { get; } = new(StringComparer.OrdinalIgnoreCase);
    public Severity MinSeverity { get; set; } = Severity.Info;
    public string? OutFile { get; set; }
    public string? KnownFile { get; set; }
    public string? PathFilter { get; set; }

    public bool Enabled(string id) => (Only == null || Only.Contains(id)) && !Skip.Contains(id);

    public static Options? Parse(string[] args)
    {
        var o = new Options();
        for (int i = 0; i < args.Length; i++)
        {
            string Next() => i + 1 < args.Length ? args[++i] : throw new ArgumentException($"Missing value for {args[i]}");
            switch (args[i])
            {
                case "--mod": o.ModRoot = Next(); break;
                case "--game": o.GameRoot = Next(); break;
                case "--docs": o.DocsDir = Next(); break;
                case "--only": o.Only = Next().Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToHashSet(StringComparer.OrdinalIgnoreCase); break;
                case "--skip": foreach (var s in Next().Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)) o.Skip.Add(s); break;
                case "--min":
                    o.MinSeverity = Next().ToLowerInvariant() switch
                    {
                        "error" => Severity.Error, "warn" or "warning" => Severity.Warning, _ => Severity.Info
                    };
                    break;
                case "--out": o.OutFile = Next(); break;
                case "--known": o.KnownFile = Next(); break;
                case "--path": o.PathFilter = Next().Replace('\\', '/'); break;
                case "-h": case "--help":
                    Console.WriteLine("""
                        PdxValidator: static checks for an EU4 mod (no game launch).
                          --mod <dir>      mod root (default: walk up from CWD to a folder with descriptor.mod)
                          --game <dir>     EU4 install (default F:\SteamLibrary\steamapps\common\Europa Universalis IV)
                          --docs <dir>     script_docs folder (default <mod>/# Development/script_docs)
                          --only a,b       run only these checks
                          --skip a,b       skip these checks
                          --min level      info | warn | error (default info)
                          --path text      only report diagnostics whose file path contains text
                          --out file.md    write a Markdown report instead of listing to stdout
                          --known file     accepted-issue list (default <mod>/.Claude/Tools/PdxValidator/known_issues.txt)
                        Checks: parse encoding loc-dup event-dup event-ns event-ref event-loc event-pic on-action
                                gfx-texture modifier decision-loc mission tags unknown-key unknown-tag scripted-param flag variable
                        """);
                    return null;
                default:
                    Console.Error.WriteLine($"Unknown argument {args[i]} (try --help)");
                    return null;
            }
        }

        if (o.ModRoot == "")
        {
            var dir = new DirectoryInfo(Environment.CurrentDirectory);
            while (dir != null && !File.Exists(Path.Combine(dir.FullName, "descriptor.mod"))) dir = dir.Parent;
            if (dir == null)
            {
                dir = new DirectoryInfo(AppContext.BaseDirectory);
                while (dir != null && !File.Exists(Path.Combine(dir.FullName, "descriptor.mod"))) dir = dir.Parent;
            }
            if (dir == null) { Console.Error.WriteLine("Could not find descriptor.mod; pass --mod"); return null; }
            o.ModRoot = dir.FullName;
        }
        if (o.DocsDir == "") o.DocsDir = Path.Combine(o.ModRoot, "# Development", "script_docs");
        if (!Directory.Exists(o.GameRoot)) { Console.Error.WriteLine($"Game folder not found: {o.GameRoot}"); return null; }
        return o;
    }
}

static class Report
{
    public static string Sev(Severity s) => s switch { Severity.Error => "ERROR", Severity.Warning => "WARN ", _ => "INFO " };

    public static void WriteSummary(List<Diagnostic> results, TextWriter w)
    {
        w.WriteLine();
        w.WriteLine($"{"check",-16} {"errors",7} {"warns",7} {"infos",7}");
        foreach (var g in results.GroupBy(d => d.Check).OrderBy(g => g.Key))
            w.WriteLine($"{g.Key,-16} {g.Count(d => d.Severity == Severity.Error),7} {g.Count(d => d.Severity == Severity.Warning),7} {g.Count(d => d.Severity == Severity.Info),7}");
        w.WriteLine($"{"TOTAL",-16} {results.Count(d => d.Severity == Severity.Error),7} {results.Count(d => d.Severity == Severity.Warning),7} {results.Count(d => d.Severity == Severity.Info),7}");
        w.WriteLine();
    }

    public static string Markdown(List<Diagnostic> results, Options o)
    {
        var sb = new StringBuilder();
        sb.AppendLine("# PdxValidator report");
        sb.AppendLine();
        sb.AppendLine($"Generated {DateTime.Now:yyyy-MM-dd HH:mm} — mod `{o.ModRoot}`");
        sb.AppendLine();
        var sw = new StringWriter();
        WriteSummary(results, sw);
        sb.AppendLine("```");
        sb.Append(sw.ToString().Trim('\r', '\n'));
        sb.AppendLine();
        sb.AppendLine("```");
        foreach (var g in results.GroupBy(d => d.Check).OrderBy(g => g.Key))
        {
            sb.AppendLine();
            sb.AppendLine($"## {g.Key} ({g.Count()})");
            sb.AppendLine();
            foreach (var d in g)
                sb.AppendLine($"- **{Sev(d.Severity).Trim()}** `{d.Location}` — {d.Message.Replace("|", "\\|")}");
        }
        return sb.ToString();
    }
}
