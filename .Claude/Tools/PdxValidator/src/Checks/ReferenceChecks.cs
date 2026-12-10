using System.Text.RegularExpressions;
using PdxValidator.Parsing;

namespace PdxValidator.Checks;

/// <summary>gfx-texture, modifier, decision-loc, mission, tags.</summary>
public static class ReferenceChecks
{
    public static void GfxTextures(ModDatabase db, DiagnosticSink sink)
    {
        foreach (var s in db.Sprites.Values.Where(s => s.Node.File.IsMod))
        {
            if (string.IsNullOrEmpty(s.Texture)) continue;
            if (db.Fs.Exists(s.Texture)) continue;
            var alt = new[] { ".dds", ".tga", ".png" }
                .Select(e => Path.ChangeExtension(s.Texture, e))
                .FirstOrDefault(p => db.Fs.Exists(p));
            if (alt != null)
                sink.Add("gfx-texture", Severity.Info, s.Node,
                    $"Sprite '{s.Name}' texture '{s.Texture}' only exists as '{Path.GetFileName(alt)}' (engine falls back to the other extension; fix the path to be explicit)");
            else
                sink.Add("gfx-texture", Severity.Warning, s.Node,
                    $"Sprite '{s.Name}' texture '{s.Texture}' not found in mod, vanilla or DLC zips");
        }
        foreach (var f in db.Fs.AllFiles.Where(f => f.IsMod && f.RelativePath.EndsWith(".gfx", StringComparison.OrdinalIgnoreCase)))
        {
            var bad = f.Ast.SelectMany(r => r.Descendants())
                .Where(n => n.Key != null && n.Key.Equals("allwaystransparent", StringComparison.OrdinalIgnoreCase)).ToList();
            if (bad.Count > 0)
                sink.Add("gfx-texture", Severity.Warning, bad[0],
                    $"Misspelled 'allwaystransparent' ×{bad.Count} in this file (engine key is 'alwaystransparent'); the setting is ignored");
        }
    }

    private static readonly string[] AddModifierKeys =
        { "add_country_modifier", "add_province_modifier", "add_permanent_province_modifier", "add_ruler_modifier",
          "add_trade_modifier", "add_disaster_modifier", "add_province_triggered_modifier", "add_triggered_modifier" };

    private static readonly string[] NamedModifierKeys =
        { "has_country_modifier", "has_province_modifier", "has_ruler_modifier", "remove_country_modifier",
          "remove_province_modifier", "remove_ruler_modifier", "has_triggered_modifier",
          "remove_province_triggered_modifier", "add_province_triggered_modifier", "add_triggered_modifier",
          "remove_triggered_modifier" };

    public static void Modifiers(ModDatabase db, DiagnosticSink sink)
    {
        foreach (var f in db.ModScriptFiles)
            foreach (var n in f.Ast.SelectMany(r => r.Descendants()))
            {
                if (n.Key == null) continue;
                string? name = null;
                Node at = n;
                if (n.IsBlock && AddModifierKeys.Contains(n.Key, StringComparer.OrdinalIgnoreCase))
                {
                    if (n.Key.Equals("add_trade_modifier", StringComparison.OrdinalIgnoreCase)) continue; // free-form key
                    var c = n.Child("name");
                    if (c == null) continue;
                    name = c.Value; at = c;
                }
                else if (n.IsLeaf && NamedModifierKeys.Contains(n.Key, StringComparer.OrdinalIgnoreCase))
                    name = n.Value;
                if (string.IsNullOrEmpty(name) || name.Contains('$')) continue;
                if (!db.Modifiers.ContainsKey(name))
                    sink.Add("modifier", Severity.Error, at, $"Modifier '{name}' is not defined in event/static/triggered modifiers");
                else if (n.Key.StartsWith("add_", StringComparison.OrdinalIgnoreCase) && !db.Loc.Has(name)
                         && db.Modifiers[name].File.IsMod && !n.Ancestors().Any(a => a.Key == "hidden_effect")
                         && !n.IsYes("hidden"))
                    sink.Add("modifier", Severity.Info, at, $"Modifier '{name}' has no English loc (shows its raw key)");
            }
    }

    public static void Decisions(ModDatabase db, DiagnosticSink sink)
    {
        foreach (var f in db.Fs.Under("decisions", ".txt").Where(f => f.IsMod))
            foreach (var group in f.Ast.Where(n => n.IsBlock))
                foreach (var dec in group.Kids.Where(k => k.Key != null && k.IsBlock))
                {
                    foreach (var suffix in new[] { "_title", "_desc" })
                        if (!db.Loc.Has(dec.Key + suffix))
                            sink.Add("decision-loc", suffix == "_title" ? Severity.Error : Severity.Warning, dec,
                                $"Decision '{dec.Key}' is missing loc key '{dec.Key}{suffix}'");
                    if (dec.Child("potential") == null)
                        sink.Add("decision-loc", Severity.Warning, dec, $"Decision '{dec.Key}' has no potential block (visible to everyone)");
                }
    }

    public static void Missions(ModDatabase db, DiagnosticSink sink)
    {
        foreach (var f in db.Fs.Under("missions", ".txt").Where(f => f.IsMod))
            foreach (var tree in f.Ast.Where(n => n.IsBlock && n.Key != null))
                foreach (var m in tree.Kids.Where(k => k.IsBlock && k.Key != null && k.Child("icon") != null))
                {
                    var icon = m.ChildValue("icon")!;
                    if (!db.Sprites.ContainsKey("GFX_" + icon) && !db.Sprites.ContainsKey(icon))
                        sink.Add("mission", Severity.Warning, m.Child("icon")!, $"Mission '{m.Key}' icon sprite 'GFX_{icon}' is not defined");
                    foreach (var suffix in new[] { "_title", "_desc" })
                        if (!db.Loc.Has(m.Key + suffix))
                            sink.Add("mission", Severity.Error, m, $"Mission '{m.Key}' is missing loc key '{m.Key}{suffix}'");
                    foreach (var req in m.ChildrenNamed("required_missions").SelectMany(r => r.Kids))
                        if (req.Value != null && !MissionExists(db, req.Value))
                            sink.Add("mission", Severity.Error, req, $"Mission '{m.Key}' requires unknown mission '{req.Value}'");
                }
    }

    private static HashSet<string>? _missionNames;
    private static bool MissionExists(ModDatabase db, string name)
    {
        _missionNames ??= db.Fs.Under("missions", ".txt")
            .SelectMany(f => f.Ast.Where(n => n.IsBlock).SelectMany(t => t.Kids.Where(k => k.IsBlock && k.Key != null)))
            .Select(k => k.Key!).ToHashSet(StringComparer.OrdinalIgnoreCase);
        return _missionNames.Contains(name);
    }

    public static void Tags(ModDatabase db, DiagnosticSink sink)
    {
        var referenced = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var (tag, n) in db.CountryTags)
        {
            var path = "common/" + n.Value!.Replace('\\', '/');
            referenced.Add(GameFileSystem.NormalizePath(path));
            if (!db.Fs.Exists(path))
                sink.Add("tags", Severity.Error, n, $"Tag {tag} points at missing file '{path}'");
            if (!db.Loc.Has(tag))
                sink.Add("tags", Severity.Warning, n, $"Tag {tag} has no name loc key '{tag}'");
            if (!db.Loc.Has(tag + "_ADJ"))
                sink.Add("tags", Severity.Warning, n, $"Tag {tag} has no adjective loc key '{tag}_ADJ'");
            if (tag is not ("REB" or "PIR" or "NAT") && !db.Fs.Exists($"gfx/flags/{tag}.tga"))
                sink.Add("tags", Severity.Warning, n, $"Tag {tag} has no flag gfx/flags/{tag}.tga");
        }
        foreach (var f in db.Fs.Under("common/countries", ".txt").Where(f => f.IsMod))
            if (!referenced.Contains(f.RelativePath))
                sink.Add("tags", Severity.Info, f, 0, "Country file is not referenced by any country_tags entry (unused)");
    }
}
