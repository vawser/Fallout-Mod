using System.Text.RegularExpressions;
using PdxValidator.Parsing;

namespace PdxValidator.Checks;

/// <summary>unknown-key, unknown-tag, scripted-param, flag, variable.</summary>
public static class ScriptChecks
{
    /// <summary>Folder → depth at which script (trigger/effect) keys start.</summary>
    private static readonly (string folder, int depth)[] ScriptContexts =
    {
        ("events/", 1), ("decisions/", 2), ("missions/", 2), ("common/on_actions/", 1),
        ("common/scripted_effects/", 1), ("common/scripted_triggers/", 1),
    };

    private static int? ScriptDepth(SourceFile f)
    {
        foreach (var (folder, depth) in ScriptContexts)
            if (f.RelativePath.StartsWith(folder, StringComparison.OrdinalIgnoreCase)) return depth;
        return null;
    }

    /// <summary>Keys whose children are data, not triggers/effects.</summary>
    private static readonly HashSet<string> OpaqueParents = new(StringComparer.OrdinalIgnoreCase)
    {
        "trigger_switch", "effect_switch", "random_list", "events", "random_events", "color", "revolutionary_colors",
    };

    private static bool IsSkippableKey(string k) =>
        k.Length == 0 || k.All(c => char.IsDigit(c) || c == '.' || c == '-')
        || k.IndexOfAny(new[] { '$', ':', '@', '[', ']', '.', '|' }) >= 0;

    /// <summary>Depth of definition-name nodes per folder (their children are fields, not calls).</summary>
    private static int DefinitionDepth(SourceFile f) =>
        f.RelativePath.StartsWith("decisions/", StringComparison.OrdinalIgnoreCase) ||
        f.RelativePath.StartsWith("missions/", StringComparison.OrdinalIgnoreCase) ? 1 : 0;

    /// <summary>
    /// scripted-param: calls to mod scripted effects/triggers anywhere in mod script.
    /// Missing required $PARAM$ → Warning (the literal "$PARAM$" ends up in the game).
    /// Extra parameter the definition never reads → Info.
    /// </summary>
    public static void ScriptedCalls(ModDatabase db, DiagnosticSink sink)
    {
        foreach (var f in db.ModScriptFiles)
        {
            var defDepth = DefinitionDepth(f);
            Walk(f.Ast, 0);

            void Walk(IEnumerable<Node> nodes, int depth)
            {
                foreach (var n in nodes)
                {
                    var def = n.Key != null && depth > defDepth ? db.FindScripted(n.Key) : null;
                    if (def != null)
                    {
                        var given = n.IsBlock
                            ? n.Kids.Where(k => k.Key != null).Select(k => k.Key!).ToHashSet(StringComparer.OrdinalIgnoreCase)
                            : new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                        var missing = def.Required.Where(p => !given.Contains(p)).ToList();
                        if (missing.Count > 0)
                            sink.Add("scripted-param", Severity.Warning, n,
                                $"'{n.Key}' called without required parameter(s) {string.Join(", ", missing.Select(m => "$" + m + "$"))} (definition {def.Node.Location})");
                        foreach (var k in n.Kids.Where(k => k.Key != null && !def.Params.Contains(k.Key!) && !IsSkippableKey(k.Key!)))
                            sink.Add("scripted-param", Severity.Info, k,
                                $"'{n.Key}' is passed '{k.Key}', which its definition never uses (definition {def.Node.Location})");
                        continue; // argument values are data, not script
                    }
                    if (n.Children != null) Walk(n.Children, depth + 1);
                }
            }
        }
    }

    public static void UnknownKeys(ModDatabase db, DiagnosticSink sink, bool reportKeys, bool reportTags)
    {
        foreach (var f in db.ModScriptFiles)
        {
            var minDepth = ScriptDepth(f);
            if (minDepth == null) continue;
            var defDepth = DefinitionDepth(f);
            Walk(f.Ast, 0);

            void Walk(IEnumerable<Node> nodes, int depth)
            {
                foreach (var n in nodes)
                {
                    // A scripted effect/trigger call: its children are arguments, not script.
                    if (n.Key != null && depth > defDepth && n.IsBlock && db.FindScripted(n.Key) != null) continue;

                    if (n.Key != null && depth >= minDepth)
                    {
                        var parentKey = n.Parent?.Key;
                        if (parentKey != null && OpaqueParents.Contains(parentKey) && n.Key != "on_trigger")
                        {
                            // children of switches/random_list are values or weights; still walk their bodies
                        }
                        else if (!IsSkippableKey(n.Key))
                        {
                            if (EngineRejected.TryGetValue(n.Key, out var instead))
                                sink.Add("unknown-key", Severity.Error, n,
                                    $"'{n.Key}' is listed in script_docs but the game rejects it (\"Unknown trigger type\"); use {instead}");
                            else if (n.Key.Equals("add", StringComparison.OrdinalIgnoreCase)
                                && n.Parent?.Key?.Equals("modifier", StringComparison.OrdinalIgnoreCase) == true
                                && n.Parent.Parent?.Key?.Equals("ai_chance", StringComparison.OrdinalIgnoreCase) == true)
                                sink.Add("unknown-key", Severity.Error, n,
                                    "'add' is not allowed in an event option's ai_chance modifier (the game reads it as an unknown trigger); use 'factor'");
                            else if (ModDatabase.IsTagLike(n.Key) && !ReservedUpper.Contains(n.Key))
                            {
                                if (reportTags && !db.CountryTags.ContainsKey(n.Key))
                                    sink.Add("unknown-tag", Severity.Warning, n, $"'{n.Key}' looks like a country scope but is not a defined tag");
                            }
                            else if (reportKeys && !IsKnown(db, n.Key))
                                sink.Add("unknown-key", Severity.Warning, n,
                                    $"Unknown key '{n.Key}': not an engine trigger/effect/scope seen in vanilla or script_docs, nor a mod scripted effect/trigger");
                        }
                    }
                    if (n.Children != null) Walk(n.Children, depth + 1);
                }
            }
        }
    }

    /// <summary>Uppercase three-letter keywords that are not country tags.</summary>
    /// <summary>
    /// Keys that script_docs lists but the game rejects at load (seen in error.log), with the replacement.
    /// Add to this when error.log reports "Unknown trigger type" for a documented key.
    /// </summary>
    private static readonly Dictionary<string, string> EngineRejected = new(StringComparer.OrdinalIgnoreCase)
    {
        ["num_of_vassals"] = "'vassal = <int>' (number of vassals) or 'num_of_subjects = <int>'",
    };

    private static readonly HashSet<string> ReservedUpper = new(StringComparer.Ordinal)
        { "AND", "NOT", "NOR", "ADM", "DIP", "MIL", "ROOT", "FROM", "PREV", "THIS" };

    private static bool IsKnown(ModDatabase db, string key) =>
        db.KnownKeys.Contains(key) || db.FindScripted(key) != null || db.MapNames.Contains(key)
        || ReservedUpper.Contains(key)
        || key.StartsWith("event_target", StringComparison.OrdinalIgnoreCase);

    // ---------------------------------------------------------------- flags

    private static readonly Regex SetFlagRx = new(@"^set_([a-z_]+?)_flag$", RegexOptions.Compiled | RegexOptions.IgnoreCase);
    private static readonly Regex HasFlagRx = new(@"^(has|had)_([a-z_]+?)_flag$", RegexOptions.Compiled | RegexOptions.IgnoreCase);

    private sealed record FlagUse(string Kind, string Name, Node At);

    public static void Flags(ModDatabase db, DiagnosticSink sink)
    {
        var sets = new List<FlagUse>();
        var checks = new List<FlagUse>();
        foreach (var f in db.ModScriptFiles)
            foreach (var n in f.Ast.SelectMany(r => r.Descendants().Prepend(r)))
            {
                if (n.Key == null) continue;
                var s = SetFlagRx.Match(n.Key);
                if (s.Success && n.Value != null) { sets.Add(new FlagUse(s.Groups[1].Value.ToLowerInvariant(), n.Value, n)); continue; }
                var h = HasFlagRx.Match(n.Key);
                if (h.Success)
                {
                    var name = n.IsLeaf ? n.Value : n.ChildValue("flag");
                    if (name != null) checks.Add(new FlagUse(h.Groups[2].Value.ToLowerInvariant(), name, n));
                }
            }

        var setByKind = sets.GroupBy(x => x.Kind).ToDictionary(g => g.Key, g => g.Select(x => x.Name).Distinct(StringComparer.OrdinalIgnoreCase).ToList());

        foreach (var group in checks.GroupBy(c => (c.Kind, Name: c.Name.ToLowerInvariant())))
        {
            var (kind, name) = group.Key;
            setByKind.TryGetValue(kind, out var candidates);
            if (candidates != null && candidates.Any(sname => Matches(sname, name))) continue;
            // a flag set as another kind is a likely kind mix-up
            var other = setByKind.Where(kv => kv.Key != kind && kv.Value.Any(sname => Matches(sname, name))).Select(kv => kv.Key).FirstOrDefault();
            var first = group.First().At;
            var shown = group.First().Name;
            var extra = group.Count() > 1 ? $" (checked {group.Count()}×)" : "";

            if (other != null)
            {
                sink.Add("flag", Severity.Warning, first, $"{kind} flag '{shown}' is checked but only ever set as a {other} flag{extra}");
                continue;
            }
            if (DebugFlagRx.IsMatch(name))
            {
                sink.Add("flag", Severity.Info, first, $"{kind} flag '{shown}' is a debug switch, set from the console (set_global_flag){extra}");
                continue;
            }
            if (VanillaFlags(db).Contains(name))
            {
                sink.Add("flag", Severity.Info, first,
                    $"{kind} flag '{shown}' is never set by the mod; it is a vanilla flag (leftover from a copied vanilla file), so the check is always false{extra}");
                continue;
            }
            var suggestion = candidates?.Where(c => !WildRx.IsMatch(c))
                .Select(c => (c, d: Distance(c.ToLowerInvariant(), name)))
                .Where(x => x.d <= Math.Max(2, name.Length / 5))
                .OrderBy(x => x.d).Select(x => x.c).FirstOrDefault();
            sink.Add("flag", Severity.Warning, first,
                $"{kind} flag '{shown}' is checked but never set anywhere in the mod{extra}" +
                (suggestion != null ? $"; did you mean '{suggestion}'?" : ""));
        }
    }

    private static readonly Regex DebugFlagRx = new(@"^enable_[a-z_]*logging$", RegexOptions.Compiled | RegexOptions.IgnoreCase);

    private static HashSet<string>? _vanillaFlags;
    /// <summary>Every flag name vanilla script sets or checks (including files hidden by replace_path).</summary>
    private static HashSet<string> VanillaFlags(ModDatabase db)
    {
        if (_vanillaFlags != null) return _vanillaFlags;
        var set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var folder in new[] { "events", "decisions", "missions", "common" })
            foreach (var f in db.Fs.VanillaReference(folder))
                foreach (var n in f.Ast.SelectMany(r => r.Descendants().Prepend(r)))
                {
                    if (n.Key == null || !n.Key.EndsWith("_flag", StringComparison.OrdinalIgnoreCase)) continue;
                    var v = n.IsLeaf ? n.Value : n.ChildValue("flag");
                    if (v != null) set.Add(v);
                }
        return _vanillaFlags = set;
    }

    private static int Distance(string a, string b)
    {
        var d = new int[a.Length + 1, b.Length + 1];
        for (int i = 0; i <= a.Length; i++) d[i, 0] = i;
        for (int j = 0; j <= b.Length; j++) d[0, j] = j;
        for (int i = 1; i <= a.Length; i++)
            for (int j = 1; j <= b.Length; j++)
                d[i, j] = Math.Min(Math.Min(d[i - 1, j] + 1, d[i, j - 1] + 1), d[i - 1, j - 1] + (a[i - 1] == b[j - 1] ? 0 : 1));
        return d[a.Length, b.Length];
    }

    private static readonly Regex WildRx = new(@"\$[A-Za-z0-9_|]+\$|@[A-Za-z0-9_.]+", RegexOptions.Compiled);

    /// <summary>Does a set-pattern match a check-pattern? $PARAM$ and @SCOPE parts are wildcards on either side.</summary>
    private static bool Matches(string set, string check)
    {
        if (string.Equals(set, check, StringComparison.OrdinalIgnoreCase)) return true;
        bool setWild = WildRx.IsMatch(set), checkWild = WildRx.IsMatch(check);
        if (!setWild && !checkWild) return false;
        return ToRegex(set).IsMatch(Sample(check)) || ToRegex(check).IsMatch(Sample(set));
    }

    private static string Sample(string s) => WildRx.Replace(s, "WILDCARD");

    private static readonly Dictionary<string, Regex> RxCache = new();
    private static Regex ToRegex(string pattern)
    {
        if (RxCache.TryGetValue(pattern, out var rx)) return rx;
        var parts = WildRx.Split(pattern).Select(Regex.Escape);
        rx = new Regex("^" + string.Join(".*", parts) + "$", RegexOptions.IgnoreCase);
        RxCache[pattern] = rx;
        return rx;
    }

    // ---------------------------------------------------------------- variables

    private static readonly HashSet<string> VarWriters = new(StringComparer.OrdinalIgnoreCase)
        { "set_variable", "change_variable", "subtract_variable", "multiply_variable", "divide_variable",
          "export_to_variable", "round_variable", "set_variable_to_score_value" };
    private static readonly HashSet<string> VarReaders = new(StringComparer.OrdinalIgnoreCase)
        { "check_variable", "is_variable_equal" };

    public static void Variables(ModDatabase db, DiagnosticSink sink)
    {
        var written = new List<string>();
        var reads = new List<(string name, Node at)>();
        foreach (var f in db.ModScriptFiles)
            foreach (var n in f.Ast.SelectMany(r => r.Descendants()))
            {
                if (n.Key == null || !n.IsBlock) continue;
                if (VarWriters.Contains(n.Key))
                {
                    var name = n.ChildValue("which") ?? n.ChildValue("variable_name") ?? n.ChildValue("var");
                    if (name != null) written.Add(name);
                    else written.AddRange(n.Kids.Where(k => k.Key != null).Select(k => k.Key!)); // { var = value } form
                }
                else if (VarReaders.Contains(n.Key))
                {
                    var name = n.ChildValue("which") ?? n.ChildValue("var");
                    if (name != null) reads.Add((name, n));
                    else foreach (var k in n.Kids.Where(k => k.Key != null)) reads.Add((k.Key!, k));
                }
            }

        foreach (var g in reads.GroupBy(r => r.name.ToLowerInvariant()))
        {
            var name = g.First().name;
            if (written.Any(w => Matches(w, name))) continue;
            sink.Add("variable", Severity.Warning, g.First().at,
                $"Variable '{name}' is read but never written by mod script (reads as 0){(g.Count() > 1 ? $" (read {g.Count()}×)" : "")}");
        }
    }
}
