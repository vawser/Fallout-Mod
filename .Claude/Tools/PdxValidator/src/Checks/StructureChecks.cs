using PdxValidator.Parsing;

namespace PdxValidator.Checks;

/// <summary>parse, encoding, loc-dup.</summary>
public static class StructureChecks
{
    public static void Parse(ModDatabase db, DiagnosticSink sink)
    {
        foreach (var f in db.ModScriptFiles.Concat(db.Fs.AllFiles.Where(f => f.IsMod &&
                     (f.RelativePath.EndsWith(".gfx", StringComparison.OrdinalIgnoreCase) ||
                      f.RelativePath.EndsWith(".gui", StringComparison.OrdinalIgnoreCase)))))
        {
            foreach (var e in f.ParseErrors)
                sink.Add("parse", Severity.Error, f, e.Line, e.Message);
        }

        // Unexpected top-level keys: usually a brace closed too early.
        foreach (var f in db.Fs.Under("events", ".txt").Where(f => f.IsMod))
            foreach (var n in f.Ast)
            {
                if (n.Key == null)
                    sink.Add("parse", Severity.Error, n, $"Bare value '{n.Value}' at top level of an events file");
                else if (!db.VanillaEventTopKeys.Contains(n.Key))
                    sink.Add("parse", Severity.Error, n,
                        $"'{n.Key}' at top level of an events file: a '}}' above probably closes the event too early");
            }

        foreach (var f in db.Fs.Under("decisions", ".txt").Where(f => f.IsMod))
            foreach (var n in f.Ast)
                if (n.Key is not ("country_decisions" or "province_decisions"))
                    sink.Add("parse", Severity.Error, n,
                        $"'{n.Key ?? n.Value}' at top level of a decisions file: expected country_decisions/province_decisions (brace slip?)");
    }

    public static void Encoding(ModDatabase db, DiagnosticSink sink)
    {
        foreach (var p in db.Loc.Problems)
            sink.Add("encoding", p.IsError ? Severity.Error : Severity.Warning, p.File, p.Line, p.Message);

        foreach (var f in db.ModScriptFiles)
        {
            if (f.HasUtf8Bom && !f.RelativePath.StartsWith("history/", StringComparison.OrdinalIgnoreCase))
                sink.Add("encoding", Severity.Info, f, 1,
                    "Script file has a UTF-8 BOM; EU4 scripts are normally ANSI (Windows-1252). Usually harmless, but non-ASCII text may display wrongly");
        }
    }

    public static void LocDuplicates(ModDatabase db, DiagnosticSink sink)
    {
        foreach (var (lang, dict) in db.Loc.ByLanguage)
        {
            if (lang != "l_english") continue; // other languages mirror English; avoid N× noise
            foreach (var (key, entries) in dict)
            {
                var mod = entries.Where(e => e.File.IsMod).ToList();

                // A vanilla file the mod doesn't shadow (same path) is still loaded; if it defines the same key
                // with different text, the game reports a hash collision and either value may show.
                // Keys under localisation/replace/ override everything, so they are fine.
                var vanilla = entries.Where(e => !e.File.IsMod).ToList();
                var plainMod = mod.Where(e => !e.File.RelativePath.Contains("/replace/", StringComparison.OrdinalIgnoreCase)).ToList();
                if (plainMod.Count > 0 && vanilla.Count > 0 && plainMod.Count == mod.Count
                    && vanilla.Any(v => v.Text != plainMod[0].Text))
                {
                    var v = vanilla[0];
                    sink.Add("loc-dup", Severity.Warning, plainMod[0].File, plainMod[0].Line,
                        $"Loc key '{key}' also defined by vanilla {v.File.RelativePath}:{v.Line} (\"{(v.Text.Length > 40 ? v.Text[..40] + "…" : v.Text)}\"), " +
                        "a file the mod doesn't shadow; move the mod's value to localisation/replace/ so it wins");
                }

                if (mod.Count < 2) continue;
                var differ = mod.Select(e => e.Text).Distinct().Count() > 1;
                sink.Add("loc-dup", differ ? Severity.Warning : Severity.Info, mod[^1].File, mod[^1].Line,
                    $"Loc key '{key}' defined {mod.Count}× ({string.Join(", ", mod.Take(4).Select(e => $"{e.File.RelativePath}:{e.Line}"))})" +
                    (differ ? " with different text; which one wins depends on load order" : " (same text)"));
            }
        }
    }
}
