using System.IO.Compression;
using System.Text;
using PdxValidator.Parsing;

namespace PdxValidator;

public enum Origin { Vanilla, Dlc, Mod }

/// <summary>A file in the merged virtual file system.</summary>
public sealed class SourceFile
{
    /// <summary>Game-relative path with forward slashes, e.g. "events/Flavour - Primm.txt".</summary>
    public required string RelativePath { get; init; }
    public required Origin Origin { get; init; }
    /// <summary>Absolute path on disk (loose files) or null for zip entries.</summary>
    public string? DiskPath { get; init; }
    public Func<byte[]>? ZipReader { get; init; }

    public bool IsMod => Origin == Origin.Mod;

    private byte[]? _bytes;
    public byte[] Bytes => _bytes ??= DiskPath != null ? File.ReadAllBytes(DiskPath) : ZipReader!();

    public bool HasUtf8Bom => Bytes.Length >= 3 && Bytes[0] == 0xEF && Bytes[1] == 0xBB && Bytes[2] == 0xBF;

    private string? _text;
    public string Text => _text ??= Decode(Bytes);

    private List<Node>? _ast;
    private List<ParseError>? _errors;
    public List<Node> Ast { get { EnsureParsed(); return _ast!; } }
    public List<ParseError> ParseErrors { get { EnsureParsed(); return _errors!; } }

    private void EnsureParsed()
    {
        if (_ast != null) return;
        _errors = new List<ParseError>();
        _ast = Parser.Parse(this, Text, _errors);
    }

    private static readonly Encoding StrictUtf8 = new UTF8Encoding(false, true);
    private static readonly Encoding Win1252;

    static SourceFile()
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        Win1252 = Encoding.GetEncoding(1252);
    }

    public static string Decode(byte[] b)
    {
        if (b.Length >= 3 && b[0] == 0xEF && b[1] == 0xBB && b[2] == 0xBF)
            return Encoding.UTF8.GetString(b, 3, b.Length - 3);
        try { return StrictUtf8.GetString(b); }
        catch (DecoderFallbackException) { return Win1252.GetString(b); }
    }

    public string FileName => Path.GetFileName(RelativePath);
    public override string ToString() => $"{Origin}:{RelativePath}";
}

/// <summary>
/// Merged view of vanilla + DLC zips + mod, honouring the mod's replace_path entries
/// and same-path shadowing.
/// </summary>
public sealed class GameFileSystem
{
    public string ModRoot { get; }
    public string GameRoot { get; }
    public IReadOnlyList<string> ReplacePaths { get; }

    private readonly Dictionary<string, SourceFile> _files = new(StringComparer.OrdinalIgnoreCase);
    public IEnumerable<SourceFile> AllFiles => _files.Values;

    /// <summary>Vanilla files hidden by replace_path (still useful as a reference corpus).</summary>
    public List<SourceFile> ReplacedVanillaFiles { get; } = new();

    private static readonly string[] SkipModDirs = { ".git", ".Claude", ".claude", ".Archive", "# Development" };

    public GameFileSystem(string modRoot, string gameRoot)
    {
        ModRoot = Path.GetFullPath(modRoot);
        GameRoot = Path.GetFullPath(gameRoot);
        ReplacePaths = ReadReplacePaths();

        LoadVanilla();
        LoadDlcZips();
        LoadMod();
    }

    private List<string> ReadReplacePaths()
    {
        var result = new List<string>();
        var desc = Path.Combine(ModRoot, "descriptor.mod");
        if (!File.Exists(desc)) return result;
        var sf = new SourceFile { RelativePath = "descriptor.mod", Origin = Origin.Mod, DiskPath = desc };
        foreach (var n in sf.Ast)
            if (n.Key == "replace_path" && n.Value != null)
                result.Add(n.Value.Replace('\\', '/').TrimEnd('/'));
        return result;
    }

    public bool IsReplaced(string rel)
    {
        var dir = Path.GetDirectoryName(rel)?.Replace('\\', '/') ?? "";
        // EU4's replace_path covers the folder itself; subfolders are treated as replaced too.
        return ReplacePaths.Any(rp => dir.Equals(rp, StringComparison.OrdinalIgnoreCase)
                                      || dir.StartsWith(rp + "/", StringComparison.OrdinalIgnoreCase));
    }

    private static readonly string[] ContentDirs =
        { "common", "events", "decisions", "missions", "localisation", "interface", "gfx", "history",
          "map", "customizable_localization", "music", "sound", "tutorial", "hints" };

    private static readonly HashSet<string> IndexedExtensions = new(StringComparer.OrdinalIgnoreCase)
        { ".txt", ".yml", ".gfx", ".gui", ".csv", ".dds", ".tga", ".png", ".map", ".lua", ".bmp", ".asset", ".mesh", ".anim", ".ogg", ".wav" };

    private void LoadVanilla()
    {
        foreach (var top in ContentDirs)
        {
            var dir = Path.Combine(GameRoot, top);
            if (!Directory.Exists(dir)) continue;
            foreach (var f in Directory.EnumerateFiles(dir, "*", SearchOption.AllDirectories))
            {
                if (!IndexedExtensions.Contains(Path.GetExtension(f))) continue;
                var rel = Rel(GameRoot, f);
                var sf = new SourceFile { RelativePath = rel, Origin = Origin.Vanilla, DiskPath = f };
                if (IsReplaced(rel)) { ReplacedVanillaFiles.Add(sf); continue; }
                _files[rel] = sf;
            }
        }
    }

    private void LoadDlcZips()
    {
        foreach (var sub in new[] { "dlc", "builtin_dlc" })
        {
            var dir = Path.Combine(GameRoot, sub);
            if (!Directory.Exists(dir)) continue;
            foreach (var zipPath in Directory.EnumerateFiles(dir, "*.zip", SearchOption.AllDirectories))
            {
                try
                {
                    using var zip = ZipFile.OpenRead(zipPath);
                    foreach (var e in zip.Entries)
                    {
                        if (e.FullName.EndsWith('/')) continue;
                        if (!IndexedExtensions.Contains(Path.GetExtension(e.FullName))) continue;
                        var rel = e.FullName.Replace('\\', '/');
                        if (IsReplaced(rel) || _files.ContainsKey(rel)) continue;
                        var zp = zipPath; var name = e.FullName;
                        _files[rel] = new SourceFile
                        {
                            RelativePath = rel, Origin = Origin.Dlc,
                            ZipReader = () =>
                            {
                                using var z = ZipFile.OpenRead(zp);
                                using var s = z.GetEntry(name)!.Open();
                                using var ms = new MemoryStream();
                                s.CopyTo(ms);
                                return ms.ToArray();
                            }
                        };
                    }
                }
                catch (InvalidDataException) { /* not a real zip */ }
            }
        }
    }

    private void LoadMod()
    {
        foreach (var f in Directory.EnumerateFiles(ModRoot, "*", SearchOption.AllDirectories))
        {
            var rel = Rel(ModRoot, f);
            var first = rel.Split('/')[0];
            if (SkipModDirs.Contains(first, StringComparer.OrdinalIgnoreCase)) continue;
            if (!rel.Contains('/')) continue; // root files (descriptor, readme...)
            if (!IndexedExtensions.Contains(Path.GetExtension(f))) continue;
            _files[rel] = new SourceFile { RelativePath = rel, Origin = Origin.Mod, DiskPath = f };
        }
    }

    private static string Rel(string root, string full) =>
        Path.GetRelativePath(root, full).Replace('\\', '/');

    public bool Exists(string rel) => _files.ContainsKey(NormalizePath(rel));

    public SourceFile? Get(string rel) => _files.TryGetValue(NormalizePath(rel), out var f) ? f : null;

    public static string NormalizePath(string p)
    {
        p = p.Replace('\\', '/');
        while (p.Contains("//")) p = p.Replace("//", "/");
        return p.TrimStart('/');
    }

    /// <summary>Effective files under a folder (recursive), optionally filtered by extension.</summary>
    public IEnumerable<SourceFile> Under(string folder, string? ext = null, bool recursive = true)
    {
        folder = NormalizePath(folder).TrimEnd('/') + "/";
        return _files.Values
            .Where(f => f.RelativePath.StartsWith(folder, StringComparison.OrdinalIgnoreCase)
                        && (recursive || !f.RelativePath[folder.Length..].Contains('/'))
                        && (ext == null || f.RelativePath.EndsWith(ext, StringComparison.OrdinalIgnoreCase)))
            .OrderBy(f => f.RelativePath, StringComparer.OrdinalIgnoreCase);
    }

    /// <summary>Vanilla files under a folder including those hidden by replace_path (reference corpus).</summary>
    public IEnumerable<SourceFile> VanillaReference(string folder, string ext = ".txt")
    {
        folder = NormalizePath(folder).TrimEnd('/') + "/";
        return ReplacedVanillaFiles.Concat(_files.Values.Where(f => f.Origin == Origin.Vanilla))
            .Where(f => f.RelativePath.StartsWith(folder, StringComparison.OrdinalIgnoreCase)
                        && f.RelativePath.EndsWith(ext, StringComparison.OrdinalIgnoreCase));
    }
}
