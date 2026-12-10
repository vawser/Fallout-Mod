using PdxValidator.Parsing;

namespace PdxValidator.Checks;

/// <summary>event-dup, event-ref, event-ns, event-loc, event-pic, on-action.</summary>
public static class EventChecks
{
    public static void Duplicates(ModDatabase db, DiagnosticSink sink)
    {
        foreach (var (id, defs) in db.Events)
        {
            if (defs.Count < 2) continue;
            foreach (var d in defs.Skip(1))
                sink.Add("event-dup", Severity.Error, d,
                    $"Event id '{id}' is defined more than once (first at {defs[0].Location})");
        }
    }

    public static void Namespaces(ModDatabase db, DiagnosticSink sink)
    {
        foreach (var f in db.Fs.Under("events", ".txt").Where(f => f.IsMod))
        {
            var ns = new HashSet<string>(f.Ast.Where(n => n.Key == "namespace" && n.Value != null).Select(n => n.Value!),
                StringComparer.OrdinalIgnoreCase);
            foreach (var ev in f.Ast.Where(n => ModDatabase.IsEventKey(n.Key)))
            {
                var id = ev.ChildValue("id");
                if (id == null)
                {
                    sink.Add("event-ns", Severity.Error, ev, "Event has no id");
                    continue;
                }
                var dot = id.IndexOf('.');
                if (dot < 0) continue; // numeric id (legacy)
                var prefix = id[..dot];
                if (!ns.Contains(prefix))
                    sink.Add("event-ns", Severity.Warning, ev,
                        $"Event '{id}' uses namespace '{prefix}', which is not declared in this file");
            }
        }
    }

    /// <summary>Every place an event id is referenced from mod script.</summary>
    public static IEnumerable<(string id, Node at)> EventReferences(ModDatabase db)
    {
        foreach (var f in db.ModScriptFiles)
        {
            foreach (var n in f.Ast.SelectMany(r => r.Descendants().Prepend(r)))
            {
                if (ModDatabase.IsEventKey(n.Key) && n.IsBlock && n.Parent != null)
                {
                    var id = n.ChildValue("id");
                    if (id != null) yield return (id, n);
                }
                if (f.RelativePath.StartsWith("common/on_actions/", StringComparison.OrdinalIgnoreCase) && n.IsBlock)
                {
                    if (n.Key == "events")
                        foreach (var item in n.Kids.Where(k => k.Key == null && k.Value != null))
                            yield return (item.Value!, item);
                    else if (n.Key == "random_events")
                        foreach (var item in n.Kids.Where(k => k.Key != null && k.Value != null))
                            yield return (item.Value!, item);
                }
            }
        }
    }

    public static void References(ModDatabase db, DiagnosticSink sink)
    {
        foreach (var (id, at) in EventReferences(db))
        {
            if (id.Contains('$') || id == "0") continue;
            if (!db.Events.ContainsKey(id))
                sink.Add("event-ref", Severity.Error, at, $"Reference to undefined event '{id}'");
        }
    }

    private static IEnumerable<string> LocKeysOf(Node? n, string field)
    {
        if (n == null) yield break;
        if (n.IsLeaf) { if (!string.IsNullOrEmpty(n.Value)) yield return n.Value!; yield break; }
        // block form: desc = { trigger = {...} desc = key }
        foreach (var c in n.ChildrenNamed(field).Where(c => c.IsLeaf && c.Value != null)) yield return c.Value!;
    }

    public static void Localisation(ModDatabase db, DiagnosticSink sink)
    {
        foreach (var (id, defs) in db.Events)
        {
            var ev = defs[0];
            if (!ev.File.IsMod || ev.IsYes("hidden")) continue;

            foreach (var field in new[] { "title", "desc" })
                foreach (var node in ev.ChildrenNamed(field))
                    foreach (var key in LocKeysOf(node, field))
                        CheckKey(db, sink, node, key, $"event '{id}' {field}");

            if (!ev.ChildrenNamed("title").Any())
                sink.Add("event-loc", Severity.Warning, ev, $"Visible event '{id}' has no title");

            foreach (var opt in ev.ChildrenNamed("option"))
            {
                var name = opt.Child("name");
                if (name == null)
                {
                    sink.Add("event-loc", Severity.Warning, opt, $"Option in event '{id}' has no name (shows as raw text)");
                    continue;
                }
                foreach (var key in LocKeysOf(name, "name")) CheckKey(db, sink, name, key, $"event '{id}' option");
            }
        }
    }

    private static void CheckKey(ModDatabase db, DiagnosticSink sink, Node at, string key, string what)
    {
        if (key.Contains('$') || key.Contains(' ')) return; // parameter or literal text
        if (!db.Loc.Has(key))
            sink.Add("event-loc", Severity.Error, at, $"Missing English loc key '{key}' ({what})");
    }

    public static void Pictures(ModDatabase db, DiagnosticSink sink)
    {
        foreach (var (id, defs) in db.Events)
        {
            var ev = defs[0];
            if (!ev.File.IsMod || ev.IsYes("hidden")) continue;
            foreach (var pic in ev.ChildrenNamed("picture"))
                foreach (var name in LocKeysOf(pic, "picture"))
                    if (!db.Sprites.ContainsKey(name))
                        sink.Add("event-pic", Severity.Error, pic, $"Event '{id}' picture sprite '{name}' is not defined in any .gfx");
        }
    }

    public static void OnActions(ModDatabase db, DiagnosticSink sink)
    {
        if (db.EngineOnActions.Count == 0) return;
        foreach (var f in db.Fs.Under("common/on_actions", ".txt").Where(f => f.IsMod))
            foreach (var n in f.Ast.Where(n => n.Key != null))
                if (!db.EngineOnActions.Contains(n.Key!))
                    sink.Add("on-action", Severity.Error, n,
                        $"'{n.Key}' is not an on_action the engine knows (not in vanilla 00_on_actions.txt): it never fires");
    }
}
