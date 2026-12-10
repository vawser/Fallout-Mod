using System.Text.RegularExpressions;
using PdxValidator.Parsing;

namespace PdxValidator;

public sealed record SpriteDef(string Name, string? Texture, Node Node);

public sealed record ScriptedDef(string Name, bool IsEffect, Node Node, HashSet<string> Params, HashSet<string> Required);

/// <summary>All cross-reference indexes built from the merged file system.</summary>
public sealed class ModDatabase
{
    public GameFileSystem Fs { get; }
    public string DocsDir { get; }

    public Localisation Loc { get; } = new();
    public Dictionary<string, SpriteDef> Sprites { get; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, List<Node>> Events { get; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, ScriptedDef> ScriptedEffects { get; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, ScriptedDef> ScriptedTriggers { get; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, Node> Modifiers { get; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, Node> CountryTags { get; } = new(StringComparer.Ordinal);
    public HashSet<string> EngineOnActions { get; } = new(StringComparer.OrdinalIgnoreCase);
    public HashSet<string> KnownKeys { get; } = new(StringComparer.OrdinalIgnoreCase);
    public HashSet<string> MapNames { get; } = new(StringComparer.OrdinalIgnoreCase);
    public HashSet<string> VanillaEventTopKeys { get; } = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>Effective (loaded) mod script files: .txt under the content folders.</summary>
    public List<SourceFile> ModScriptFiles { get; }

    public ModDatabase(GameFileSystem fs, string docsDir)
    {
        Fs = fs;
        DocsDir = docsDir;
        ModScriptFiles = fs.AllFiles
            .Where(f => f.IsMod && f.RelativePath.EndsWith(".txt", StringComparison.OrdinalIgnoreCase)
                        && !f.RelativePath.StartsWith("map/", StringComparison.OrdinalIgnoreCase)
                        && !f.RelativePath.StartsWith("music/", StringComparison.OrdinalIgnoreCase)
                        && !f.RelativePath.StartsWith("sound/", StringComparison.OrdinalIgnoreCase)
                        && !f.RelativePath.StartsWith("common/province_names/", StringComparison.OrdinalIgnoreCase))
            .OrderBy(f => f.RelativePath, StringComparer.OrdinalIgnoreCase)
            .ToList();

        Loc.Load(fs.Under("localisation", ".yml"));
        LoadSprites();
        LoadEvents();
        LoadScripted();
        LoadModifiers();
        LoadTags();
        LoadEngineOnActions();
        LoadMapNames();
        LoadKnownKeys();
    }

    private void LoadSprites()
    {
        foreach (var f in Fs.AllFiles.Where(f => f.RelativePath.EndsWith(".gfx", StringComparison.OrdinalIgnoreCase)))
        {
            foreach (var n in f.Ast.SelectMany(r => r.Descendants().Prepend(r)))
            {
                if (n.Key == null || !n.IsBlock || !n.Key.EndsWith("type", StringComparison.OrdinalIgnoreCase)) continue;
                var name = n.ChildValue("name");
                if (name == null) continue;
                var tex = n.ChildValue("texturefile") ?? n.ChildValue("textureFile1");
                // Mod definitions shadow vanilla ones (load order: mod last).
                if (!Sprites.TryGetValue(name, out var existing) || f.IsMod || !existing.Node.File.IsMod)
                    Sprites[name] = new SpriteDef(name, tex, n);
            }
        }
    }

    private void LoadEvents()
    {
        foreach (var f in Fs.Under("events", ".txt"))
            foreach (var n in f.Ast)
            {
                if (!IsEventKey(n.Key) || !n.IsBlock) continue;
                var id = n.ChildValue("id");
                if (id == null) continue;
                if (!Events.TryGetValue(id, out var list)) Events[id] = list = new List<Node>();
                list.Add(n);
            }
    }

    public static bool IsEventKey(string? k) =>
        k != null && (k.Equals("country_event", StringComparison.OrdinalIgnoreCase)
                      || k.Equals("province_event", StringComparison.OrdinalIgnoreCase));

    private static readonly Regex ParamRx = new(@"\$([A-Za-z0-9_]+)(\|[^$]*)?\$", RegexOptions.Compiled);
    private static readonly Regex SwitchRx = new(@"^\[\[!?([A-Za-z0-9_]+)\]", RegexOptions.Compiled);

    /// <summary>
    /// All parameter names a definition uses, plus the subset that is "required":
    /// used as $X$ with no |default, and not itself a [[X] switch.
    /// </summary>
    public static (HashSet<string> all, HashSet<string> required) CollectParams(Node def)
    {
        var all = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var dollar = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var optional = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var n in def.Descendants())
        {
            foreach (var s in new[] { n.Key, n.Value })
            {
                if (s == null) continue;
                foreach (Match m in ParamRx.Matches(s))
                {
                    var p = m.Groups[1].Value;
                    all.Add(p);
                    if (m.Groups[2].Success) optional.Add(p); else dollar.Add(p);
                }
                var sw = SwitchRx.Match(s);
                if (sw.Success) { all.Add(sw.Groups[1].Value); optional.Add(sw.Groups[1].Value); }
            }
        }
        dollar.ExceptWith(optional);
        return (all, dollar);
    }

    private void LoadScripted()
    {
        foreach (var (folder, dict, isEffect) in new[]
                 {
                     ("common/scripted_effects", ScriptedEffects, true),
                     ("common/scripted_triggers", ScriptedTriggers, false)
                 })
        {
            foreach (var f in Fs.Under(folder, ".txt"))
                foreach (var n in f.Ast.Where(n => n.Key != null && n.IsBlock))
                    { var (all, req) = CollectParams(n); dict[n.Key!] = new ScriptedDef(n.Key!, isEffect, n, all, req); }
        }
    }

    private void LoadModifiers()
    {
        foreach (var folder in new[] { "common/event_modifiers", "common/static_modifiers",
                     "common/triggered_modifiers", "common/province_triggered_modifiers" })
            foreach (var f in Fs.Under(folder, ".txt"))
                foreach (var n in f.Ast.Where(n => n.Key != null && n.IsBlock))
                    Modifiers.TryAdd(n.Key!, n);
    }

    private void LoadTags()
    {
        foreach (var f in Fs.Under("common/country_tags", ".txt"))
            foreach (var n in f.Ast.Where(n => n.Key != null && n.Value != null))
                CountryTags[n.Key!] = n;
    }

    private void LoadEngineOnActions()
    {
        foreach (var f in Fs.VanillaReference("common/on_actions"))
            foreach (var n in f.Ast.Where(n => n.Key != null))
                EngineOnActions.Add(n.Key!);
    }

    private void LoadMapNames()
    {
        foreach (var name in new[] { "map/area.txt", "map/region.txt", "map/superregion.txt",
                     "map/continent.txt", "map/provincegroup.txt", "common/tradenodes/00_tradenodes.txt" })
        {
            var f = Fs.Get(name);
            if (f == null) continue;
            foreach (var n in f.Ast.Where(n => n.Key != null)) MapNames.Add(n.Key!);
        }
        foreach (var f in Fs.Under("common/tradenodes", ".txt"))
            foreach (var n in f.Ast.Where(n => n.Key != null)) MapNames.Add(n.Key!);
        foreach (var f in Fs.Under("common/colonial_regions", ".txt"))
            foreach (var n in f.Ast.Where(n => n.Key != null)) MapNames.Add(n.Key!);

        // Mod-defined content whose names double as trigger/scope keys
        // (e.g. `<building> = 1`, `<trade_good> = 5`, `<institution> = 100` in province scope).
        foreach (var folder in new[] { "common/buildings", "common/institutions", "common/tradegoods",
                     "common/advisortypes", "common/estates", "common/units", "common/ideas", "common/policies",
                     "common/government_mechanics" })
            foreach (var f in Fs.Under(folder, ".txt"))
                foreach (var n in f.Ast.Where(n => n.Key != null)) MapNames.Add(n.Key!);
        // Two-level definitions: religion groups / culture groups contain the real names.
        foreach (var folder in new[] { "common/religions", "common/cultures" })
            foreach (var f in Fs.Under(folder, ".txt"))
                foreach (var g in f.Ast.Where(n => n.Key != null && n.IsBlock))
                {
                    MapNames.Add(g.Key!);
                    foreach (var c in g.Kids.Where(c => c.Key != null && c.IsBlock)) MapNames.Add(c.Key!);
                }
    }

    private static readonly Regex DocKeyRx = new(@"^\s*([A-Za-z_][A-Za-z0-9_]*)\s*(=|<|>|\{)", RegexOptions.Compiled);
    private static readonly Regex TagLikeRx = new(@"^[A-Z][A-Z0-9]{2}$", RegexOptions.Compiled);

    /// <summary>
    /// Keyword corpus: everything the engine's own script_docs mention, plus every key used inside
    /// vanilla script bodies (events, decisions, missions, on_actions, scripted effects/triggers,
    /// and most of common/), minus the names of vanilla scripted effects/triggers (not loaded with this mod).
    /// </summary>
    private void LoadKnownKeys()
    {
        if (Directory.Exists(DocsDir))
        {
            foreach (var file in Directory.EnumerateFiles(DocsDir, "*.txt", SearchOption.AllDirectories))
                foreach (var line in File.ReadLines(file))
                {
                    var m = DocKeyRx.Match(line);
                    if (m.Success) KnownKeys.Add(m.Groups[1].Value);
                }
        }

        var vanillaScriptedNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var folder in new[] { "common/scripted_effects", "common/scripted_triggers" })
            foreach (var f in Fs.VanillaReference(folder))
                foreach (var n in f.Ast.Where(n => n.Key != null)) vanillaScriptedNames.Add(n.Key!);

        foreach (var f in Fs.VanillaReference("events"))
            foreach (var n in f.Ast.Where(n => n.Key != null)) VanillaEventTopKeys.Add(n.Key!);

        // Keys at depth >= minDepth are "script" keys rather than definition names.
        var sources = new (string folder, int minDepth)[]
        {
            ("events", 1), ("decisions", 2), ("missions", 2), ("common/on_actions", 1),
            ("common/scripted_effects", 1), ("common/scripted_triggers", 1),
            ("common/government_reforms", 1), ("common/estate_privileges", 1), ("common/estate_agendas", 1),
            ("common/disasters", 1), ("common/policies", 1), ("common/ideas", 1), ("common/cb_types", 1),
            ("common/new_diplomatic_actions", 1), ("common/government_mechanics", 1), ("common/estates", 1),
            ("common/great_projects", 1), ("common/incidents", 1), ("common/triggered_modifiers", 1),
            ("common/rebel_types", 1), ("common/ages", 1), ("common/peace_treaties", 1), ("common/buildings", 1),
            ("common/subject_types", 1), ("common/parliament_issues", 1), ("common/state_edicts", 1),
            ("common/holy_orders", 1), ("common/factions", 1), ("common/religions", 2), ("common/custom_gui", 1),
            ("common/scripted_functions", 1), ("common/imperial_reforms", 1), ("common/church_aspects", 1),
            ("common/decrees", 1), ("common/hegemons", 1), ("common/personal_deities", 1),
            ("common/fetishist_cults", 1), ("common/government_names", 1), ("common/ruler_personalities", 1),
            ("common/advisortypes", 1), ("common/diplomatic_actions", 1), ("common/estate_crown_land", 1),
            ("common/static_modifiers", 1), ("common/event_modifiers", 1), ("common/tradegoods", 1),
            ("common/trading_policies", 1), ("common/flagship_modifications", 1), ("common/mercenary_companies", 1),
            ("common/naval_doctrines", 1), ("common/professionalism", 1), ("common/isolationism", 1),
            ("common/golden_bulls", 1), ("common/defender_of_faith", 1), ("common/powerprojection", 1),
            ("common/insults", 1), ("common/institutions", 1), ("common/technologies", 1),
            ("common/religious_reforms", 1), ("common/religious_conversions", 1), ("common/revolution", 1),
            ("common/subject_type_upgrades", 1), ("common/federation_advancements", 1),
            ("common/tradecompany_investments", 1), ("common/centers_of_trade", 1), ("common/government_ranks", 1),
            ("common/client_states", 1), ("common/leader_personalities", 1), ("common/ancestor_personalities", 1),
            ("common/governments", 1), ("common/custom_ideas", 1), ("common/imperial_incidents", 1),
            ("customizable_localization", 1), ("history/countries", 0), ("history/provinces", 0),
        };
        foreach (var (folder, minDepth) in sources)
            foreach (var f in Fs.VanillaReference(folder))
                CollectKeys(f.Ast, 0, minDepth);

        foreach (var n in vanillaScriptedNames) KnownKeys.Remove(n);
        // Tags are validated separately.
        KnownKeys.RemoveWhere(k => TagLikeRx.IsMatch(k));
    }

    private void CollectKeys(IEnumerable<Node> nodes, int depth, int minDepth)
    {
        foreach (var n in nodes)
        {
            if (n.Key != null && depth >= minDepth) KnownKeys.Add(n.Key);
            if (n.Children != null) CollectKeys(n.Children, depth + 1, minDepth);
        }
    }

    public static bool IsTagLike(string s) => TagLikeRx.IsMatch(s);

    public ScriptedDef? FindScripted(string key) =>
        ScriptedEffects.TryGetValue(key, out var e) ? e : ScriptedTriggers.TryGetValue(key, out var t) ? t : null;
}
